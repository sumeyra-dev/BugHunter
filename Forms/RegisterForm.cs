using System;
using System.Windows.Forms;
using BugHunter.Services;
using BugHunter.UI;

namespace BugHunter.Forms
{
    public partial class RegisterForm : Form
    {
        private readonly AuthenticationService _authService;

        public string RegisteredUsername { get; private set; }

        public RegisterForm(AuthenticationService authService)
        {
            _authService = authService;
            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            ThemeManager.ApplyFormTheme(this);
            ThemeManager.StyleTextBox(txtUsername);
            ThemeManager.StyleTextBox(txtEmail);
            ThemeManager.StyleTextBox(txtPassword);
            ThemeManager.StyleTextBox(txtConfirmPassword);
            ThemeManager.StylePrimaryButton(btnRegister);
            ThemeManager.StyleSecondaryButton(btnBackToLogin);
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            bool hide = !chkShowPassword.Checked;
            txtPassword.UseSystemPasswordChar = hide;
            txtConfirmPassword.UseSystemPasswordChar = hide;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;

            AuthResult result = _authService.Register(
                txtUsername.Text,
                txtEmail.Text,
                txtPassword.Text,
                txtConfirmPassword.Text);

            if (!result.Success)
            {
                lblError.ForeColor = ThemeManager.Danger;
                lblError.Text = result.Message;
                return;
            }

            RegisteredUsername = result.User.Username;
            MessageBox.Show(
                "Hesabınız başarıyla oluşturuldu!\nGiriş ekranına yönlendiriliyorsunuz.",
                "BUG HUNTER - Kayıt Başarılı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
