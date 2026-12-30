using KampusEkipmanTakip.Data;
using KampusEkipmanTakip.Forms;

namespace KampusEkipmanTakip
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın başlangıç noktası.
        /// Önce veritabanını hazırlar, ardından Giriş (Login) ekranını açar.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Uygulama açılırken SQLite veritabanı ve tablolar yoksa otomatik oluşturulur
            DatabaseHelper.InitializeDatabase();

            // Giriş ekranı ile başlat
            Application.Run(new LoginForm());
        }
    }
}
