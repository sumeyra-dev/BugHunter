namespace BugHunter.Forms
{
    partial class MainMenuForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel headerPanel;
        private BugHunter.UI.BrandLogoControl brandLogo;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblRankSubtitle;
        private BugHunter.UI.RoundedPanel cardXp;
        private System.Windows.Forms.Label lblXpTitle;
        private System.Windows.Forms.Label lblXpValue;
        private BugHunter.UI.RoundedPanel cardLevel;
        private System.Windows.Forms.Label lblLevelTitle;
        private System.Windows.Forms.Label lblLevelValue;
        private BugHunter.UI.RoundedPanel cardCompleted;
        private System.Windows.Forms.Label lblCompletedTitle;
        private System.Windows.Forms.Label lblCompletedValue;
        private BugHunter.UI.RoundedPanel cardBestScore;
        private System.Windows.Forms.Label lblBestScoreTitle;
        private System.Windows.Forms.Label lblBestScoreValue;
        private BugHunter.UI.RoundedPanel progressCard;
        private System.Windows.Forms.Label lblProgressTitle;
        private System.Windows.Forms.Label lblProgressPercent;
        private System.Windows.Forms.Panel progressTrack;
        private System.Windows.Forms.Panel progressFill;
        private System.Windows.Forms.Label lblMenuSection;
        private System.Windows.Forms.Button btnStartGame;
        private System.Windows.Forms.Button btnLevels;
        private System.Windows.Forms.Button btnLeaderboard;
        private System.Windows.Forms.Button btnNotebook;
        private System.Windows.Forms.Button btnStatistics;
        private System.Windows.Forms.Button btnProfile;
        private BugHunter.UI.RoundedPanel footerCard;
        private System.Windows.Forms.Label lblXpRules;
        private System.Windows.Forms.Button btnLogout;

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
            this.brandLogo = new BugHunter.UI.BrandLogoControl();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblRankSubtitle = new System.Windows.Forms.Label();
            this.cardXp = new BugHunter.UI.RoundedPanel();
            this.lblXpTitle = new System.Windows.Forms.Label();
            this.lblXpValue = new System.Windows.Forms.Label();
            this.cardLevel = new BugHunter.UI.RoundedPanel();
            this.lblLevelTitle = new System.Windows.Forms.Label();
            this.lblLevelValue = new System.Windows.Forms.Label();
            this.cardCompleted = new BugHunter.UI.RoundedPanel();
            this.lblCompletedTitle = new System.Windows.Forms.Label();
            this.lblCompletedValue = new System.Windows.Forms.Label();
            this.cardBestScore = new BugHunter.UI.RoundedPanel();
            this.lblBestScoreTitle = new System.Windows.Forms.Label();
            this.lblBestScoreValue = new System.Windows.Forms.Label();
            this.progressCard = new BugHunter.UI.RoundedPanel();
            this.lblProgressTitle = new System.Windows.Forms.Label();
            this.lblProgressPercent = new System.Windows.Forms.Label();
            this.progressTrack = new System.Windows.Forms.Panel();
            this.progressFill = new System.Windows.Forms.Panel();
            this.lblMenuSection = new System.Windows.Forms.Label();
            this.btnStartGame = new System.Windows.Forms.Button();
            this.btnLevels = new System.Windows.Forms.Button();
            this.btnLeaderboard = new System.Windows.Forms.Button();
            this.btnNotebook = new System.Windows.Forms.Button();
            this.btnStatistics = new System.Windows.Forms.Button();
            this.btnProfile = new System.Windows.Forms.Button();
            this.footerCard = new BugHunter.UI.RoundedPanel();
            this.lblXpRules = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.headerPanel.SuspendLayout();
            this.cardXp.SuspendLayout();
            this.cardLevel.SuspendLayout();
            this.cardCompleted.SuspendLayout();
            this.cardBestScore.SuspendLayout();
            this.progressCard.SuspendLayout();
            this.progressTrack.SuspendLayout();
            this.footerCard.SuspendLayout();
            this.SuspendLayout();

            // headerPanel
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(16, 22, 42);
            this.headerPanel.Controls.Add(this.lblRankSubtitle);
            this.headerPanel.Controls.Add(this.lblWelcome);
            this.headerPanel.Controls.Add(this.brandLogo);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1024, 84);

            // brandLogo
            this.brandLogo.CompactMode = true;
            this.brandLogo.Location = new System.Drawing.Point(24, 14);
            this.brandLogo.Name = "brandLogo";
            this.brandLogo.Size = new System.Drawing.Size(360, 56);

            // lblWelcome
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblWelcome.Location = new System.Drawing.Point(560, 18);
            this.lblWelcome.Size = new System.Drawing.Size(436, 26);
            this.lblWelcome.Text = "Hoş geldin, Oyuncu!";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // lblRankSubtitle
            this.lblRankSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblRankSubtitle.ForeColor = System.Drawing.Color.FromArgb(0, 212, 255);
            this.lblRankSubtitle.Location = new System.Drawing.Point(560, 46);
            this.lblRankSubtitle.Size = new System.Drawing.Size(436, 20);
            this.lblRankSubtitle.Text = "Seviye 1 • Çaylak Avcı";
            this.lblRankSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // cardXp
            this.cardXp.AccentColor = System.Drawing.Color.FromArgb(0, 212, 255);
            this.cardXp.AccentTopHeight = 3;
            this.cardXp.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.cardXp.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.cardXp.Controls.Add(this.lblXpTitle);
            this.cardXp.Controls.Add(this.lblXpValue);
            this.cardXp.Location = new System.Drawing.Point(28, 108);
            this.cardXp.Size = new System.Drawing.Size(228, 98);

            this.lblXpTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblXpTitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblXpTitle.Location = new System.Drawing.Point(18, 18);
            this.lblXpTitle.Size = new System.Drawing.Size(192, 18);
            this.lblXpTitle.Text = "TOPLAM XP";

            this.lblXpValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblXpValue.ForeColor = System.Drawing.Color.FromArgb(0, 212, 255);
            this.lblXpValue.Location = new System.Drawing.Point(18, 42);
            this.lblXpValue.Size = new System.Drawing.Size(192, 42);
            this.lblXpValue.Text = "0 XP";

            // cardLevel
            this.cardLevel.AccentColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.cardLevel.AccentTopHeight = 3;
            this.cardLevel.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.cardLevel.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.cardLevel.Controls.Add(this.lblLevelTitle);
            this.cardLevel.Controls.Add(this.lblLevelValue);
            this.cardLevel.Location = new System.Drawing.Point(274, 108);
            this.cardLevel.Size = new System.Drawing.Size(228, 98);

            this.lblLevelTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblLevelTitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblLevelTitle.Location = new System.Drawing.Point(18, 18);
            this.lblLevelTitle.Size = new System.Drawing.Size(192, 18);
            this.lblLevelTitle.Text = "MEVCUT SEVİYE";

            this.lblLevelValue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblLevelValue.ForeColor = System.Drawing.Color.FromArgb(167, 139, 250);
            this.lblLevelValue.Location = new System.Drawing.Point(18, 42);
            this.lblLevelValue.Size = new System.Drawing.Size(192, 42);
            this.lblLevelValue.Text = "Level 1";

            // cardCompleted
            this.cardCompleted.AccentColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.cardCompleted.AccentTopHeight = 3;
            this.cardCompleted.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.cardCompleted.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.cardCompleted.Controls.Add(this.lblCompletedTitle);
            this.cardCompleted.Controls.Add(this.lblCompletedValue);
            this.cardCompleted.Location = new System.Drawing.Point(520, 108);
            this.cardCompleted.Size = new System.Drawing.Size(228, 98);

            this.lblCompletedTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCompletedTitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblCompletedTitle.Location = new System.Drawing.Point(18, 18);
            this.lblCompletedTitle.Size = new System.Drawing.Size(192, 18);
            this.lblCompletedTitle.Text = "TAMAMLANAN SEVİYE";

            this.lblCompletedValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblCompletedValue.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.lblCompletedValue.Location = new System.Drawing.Point(18, 42);
            this.lblCompletedValue.Size = new System.Drawing.Size(192, 42);
            this.lblCompletedValue.Text = "0 / 4";

            // cardBestScore
            this.cardBestScore.AccentColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.cardBestScore.AccentTopHeight = 3;
            this.cardBestScore.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.cardBestScore.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.cardBestScore.Controls.Add(this.lblBestScoreTitle);
            this.cardBestScore.Controls.Add(this.lblBestScoreValue);
            this.cardBestScore.Location = new System.Drawing.Point(766, 108);
            this.cardBestScore.Size = new System.Drawing.Size(230, 98);

            this.lblBestScoreTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBestScoreTitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblBestScoreTitle.Location = new System.Drawing.Point(18, 18);
            this.lblBestScoreTitle.Size = new System.Drawing.Size(194, 18);
            this.lblBestScoreTitle.Text = "EN YÜKSEK SKOR";

            this.lblBestScoreValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblBestScoreValue.ForeColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.lblBestScoreValue.Location = new System.Drawing.Point(18, 42);
            this.lblBestScoreValue.Size = new System.Drawing.Size(194, 42);
            this.lblBestScoreValue.Text = "0";

            // progressCard
            this.progressCard.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.progressCard.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.progressCard.Controls.Add(this.lblProgressTitle);
            this.progressCard.Controls.Add(this.lblProgressPercent);
            this.progressCard.Controls.Add(this.progressTrack);
            this.progressCard.Location = new System.Drawing.Point(28, 224);
            this.progressCard.Size = new System.Drawing.Size(968, 72);

            this.lblProgressTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblProgressTitle.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblProgressTitle.Location = new System.Drawing.Point(20, 14);
            this.lblProgressTitle.Size = new System.Drawing.Size(500, 22);
            this.lblProgressTitle.Text = "Genel İlerleme (Seviye Tamamlama Durumu)";

            this.lblProgressPercent.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblProgressPercent.ForeColor = System.Drawing.Color.FromArgb(0, 212, 255);
            this.lblProgressPercent.Location = new System.Drawing.Point(820, 14);
            this.lblProgressPercent.Size = new System.Drawing.Size(128, 22);
            this.lblProgressPercent.Text = "%0";
            this.lblProgressPercent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.progressTrack.BackColor = System.Drawing.Color.FromArgb(11, 16, 32);
            this.progressTrack.Controls.Add(this.progressFill);
            this.progressTrack.Location = new System.Drawing.Point(20, 44);
            this.progressTrack.Size = new System.Drawing.Size(928, 14);

            this.progressFill.BackColor = System.Drawing.Color.FromArgb(0, 212, 255);
            this.progressFill.Location = new System.Drawing.Point(0, 0);
            this.progressFill.Size = new System.Drawing.Size(0, 14);

            // lblMenuSection
            this.lblMenuSection.AutoSize = true;
            this.lblMenuSection.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMenuSection.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblMenuSection.Location = new System.Drawing.Point(30, 314);
            this.lblMenuSection.Text = "ANA MENÜ";

            // Menu buttons Row 1
            this.btnStartGame.Location = new System.Drawing.Point(28, 344);
            this.btnStartGame.Size = new System.Drawing.Size(310, 92);
            this.btnStartGame.TabIndex = 0;
            this.btnStartGame.Text = "▶   Oyuna Başla\r\nAktif seviyeden devam et";
            this.btnStartGame.Click += new System.EventHandler(this.btnStartGame_Click);

            this.btnLevels.Location = new System.Drawing.Point(357, 344);
            this.btnLevels.Size = new System.Drawing.Size(310, 92);
            this.btnLevels.TabIndex = 1;
            this.btnLevels.Text = "◈   Seviyeler\r\n4 seviye ve oyun modu seçimi";
            this.btnLevels.Click += new System.EventHandler(this.btnLevels_Click);

            this.btnLeaderboard.Location = new System.Drawing.Point(686, 344);
            this.btnLeaderboard.Size = new System.Drawing.Size(310, 92);
            this.btnLeaderboard.TabIndex = 2;
            this.btnLeaderboard.Text = "★   Liderlik Tablosu\r\nEn yüksek XP sıralaması";
            this.btnLeaderboard.Click += new System.EventHandler(this.btnLeaderboard_Click);

            // Menu buttons Row 2
            this.btnNotebook.Location = new System.Drawing.Point(28, 454);
            this.btnNotebook.Size = new System.Drawing.Size(310, 92);
            this.btnNotebook.TabIndex = 3;
            this.btnNotebook.Text = "✎   Hata Defterim\r\nYanlışlarını ve açıklamalarını incele";
            this.btnNotebook.Click += new System.EventHandler(this.btnNotebook_Click);

            this.btnStatistics.Location = new System.Drawing.Point(357, 454);
            this.btnStatistics.Size = new System.Drawing.Size(310, 92);
            this.btnStatistics.TabIndex = 4;
            this.btnStatistics.Text = "▥   İstatistikler\r\nGrafikler, başarı oranı ve CSV rapor";
            this.btnStatistics.Click += new System.EventHandler(this.btnStatistics_Click);

            this.btnProfile.Location = new System.Drawing.Point(686, 454);
            this.btnProfile.Size = new System.Drawing.Size(310, 92);
            this.btnProfile.TabIndex = 5;
            this.btnProfile.Text = "◉   Profilim\r\nHesap bilgileri ve rozetlerim";
            this.btnProfile.Click += new System.EventHandler(this.btnProfile_Click);

            // footerCard
            this.footerCard.BackColor = System.Drawing.Color.FromArgb(16, 22, 42);
            this.footerCard.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.footerCard.Controls.Add(this.lblXpRules);
            this.footerCard.Controls.Add(this.btnLogout);
            this.footerCard.Location = new System.Drawing.Point(28, 568);
            this.footerCard.Size = new System.Drawing.Size(968, 70);

            this.lblXpRules.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblXpRules.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblXpRules.Location = new System.Drawing.Point(22, 23);
            this.lblXpRules.Size = new System.Drawing.Size(700, 24);
            this.lblXpRules.Text = "Puanlama: Doğru Cevap +10 XP   •   Yanlış Cevap 0 XP   •   Seviye Tamamlama Bonusu +50 XP (ilk seferde)";

            this.btnLogout.Location = new System.Drawing.Point(762, 14);
            this.btnLogout.Size = new System.Drawing.Size(184, 42);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "Çıkış Yap";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // MainMenuForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 662);
            this.Controls.Add(this.footerCard);
            this.Controls.Add(this.btnProfile);
            this.Controls.Add(this.btnStatistics);
            this.Controls.Add(this.btnNotebook);
            this.Controls.Add(this.btnLeaderboard);
            this.Controls.Add(this.btnLevels);
            this.Controls.Add(this.btnStartGame);
            this.Controls.Add(this.lblMenuSection);
            this.Controls.Add(this.progressCard);
            this.Controls.Add(this.cardBestScore);
            this.Controls.Add(this.cardCompleted);
            this.Controls.Add(this.cardLevel);
            this.Controls.Add(this.cardXp);
            this.Controls.Add(this.headerPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainMenuForm";
            this.Text = "BUG HUNTER - Ana Menü";
            this.Load += new System.EventHandler(this.MainMenuForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.cardXp.ResumeLayout(false);
            this.cardLevel.ResumeLayout(false);
            this.cardCompleted.ResumeLayout(false);
            this.cardBestScore.ResumeLayout(false);
            this.progressCard.ResumeLayout(false);
            this.progressTrack.ResumeLayout(false);
            this.footerCard.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
