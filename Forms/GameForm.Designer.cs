namespace BugHunter.Forms
{
    partial class GameForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblLevelTitle;
        private System.Windows.Forms.Label lblModeBadge;
        private System.Windows.Forms.Label lblQuestionCounter;
        private System.Windows.Forms.Label lblLiveXp;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Panel progressTrack;
        private System.Windows.Forms.Panel progressFill;
        private BugHunter.UI.RoundedPanel timerCard;
        private System.Windows.Forms.Label lblTimerText;
        private System.Windows.Forms.Panel timerTrack;
        private System.Windows.Forms.Panel timerFill;
        private BugHunter.UI.RoundedPanel questionCard;
        private System.Windows.Forms.Label lblTypeBadge;
        private System.Windows.Forms.Label lblCategoryBadge;
        private System.Windows.Forms.Label lblDifficultyBadge;
        private System.Windows.Forms.Label lblQuestionText;
        private System.Windows.Forms.Panel codeContainer;
        private System.Windows.Forms.Label lblCodeHeader;
        private System.Windows.Forms.RichTextBox rtbCode;
        private System.Windows.Forms.Button btnOptionA;
        private System.Windows.Forms.Button btnOptionB;
        private System.Windows.Forms.Button btnOptionC;
        private System.Windows.Forms.Button btnOptionD;
        private BugHunter.UI.RoundedPanel explanationCard;
        private System.Windows.Forms.Label lblFeedbackTitle;
        private System.Windows.Forms.Label lblExplanation;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Timer questionTimer;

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
            this.components = new System.ComponentModel.Container();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.lblLevelTitle = new System.Windows.Forms.Label();
            this.lblModeBadge = new System.Windows.Forms.Label();
            this.lblQuestionCounter = new System.Windows.Forms.Label();
            this.lblLiveXp = new System.Windows.Forms.Label();
            this.btnQuit = new System.Windows.Forms.Button();
            this.progressTrack = new System.Windows.Forms.Panel();
            this.progressFill = new System.Windows.Forms.Panel();
            this.timerCard = new BugHunter.UI.RoundedPanel();
            this.lblTimerText = new System.Windows.Forms.Label();
            this.timerTrack = new System.Windows.Forms.Panel();
            this.timerFill = new System.Windows.Forms.Panel();
            this.questionCard = new BugHunter.UI.RoundedPanel();
            this.lblTypeBadge = new System.Windows.Forms.Label();
            this.lblCategoryBadge = new System.Windows.Forms.Label();
            this.lblDifficultyBadge = new System.Windows.Forms.Label();
            this.lblQuestionText = new System.Windows.Forms.Label();
            this.codeContainer = new System.Windows.Forms.Panel();
            this.lblCodeHeader = new System.Windows.Forms.Label();
            this.rtbCode = new System.Windows.Forms.RichTextBox();
            this.btnOptionA = new System.Windows.Forms.Button();
            this.btnOptionB = new System.Windows.Forms.Button();
            this.btnOptionC = new System.Windows.Forms.Button();
            this.btnOptionD = new System.Windows.Forms.Button();
            this.explanationCard = new BugHunter.UI.RoundedPanel();
            this.lblFeedbackTitle = new System.Windows.Forms.Label();
            this.lblExplanation = new System.Windows.Forms.Label();
            this.btnNext = new System.Windows.Forms.Button();
            this.questionTimer = new System.Windows.Forms.Timer(this.components);
            this.headerPanel.SuspendLayout();
            this.progressTrack.SuspendLayout();
            this.timerCard.SuspendLayout();
            this.timerTrack.SuspendLayout();
            this.questionCard.SuspendLayout();
            this.codeContainer.SuspendLayout();
            this.explanationCard.SuspendLayout();
            this.SuspendLayout();

            // headerPanel
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(16, 22, 42);
            this.headerPanel.Controls.Add(this.btnQuit);
            this.headerPanel.Controls.Add(this.lblLiveXp);
            this.headerPanel.Controls.Add(this.lblQuestionCounter);
            this.headerPanel.Controls.Add(this.lblModeBadge);
            this.headerPanel.Controls.Add(this.lblLevelTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Size = new System.Drawing.Size(1024, 72);

            this.lblLevelTitle.AutoSize = true;
            this.lblLevelTitle.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblLevelTitle.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblLevelTitle.Location = new System.Drawing.Point(24, 13);
            this.lblLevelTitle.Text = "LEVEL 1 – BEGINNER BUG HUNTER";

            this.lblModeBadge.AutoSize = true;
            this.lblModeBadge.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblModeBadge.ForeColor = System.Drawing.Color.FromArgb(0, 212, 255);
            this.lblModeBadge.Location = new System.Drawing.Point(26, 42);
            this.lblModeBadge.Text = "Mod: Süresiz";

            this.lblQuestionCounter.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblQuestionCounter.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblQuestionCounter.Location = new System.Drawing.Point(560, 22);
            this.lblQuestionCounter.Size = new System.Drawing.Size(140, 26);
            this.lblQuestionCounter.Text = "Soru 1 / 12";
            this.lblQuestionCounter.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblLiveXp.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblLiveXp.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.lblLiveXp.Location = new System.Drawing.Point(710, 22);
            this.lblLiveXp.Size = new System.Drawing.Size(150, 26);
            this.lblLiveXp.Text = "+0 XP";
            this.lblLiveXp.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.btnQuit.Location = new System.Drawing.Point(880, 17);
            this.btnQuit.Size = new System.Drawing.Size(120, 36);
            this.btnQuit.Text = "Çıkış";
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);

            // progressTrack
            this.progressTrack.BackColor = System.Drawing.Color.FromArgb(25, 34, 62);
            this.progressTrack.Controls.Add(this.progressFill);
            this.progressTrack.Location = new System.Drawing.Point(0, 72);
            this.progressTrack.Size = new System.Drawing.Size(1024, 6);

            this.progressFill.BackColor = System.Drawing.Color.FromArgb(0, 212, 255);
            this.progressFill.Location = new System.Drawing.Point(0, 0);
            this.progressFill.Size = new System.Drawing.Size(0, 6);

            // timerCard
            this.timerCard.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.timerCard.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.timerCard.BorderRadius = 8;
            this.timerCard.Controls.Add(this.timerTrack);
            this.timerCard.Controls.Add(this.lblTimerText);
            this.timerCard.Location = new System.Drawing.Point(28, 92);
            this.timerCard.Size = new System.Drawing.Size(968, 36);

            this.lblTimerText.Font = new System.Drawing.Font("Consolas", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTimerText.ForeColor = System.Drawing.Color.FromArgb(0, 212, 255);
            this.lblTimerText.Location = new System.Drawing.Point(16, 7);
            this.lblTimerText.Size = new System.Drawing.Size(180, 22);
            this.lblTimerText.Text = "Süre: 30 sn";

            this.timerTrack.BackColor = System.Drawing.Color.FromArgb(11, 16, 32);
            this.timerTrack.Controls.Add(this.timerFill);
            this.timerTrack.Location = new System.Drawing.Point(210, 12);
            this.timerTrack.Size = new System.Drawing.Size(738, 12);

            this.timerFill.BackColor = System.Drawing.Color.FromArgb(0, 212, 255);
            this.timerFill.Location = new System.Drawing.Point(0, 0);
            this.timerFill.Size = new System.Drawing.Size(738, 12);

            // questionCard
            this.questionCard.AccentColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.questionCard.AccentTopHeight = 3;
            this.questionCard.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.questionCard.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.questionCard.Controls.Add(this.codeContainer);
            this.questionCard.Controls.Add(this.lblQuestionText);
            this.questionCard.Controls.Add(this.lblDifficultyBadge);
            this.questionCard.Controls.Add(this.lblCategoryBadge);
            this.questionCard.Controls.Add(this.lblTypeBadge);
            this.questionCard.Location = new System.Drawing.Point(28, 138);
            this.questionCard.Size = new System.Drawing.Size(968, 268);

            this.lblTypeBadge.BackColor = System.Drawing.Color.FromArgb(49, 46, 129);
            this.lblTypeBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTypeBadge.ForeColor = System.Drawing.Color.FromArgb(196, 181, 253);
            this.lblTypeBadge.Location = new System.Drawing.Point(22, 16);
            this.lblTypeBadge.Size = new System.Drawing.Size(150, 24);
            this.lblTypeBadge.Text = "Çıktı Tahmini";
            this.lblTypeBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblCategoryBadge.BackColor = System.Drawing.Color.FromArgb(12, 74, 110);
            this.lblCategoryBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCategoryBadge.ForeColor = System.Drawing.Color.FromArgb(125, 211, 252);
            this.lblCategoryBadge.Location = new System.Drawing.Point(182, 16);
            this.lblCategoryBadge.Size = new System.Drawing.Size(170, 24);
            this.lblCategoryBadge.Text = "Kategori";
            this.lblCategoryBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblDifficultyBadge.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblDifficultyBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDifficultyBadge.ForeColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.lblDifficultyBadge.Location = new System.Drawing.Point(842, 16);
            this.lblDifficultyBadge.Size = new System.Drawing.Size(104, 24);
            this.lblDifficultyBadge.Text = "Kolay";
            this.lblDifficultyBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblQuestionText.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblQuestionText.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblQuestionText.Location = new System.Drawing.Point(22, 50);
            this.lblQuestionText.Size = new System.Drawing.Size(924, 48);
            this.lblQuestionText.Text = "Soru metni burada görünecek.";

            // codeContainer
            this.codeContainer.BackColor = System.Drawing.Color.FromArgb(8, 12, 24);
            this.codeContainer.Controls.Add(this.rtbCode);
            this.codeContainer.Controls.Add(this.lblCodeHeader);
            this.codeContainer.Location = new System.Drawing.Point(22, 102);
            this.codeContainer.Size = new System.Drawing.Size(924, 150);

            this.lblCodeHeader.BackColor = System.Drawing.Color.FromArgb(17, 25, 46);
            this.lblCodeHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCodeHeader.Font = new System.Drawing.Font("Consolas", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCodeHeader.ForeColor = System.Drawing.Color.FromArgb(0, 212, 255);
            this.lblCodeHeader.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblCodeHeader.Size = new System.Drawing.Size(924, 24);
            this.lblCodeHeader.Text = "Program.cs  •  C# Kod Örneği";
            this.lblCodeHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.rtbCode.Location = new System.Drawing.Point(12, 30);
            this.rtbCode.Size = new System.Drawing.Size(900, 112);

            // Option buttons (2x2 grid)
            this.btnOptionA.Location = new System.Drawing.Point(28, 420);
            this.btnOptionA.Size = new System.Drawing.Size(474, 58);
            this.btnOptionA.Tag = "A";
            this.btnOptionA.Text = "A)";
            this.btnOptionA.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOptionA.Click += new System.EventHandler(this.OptionButton_Click);

            this.btnOptionB.Location = new System.Drawing.Point(522, 420);
            this.btnOptionB.Size = new System.Drawing.Size(474, 58);
            this.btnOptionB.Tag = "B";
            this.btnOptionB.Text = "B)";
            this.btnOptionB.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOptionB.Click += new System.EventHandler(this.OptionButton_Click);

            this.btnOptionC.Location = new System.Drawing.Point(28, 490);
            this.btnOptionC.Size = new System.Drawing.Size(474, 58);
            this.btnOptionC.Tag = "C";
            this.btnOptionC.Text = "C)";
            this.btnOptionC.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOptionC.Click += new System.EventHandler(this.OptionButton_Click);

            this.btnOptionD.Location = new System.Drawing.Point(522, 490);
            this.btnOptionD.Size = new System.Drawing.Size(474, 58);
            this.btnOptionD.Tag = "D";
            this.btnOptionD.Text = "D)";
            this.btnOptionD.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOptionD.Click += new System.EventHandler(this.OptionButton_Click);

            // explanationCard
            this.explanationCard.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.explanationCard.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.explanationCard.Controls.Add(this.btnNext);
            this.explanationCard.Controls.Add(this.lblExplanation);
            this.explanationCard.Controls.Add(this.lblFeedbackTitle);
            this.explanationCard.Location = new System.Drawing.Point(28, 562);
            this.explanationCard.Size = new System.Drawing.Size(968, 108);

            this.lblFeedbackTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblFeedbackTitle.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.lblFeedbackTitle.Location = new System.Drawing.Point(20, 12);
            this.lblFeedbackTitle.Size = new System.Drawing.Size(740, 24);
            this.lblFeedbackTitle.Text = "Açıklama";

            this.lblExplanation.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblExplanation.ForeColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.lblExplanation.Location = new System.Drawing.Point(20, 38);
            this.lblExplanation.Size = new System.Drawing.Size(740, 58);
            this.lblExplanation.Text = "";

            this.btnNext.Location = new System.Drawing.Point(774, 29);
            this.btnNext.Size = new System.Drawing.Size(172, 48);
            this.btnNext.Text = "Sonraki Soru →";
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);

            // questionTimer
            this.questionTimer.Interval = 1000;
            this.questionTimer.Tick += new System.EventHandler(this.questionTimer_Tick);

            // GameForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 686);
            this.Controls.Add(this.explanationCard);
            this.Controls.Add(this.btnOptionD);
            this.Controls.Add(this.btnOptionC);
            this.Controls.Add(this.btnOptionB);
            this.Controls.Add(this.btnOptionA);
            this.Controls.Add(this.questionCard);
            this.Controls.Add(this.timerCard);
            this.Controls.Add(this.progressTrack);
            this.Controls.Add(this.headerPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "GameForm";
            this.Text = "BUG HUNTER - Oyun Ekranı";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.GameForm_FormClosing);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.GameForm_KeyDown);
            this.Load += new System.EventHandler(this.GameForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.progressTrack.ResumeLayout(false);
            this.timerCard.ResumeLayout(false);
            this.timerTrack.ResumeLayout(false);
            this.questionCard.ResumeLayout(false);
            this.codeContainer.ResumeLayout(false);
            this.explanationCard.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
