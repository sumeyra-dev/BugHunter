namespace BugHunter.Forms
{
    partial class LevelSelectionForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnBack;
        private BugHunter.UI.RoundedPanel modeCard;
        private System.Windows.Forms.Label lblModeTitle;
        private System.Windows.Forms.RadioButton rbUntimed;
        private System.Windows.Forms.RadioButton rbTimed;
        private System.Windows.Forms.Label lblModeHint;
        private System.Windows.Forms.Panel levelsHost;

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
            this.btnBack = new System.Windows.Forms.Button();
            this.modeCard = new BugHunter.UI.RoundedPanel();
            this.lblModeTitle = new System.Windows.Forms.Label();
            this.rbUntimed = new System.Windows.Forms.RadioButton();
            this.rbTimed = new System.Windows.Forms.RadioButton();
            this.lblModeHint = new System.Windows.Forms.Label();
            this.levelsHost = new System.Windows.Forms.Panel();
            this.headerPanel.SuspendLayout();
            this.modeCard.SuspendLayout();
            this.SuspendLayout();

            // headerPanel
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(16, 22, 42);
            this.headerPanel.Controls.Add(this.btnBack);
            this.headerPanel.Controls.Add(this.lblSubtitle);
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Size = new System.Drawing.Size(1024, 78);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblTitle.Location = new System.Drawing.Point(28, 14);
            this.lblTitle.Text = "Seviye Seçimi";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblSubtitle.Location = new System.Drawing.Point(30, 46);
            this.lblSubtitle.Text = "Bir sonraki seviyenin kilidini açmak için mevcut seviyede en az %50 başarı elde et.";

            this.btnBack.Location = new System.Drawing.Point(842, 20);
            this.btnBack.Size = new System.Drawing.Size(154, 38);
            this.btnBack.Text = "← Ana Menü";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // modeCard
            this.modeCard.AccentColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.modeCard.AccentTopHeight = 3;
            this.modeCard.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.modeCard.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.modeCard.Controls.Add(this.lblModeHint);
            this.modeCard.Controls.Add(this.rbTimed);
            this.modeCard.Controls.Add(this.rbUntimed);
            this.modeCard.Controls.Add(this.lblModeTitle);
            this.modeCard.Location = new System.Drawing.Point(28, 98);
            this.modeCard.Size = new System.Drawing.Size(968, 70);

            this.lblModeTitle.AutoSize = true;
            this.lblModeTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblModeTitle.ForeColor = System.Drawing.Color.FromArgb(0, 212, 255);
            this.lblModeTitle.Location = new System.Drawing.Point(22, 24);
            this.lblModeTitle.Text = "OYUN MODU:";

            this.rbUntimed.AutoSize = true;
            this.rbUntimed.Checked = true;
            this.rbUntimed.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.rbUntimed.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.rbUntimed.Location = new System.Drawing.Point(150, 22);
            this.rbUntimed.Text = "Süresiz Mod";
            this.rbUntimed.UseVisualStyleBackColor = true;
            this.rbUntimed.CheckedChanged += new System.EventHandler(this.ModeChanged);

            this.rbTimed.AutoSize = true;
            this.rbTimed.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.rbTimed.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.rbTimed.Location = new System.Drawing.Point(296, 22);
            this.rbTimed.Text = "Süreli Mod (30 sn / soru)";
            this.rbTimed.UseVisualStyleBackColor = true;
            this.rbTimed.CheckedChanged += new System.EventHandler(this.ModeChanged);

            this.lblModeHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblModeHint.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblModeHint.Location = new System.Drawing.Point(540, 24);
            this.lblModeHint.Size = new System.Drawing.Size(408, 22);
            this.lblModeHint.Text = "Süre sınırı olmadan rahatça çöz.";
            this.lblModeHint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // levelsHost
            this.levelsHost.BackColor = System.Drawing.Color.Transparent;
            this.levelsHost.Location = new System.Drawing.Point(28, 186);
            this.levelsHost.Size = new System.Drawing.Size(968, 456);

            // LevelSelectionForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 662);
            this.Controls.Add(this.levelsHost);
            this.Controls.Add(this.modeCard);
            this.Controls.Add(this.headerPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LevelSelectionForm";
            this.Text = "BUG HUNTER - Seviye Seçimi";
            this.Load += new System.EventHandler(this.LevelSelectionForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.modeCard.ResumeLayout(false);
            this.modeCard.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
