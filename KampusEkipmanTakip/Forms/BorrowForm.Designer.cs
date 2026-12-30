namespace KampusEkipmanTakip.Forms
{
    partial class BorrowForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpBorrow = new GroupBox();
            lblEquipment = new Label();
            cmbEquipment = new ComboBox();
            lblBorrower = new Label();
            txtBorrowerName = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblBorrowDate = new Label();
            dtpBorrowDate = new DateTimePicker();
            lblDueDate = new Label();
            dtpDueDate = new DateTimePicker();
            lblEstimatedCost = new Label();
            btnLend = new Button();

            grpFilter = new GroupBox();
            rbAll = new RadioButton();
            rbActive = new RadioButton();
            rbReturned = new RadioButton();
            btnReturn = new Button();

            dgvBorrowings = new DataGridView();

            grpBorrow.SuspendLayout();
            grpFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBorrowings).BeginInit();
            SuspendLayout();

            // grpBorrow
            grpBorrow.Controls.AddRange(new Control[] {
                lblEquipment, cmbEquipment, lblBorrower, txtBorrowerName,
                lblPhone, txtPhone, lblBorrowDate, dtpBorrowDate,
                lblDueDate, dtpDueDate, lblEstimatedCost, btnLend
            });
            grpBorrow.Location = new Point(15, 12);
            grpBorrow.Size = new Size(310, 420);
            grpBorrow.Text = "Yeni Ödünç Verme";

            lblEquipment.Location = new Point(15, 28);
            lblEquipment.Size = new Size(200, 20);
            lblEquipment.Text = "Müsait Ekipman Seçin:";
            cmbEquipment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEquipment.Location = new Point(15, 50);
            cmbEquipment.Size = new Size(275, 23);
            cmbEquipment.SelectedIndexChanged += (s, e) => UpdateCostPreview();

            lblBorrower.Location = new Point(15, 85);
            lblBorrower.Size = new Size(200, 20);
            lblBorrower.Text = "Öğrenci Adı Soyadı:";
            txtBorrowerName.Location = new Point(15, 107);
            txtBorrowerName.Size = new Size(275, 23);

            lblPhone.Location = new Point(15, 142);
            lblPhone.Size = new Size(200, 20);
            lblPhone.Text = "Telefon Numarası:";
            txtPhone.Location = new Point(15, 164);
            txtPhone.Size = new Size(275, 23);

            lblBorrowDate.Location = new Point(15, 199);
            lblBorrowDate.Size = new Size(200, 20);
            lblBorrowDate.Text = "Veriliş Tarihi:";
            dtpBorrowDate.Format = DateTimePickerFormat.Short;
            dtpBorrowDate.Location = new Point(15, 221);
            dtpBorrowDate.Size = new Size(275, 23);
            dtpBorrowDate.ValueChanged += (s, e) => UpdateCostPreview();

            lblDueDate.Location = new Point(15, 256);
            lblDueDate.Size = new Size(200, 20);
            lblDueDate.Text = "Planlanan İade Tarihi:";
            dtpDueDate.Format = DateTimePickerFormat.Short;
            dtpDueDate.Location = new Point(15, 278);
            dtpDueDate.Size = new Size(275, 23);
            dtpDueDate.ValueChanged += (s, e) => UpdateCostPreview();

            lblEstimatedCost.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblEstimatedCost.ForeColor = Color.FromArgb(30, 64, 175);
            lblEstimatedCost.Location = new Point(15, 316);
            lblEstimatedCost.Size = new Size(275, 24);
            lblEstimatedCost.Text = "Toplam Tutar: 0 TL";

            btnLend.BackColor = Color.FromArgb(5, 150, 105);
            btnLend.FlatStyle = FlatStyle.Flat;
            btnLend.ForeColor = Color.White;
            btnLend.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLend.Location = new Point(15, 355);
            btnLend.Size = new Size(275, 38);
            btnLend.Text = "Ekipmanı Ödünç Ver";
            btnLend.Click += btnLend_Click;

            // grpFilter
            grpFilter.Controls.AddRange(new Control[] { rbAll, rbActive, rbReturned, btnReturn });
            grpFilter.Location = new Point(340, 12);
            grpFilter.Size = new Size(590, 65);
            grpFilter.Text = "Kayıt Filtresi & İade";

            rbAll.Checked = true;
            rbAll.Location = new Point(15, 26);
            rbAll.Size = new Size(70, 22);
            rbAll.Text = "Tümü";
            rbAll.CheckedChanged += (s, e) => LoadBorrowings();

            rbActive.Location = new Point(95, 26);
            rbActive.Size = new Size(125, 22);
            rbActive.Text = "Sadece Ödünçte";
            rbActive.CheckedChanged += (s, e) => LoadBorrowings();

            rbReturned.Location = new Point(225, 26);
            rbReturned.Size = new Size(115, 22);
            rbReturned.Text = "İade Edilenler";
            rbReturned.CheckedChanged += (s, e) => LoadBorrowings();

            btnReturn.BackColor = Color.FromArgb(217, 119, 6);
            btnReturn.FlatStyle = FlatStyle.Flat;
            btnReturn.ForeColor = Color.White;
            btnReturn.Location = new Point(390, 20);
            btnReturn.Size = new Size(185, 32);
            btnReturn.Text = "Seçili Ekipmanı İade Al";
            btnReturn.Click += btnReturn_Click;

            // dgvBorrowings
            dgvBorrowings.AllowUserToAddRows = false;
            dgvBorrowings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBorrowings.Location = new Point(340, 88);
            dgvBorrowings.MultiSelect = false;
            dgvBorrowings.ReadOnly = true;
            dgvBorrowings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBorrowings.Size = new Size(590, 344);

            // BorrowForm
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(945, 450);
            Controls.Add(grpBorrow);
            Controls.Add(grpFilter);
            Controls.Add(dgvBorrowings);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ödünç & İade İşlemleri";
            Load += BorrowForm_Load;

            grpBorrow.ResumeLayout(false);
            grpBorrow.PerformLayout();
            grpFilter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBorrowings).EndInit();
            ResumeLayout(false);
        }

        private GroupBox grpBorrow = null!;
        private Label lblEquipment = null!;
        private ComboBox cmbEquipment = null!;
        private Label lblBorrower = null!;
        private TextBox txtBorrowerName = null!;
        private Label lblPhone = null!;
        private TextBox txtPhone = null!;
        private Label lblBorrowDate = null!;
        private DateTimePicker dtpBorrowDate = null!;
        private Label lblDueDate = null!;
        private DateTimePicker dtpDueDate = null!;
        private Label lblEstimatedCost = null!;
        private Button btnLend = null!;
        private GroupBox grpFilter = null!;
        private RadioButton rbAll = null!;
        private RadioButton rbActive = null!;
        private RadioButton rbReturned = null!;
        private Button btnReturn = null!;
        private DataGridView dgvBorrowings = null!;
    }
}
