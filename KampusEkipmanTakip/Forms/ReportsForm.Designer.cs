namespace KampusEkipmanTakip.Forms
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            dgvReport = new DataGridView();
            pnlChart = new Panel();
            lblChartTitle = new Label();
            btnExportCsv = new Button();
            btnClose = new Button();

            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            pnlChart.SuspendLayout();
            SuspendLayout();

            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 64, 175);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Size = new Size(450, 28);
            lblTitle.Text = "Kategori Bazlı Ödünç & Gelir Raporu";

            dgvReport.AllowUserToAddRows = false;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.Location = new Point(20, 52);
            dgvReport.ReadOnly = true;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.Size = new Size(760, 165);

            pnlChart.BackColor = Color.White;
            pnlChart.BorderStyle = BorderStyle.FixedSingle;
            pnlChart.Controls.Add(lblChartTitle);
            pnlChart.Location = new Point(20, 230);
            pnlChart.Size = new Size(760, 175);
            pnlChart.Paint += pnlChart_Paint;

            lblChartTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblChartTitle.ForeColor = Color.DimGray;
            lblChartTitle.Location = new Point(12, 8);
            lblChartTitle.Size = new Size(350, 20);
            lblChartTitle.Text = "Kategorilere Göre Ödünç Sayısı Grafiği";

            btnExportCsv.BackColor = Color.FromArgb(5, 150, 105);
            btnExportCsv.FlatStyle = FlatStyle.Flat;
            btnExportCsv.ForeColor = Color.White;
            btnExportCsv.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExportCsv.Location = new Point(20, 420);
            btnExportCsv.Size = new Size(250, 36);
            btnExportCsv.Text = "Excel / CSV Olarak Dışa Aktar";
            btnExportCsv.Click += btnExportCsv_Click;

            btnClose.Location = new Point(660, 420);
            btnClose.Size = new Size(120, 36);
            btnClose.Text = "Kapat";
            btnClose.Click += (s, e) => this.Close();

            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(800, 472);
            Controls.Add(lblTitle);
            Controls.Add(dgvReport);
            Controls.Add(pnlChart);
            Controls.Add(btnExportCsv);
            Controls.Add(btnClose);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Raporlar ve İstatistikler";
            Load += ReportsForm_Load;

            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            pnlChart.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Label lblTitle = null!;
        private DataGridView dgvReport = null!;
        private Panel pnlChart = null!;
        private Label lblChartTitle = null!;
        private Button btnExportCsv = null!;
        private Button btnClose = null!;
    }
}
