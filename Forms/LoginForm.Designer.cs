namespace BugHunter.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private BugHunter.UI.BrandLogoControl brandLogo;
        private BugHunter.UI.RoundedPanel cardPanel;
        private System.Windows.Forms.Label lblCardTitle;
        private System.Windows.Forms.Label lblCardSubtitle;
        private System.Windows.Forms.Label lblIdentity;
        private System.Windows.Forms.TextBox txtIdentity;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnGoRegister;
        private System.Windows.Forms.Label lblFooter;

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
            this.brandLogo = new BugHunter.UI.BrandLogoControl();
            this.cardPanel = new BugHunter.UI.RoundedPanel();
            this.lblCardTitle = new System.Windows.Forms.Label();
            this.lblCardSubtitle = new System.Windows.Forms.Label();
            this.lblIdentity = new System.Windows.Forms.Label();
            this.txtIdentity = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.lblError = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnGoRegister = new System.Windows.Forms.Button();
            this.lblFooter = new System.Windows.Forms.Label();
            this.cardPanel.SuspendLayout();
            this.SuspendLayout();

            // brandLogo
            this.brandLogo.CompactMode = false;
            this.brandLogo.Location = new System.Drawing.Point(60, 26);
            this.brandLogo.Name = "brandLogo";
            this.brandLogo.Size = new System.Drawing.Size(420, 88);
            this.brandLogo.TabIndex = 0;

            // cardPanel
            this.cardPanel.AccentColor = System.Drawing.Color.FromArgb(0, 212, 255);
            this.cardPanel.AccentTopHeight = 4;
            this.cardPanel.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.cardPanel.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.cardPanel.BorderRadius = 10;
            this.cardPanel.BorderThickness = 1;
            this.cardPanel.Controls.Add(this.lblCardTitle);
            this.cardPanel.Controls.Add(this.lblCardSubtitle);
            this.cardPanel.Controls.Add(this.lblIdentity);
            this.cardPanel.Controls.Add(this.txtIdentity);
            this.cardPanel.Controls.Add(this.lblPassword);
            this.cardPanel.Controls.Add(this.txtPassword);
            this.cardPanel.Controls.Add(this.chkShowPassword);
            this.cardPanel.Controls.Add(this.lblError);
            this.cardPanel.Controls.Add(this.btnLogin);
            this.cardPanel.Controls.Add(this.btnGoRegister);
            this.cardPanel.Location = new System.Drawing.Point(50, 128);
            this.cardPanel.Name = "cardPanel";
            this.cardPanel.Size = new System.Drawing.Size(440, 386);
            this.cardPanel.TabIndex = 1;

            // lblCardTitle
            this.lblCardTitle.AutoSize = true;
            this.lblCardTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblCardTitle.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblCardTitle.Location = new System.Drawing.Point(28, 22);
            this.lblCardTitle.Name = "lblCardTitle";
            this.lblCardTitle.Size = new System.Drawing.Size(102, 30);
            this.lblCardTitle.Text = "Giriş Yap";

            // lblCardSubtitle
            this.lblCardSubtitle.AutoSize = true;
            this.lblCardSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCardSubtitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblCardSubtitle.Location = new System.Drawing.Point(30, 56);
            this.lblCardSubtitle.Name = "lblCardSubtitle";
            this.lblCardSubtitle.Size = new System.Drawing.Size(262, 17);
            this.lblCardSubtitle.Text = "C# hata avına kaldığın yerden devam et.";

            // lblIdentity
            this.lblIdentity.AutoSize = true;
            this.lblIdentity.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblIdentity.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblIdentity.Location = new System.Drawing.Point(28, 92);
            this.lblIdentity.Name = "lblIdentity";
            this.lblIdentity.Text = "Kullanıcı Adı veya E-posta";

            // txtIdentity
            this.txtIdentity.Location = new System.Drawing.Point(28, 115);
            this.txtIdentity.Name = "txtIdentity";
            this.txtIdentity.Size = new System.Drawing.Size(384, 29);
            this.txtIdentity.TabIndex = 0;

            // lblPassword
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblPassword.Location = new System.Drawing.Point(28, 158);
            this.lblPassword.Name = "lblPassword";
            this.lblPassword.Text = "Şifre";

            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(28, 181);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(384, 29);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.UseSystemPasswordChar = true;

            // chkShowPassword
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.chkShowPassword.Location = new System.Drawing.Point(28, 218);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.Size = new System.Drawing.Size(112, 21);
            this.chkShowPassword.TabIndex = 2;
            this.chkShowPassword.Text = "Şifreyi göster";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);

            // lblError
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(248, 113, 113);
            this.lblError.Location = new System.Drawing.Point(28, 244);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(384, 34);
            this.lblError.Text = "";

            // btnLogin
            this.btnLogin.Location = new System.Drawing.Point(28, 282);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(384, 42);
            this.btnLogin.TabIndex = 3;
            this.btnLogin.Text = "Giriş Yap";
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            // btnGoRegister
            this.btnGoRegister.Location = new System.Drawing.Point(28, 334);
            this.btnGoRegister.Name = "btnGoRegister";
            this.btnGoRegister.Size = new System.Drawing.Size(384, 36);
            this.btnGoRegister.TabIndex = 4;
            this.btnGoRegister.Text = "Hesabın yok mu? Kayıt Ol";
            this.btnGoRegister.Click += new System.EventHandler(this.btnGoRegister_Click);

            // lblFooter
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblFooter.Location = new System.Drawing.Point(50, 526);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(440, 22);
            this.lblFooter.Text = "BUG HUNTER • C# Kodlama ve Hata Ayıklama Oyunu";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // LoginForm
            this.AcceptButton = this.btnLogin;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(540, 560);
            this.Controls.Add(this.lblFooter);
            this.Controls.Add(this.cardPanel);
            this.Controls.Add(this.brandLogo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.Text = "BUG HUNTER - Giriş Yap";
            this.cardPanel.ResumeLayout(false);
            this.cardPanel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
