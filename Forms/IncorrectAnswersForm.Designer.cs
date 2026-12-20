namespace BugHunter.Forms
{
    partial class IncorrectAnswersForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox cmbLevelFilter;
        private System.Windows.Forms.Button btnBack;
        private BugHunter.UI.RoundedPanel listCard;
        private System.Windows.Forms.DataGridView dgvIncorrect;
        private System.Windows.Forms.Label lblEmptyMessage;
        private BugHunter.UI.RoundedPanel detailCard;
        private System.Windows.Forms.Label lblDetailMeta;
        private System.Windows.Forms.Label lblDetailQuestion;
        private System.Windows.Forms.RichTextBox rtbDetailCode;
        private System.Windows.Forms.Label lblWrongAnswer;
        private System.Windows.Forms.Label lblCorrectAnswer;
        private System.Windows.Forms.Label lblExplanation;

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
            this.lblFilter = new System.Windows.Forms.Label();
            this.cmbLevelFilter = new System.Windows.Forms.ComboBox();
            this.btnBack = new System.Windows.Forms.Button();
            this.listCard = new BugHunter.UI.RoundedPanel();
            this.lblEmptyMessage = new System.Windows.Forms.Label();
            this.dgvIncorrect = new System.Windows.Forms.DataGridView();
            this.detailCard = new BugHunter.UI.RoundedPanel();
            this.lblDetailMeta = new System.Windows.Forms.Label();
            this.lblDetailQuestion = new System.Windows.Forms.Label();
            this.rtbDetailCode = new System.Windows.Forms.RichTextBox();
            this.lblWrongAnswer = new System.Windows.Forms.Label();
            this.lblCorrectAnswer = new System.Windows.Forms.Label();
            this.lblExplanation = new System.Windows.Forms.Label();
            this.headerPanel.SuspendLayout();
            this.listCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIncorrect)).BeginInit();
            this.detailCard.SuspendLayout();
            this.SuspendLayout();

            // headerPanel
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(16, 22, 42);
            this.headerPanel.Controls.Add(this.btnBack);
            this.headerPanel.Controls.Add(this.cmbLevelFilter);
            this.headerPanel.Controls.Add(this.lblFilter);
            this.headerPanel.Controls.Add(this.lblSubtitle);
            this.headerPanel.Controls.Add(this.lblTitle);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Size = new System.Drawing.Size(1040, 78);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblTitle.Location = new System.Drawing.Point(28, 14);
            this.lblTitle.Text = "✎ Hata Defterim";

            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblSubtitle.Location = new System.Drawing.Point(30, 46);
            this.lblSubtitle.Text = "Yanlış yanıtladığın soruların doğru cevaplarını ve açıklamalarını incele.";

            this.lblFilter.AutoSize = true;
            this.lblFilter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFilter.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblFilter.Location = new System.Drawing.Point(626, 28);
            this.lblFilter.Text = "Filtre:";

            this.cmbLevelFilter.BackColor = System.Drawing.Color.FromArgb(15, 22, 42);
            this.cmbLevelFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLevelFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbLevelFilter.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.cmbLevelFilter.Location = new System.Drawing.Point(674, 24);
            this.cmbLevelFilter.Size = new System.Drawing.Size(172, 25);
            this.cmbLevelFilter.SelectedIndexChanged += new System.EventHandler(this.cmbLevelFilter_SelectedIndexChanged);

            this.btnBack.Location = new System.Drawing.Point(862, 20);
            this.btnBack.Size = new System.Drawing.Size(150, 38);
            this.btnBack.Text = "← Ana Menü";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // listCard
            this.listCard.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.listCard.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.listCard.Controls.Add(this.lblEmptyMessage);
            this.listCard.Controls.Add(this.dgvIncorrect);
            this.listCard.Location = new System.Drawing.Point(28, 96);
            this.listCard.Padding = new System.Windows.Forms.Padding(10);
            this.listCard.Size = new System.Drawing.Size(984, 248);

            this.dgvIncorrect.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvIncorrect.Location = new System.Drawing.Point(10, 10);
            this.dgvIncorrect.Size = new System.Drawing.Size(964, 228);
            this.dgvIncorrect.SelectionChanged += new System.EventHandler(this.dgvIncorrect_SelectionChanged);

            this.lblEmptyMessage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEmptyMessage.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblEmptyMessage.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.lblEmptyMessage.Text = "Harika! Bu filtreye göre henüz yanlış cevapladığın soru bulunmuyor.";
            this.lblEmptyMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEmptyMessage.Visible = false;

            // detailCard
            this.detailCard.AccentColor = System.Drawing.Color.FromArgb(239, 68, 68);
            this.detailCard.AccentTopHeight = 3;
            this.detailCard.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.detailCard.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.detailCard.Controls.Add(this.lblExplanation);
            this.detailCard.Controls.Add(this.lblCorrectAnswer);
            this.detailCard.Controls.Add(this.lblWrongAnswer);
            this.detailCard.Controls.Add(this.rtbDetailCode);
            this.detailCard.Controls.Add(this.lblDetailQuestion);
            this.detailCard.Controls.Add(this.lblDetailMeta);
            this.detailCard.Location = new System.Drawing.Point(28, 360);
            this.detailCard.Size = new System.Drawing.Size(984, 304);

            this.lblDetailMeta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDetailMeta.ForeColor = System.Drawing.Color.FromArgb(0, 212, 255);
            this.lblDetailMeta.Location = new System.Drawing.Point(20, 14);
            this.lblDetailMeta.Size = new System.Drawing.Size(944, 20);
            this.lblDetailMeta.Text = "İncelemek için yukarıdaki listeden bir kayıt seçin.";

            this.lblDetailQuestion.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblDetailQuestion.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblDetailQuestion.Location = new System.Drawing.Point(20, 38);
            this.lblDetailQuestion.Size = new System.Drawing.Size(944, 42);
            this.lblDetailQuestion.Text = "";

            this.rtbDetailCode.Location = new System.Drawing.Point(20, 84);
            this.rtbDetailCode.Size = new System.Drawing.Size(944, 96);

            this.lblWrongAnswer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblWrongAnswer.ForeColor = System.Drawing.Color.FromArgb(248, 113, 113);
            this.lblWrongAnswer.Location = new System.Drawing.Point(20, 190);
            this.lblWrongAnswer.Size = new System.Drawing.Size(944, 24);
            this.lblWrongAnswer.Text = "Senin Cevabın: -";

            this.lblCorrectAnswer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCorrectAnswer.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
            this.lblCorrectAnswer.Location = new System.Drawing.Point(20, 216);
            this.lblCorrectAnswer.Size = new System.Drawing.Size(944, 24);
            this.lblCorrectAnswer.Text = "Doğru Cevap: -";

            this.lblExplanation.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblExplanation.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblExplanation.Location = new System.Drawing.Point(20, 244);
            this.lblExplanation.Size = new System.Drawing.Size(944, 48);
            this.lblExplanation.Text = "Açıklama: -";

            // IncorrectAnswersForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 686);
            this.Controls.Add(this.detailCard);
            this.Controls.Add(this.listCard);
            this.Controls.Add(this.headerPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "IncorrectAnswersForm";
            this.Text = "BUG HUNTER - Hata Defterim";
            this.Load += new System.EventHandler(this.IncorrectAnswersForm_Load);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.listCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvIncorrect)).EndInit();
            this.detailCard.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
