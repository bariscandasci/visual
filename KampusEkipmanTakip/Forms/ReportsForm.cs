using System.Text;
using KampusEkipmanTakip.Data;

namespace KampusEkipmanTakip.Forms
{
    public partial class ReportsForm : Form
    {
        private List<CategoryReportRow> _reportRows = new();

        public ReportsForm()
        {
            InitializeComponent();
        }

        private void ReportsForm_Load(object? sender, EventArgs e)
        {
            try
            {
                _reportRows = DatabaseHelper.GetCategoryReport();
                dgvReport.DataSource = _reportRows.Select(r => new
                {
                    Kategori = r.CategoryName,
                    EkipmanSayisi = r.EquipmentCount,
                    OduncVerilmeSayisi = r.BorrowCount,
                    ToplamGelir = $"{r.TotalRevenue:N2} TL"
                }).ToList();

                pnlChart.Invalidate(); // Grafiği yeniden çiz
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Rapor yüklenemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Panel üzerine GDI+ (Graphics) kullanarak basit bir yatay çubuk grafik çizer.
        /// Harici kütüphane gerektirmez.
        /// </summary>
        private void pnlChart_Paint(object? sender, PaintEventArgs e)
        {
            if (_reportRows.Count == 0) return;

            var g = e.Graphics;
            int maxBorrow = Math.Max(1, _reportRows.Max(r => r.BorrowCount));
            int y = 38;
            int barMaxWidth = 420;
            Color[] colors = { Color.SteelBlue, Color.SeaGreen, Color.DarkOrange, Color.MediumPurple, Color.Teal };

            for (int i = 0; i < _reportRows.Count && y < pnlChart.Height - 25; i++)
            {
                var row = _reportRows[i];
                int width = (int)((double)row.BorrowCount / maxBorrow * barMaxWidth);
                if (width < 6 && row.BorrowCount > 0) width = 6;

                using var brush = new SolidBrush(colors[i % colors.Length]);
                g.DrawString(row.CategoryName, new Font("Segoe UI", 9F), Brushes.Black, 15, y + 3);
                g.FillRectangle(brush, 180, y, width, 22);
                g.DrawString($"{row.BorrowCount} ödünç ({row.TotalRevenue:N0} TL)",
                    new Font("Segoe UI", 8.5F, FontStyle.Bold), Brushes.DimGray, 188 + width, y + 3);

                y += 30;
            }
        }

        private void btnExportCsv_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "CSV Dosyası (*.csv)|*.csv",
                FileName = $"Kampus_Ekipman_Raporu_{DateTime.Now:yyyyMMdd}.csv"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("Kategori;Ekipman Sayisi;Odunc Sayisi;Toplam Gelir (TL)");
                foreach (var r in _reportRows)
                {
                    sb.AppendLine($"{r.CategoryName};{r.EquipmentCount};{r.BorrowCount};{r.TotalRevenue:N2}");
                }

                // UTF-8 BOM ile kaydet ki Excel Türkçe karakterleri düzgün açsın
                File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                MessageBox.Show("Rapor başarıyla CSV (Excel) olarak kaydedildi!", "Başarılı",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Dışa aktarma hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
