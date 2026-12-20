namespace BugHunter.Forms
{
    partial class LeaderboardForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnBack;
        private BugHunter.UI.RoundedPanel summaryCard;
        private System.Windows.Forms.Label lblMyRank;
        private System.Windows.Forms.Label lblTotalPlayers;
        private BugHunter.UI.RoundedPanel tableCard;
        private System.Windows.Forms.DataGridView dgvLeaderboard;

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
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.summaryCard = new BugHunter.UI.RoundedPanel();
            this.lblMyRank = new System.Windows.Forms.Label();
            this.lblTotalPlayers = new System.Windows.Forms.Label();
            this.tableCard = new BugHunter.UI.RoundedPanel();
            this.dgvLeaderboard = new System.Windows.Forms.DataGridView();
            this.headerPanel.SuspendLayout();
            this.summaryCard.SuspendLayout();
            this.tableCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeaderboard)).BeginInit();
            this.SuspendLayout();

            // headerPanel
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(16, 22, 42);
            this.headerPanel.Controls.Add(this.btnBack);
            this.headerPanel.Controls.Add(this.btnRefresh);
            this.headerPanel.Controls.Add(this.lblSubtitle);
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Size = new System.Drawing.Size(960, 78);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblTitle.Location = new System.Drawing.Point(28, 14);
            this.lblTitle.Text = "★ Liderlik Tablosu";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblSubtitle.Location = new System.Drawing.Point(30, 46);
            this.lblSubtitle.Text = "Tüm oyuncular SQLite veritabanından toplam XP'ye göre sıralanır.";

            this.btnRefresh.Location = new System.Drawing.Point(642, 20);
            this.btnRefresh.Size = new System.Drawing.Size(128, 38);
            this.btnRefresh.Text = "↻ Yenile";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.btnBack.Location = new System.Drawing.Point(782, 20);
            this.btnBack.Size = new System.Drawing.Size(150, 38);
            this.btnBack.Text = "← Ana Menü";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // summaryCard
            this.summaryCard.AccentColor = System.Drawing.Color.FromArgb(0, 212, 255);
            this.summaryCard.AccentTopHeight = 3;
            this.summaryCard.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.summaryCard.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.summaryCard.Controls.Add(this.lblTotalPlayers);
            this.summaryCard.Controls.Add(this.lblMyRank);
            this.summaryCard.Location = new System.Drawing.Point(28, 98);
            this.summaryCard.Size = new System.Drawing.Size(904, 58);

            this.lblMyRank.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblMyRank.ForeColor = System.Drawing.Color.FromArgb(0, 212, 255);
            this.lblMyRank.Location = new System.Drawing.Point(20, 17);
            this.lblMyRank.Size = new System.Drawing.Size(560, 24);
            this.lblMyRank.Text = "Senin Sıralaman: -";

            this.lblTotalPlayers.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalPlayers.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblTotalPlayers.Location = new System.Drawing.Point(610, 17);
            this.lblTotalPlayers.Size = new System.Drawing.Size(274, 24);
            this.lblTotalPlayers.Text = "Toplam Oyuncu: 0";
            this.lblTotalPlayers.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // tableCard
            this.tableCard.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.tableCard.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.tableCard.Controls.Add(this.dgvLeaderboard);
            this.tableCard.Location = new System.Drawing.Point(28, 174);
            this.tableCard.Padding = new System.Windows.Forms.Padding(12);
            this.tableCard.Size = new System.Drawing.Size(904, 430);

            this.dgvLeaderboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLeaderboard.Location = new System.Drawing.Point(12, 12);
            this.dgvLeaderboard.Size = new System.Drawing.Size(880, 406);

            // LeaderboardForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 628);
            this.Controls.Add(this.tableCard);
            this.Controls.Add(this.summaryCard);
            this.Controls.Add(this.headerPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LeaderboardForm";
            this.Text = "BUG HUNTER - Liderlik Tablosu";
            this.Load += new System.EventHandler(this.LeaderboardForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.summaryCard.ResumeLayout(false);
            this.tableCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLeaderboard)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
