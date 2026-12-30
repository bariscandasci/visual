using KampusEkipmanTakip.Data;

namespace KampusEkipmanTakip.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            var user = DatabaseHelper.CurrentUser;
            if (user != null)
            {
                lblWelcome.Text = $"Hoş Geldiniz, {user.FullName}";
                lblRoleInfo.Text = $"Kullanıcı: {user.Username}  |  Rol: {user.Role}";

                // Rol bazlı yetkilendirme: Sadece Admin rolü yönetim paneline erişebilir
                bool isAdmin = user.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);
                mnuYonetim.Enabled = isAdmin;
                btnOpenAdmin.Enabled = isAdmin;
                if (!isAdmin)
                {
                    btnOpenAdmin.BackColor = Color.Gray;
                    btnOpenAdmin.Text = "Admin Paneli\n(Yetki Gerekli)";
                }
            }

            LoadDashboard();
        }

        private void LoadDashboard()
        {
            try
            {
                var stats = DatabaseHelper.GetDashboardStats();
                lblTotalVal.Text = stats.TotalEquipments.ToString();
                lblAvailVal.Text = stats.AvailableEquipments.ToString();
                lblActiveVal.Text = stats.ActiveBorrowings.ToString();
                lblRevVal.Text = $"{stats.TotalRevenue:N0} TL";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Özet yüklenirken hata: {ex.Message}", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenForm(Form form)
        {
            using (form)
            {
                form.ShowDialog();
            }
            // Alt form kapandığında ana paneldeki sayıları güncelle
            LoadDashboard();
        }
    }
}
