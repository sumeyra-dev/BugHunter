namespace BugHunter.Forms
{
    partial class ProfileForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Button btnBack;
        private BugHunter.UI.RoundedPanel userCard;
        private System.Windows.Forms.Panel avatarBox;
        private System.Windows.Forms.Label lblAvatarLetter;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblRegDate;
        private System.Windows.Forms.Label lblRankBadge;
        private System.Windows.Forms.Label lblXpSummary;
        private System.Windows.Forms.Label lblProgressSummary;
        private System.Windows.Forms.Panel progressTrack;
        private System.Windows.Forms.Panel progressFill;
        private System.Windows.Forms.Label lblAchievementsTitle;
        private System.Windows.Forms.Label lblAchievementsCount;
        private System.Windows.Forms.Panel badgesHost;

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
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.userCard = new BugHunter.UI.RoundedPanel();
            this.avatarBox = new System.Windows.Forms.Panel();
            this.lblAvatarLetter = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblRegDate = new System.Windows.Forms.Label();
            this.lblRankBadge = new System.Windows.Forms.Label();
            this.lblXpSummary = new System.Windows.Forms.Label();
            this.lblProgressSummary = new System.Windows.Forms.Label();
            this.progressTrack = new System.Windows.Forms.Panel();
            this.progressFill = new System.Windows.Forms.Panel();
            this.lblAchievementsTitle = new System.Windows.Forms.Label();
            this.lblAchievementsCount = new System.Windows.Forms.Label();
            this.badgesHost = new System.Windows.Forms.Panel();
            this.headerPanel.SuspendLayout();
            this.userCard.SuspendLayout();
            this.avatarBox.SuspendLayout();
            this.progressTrack.SuspendLayout();
            this.SuspendLayout();

            // headerPanel
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(16, 22, 42);
            this.headerPanel.Controls.Add(this.btnBack);
            this.headerPanel.Controls.Add(this.btnExportCsv);
            this.headerPanel.Controls.Add(this.lblSubtitle);
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Size = new System.Drawing.Size(1024, 78);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblTitle.Location = new System.Drawing.Point(28, 14);
            this.lblTitle.Text = "◉ Profilim ve Rozetlerim";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblSubtitle.Location = new System.Drawing.Point(30, 46);
            this.lblSubtitle.Text = "Hesap bilgilerin, seviye ilerlemen ve kazandığın başarımlar.";

            this.btnExportCsv.Location = new System.Drawing.Point(640, 20);
            this.btnExportCsv.Size = new System.Drawing.Size(192, 38);
            this.btnExportCsv.Text = "⬇ Sonuçları İndir (CSV)";
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);

            this.btnBack.Location = new System.Drawing.Point(844, 20);
            this.btnBack.Size = new System.Drawing.Size(152, 38);
            this.btnBack.Text = "← Ana Menü";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // userCard
            this.userCard.AccentColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.userCard.AccentTopHeight = 4;
            this.userCard.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.userCard.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.userCard.Controls.Add(this.progressTrack);
            this.userCard.Controls.Add(this.lblProgressSummary);
            this.userCard.Controls.Add(this.lblXpSummary);
            this.userCard.Controls.Add(this.lblRankBadge);
            this.userCard.Controls.Add(this.lblRegDate);
            this.userCard.Controls.Add(this.lblEmail);
            this.userCard.Controls.Add(this.lblUsername);
            this.userCard.Controls.Add(this.avatarBox);
            this.userCard.Location = new System.Drawing.Point(28, 98);
            this.userCard.Size = new System.Drawing.Size(968, 178);

            this.avatarBox.BackColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.avatarBox.Controls.Add(this.lblAvatarLetter);
            this.avatarBox.Location = new System.Drawing.Point(26, 26);
            this.avatarBox.Size = new System.Drawing.Size(84, 84);

            this.lblAvatarLetter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAvatarLetter.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblAvatarLetter.ForeColor = System.Drawing.Color.White;
            this.lblAvatarLetter.Text = "B";
            this.lblAvatarLetter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblUsername.Location = new System.Drawing.Point(130, 24);
            this.lblUsername.Size = new System.Drawing.Size(440, 32);
            this.lblUsername.Text = "Kullanıcı";

            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblEmail.Location = new System.Drawing.Point(132, 60);
            this.lblEmail.Size = new System.Drawing.Size(440, 22);
            this.lblEmail.Text = "E-posta: -";

            this.lblRegDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblRegDate.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblRegDate.Location = new System.Drawing.Point(132, 84);
            this.lblRegDate.Size = new System.Drawing.Size(440, 22);
            this.lblRegDate.Text = "Kayıt Tarihi: -";

            this.lblRankBadge.BackColor = System.Drawing.Color.FromArgb(12, 74, 110);
            this.lblRankBadge.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRankBadge.ForeColor = System.Drawing.Color.FromArgb(0, 212, 255);
            this.lblRankBadge.Location = new System.Drawing.Point(680, 28);
            this.lblRankBadge.Size = new System.Drawing.Size(262, 34);
            this.lblRankBadge.Text = "Seviye 1 • Çaylak Avcı";
            this.lblRankBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblXpSummary.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblXpSummary.ForeColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.lblXpSummary.Location = new System.Drawing.Point(620, 72);
            this.lblXpSummary.Size = new System.Drawing.Size(322, 24);
            this.lblXpSummary.Text = "0 XP  •  En İyi Skor: 0";
            this.lblXpSummary.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblProgressSummary.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblProgressSummary.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblProgressSummary.Location = new System.Drawing.Point(26, 126);
            this.lblProgressSummary.Size = new System.Drawing.Size(916, 20);
            this.lblProgressSummary.Text = "Tamamlanan Seviyeler: 0 / 4  (%0)";

            this.progressTrack.BackColor = System.Drawing.Color.FromArgb(11, 16, 32);
            this.progressTrack.Controls.Add(this.progressFill);
            this.progressTrack.Location = new System.Drawing.Point(26, 150);
            this.progressTrack.Size = new System.Drawing.Size(916, 12);

            this.progressFill.BackColor = System.Drawing.Color.FromArgb(0, 212, 255);
            this.progressFill.Location = new System.Drawing.Point(0, 0);
            this.progressFill.Size = new System.Drawing.Size(0, 12);

            // Achievements header
            this.lblAchievementsTitle.AutoSize = true;
            this.lblAchievementsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblAchievementsTitle.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblAchievementsTitle.Location = new System.Drawing.Point(30, 294);
            this.lblAchievementsTitle.Text = "BAŞARIMLAR VE ROZETLER";

            this.lblAchievementsCount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAchievementsCount.ForeColor = System.Drawing.Color.FromArgb(167, 139, 250);
            this.lblAchievementsCount.Location = new System.Drawing.Point(740, 294);
            this.lblAchievementsCount.Size = new System.Drawing.Size(256, 24);
            this.lblAchievementsCount.Text = "Kazanılan: 0 / 6";
            this.lblAchievementsCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // badgesHost
            this.badgesHost.BackColor = System.Drawing.Color.Transparent;
            this.badgesHost.Location = new System.Drawing.Point(28, 328);
            this.badgesHost.Size = new System.Drawing.Size(968, 316);

            // ProfileForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 668);
            this.Controls.Add(this.badgesHost);
            this.Controls.Add(this.lblAchievementsCount);
            this.Controls.Add(this.lblAchievementsTitle);
            this.Controls.Add(this.userCard);
            this.Controls.Add(this.headerPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ProfileForm";
            this.Text = "BUG HUNTER - Profilim";
            this.Load += new System.EventHandler(this.ProfileForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.userCard.ResumeLayout(false);
            this.avatarBox.ResumeLayout(false);
            this.progressTrack.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
