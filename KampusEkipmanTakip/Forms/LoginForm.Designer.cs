namespace KampusEkipmanTakip.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            grpLogin = new GroupBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            btnLogin = new Button();
            lblHint = new Label();
            grpLogin.SuspendLayout();
            SuspendLayout();

            // lblTitle
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 64, 175);
            lblTitle.Location = new Point(25, 20);
            lblTitle.Size = new Size(370, 32);
            lblTitle.Text = "Kampüs Ekipman Takip";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblSubtitle
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.DimGray;
            lblSubtitle.Location = new Point(25, 52);
            lblSubtitle.Size = new Size(370, 22);
            lblSubtitle.Text = "Öğrenci Kulübü Ödünç & Envanter Sistemi";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;

            // grpLogin
            grpLogin.Controls.Add(lblUsername);
            grpLogin.Controls.Add(txtUsername);
            grpLogin.Controls.Add(lblPassword);
            grpLogin.Controls.Add(txtPassword);
            grpLogin.Controls.Add(chkShowPassword);
            grpLogin.Controls.Add(btnLogin);
            grpLogin.Font = new Font("Segoe UI", 9.5F);
            grpLogin.Location = new Point(35, 90);
            grpLogin.Size = new Size(350, 210);
            grpLogin.TabStop = false;
            grpLogin.Text = "Kullanıcı Girişi";

            // lblUsername
            lblUsername.Location = new Point(20, 32);
            lblUsername.Size = new Size(120, 20);
            lblUsername.Text = "Kullanıcı Adı:";

            // txtUsername
            txtUsername.Location = new Point(20, 55);
            txtUsername.Size = new Size(305, 25);

            // lblPassword
            lblPassword.Location = new Point(20, 92);
            lblPassword.Size = new Size(120, 20);
            lblPassword.Text = "Şifre:";

            // txtPassword
            txtPassword.Location = new Point(20, 115);
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(305, 25);

            // chkShowPassword
            chkShowPassword.Location = new Point(20, 146);
            chkShowPassword.Size = new Size(150, 22);
            chkShowPassword.Text = "Şifreyi Göster";
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

            // btnLogin
            btnLogin.BackColor = Color.FromArgb(30, 64, 175);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.ForeColor = Color.White;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.Location = new Point(20, 172);
            btnLogin.Size = new Size(305, 30);
            btnLogin.Text = "Giriş Yap";
            btnLogin.Click += btnLogin_Click;

            // lblHint
            lblHint.Font = new Font("Segoe UI", 8.5F);
            lblHint.ForeColor = Color.Gray;
            lblHint.Location = new Point(35, 310);
            lblHint.Size = new Size(350, 35);
            lblHint.Text = "Örnek Giriş -> Admin: admin / 1234  |  Görevli: gorevli / 1234";
            lblHint.TextAlign = ContentAlignment.MiddleCenter;

            // LoginForm
            AcceptButton = btnLogin;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(420, 360);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(grpLogin);
            Controls.Add(lblHint);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Giriş - Kampüs Ekipman Takip";
            grpLogin.ResumeLayout(false);
            grpLogin.PerformLayout();
            ResumeLayout(false);
        }

        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private GroupBox grpLogin = null!;
        private Label lblUsername = null!;
        private TextBox txtUsername = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private CheckBox chkShowPassword = null!;
        private Button btnLogin = null!;
        private Label lblHint = null!;
    }
}
