using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BugHunter.Models;
using BugHunter.Services;
using BugHunter.UI;

namespace BugHunter.Forms
{
    public partial class MainMenuForm : Form
    {
        private readonly int _userId;
        private readonly string _username;
        private readonly AuthenticationService _authService;
        private readonly GameService _gameService;
        private readonly ScoreManager _scoreManager;
        private readonly AchievementManager _achievementManager;
        private readonly StatisticsService _statisticsService;
        private readonly FileManager _fileManager;

        public bool LoggedOut { get; private set; }

        public MainMenuForm(
            int userId,
            string username,
            AuthenticationService authService,
            GameService gameService,
            ScoreManager scoreManager,
            AchievementManager achievementManager,
            StatisticsService statisticsService,
            FileManager fileManager)
        {
            _userId = userId;
            _username = username;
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
            headerPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(ThemeManager.Border, 1))
                {
                    e.Graphics.DrawLine(pen, 0, headerPanel.Height - 1, headerPanel.Width, headerPanel.Height - 1);
                }
            };

            ThemeManager.StylePrimaryButton(btnStartGame);
            btnStartGame.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            ThemeManager.StyleNeonButton(btnLevels);
            btnLevels.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);

            ThemeManager.StyleSecondaryButton(btnLeaderboard);
            ThemeManager.StyleSecondaryButton(btnNotebook);
            ThemeManager.StyleSecondaryButton(btnStatistics);
            ThemeManager.StyleSecondaryButton(btnProfile);

            btnLeaderboard.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnNotebook.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnStatistics.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnProfile.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);

            ThemeManager.StyleDangerButton(btnLogout);
        }

        private void MainMenuForm_Load(object sender, EventArgs e)
        {
            RefreshDashboard();
        }

        private void RefreshDashboard()
        {
            try
            {
                UserStatistics stats = _statisticsService.GetUserStatistics(_userId);
                int playerLevel = ScoreManager.GetPlayerLevel(stats.TotalXP);
                string rankTitle = ScoreManager.GetRankTitle(stats.TotalXP);

                lblWelcome.Text = string.Format("Hoş geldin, {0}!", _username);
                lblRankSubtitle.Text = string.Format("Seviye {0} • {1}", playerLevel, rankTitle);

                lblXpValue.Text = stats.TotalXP + " XP";
                lblLevelValue.Text = "Seviye " + playerLevel;
                lblCompletedValue.Text = string.Format("{0} / 4", stats.CompletedLevels);
                lblBestScoreValue.Text = stats.BestScore.ToString();

                int percent = (int)Math.Round((stats.CompletedLevels / 4.0) * 100.0);
                lblProgressPercent.Text = "%" + percent;
                int fillWidth = (int)Math.Round(progressTrack.Width * (percent / 100.0));
                progressFill.Width = Math.Max(0, Math.Min(progressTrack.Width, fillWidth));
                progressFill.BackColor = stats.CompletedLevels >= 4 ? ThemeManager.Success : ThemeManager.NeonBlue;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kullanıcı bilgileri yüklenirken hata oluştu:\n" + ex.Message,
                    "BUG HUNTER", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenModal(Form childForm)
        {
            Hide();
            using (childForm)
            {
                childForm.ShowDialog(this);
            }
            RefreshDashboard();
            Show();
        }

        private void btnStartGame_Click(object sender, EventArgs e)
        {
            List<LevelInfo> levels = _gameService.GetLevelsForUser(_userId);
            LevelInfo recommended = levels.FirstOrDefault(l => l.IsUnlocked && !l.IsCompleted) ?? levels.Last();
            OpenModal(new LevelSelectionForm(_userId, _username, _gameService, recommended.LevelId));
        }

        private void btnLevels_Click(object sender, EventArgs e)
        {
            OpenModal(new LevelSelectionForm(_userId, _username, _gameService, 0));
        }

        private void btnLeaderboard_Click(object sender, EventArgs e)
        {
            OpenModal(new LeaderboardForm(_userId, _username, _statisticsService));
        }

        private void btnNotebook_Click(object sender, EventArgs e)
        {
            OpenModal(new IncorrectAnswersForm(_userId, _username, _statisticsService));
        }

        private void btnStatistics_Click(object sender, EventArgs e)
        {
            OpenModal(new StatisticsForm(_userId, _username, _statisticsService, _fileManager));
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            OpenModal(new ProfileForm(_userId, _username, _authService, _achievementManager, _statisticsService, _fileManager));
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "Hesabınızdan çıkış yapmak istiyor musunuz?",
                "BUG HUNTER - Çıkış Yap",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                LoggedOut = true;
                Close();
            }
        }
    }
}
