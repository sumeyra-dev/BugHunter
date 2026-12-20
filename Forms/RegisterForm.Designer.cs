namespace BugHunter.Forms
{
    partial class RegisterForm
    {
        private System.ComponentModel.IContainer components = null;
        private BugHunter.UI.BrandLogoControl brandLogo;
        private BugHunter.UI.RoundedPanel cardPanel;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnBackToLogin;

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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblPassword = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblConfirmPassword = new System.Windows.Forms.Label();
            this.txtConfirmPassword = new System.Windows.Forms.TextBox();
            this.chkShowPassword = new System.Windows.Forms.CheckBox();
            this.lblError = new System.Windows.Forms.Label();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnBackToLogin = new System.Windows.Forms.Button();
            this.cardPanel.SuspendLayout();
            this.SuspendLayout();

            // brandLogo
            this.brandLogo.CompactMode = false;
            this.brandLogo.Location = new System.Drawing.Point(60, 18);
            this.brandLogo.Name = "brandLogo";
            this.brandLogo.Size = new System.Drawing.Size(420, 84);

            // cardPanel
            this.cardPanel.AccentColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.cardPanel.AccentTopHeight = 4;
            this.cardPanel.BackColor = System.Drawing.Color.FromArgb(19, 26, 48);
            this.cardPanel.BorderColor = System.Drawing.Color.FromArgb(42, 56, 96);
            this.cardPanel.BorderRadius = 10;
            this.cardPanel.BorderThickness = 1;
            this.cardPanel.Controls.Add(this.lblTitle);
            this.cardPanel.Controls.Add(this.lblSubtitle);
            this.cardPanel.Controls.Add(this.lblUsername);
            this.cardPanel.Controls.Add(this.txtUsername);
            this.cardPanel.Controls.Add(this.lblEmail);
            this.cardPanel.Controls.Add(this.txtEmail);
            this.cardPanel.Controls.Add(this.lblPassword);
            this.cardPanel.Controls.Add(this.txtPassword);
            this.cardPanel.Controls.Add(this.lblConfirmPassword);
            this.cardPanel.Controls.Add(this.txtConfirmPassword);
            this.cardPanel.Controls.Add(this.chkShowPassword);
            this.cardPanel.Controls.Add(this.lblError);
            this.cardPanel.Controls.Add(this.btnRegister);
            this.cardPanel.Controls.Add(this.btnBackToLogin);
            this.cardPanel.Location = new System.Drawing.Point(50, 114);
            this.cardPanel.Name = "cardPanel";
            this.cardPanel.Size = new System.Drawing.Size(440, 504);

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.lblTitle.Location = new System.Drawing.Point(28, 18);
            this.lblTitle.Text = "Yeni Hesap Oluştur";

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblSubtitle.Location = new System.Drawing.Point(30, 50);
            this.lblSubtitle.Text = "XP topla, rozetler kazan, liderlik tablosuna gir.";

            // lblUsername
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblUsername.Location = new System.Drawing.Point(28, 86);
            this.lblUsername.Text = "Kullanıcı Adı";

            // txtUsername
            this.txtUsername.Location = new System.Drawing.Point(28, 108);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(384, 29);
            this.txtUsername.TabIndex = 0;

            // lblEmail
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblEmail.Location = new System.Drawing.Point(28, 148);
            this.lblEmail.Text = "E-posta Adresi";

            // txtEmail
            this.txtEmail.Location = new System.Drawing.Point(28, 170);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(384, 29);
            this.txtEmail.TabIndex = 1;

            // lblPassword
            this.lblPassword.AutoSize = true;
            this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblPassword.Location = new System.Drawing.Point(28, 210);
            this.lblPassword.Text = "Şifre (en az 6 karakter)";

            // txtPassword
            this.txtPassword.Location = new System.Drawing.Point(28, 232);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(384, 29);
            this.txtPassword.TabIndex = 2;
            this.txtPassword.UseSystemPasswordChar = true;

            // lblConfirmPassword
            this.lblConfirmPassword.AutoSize = true;
            this.lblConfirmPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblConfirmPassword.ForeColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.lblConfirmPassword.Location = new System.Drawing.Point(28, 272);
            this.lblConfirmPassword.Text = "Şifre Tekrar";

            // txtConfirmPassword
            this.txtConfirmPassword.Location = new System.Drawing.Point(28, 294);
            this.txtConfirmPassword.Name = "txtConfirmPassword";
            this.txtConfirmPassword.Size = new System.Drawing.Size(384, 29);
            this.txtConfirmPassword.TabIndex = 3;
            this.txtConfirmPassword.UseSystemPasswordChar = true;

            // chkShowPassword
            this.chkShowPassword.AutoSize = true;
            this.chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.chkShowPassword.Location = new System.Drawing.Point(28, 330);
            this.chkShowPassword.Name = "chkShowPassword";
            this.chkShowPassword.TabIndex = 4;
            this.chkShowPassword.Text = "Şifreleri göster";
            this.chkShowPassword.UseVisualStyleBackColor = true;
            this.chkShowPassword.CheckedChanged += new System.EventHandler(this.chkShowPassword_CheckedChanged);

            // lblError
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(248, 113, 113);
            this.lblError.Location = new System.Drawing.Point(28, 358);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(384, 38);

            // btnRegister
            this.btnRegister.Location = new System.Drawing.Point(28, 404);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(384, 42);
            this.btnRegister.TabIndex = 5;
            this.btnRegister.Text = "Kayıt Ol";
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);

            // btnBackToLogin
            this.btnBackToLogin.Location = new System.Drawing.Point(28, 454);
            this.btnBackToLogin.Name = "btnBackToLogin";
            this.btnBackToLogin.Size = new System.Drawing.Size(384, 36);
            this.btnBackToLogin.TabIndex = 6;
            this.btnBackToLogin.Text = "Zaten hesabım var, Giriş Yap";
            this.btnBackToLogin.Click += new System.EventHandler(this.btnBackToLogin_Click);

            // RegisterForm
            this.AcceptButton = this.btnRegister;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(540, 640);
            this.Controls.Add(this.cardPanel);
            this.Controls.Add(this.brandLogo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "RegisterForm";
            this.Text = "BUG HUNTER - Kayıt Ol";
            this.cardPanel.ResumeLayout(false);
            this.cardPanel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
