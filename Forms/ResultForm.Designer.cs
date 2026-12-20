namespace BugHunter.Forms
{
    partial class ResultForm
    {
        private System.ComponentModel.IContainer components = null;
        private BugHunter.UI.RoundedPanel bannerCard;
        private System.Windows.Forms.Label lblStatusIcon;
        private System.Windows.Forms.Label lblStatusTitle;
        private System.Windows.Forms.Label lblLevelName;
        private System.Windows.Forms.Label lblStatusSub;
        private BugHunter.UI.RoundedPanel cardCorrect;
        private System.Windows.Forms.Label lblCorrectTitle;
        private System.Windows.Forms.Label lblCorrectValue;
        private BugHunter.UI.RoundedPanel cardIncorrect;
        private System.Windows.Forms.Label lblIncorrectTitle;
        private System.Windows.Forms.Label lblIncorrectValue;
        private BugHunter.UI.RoundedPanel cardScore;
        private System.Windows.Forms.Label lblScoreTitle;
        private System.Windows.Forms.Label lblScoreValue;
        private BugHunter.UI.RoundedPanel cardXpEarned;
        private System.Windows.Forms.Label lblXpEarnedTitle;
        private System.Windows.Forms.Label lblXpEarnedValue;
        private BugHunter.UI.RoundedPanel detailCard;
        private System.Windows.Forms.Label lblBonusInfo;
        private System.Windows.Forms.Label lblTotalXpInfo;
        private System.Windows.Forms.Label lblAchievementsHeader;
        private System.Windows.Forms.ListBox lstAchievements;
        private System.Windows.Forms.Button btnMainMenu;
        private System.Windows.Forms.Button btnRetry;
        private System.Windows.Forms.Button btnNextLevel;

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
            this.bannerCard = new BugHunter.UI.RoundedPanel();
            this.lblStatusIcon = new System.Windows.Forms.Label();
            this.lblStatusTitle = new System.Windows.Forms.Label();
            this.lblLevelName = new System.Windows.Forms.Label();
            this.lblStatusSub = new System.Windows.Forms.Label();
            this.cardCorrect = new BugHunter.UI.RoundedPanel();
            this.lblCorrectTitle = new System.Windows.Forms.Label();
            this.lblCorrectValue = new System.Windows.Forms.Label();
            this.cardIncorrect = new BugHunter.UI.RoundedPanel();
            this.lblIncorrectTitle = new System.Windows.Forms.Label();
            this.lblIncorrectValue = new System.Windows.Forms.Label();
            this.cardScore = new BugHunter.UI.RoundedPanel();
            this.lblScoreTitle = new System.Windows.Forms.Label();
            this.lblScoreValue = new System.Windows.Forms.Label();
            this.cardXpEarned = new BugHunter.UI.RoundedPanel();
            this.lblXpEarnedTitle = new System.Windows.Forms.Label();
            this.lblXpEarnedValue = new System.Windows.Forms.Label();
            this.detailCard = new BugHunter.UI.RoundedPanel();
            this.lblBonusInfo = new System.Windows.Forms.Label();
            this.lblTotalXpInfo = new System.Windows.Forms.Label();
            this.lblAchievementsHeader = new System.Windows.Forms.Label();
            this.lstAchievements = new System.Windows.Forms.ListBox();
            this.btnMainMenu = new System.Windows.Forms.Button();
            this.btnRetry = new System.Windows.Forms.Button();
            this.btnNextLevel = new System.Windows.Forms.Button();
            this.bannerCard.SuspendLayout();
            this.cardCorrect.SuspendLayout();
            this.cardIncorrect.SuspendLayout();
            this.cardScore.SuspendLayout();
            this.cardXpEarned.SuspendLayout();
            this.detailCard.SuspendLayout();
            this.SuspendLayout();

            // bannerCard
            this.bannerCard.AccentColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.bannerCard.AccentTopHeight = 4;
            this.bannerCard.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.bannerCard.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.bannerCard.Controls.Add(this.lblStatusSub);
            this.bannerCard.Controls.Add(this.lblLevelName);
            this.bannerCard.Controls.Add(this.lblStatusTitle);
            this.bannerCard.Controls.Add(this.lblStatusIcon);
            this.bannerCard.Location = new System.Drawing.Point(28, 22);
            this.bannerCard.Size = new System.Drawing.Size(704, 120);

            this.lblStatusIcon.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold);
            this.lblStatusIcon.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.lblStatusIcon.Location = new System.Drawing.Point(22, 24);
            this.lblStatusIcon.Size = new System.Drawing.Size(68, 70);
            this.lblStatusIcon.Text = "✔";
            this.lblStatusIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblStatusTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblStatusTitle.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblStatusTitle.Location = new System.Drawing.Point(100, 18);
            this.lblStatusTitle.Size = new System.Drawing.Size(580, 34);
            this.lblStatusTitle.Text = "Seviye Tamamlandı!";

            this.lblLevelName.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblLevelName.ForeColor = System.Drawing.Color.FromArgb(0, 212, 255);
            this.lblLevelName.Location = new System.Drawing.Point(102, 54);
            this.lblLevelName.Size = new System.Drawing.Size(580, 24);
            this.lblLevelName.Text = "LEVEL 1 – BEGINNER BUG HUNTER";

            this.lblStatusSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStatusSub.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblStatusSub.Location = new System.Drawing.Point(102, 80);
            this.lblStatusSub.Size = new System.Drawing.Size(580, 22);
            this.lblStatusSub.Text = "Bir sonraki seviyenin kilidi açıldı!";

            // KPI row
            this.cardCorrect.AccentColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.cardCorrect.AccentTopHeight = 3;
            this.cardCorrect.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.cardCorrect.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.cardCorrect.Controls.Add(this.lblCorrectValue);
            this.cardCorrect.Controls.Add(this.lblCorrectTitle);
            this.cardCorrect.Location = new System.Drawing.Point(28, 160);
            this.cardCorrect.Size = new System.Drawing.Size(164, 96);

            this.lblCorrectTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCorrectTitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblCorrectTitle.Location = new System.Drawing.Point(12, 16);
            this.lblCorrectTitle.Size = new System.Drawing.Size(140, 20);
            this.lblCorrectTitle.Text = "DOĞRU CEVAP";
            this.lblCorrectTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblCorrectValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblCorrectValue.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.lblCorrectValue.Location = new System.Drawing.Point(12, 42);
            this.lblCorrectValue.Size = new System.Drawing.Size(140, 40);
            this.lblCorrectValue.Text = "0";
            this.lblCorrectValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.cardIncorrect.AccentColor = System.Drawing.Color.FromArgb(239, 68, 68);
            this.cardIncorrect.AccentTopHeight = 3;
            this.cardIncorrect.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.cardIncorrect.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.cardIncorrect.Controls.Add(this.lblIncorrectValue);
            this.cardIncorrect.Controls.Add(this.lblIncorrectTitle);
            this.cardIncorrect.Location = new System.Drawing.Point(208, 160);
            this.cardIncorrect.Size = new System.Drawing.Size(164, 96);

            this.lblIncorrectTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblIncorrectTitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblIncorrectTitle.Location = new System.Drawing.Point(12, 16);
            this.lblIncorrectTitle.Size = new System.Drawing.Size(140, 20);
            this.lblIncorrectTitle.Text = "YANLIŞ CEVAP";
            this.lblIncorrectTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblIncorrectValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblIncorrectValue.ForeColor = System.Drawing.Color.FromArgb(239, 68, 68);
            this.lblIncorrectValue.Location = new System.Drawing.Point(12, 42);
            this.lblIncorrectValue.Size = new System.Drawing.Size(140, 40);
            this.lblIncorrectValue.Text = "0";
            this.lblIncorrectValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.cardScore.AccentColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.cardScore.AccentTopHeight = 3;
            this.cardScore.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.cardScore.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.cardScore.Controls.Add(this.lblScoreValue);
            this.cardScore.Controls.Add(this.lblScoreTitle);
            this.cardScore.Location = new System.Drawing.Point(388, 160);
            this.cardScore.Size = new System.Drawing.Size(164, 96);

            this.lblScoreTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblScoreTitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblScoreTitle.Location = new System.Drawing.Point(12, 16);
            this.lblScoreTitle.Size = new System.Drawing.Size(140, 20);
            this.lblScoreTitle.Text = "TOPLAM SKOR";
            this.lblScoreTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblScoreValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblScoreValue.ForeColor = System.Drawing.Color.FromArgb(167, 139, 250);
            this.lblScoreValue.Location = new System.Drawing.Point(12, 42);
            this.lblScoreValue.Size = new System.Drawing.Size(140, 40);
            this.lblScoreValue.Text = "0";
            this.lblScoreValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.cardXpEarned.AccentColor = System.Drawing.Color.FromArgb(0, 212, 255);
            this.cardXpEarned.AccentTopHeight = 3;
            this.cardXpEarned.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.cardXpEarned.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.cardXpEarned.Controls.Add(this.lblXpEarnedValue);
            this.cardXpEarned.Controls.Add(this.lblXpEarnedTitle);
            this.cardXpEarned.Location = new System.Drawing.Point(568, 160);
            this.cardXpEarned.Size = new System.Drawing.Size(164, 96);

            this.lblXpEarnedTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblXpEarnedTitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblXpEarnedTitle.Location = new System.Drawing.Point(12, 16);
            this.lblXpEarnedTitle.Size = new System.Drawing.Size(140, 20);
            this.lblXpEarnedTitle.Text = "KAZANILAN XP";
            this.lblXpEarnedTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblXpEarnedValue.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblXpEarnedValue.ForeColor = System.Drawing.Color.FromArgb(0, 212, 255);
            this.lblXpEarnedValue.Location = new System.Drawing.Point(12, 42);
            this.lblXpEarnedValue.Size = new System.Drawing.Size(140, 40);
            this.lblXpEarnedValue.Text = "+0";
            this.lblXpEarnedValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // detailCard
            this.detailCard.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.detailCard.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.detailCard.Controls.Add(this.lstAchievements);
            this.detailCard.Controls.Add(this.lblAchievementsHeader);
            this.detailCard.Controls.Add(this.lblTotalXpInfo);
            this.detailCard.Controls.Add(this.lblBonusInfo);
            this.detailCard.Location = new System.Drawing.Point(28, 274);
            this.detailCard.Size = new System.Drawing.Size(704, 196);

            this.lblBonusInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBonusInfo.ForeColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.lblBonusInfo.Location = new System.Drawing.Point(20, 16);
            this.lblBonusInfo.Size = new System.Drawing.Size(664, 24);
            this.lblBonusInfo.Text = "Bonus XP: +0 XP";

            this.lblTotalXpInfo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTotalXpInfo.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblTotalXpInfo.Location = new System.Drawing.Point(20, 42);
            this.lblTotalXpInfo.Size = new System.Drawing.Size(664, 22);
            this.lblTotalXpInfo.Text = "Güncel Toplam XP: 0 XP";

            this.lblAchievementsHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAchievementsHeader.ForeColor = System.Drawing.Color.FromArgb(167, 139, 250);
            this.lblAchievementsHeader.Location = new System.Drawing.Point(20, 76);
            this.lblAchievementsHeader.Size = new System.Drawing.Size(664, 22);
            this.lblAchievementsHeader.Text = "Bu Oturumda Kazanılan Rozetler:";

            this.lstAchievements.BackColor = System.Drawing.Color.FromArgb(11, 16, 32);
            this.lstAchievements.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstAchievements.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lstAchievements.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lstAchievements.ItemHeight = 22;
            this.lstAchievements.Location = new System.Drawing.Point(20, 102);
            this.lstAchievements.Size = new System.Drawing.Size(664, 76);

            // Action buttons
            this.btnMainMenu.Location = new System.Drawing.Point(28, 490);
            this.btnMainMenu.Size = new System.Drawing.Size(222, 46);
            this.btnMainMenu.Text = "Ana Menüye Dön";
            this.btnMainMenu.Click += new System.EventHandler(this.btnMainMenu_Click);

            this.btnRetry.Location = new System.Drawing.Point(269, 490);
            this.btnRetry.Size = new System.Drawing.Size(222, 46);
            this.btnRetry.Text = "↻ Tekrar Oyna";
            this.btnRetry.Click += new System.EventHandler(this.btnRetry_Click);

            this.btnNextLevel.Location = new System.Drawing.Point(510, 490);
            this.btnNextLevel.Size = new System.Drawing.Size(222, 46);
            this.btnNextLevel.Text = "Sonraki Seviye →";
            this.btnNextLevel.Click += new System.EventHandler(this.btnNextLevel_Click);

            // ResultForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 560);
            this.Controls.Add(this.btnNextLevel);
            this.Controls.Add(this.btnRetry);
            this.Controls.Add(this.btnMainMenu);
            this.Controls.Add(this.detailCard);
            this.Controls.Add(this.cardXpEarned);
            this.Controls.Add(this.cardScore);
            this.Controls.Add(this.cardIncorrect);
            this.Controls.Add(this.cardCorrect);
            this.Controls.Add(this.bannerCard);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ResultForm";
            this.Text = "BUG HUNTER - Seviye Sonucu";
            this.Load += new System.EventHandler(this.ResultForm_Load);
            this.bannerCard.ResumeLayout(false);
            this.cardCorrect.ResumeLayout(false);
            this.cardIncorrect.ResumeLayout(false);
            this.cardScore.ResumeLayout(false);
            this.cardXpEarned.ResumeLayout(false);
            this.detailCard.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
