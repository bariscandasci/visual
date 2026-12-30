namespace KampusEkipmanTakip.Forms
{
    partial class MainForm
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
            menuStrip1 = new MenuStrip();
            mnuEkipmanlar = new ToolStripMenuItem();
            mnuOdunc = new ToolStripMenuItem();
            mnuRaporlar = new ToolStripMenuItem();
            mnuYonetim = new ToolStripMenuItem();
            mnuCikis = new ToolStripMenuItem();

            pnlHeader = new Panel();
            lblWelcome = new Label();
            lblRoleInfo = new Label();

            pnlCards = new Panel();
            cardTotal = new Panel();
            lblTotalTitle = new Label();
            lblTotalVal = new Label();

            cardAvailable = new Panel();
            lblAvailTitle = new Label();
            lblAvailVal = new Label();

            cardActive = new Panel();
            lblActiveTitle = new Label();
            lblActiveVal = new Label();

            cardRevenue = new Panel();
            lblRevTitle = new Label();
            lblRevVal = new Label();

            grpQuickActions = new GroupBox();
            btnOpenEquipment = new Button();
            btnOpenBorrow = new Button();
            btnOpenReports = new Button();
            btnOpenAdmin = new Button();
            btnRefresh = new Button();

            menuStrip1.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlCards.SuspendLayout();
            cardTotal.SuspendLayout();
            cardAvailable.SuspendLayout();
            cardActive.SuspendLayout();
            cardRevenue.SuspendLayout();
            grpQuickActions.SuspendLayout();
            SuspendLayout();

            // menuStrip1
            menuStrip1.Items.AddRange(new ToolStripItem[] {
                mnuEkipmanlar, mnuOdunc, mnuRaporlar, mnuYonetim, mnuCikis
            });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Size = new Size(820, 28);

            mnuEkipmanlar.Text = "Ekipman Yönetimi";
            mnuEkipmanlar.Click += (s, e) => OpenForm(new EquipmentForm());

            mnuOdunc.Text = "Ödünç / İade İşlemleri";
            mnuOdunc.Click += (s, e) => OpenForm(new BorrowForm());

            mnuRaporlar.Text = "Raporlar & Dışa Aktar";
            mnuRaporlar.Click += (s, e) => OpenForm(new ReportsForm());

            mnuYonetim.Text = "Admin (Kategori & Kullanıcı)";
            mnuYonetim.Click += (s, e) => OpenForm(new AdminForm());

            mnuCikis.Text = "Çıkış";
            mnuCikis.Click += (s, e) => this.Close();

            // pnlHeader
            pnlHeader.BackColor = Color.FromArgb(30, 64, 175);
            pnlHeader.Controls.Add(lblWelcome);
            pnlHeader.Controls.Add(lblRoleInfo);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 28);
            pnlHeader.Size = new Size(820, 75);

            lblWelcome.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(22, 12);
            lblWelcome.Size = new Size(550, 28);
            lblWelcome.Text = "Hoş Geldiniz";

            lblRoleInfo.Font = new Font("Segoe UI", 9.5F);
            lblRoleInfo.ForeColor = Color.LightSteelBlue;
            lblRoleInfo.Location = new Point(24, 42);
            lblRoleInfo.Size = new Size(550, 22);
            lblRoleInfo.Text = "Yetki: -";

            // pnlCards
            pnlCards.Controls.Add(cardTotal);
            pnlCards.Controls.Add(cardAvailable);
            pnlCards.Controls.Add(cardActive);
            pnlCards.Controls.Add(cardRevenue);
            pnlCards.Location = new Point(22, 125);
            pnlCards.Size = new Size(775, 115);

            // Kart 1
            cardTotal.BackColor = Color.White;
            cardTotal.BorderStyle = BorderStyle.FixedSingle;
            cardTotal.Controls.Add(lblTotalTitle);
            cardTotal.Controls.Add(lblTotalVal);
            cardTotal.Location = new Point(0, 5);
            cardTotal.Size = new Size(180, 100);
            lblTotalTitle.ForeColor = Color.DimGray;
            lblTotalTitle.Location = new Point(12, 15);
            lblTotalTitle.Size = new Size(155, 22);
            lblTotalTitle.Text = "Toplam Ekipman";
            lblTotalVal.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalVal.ForeColor = Color.FromArgb(30, 64, 175);
            lblTotalVal.Location = new Point(12, 42);
            lblTotalVal.Size = new Size(155, 42);
            lblTotalVal.Text = "0";

            // Kart 2
            cardAvailable.BackColor = Color.White;
            cardAvailable.BorderStyle = BorderStyle.FixedSingle;
            cardAvailable.Controls.Add(lblAvailTitle);
            cardAvailable.Controls.Add(lblAvailVal);
            cardAvailable.Location = new Point(195, 5);
            cardAvailable.Size = new Size(180, 100);
            lblAvailTitle.ForeColor = Color.DimGray;
            lblAvailTitle.Location = new Point(12, 15);
            lblAvailTitle.Size = new Size(155, 22);
            lblAvailTitle.Text = "Müsait Ekipman";
            lblAvailVal.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblAvailVal.ForeColor = Color.SeaGreen;
            lblAvailVal.Location = new Point(12, 42);
            lblAvailVal.Size = new Size(155, 42);
            lblAvailVal.Text = "0";

            // Kart 3
            cardActive.BackColor = Color.White;
            cardActive.BorderStyle = BorderStyle.FixedSingle;
            cardActive.Controls.Add(lblActiveTitle);
            cardActive.Controls.Add(lblActiveVal);
            cardActive.Location = new Point(390, 5);
            cardActive.Size = new Size(180, 100);
            lblActiveTitle.ForeColor = Color.DimGray;
            lblActiveTitle.Location = new Point(12, 15);
            lblActiveTitle.Size = new Size(155, 22);
            lblActiveTitle.Text = "Aktif Ödünçte";
            lblActiveVal.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblActiveVal.ForeColor = Color.DarkOrange;
            lblActiveVal.Location = new Point(12, 42);
            lblActiveVal.Size = new Size(155, 42);
            lblActiveVal.Text = "0";

            // Kart 4
            cardRevenue.BackColor = Color.White;
            cardRevenue.BorderStyle = BorderStyle.FixedSingle;
            cardRevenue.Controls.Add(lblRevTitle);
            cardRevenue.Controls.Add(lblRevVal);
            cardRevenue.Location = new Point(585, 5);
            cardRevenue.Size = new Size(185, 100);
            lblRevTitle.ForeColor = Color.DimGray;
            lblRevTitle.Location = new Point(12, 15);
            lblRevTitle.Size = new Size(160, 22);
            lblRevTitle.Text = "Toplam Katkı Payı";
            lblRevVal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblRevVal.ForeColor = Color.Teal;
            lblRevVal.Location = new Point(12, 45);
            lblRevVal.Size = new Size(165, 40);
            lblRevVal.Text = "0 TL";

            // grpQuickActions
            grpQuickActions.Controls.Add(btnOpenEquipment);
            grpQuickActions.Controls.Add(btnOpenBorrow);
            grpQuickActions.Controls.Add(btnOpenReports);
            grpQuickActions.Controls.Add(btnOpenAdmin);
            grpQuickActions.Controls.Add(btnRefresh);
            grpQuickActions.Font = new Font("Segoe UI", 10F);
            grpQuickActions.Location = new Point(22, 260);
            grpQuickActions.Size = new Size(775, 180);
            grpQuickActions.TabStop = false;
            grpQuickActions.Text = "Hızlı İşlem Modülleri";

            btnOpenEquipment.BackColor = Color.FromArgb(37, 99, 235);
            btnOpenEquipment.FlatStyle = FlatStyle.Flat;
            btnOpenEquipment.ForeColor = Color.White;
            btnOpenEquipment.Location = new Point(25, 40);
            btnOpenEquipment.Size = new Size(170, 60);
            btnOpenEquipment.Text = "Ekipman Listesi\n(Ekle / Düzenle)";
            btnOpenEquipment.Click += (s, e) => OpenForm(new EquipmentForm());

            btnOpenBorrow.BackColor = Color.FromArgb(5, 150, 105);
            btnOpenBorrow.FlatStyle = FlatStyle.Flat;
            btnOpenBorrow.ForeColor = Color.White;
            btnOpenBorrow.Location = new Point(210, 40);
            btnOpenBorrow.Size = new Size(170, 60);
            btnOpenBorrow.Text = "Ödünç Ver /\nİade Al";
            btnOpenBorrow.Click += (s, e) => OpenForm(new BorrowForm());

            btnOpenReports.BackColor = Color.FromArgb(124, 58, 237);
            btnOpenReports.FlatStyle = FlatStyle.Flat;
            btnOpenReports.ForeColor = Color.White;
            btnOpenReports.Location = new Point(395, 40);
            btnOpenReports.Size = new Size(170, 60);
            btnOpenReports.Text = "Raporlar &\nCSV Dışa Aktar";
            btnOpenReports.Click += (s, e) => OpenForm(new ReportsForm());

            btnOpenAdmin.BackColor = Color.FromArgb(217, 119, 6);
            btnOpenAdmin.FlatStyle = FlatStyle.Flat;
            btnOpenAdmin.ForeColor = Color.White;
            btnOpenAdmin.Location = new Point(580, 40);
            btnOpenAdmin.Size = new Size(170, 60);
            btnOpenAdmin.Text = "Admin Paneli\n(Kategori / Üye)";
            btnOpenAdmin.Click += (s, e) => OpenForm(new AdminForm());

            btnRefresh.Location = new Point(25, 120);
            btnRefresh.Size = new Size(150, 35);
            btnRefresh.Text = "İstatistikleri Yenile";
            btnRefresh.Click += (s, e) => LoadDashboard();

            // MainForm
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(820, 470);
            Controls.Add(grpQuickActions);
            Controls.Add(pnlCards);
            Controls.Add(pnlHeader);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ana Panel - Kampüs Ekipman Takip";
            Load += MainForm_Load;

            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlCards.ResumeLayout(false);
            cardTotal.ResumeLayout(false);
            cardAvailable.ResumeLayout(false);
            cardActive.ResumeLayout(false);
            cardRevenue.ResumeLayout(false);
            grpQuickActions.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private MenuStrip menuStrip1 = null!;
        private ToolStripMenuItem mnuEkipmanlar = null!;
        private ToolStripMenuItem mnuOdunc = null!;
        private ToolStripMenuItem mnuRaporlar = null!;
        private ToolStripMenuItem mnuYonetim = null!;
        private ToolStripMenuItem mnuCikis = null!;
        private Panel pnlHeader = null!;
        private Label lblWelcome = null!;
        private Label lblRoleInfo = null!;
        private Panel pnlCards = null!;
        private Panel cardTotal = null!;
        private Label lblTotalTitle = null!;
        private Label lblTotalVal = null!;
        private Panel cardAvailable = null!;
        private Label lblAvailTitle = null!;
        private Label lblAvailVal = null!;
        private Panel cardActive = null!;
        private Label lblActiveTitle = null!;
        private Label lblActiveVal = null!;
        private Panel cardRevenue = null!;
        private Label lblRevTitle = null!;
        private Label lblRevVal = null!;
        private GroupBox grpQuickActions = null!;
        private Button btnOpenEquipment = null!;
        private Button btnOpenBorrow = null!;
        private Button btnOpenReports = null!;
        private Button btnOpenAdmin = null!;
        private Button btnRefresh = null!;
    }
}
