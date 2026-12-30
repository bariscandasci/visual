namespace KampusEkipmanTakip.Forms
{
    partial class AdminForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpCategories = new GroupBox();
            lblCatName = new Label();
            txtCategoryName = new TextBox();
            btnAddCat = new Button();
            btnDeleteCat = new Button();
            dgvCategories = new DataGridView();

            grpUsers = new GroupBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            lblRole = new Label();
            cmbRole = new ComboBox();
            btnAddUser = new Button();
            btnDeleteUser = new Button();
            dgvUsers = new DataGridView();

            grpCategories.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            grpUsers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();

            // grpCategories
            grpCategories.Controls.AddRange(new Control[] {
                lblCatName, txtCategoryName, btnAddCat, btnDeleteCat, dgvCategories
            });
            grpCategories.Location = new Point(15, 12);
            grpCategories.Size = new Size(340, 410);
            grpCategories.Text = "Kategori Yönetimi";

            lblCatName.Location = new Point(15, 28);
            lblCatName.Size = new Size(150, 20);
            lblCatName.Text = "Yeni Kategori Adı:";
            txtCategoryName.Location = new Point(15, 50);
            txtCategoryName.Size = new Size(310, 23);

            btnAddCat.BackColor = Color.FromArgb(5, 150, 105);
            btnAddCat.FlatStyle = FlatStyle.Flat;
            btnAddCat.ForeColor = Color.White;
            btnAddCat.Location = new Point(15, 82);
            btnAddCat.Size = new Size(148, 30);
            btnAddCat.Text = "Kategori Ekle";
            btnAddCat.Click += btnAddCat_Click;

            btnDeleteCat.BackColor = Color.Crimson;
            btnDeleteCat.FlatStyle = FlatStyle.Flat;
            btnDeleteCat.ForeColor = Color.White;
            btnDeleteCat.Location = new Point(177, 82);
            btnDeleteCat.Size = new Size(148, 30);
            btnDeleteCat.Text = "Seçiliyi Sil";
            btnDeleteCat.Click += btnDeleteCat_Click;

            dgvCategories.AllowUserToAddRows = false;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategories.Location = new Point(15, 125);
            dgvCategories.MultiSelect = false;
            dgvCategories.ReadOnly = true;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(310, 270);

            // grpUsers
            grpUsers.Controls.AddRange(new Control[] {
                lblUsername, txtUsername, lblPassword, txtPassword,
                lblFullName, txtFullName, lblRole, cmbRole,
                btnAddUser, btnDeleteUser, dgvUsers
            });
            grpUsers.Location = new Point(370, 12);
            grpUsers.Size = new Size(500, 410);
            grpUsers.Text = "Kullanıcı Yönetimi";

            lblUsername.Location = new Point(15, 28);
            lblUsername.Size = new Size(120, 20);
            lblUsername.Text = "Kullanıcı Adı:";
            txtUsername.Location = new Point(15, 50);
            txtUsername.Size = new Size(220, 23);

            lblPassword.Location = new Point(255, 28);
            lblPassword.Size = new Size(120, 20);
            lblPassword.Text = "Şifre:";
            txtPassword.Location = new Point(255, 50);
            txtPassword.Size = new Size(225, 23);

            lblFullName.Location = new Point(15, 82);
            lblFullName.Size = new Size(150, 20);
            lblFullName.Text = "Ad Soyad:";
            txtFullName.Location = new Point(15, 104);
            txtFullName.Size = new Size(220, 23);

            lblRole.Location = new Point(255, 82);
            lblRole.Size = new Size(120, 20);
            lblRole.Text = "Rol:";
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Items.AddRange(new object[] { "Staff", "Admin" });
            cmbRole.Location = new Point(255, 104);
            cmbRole.Size = new Size(225, 23);

            btnAddUser.BackColor = Color.FromArgb(37, 99, 235);
            btnAddUser.FlatStyle = FlatStyle.Flat;
            btnAddUser.ForeColor = Color.White;
            btnAddUser.Location = new Point(15, 138);
            btnAddUser.Size = new Size(220, 30);
            btnAddUser.Text = "Kullanıcı Ekle";
            btnAddUser.Click += btnAddUser_Click;

            btnDeleteUser.BackColor = Color.Crimson;
            btnDeleteUser.FlatStyle = FlatStyle.Flat;
            btnDeleteUser.ForeColor = Color.White;
            btnDeleteUser.Location = new Point(255, 138);
            btnDeleteUser.Size = new Size(225, 30);
            btnDeleteUser.Text = "Seçili Kullanıcıyı Sil";
            btnDeleteUser.Click += btnDeleteUser_Click;

            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.Location = new Point(15, 180);
            dgvUsers.MultiSelect = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(465, 215);

            // AdminForm
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(885, 435);
            Controls.Add(grpCategories);
            Controls.Add(grpUsers);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Admin Paneli - Kategori ve Kullanıcı Yönetimi";
            Load += AdminForm_Load;

            grpCategories.ResumeLayout(false);
            grpCategories.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            grpUsers.ResumeLayout(false);
            grpUsers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
        }

        private GroupBox grpCategories = null!;
        private Label lblCatName = null!;
        private TextBox txtCategoryName = null!;
        private Button btnAddCat = null!;
        private Button btnDeleteCat = null!;
        private DataGridView dgvCategories = null!;

        private GroupBox grpUsers = null!;
        private Label lblUsername = null!;
        private TextBox txtUsername = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private Label lblFullName = null!;
        private TextBox txtFullName = null!;
        private Label lblRole = null!;
        private ComboBox cmbRole = null!;
        private Button btnAddUser = null!;
        private Button btnDeleteUser = null!;
        private DataGridView dgvUsers = null!;
    }
}
