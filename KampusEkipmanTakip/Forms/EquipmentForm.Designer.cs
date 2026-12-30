namespace KampusEkipmanTakip.Forms
{
    partial class EquipmentForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpForm = new GroupBox();
            lblName = new Label();
            txtName = new TextBox();
            lblCat = new Label();
            cmbCategory = new ComboBox();
            lblCond = new Label();
            cmbCondition = new ComboBox();
            lblFee = new Label();
            txtFee = new TextBox();
            chkAvailable = new CheckBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();

            grpFilter = new GroupBox();
            lblSearch = new Label();
            txtSearch = new TextBox();
            chkOnlyAvailable = new CheckBox();
            btnSearch = new Button();

            dgvEquipments = new DataGridView();

            grpForm.SuspendLayout();
            grpFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEquipments).BeginInit();
            SuspendLayout();

            // grpForm
            grpForm.Controls.AddRange(new Control[] {
                lblName, txtName, lblCat, cmbCategory, lblCond, cmbCondition,
                lblFee, txtFee, chkAvailable, btnAdd, btnUpdate, btnDelete, btnClear
            });
            grpForm.Location = new Point(15, 12);
            grpForm.Size = new Size(300, 410);
            grpForm.Text = "Ekipman Bilgileri";

            lblName.Location = new Point(15, 28);
            lblName.Size = new Size(150, 20);
            lblName.Text = "Ekipman Adı:";
            txtName.Location = new Point(15, 50);
            txtName.Size = new Size(265, 23);

            lblCat.Location = new Point(15, 85);
            lblCat.Size = new Size(150, 20);
            lblCat.Text = "Kategori:";
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Location = new Point(15, 107);
            cmbCategory.Size = new Size(265, 23);

            lblCond.Location = new Point(15, 142);
            lblCond.Size = new Size(150, 20);
            lblCond.Text = "Durum / Kondisyon:";
            cmbCondition.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCondition.Items.AddRange(new object[] { "Yeni", "İyi", "Orta", "Bakımda" });
            cmbCondition.Location = new Point(15, 164);
            cmbCondition.Size = new Size(265, 23);

            lblFee.Location = new Point(15, 199);
            lblFee.Size = new Size(200, 20);
            lblFee.Text = "Günlük Katkı Payı (TL):";
            txtFee.Location = new Point(15, 221);
            txtFee.Size = new Size(265, 23);
            txtFee.Text = "0";

            chkAvailable.Checked = true;
            chkAvailable.Location = new Point(15, 255);
            chkAvailable.Size = new Size(200, 24);
            chkAvailable.Text = "Ödünç Vermeye Müsait";

            btnAdd.BackColor = Color.FromArgb(5, 150, 105);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(15, 295);
            btnAdd.Size = new Size(125, 34);
            btnAdd.Text = "Ekle";
            btnAdd.Click += btnAdd_Click;

            btnUpdate.BackColor = Color.FromArgb(37, 99, 235);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(155, 295);
            btnUpdate.Size = new Size(125, 34);
            btnUpdate.Text = "Güncelle";
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.BackColor = Color.Crimson;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(15, 340);
            btnDelete.Size = new Size(125, 34);
            btnDelete.Text = "Sil";
            btnDelete.Click += btnDelete_Click;

            btnClear.Location = new Point(155, 340);
            btnClear.Size = new Size(125, 34);
            btnClear.Text = "Temizle";
            btnClear.Click += (s, e) => ClearForm();

            // grpFilter
            grpFilter.Controls.AddRange(new Control[] { lblSearch, txtSearch, chkOnlyAvailable, btnSearch });
            grpFilter.Location = new Point(330, 12);
            grpFilter.Size = new Size(560, 65);
            grpFilter.Text = "Ara & Filtrele";

            lblSearch.Location = new Point(12, 27);
            lblSearch.Size = new Size(65, 20);
            lblSearch.Text = "Ara:";
            txtSearch.Location = new Point(55, 24);
            txtSearch.Size = new Size(200, 23);

            chkOnlyAvailable.Location = new Point(270, 26);
            chkOnlyAvailable.Size = new Size(160, 22);
            chkOnlyAvailable.Text = "Sadece Müsait Olanlar";
            chkOnlyAvailable.CheckedChanged += (s, e) => LoadEquipments();

            btnSearch.Location = new Point(445, 22);
            btnSearch.Size = new Size(100, 27);
            btnSearch.Text = "Filtrele";
            btnSearch.Click += (s, e) => LoadEquipments();

            // dgvEquipments
            dgvEquipments.AllowUserToAddRows = false;
            dgvEquipments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEquipments.Location = new Point(330, 88);
            dgvEquipments.MultiSelect = false;
            dgvEquipments.ReadOnly = true;
            dgvEquipments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEquipments.Size = new Size(560, 334);
            dgvEquipments.CellClick += dgvEquipments_CellClick;

            // EquipmentForm
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(905, 440);
            Controls.Add(grpForm);
            Controls.Add(grpFilter);
            Controls.Add(dgvEquipments);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ekipman Yönetimi (CRUD)";
            Load += EquipmentForm_Load;

            grpForm.ResumeLayout(false);
            grpForm.PerformLayout();
            grpFilter.ResumeLayout(false);
            grpFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEquipments).EndInit();
            ResumeLayout(false);
        }

        private GroupBox grpForm = null!;
        private Label lblName = null!;
        private TextBox txtName = null!;
        private Label lblCat = null!;
        private ComboBox cmbCategory = null!;
        private Label lblCond = null!;
        private ComboBox cmbCondition = null!;
        private Label lblFee = null!;
        private TextBox txtFee = null!;
        private CheckBox chkAvailable = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;
        private GroupBox grpFilter = null!;
        private Label lblSearch = null!;
        private TextBox txtSearch = null!;
        private CheckBox chkOnlyAvailable = null!;
        private Button btnSearch = null!;
        private DataGridView dgvEquipments = null!;
    }
}
