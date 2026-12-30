using KampusEkipmanTakip.Data;
using KampusEkipmanTakip.Models;

namespace KampusEkipmanTakip.Forms
{
    public partial class BorrowForm : Form
    {
        private List<Equipment> _availableEquipments = new();

        public BorrowForm()
        {
            InitializeComponent();
        }

        private void BorrowForm_Load(object? sender, EventArgs e)
        {
            dtpBorrowDate.Value = DateTime.Today;
            dtpDueDate.Value = DateTime.Today.AddDays(3);
            LoadAvailableEquipments();
            LoadBorrowings();
        }

        private void LoadAvailableEquipments()
        {
            _availableEquipments = DatabaseHelper.GetAllEquipments("", null, onlyAvailable: true);
            cmbEquipment.DataSource = null;
            cmbEquipment.DataSource = _availableEquipments;
            cmbEquipment.DisplayMember = "EquipmentName";
            cmbEquipment.ValueMember = "Id";
            UpdateCostPreview();
        }

        private void LoadBorrowings()
        {
            string mode = "All";
            if (rbActive.Checked) mode = "Active";
            else if (rbReturned.Checked) mode = "Returned";

            var list = DatabaseHelper.GetAllBorrowings(mode);
            dgvBorrowings.DataSource = list.Select(b => new
            {
                b.Id,
                b.EquipmentId,
                Ekipman = b.EquipmentName,
                Ogrenci = b.BorrowerName,
                Telefon = b.BorrowerPhone,
                Verilis = b.BorrowDate.ToString("dd.MM.yyyy"),
                IadeTarihi = b.DueDate.ToString("dd.MM.yyyy"),
                Tutar = $"{b.TotalCost:N0} TL",
                Durum = b.IsReturned ? "İade Edildi" : "Ödünçte",
                b.IsReturned
            }).ToList();

            if (dgvBorrowings.Columns["EquipmentId"] != null)
                dgvBorrowings.Columns["EquipmentId"].Visible = false;
            if (dgvBorrowings.Columns["IsReturned"] != null)
                dgvBorrowings.Columns["IsReturned"].Visible = false;
        }

        private decimal CalculateTotalCost()
        {
            if (cmbEquipment.SelectedItem is not Equipment eq) return 0;
            int days = (dtpDueDate.Value.Date - dtpBorrowDate.Value.Date).Days;
            if (days < 1) days = 1; // En az 1 gün sayılır
            return days * eq.DailyFee;
        }

        private void UpdateCostPreview()
        {
            lblEstimatedCost.Text = $"Toplam Tutar: {CalculateTotalCost():N0} TL";
        }

        private void btnLend_Click(object? sender, EventArgs e)
        {
            if (cmbEquipment.SelectedItem is not Equipment selectedEq)
            {
                MessageBox.Show("Müsait ekipman bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtBorrowerName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Lütfen öğrenci adı ve telefon numarasını girin.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dtpDueDate.Value.Date < dtpBorrowDate.Value.Date)
            {
                MessageBox.Show("İade tarihi veriliş tarihinden önce olamaz!", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var borrowing = new Borrowing
                {
                    EquipmentId = selectedEq.Id,
                    BorrowerName = txtBorrowerName.Text.Trim(),
                    BorrowerPhone = txtPhone.Text.Trim(),
                    BorrowDate = dtpBorrowDate.Value.Date,
                    DueDate = dtpDueDate.Value.Date,
                    TotalCost = CalculateTotalCost(),
                    CreatedByUserId = DatabaseHelper.CurrentUser?.Id ?? 1
                };

                DatabaseHelper.CreateBorrowing(borrowing);
                MessageBox.Show("Ekipman ödünç verildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtBorrowerName.Clear();
                txtPhone.Clear();
                LoadAvailableEquipments();
                LoadBorrowings();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"İşlem sırasında hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReturn_Click(object? sender, EventArgs e)
        {
            if (dgvBorrowings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen tablodan iade alınacak kaydı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvBorrowings.SelectedRows[0];
            bool isReturned = Convert.ToBoolean(row.Cells["IsReturned"].Value);
            if (isReturned)
            {
                MessageBox.Show("Bu ekipman zaten iade edilmiş.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int borrowingId = Convert.ToInt32(row.Cells["Id"].Value);
            int equipmentId = Convert.ToInt32(row.Cells["EquipmentId"].Value);

            try
            {
                DatabaseHelper.ReturnBorrowing(borrowingId, equipmentId);
                MessageBox.Show("Ekipman iade alındı ve tekrar müsait duruma getirildi.", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadAvailableEquipments();
                LoadBorrowings();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"İade hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
