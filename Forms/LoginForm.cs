using System;
using System.Windows.Forms;
using BugHunter.Services;
using BugHunter.UI;

namespace BugHunter.Forms
{
    public partial class LoginForm : Form
    {
        private readonly AuthenticationService _authService;
        private readonly GameService _gameService;
        private readonly ScoreManager _scoreManager;
        private readonly AchievementManager _achievementManager;
        private readonly StatisticsService _statisticsService;
        private readonly FileManager _fileManager;

        public LoginForm(
            AuthenticationService authService,
            GameService gameService,
            ScoreManager scoreManager,
            AchievementManager achievementManager,
            StatisticsService statisticsService,
            FileManager fileManager)
        {
            _authService = authService;
            _gameService = gameService;
            _scoreManager = scoreManager;
            _achievementManager = achievementManager;
            _statisticsService = statisticsService;
            _fileManager = fileManager;

            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            ThemeManager.ApplyFormTheme(this);
            ThemeManager.StyleTextBox(txtIdentity);
            ThemeManager.StyleTextBox(txtPassword);
            ThemeManager.StylePrimaryButton(btnLogin);
            ThemeManager.StyleSecondaryButton(btnGoRegister);
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.ForeColor = ThemeManager.Danger;
            lblError.Text = string.Empty;

            AuthResult result = _authService.Login(txtIdentity.Text, txtPassword.Text);
            if (!result.Success)
            {
                lblError.ForeColor = ThemeManager.Danger;
                lblError.Text = result.Message;
                return;
            }

            txtPassword.Clear();
            Hide();

            var mainMenu = new MainMenuForm(
                result.User.UserId,
                result.User.Username,
                _authService,
                _gameService,
                _scoreManager,
                _achievementManager,
                _statisticsService,
                _fileManager);

            mainMenu.FormClosed += (s, args) =>
            {
                if (mainMenu.LoggedOut)
                {
                    lblError.Text = string.Empty;
                    txtIdentity.Focus();
                    Show();
                }
                else
                {
                    Close();
                }
            };

            mainMenu.Show();
        }

        private void btnGoRegister_Click(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;
            using (var registerForm = new RegisterForm(_authService))
            {
                DialogResult dialogResult = registerForm.ShowDialog(this);
                if (dialogResult == DialogResult.OK && !string.IsNullOrEmpty(registerForm.RegisteredUsername))
                {
                    txtIdentity.Text = registerForm.RegisteredUsername;
                    txtPassword.Clear();
                    txtPassword.Focus();
                    lblError.ForeColor = ThemeManager.Success;
                    lblError.Text = "Kayıt başarılı! Şifrenizi girerek oturum açabilirsiniz.";
                }
                else
                {
                    lblError.ForeColor = ThemeManager.Danger;
                }
            }
        }
    }
}
