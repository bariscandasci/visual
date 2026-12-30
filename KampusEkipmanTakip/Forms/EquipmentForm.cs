using KampusEkipmanTakip.Data;
using KampusEkipmanTakip.Models;

namespace KampusEkipmanTakip.Forms
{
    public partial class EquipmentForm : Form
    {
        private int _selectedId = 0;

        public EquipmentForm()
        {
            InitializeComponent();
        }

        private void EquipmentForm_Load(object? sender, EventArgs e)
        {
            LoadCategories();
            cmbCondition.SelectedIndex = 1; // Varsayılan: "İyi"
            LoadEquipments();

            // Yetki kontrolü: Sadece Admin silme yapabilsin
            if (DatabaseHelper.CurrentUser?.Role != "Admin")
            {
                btnDelete.Enabled = false;
            }
        }

        private void LoadCategories()
        {
            var categories = DatabaseHelper.GetAllCategories();
            cmbCategory.DataSource = categories;
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "Id";
        }

        private void LoadEquipments()
        {
            try
            {
                var list = DatabaseHelper.GetAllEquipments(txtSearch.Text, null, chkOnlyAvailable.Checked);
                dgvEquipments.DataSource = list.Select(x => new
                {
                    x.Id,
                    Ekipman = x.EquipmentName,
                    Kategori = x.CategoryName,
                    Durum = x.Condition,
                    GunlukUcret = x.DailyFee,
                    Musait = x.IsAvailable ? "Evet" : "Ödünçte",
                    x.CategoryId,
                    x.IsAvailable
                }).ToList();

                if (dgvEquipments.Columns["CategoryId"] != null)
                    dgvEquipments.Columns["CategoryId"].Visible = false;
                if (dgvEquipments.Columns["IsAvailable"] != null)
                    dgvEquipments.Columns["IsAvailable"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ekipmanlar yüklenemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvEquipments_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvEquipments.Rows[e.RowIndex];
            _selectedId = Convert.ToInt32(row.Cells["Id"].Value);
            txtName.Text = row.Cells["Ekipman"].Value?.ToString() ?? "";
            cmbCategory.SelectedValue = Convert.ToInt32(row.Cells["CategoryId"].Value);
            cmbCondition.Text = row.Cells["Durum"].Value?.ToString() ?? "İyi";
            txtFee.Text = row.Cells["GunlukUcret"].Value?.ToString() ?? "0";
            chkAvailable.Checked = Convert.ToBoolean(row.Cells["IsAvailable"].Value);
        }

        private bool ValidateInputs(out decimal fee)
        {
            fee = 0;
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Ekipman adı boş bırakılamaz.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbCategory.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir kategori seçin.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!decimal.TryParse(txtFee.Text, out fee) || fee < 0)
            {
                MessageBox.Show("Günlük ücret geçerli bir pozitif sayı olmalıdır.", "Doğrulama", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs(out decimal fee)) return;

            try
            {
                var eq = new Equipment
                {
                    EquipmentName = txtName.Text.Trim(),
                    CategoryId = Convert.ToInt32(cmbCategory.SelectedValue),
                    Condition = cmbCondition.Text,
                    DailyFee = fee,
                    IsAvailable = chkAvailable.Checked
                };
                DatabaseHelper.AddEquipment(eq);
                MessageBox.Show("Ekipman başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadEquipments();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ekleme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Lütfen tablodan güncellenecek ekipmanı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInputs(out decimal fee)) return;

            try
            {
                var eq = new Equipment
                {
                    Id = _selectedId,
                    EquipmentName = txtName.Text.Trim(),
                    CategoryId = Convert.ToInt32(cmbCategory.SelectedValue),
                    Condition = cmbCondition.Text,
                    DailyFee = fee,
                    IsAvailable = chkAvailable.Checked
                };
                DatabaseHelper.UpdateEquipment(eq);
                MessageBox.Show("Ekipman güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadEquipments();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Güncelleme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedId == 0)
            {
                MessageBox.Show("Lütfen silinecek ekipmanı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili ekipmanı silmek istediğinize emin misiniz?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    DatabaseHelper.DeleteEquipment(_selectedId);
                    ClearForm();
                    LoadEquipments();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Silme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearForm()
        {
            _selectedId = 0;
            txtName.Clear();
            txtFee.Text = "0";
            chkAvailable.Checked = true;
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
            cmbCondition.SelectedIndex = 1;
        }
    }
}
