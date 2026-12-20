namespace BugHunter.Forms
{
    partial class StatisticsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Panel kpiHost;
        private BugHunter.UI.RoundedPanel chartPieCard;
        private System.Windows.Forms.Label lblPieTitle;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartAccuracy;
        private BugHunter.UI.RoundedPanel chartBarCard;
        private System.Windows.Forms.Label lblBarTitle;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartByLevel;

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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.kpiHost = new System.Windows.Forms.Panel();
            this.chartPieCard = new BugHunter.UI.RoundedPanel();
            this.lblPieTitle = new System.Windows.Forms.Label();
            this.chartAccuracy = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartBarCard = new BugHunter.UI.RoundedPanel();
            this.lblBarTitle = new System.Windows.Forms.Label();
            this.chartByLevel = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.headerPanel.SuspendLayout();
            this.chartPieCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartAccuracy)).BeginInit();
            this.chartBarCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartByLevel)).BeginInit();
            this.SuspendLayout();

            // headerPanel
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(16, 22, 42);
            this.headerPanel.Controls.Add(this.btnBack);
            this.headerPanel.Controls.Add(this.btnExportCsv);
            this.headerPanel.Controls.Add(this.lblSubtitle);
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Size = new System.Drawing.Size(1040, 78);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblTitle.Location = new System.Drawing.Point(28, 14);
            this.lblTitle.Text = "▥ İstatistikler ve Grafikler";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblSubtitle.Location = new System.Drawing.Point(30, 46);
            this.lblSubtitle.Text = "Performans verilerin SQLite veritabanından canlı olarak hesaplanır.";

            this.btnExportCsv.Location = new System.Drawing.Point(654, 20);
            this.btnExportCsv.Size = new System.Drawing.Size(196, 38);
            this.btnExportCsv.Text = "⬇ CSV Dışa Aktar";
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);

            this.btnBack.Location = new System.Drawing.Point(862, 20);
            this.btnBack.Size = new System.Drawing.Size(150, 38);
            this.btnBack.Text = "← Ana Menü";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // kpiHost
            this.kpiHost.BackColor = System.Drawing.Color.Transparent;
            this.kpiHost.Location = new System.Drawing.Point(28, 96);
            this.kpiHost.Size = new System.Drawing.Size(984, 96);

            // chartPieCard
            this.chartPieCard.AccentColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.chartPieCard.AccentTopHeight = 3;
            this.chartPieCard.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.chartPieCard.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.chartPieCard.Controls.Add(this.chartAccuracy);
            this.chartPieCard.Controls.Add(this.lblPieTitle);
            this.chartPieCard.Location = new System.Drawing.Point(28, 210);
            this.chartPieCard.Size = new System.Drawing.Size(420, 444);

            this.lblPieTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPieTitle.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblPieTitle.Location = new System.Drawing.Point(20, 16);
            this.lblPieTitle.Size = new System.Drawing.Size(380, 24);
            this.lblPieTitle.Text = "Doğru / Yanlış Dağılımı";

            chartArea1.Name = "MainArea";
            this.chartAccuracy.ChartAreas.Add(chartArea1);
            legend1.Name = "MainLegend";
            this.chartAccuracy.Legends.Add(legend1);
            this.chartAccuracy.Location = new System.Drawing.Point(16, 48);
            this.chartAccuracy.Name = "chartAccuracy";
            this.chartAccuracy.Size = new System.Drawing.Size(388, 380);

            // chartBarCard
            this.chartBarCard.AccentColor = System.Drawing.Color.FromArgb(0, 212, 255);
            this.chartBarCard.AccentTopHeight = 3;
            this.chartBarCard.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.chartBarCard.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.chartBarCard.Controls.Add(this.chartByLevel);
            this.chartBarCard.Controls.Add(this.lblBarTitle);
            this.chartBarCard.Location = new System.Drawing.Point(466, 210);
            this.chartBarCard.Size = new System.Drawing.Size(546, 444);

            this.lblBarTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblBarTitle.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblBarTitle.Location = new System.Drawing.Point(20, 16);
            this.lblBarTitle.Size = new System.Drawing.Size(506, 24);
            this.lblBarTitle.Text = "Seviye Bazlı Performans";

            chartArea2.Name = "LevelArea";
            this.chartByLevel.ChartAreas.Add(chartArea2);
            legend2.Name = "LevelLegend";
            this.chartByLevel.Legends.Add(legend2);
            this.chartByLevel.Location = new System.Drawing.Point(16, 48);
            this.chartByLevel.Name = "chartByLevel";
            this.chartByLevel.Size = new System.Drawing.Size(514, 380);

            // StatisticsForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 678);
            this.Controls.Add(this.chartBarCard);
            this.Controls.Add(this.chartPieCard);
            this.Controls.Add(this.kpiHost);
            this.Controls.Add(this.headerPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "StatisticsForm";
            this.Text = "BUG HUNTER - İstatistikler";
            this.Load += new System.EventHandler(this.StatisticsForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.chartPieCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartAccuracy)).EndInit();
            this.chartBarCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartByLevel)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
