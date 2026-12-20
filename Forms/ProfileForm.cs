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
    public partial class ProfileForm : Form
    {
        private readonly int _userId;
        private readonly string _username;
        private readonly AuthenticationService _authService;
        private readonly AchievementManager _achievementManager;
        private readonly StatisticsService _statisticsService;
        private readonly FileManager _fileManager;

        public ProfileForm(
            int userId,
            string username,
            AuthenticationService authService,
            AchievementManager achievementManager,
            StatisticsService statisticsService,
            FileManager fileManager)
        {
            _userId = userId;
            _username = username;
            _authService = authService;
            _achievementManager = achievementManager;
            _statisticsService = statisticsService;
            _fileManager = fileManager;

            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            ThemeManager.ApplyFormTheme(this);
            ThemeManager.StyleNeonButton(btnExportCsv);
            ThemeManager.StyleSecondaryButton(btnBack);

            headerPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(ThemeManager.Border, 1))
                {
                    e.Graphics.DrawLine(pen, 0, headerPanel.Height - 1, headerPanel.Width, headerPanel.Height - 1);
                }
            };
        }

        private void ProfileForm_Load(object sender, EventArgs e)
        {
            LoadProfile();
        }

        private void LoadProfile()
        {
            try
            {
                User user = _authService.GetUserById(_userId);
                UserStatistics stats = _statisticsService.GetUserStatistics(_userId);
                List<Achievement> achievements = _achievementManager.GetUserAchievements(_userId);

                if (user != null)
                {
                    lblUsername.Text = user.Username;
                    lblAvatarLetter.Text = string.IsNullOrEmpty(user.Username)
                        ? "B"
                        : user.Username.Substring(0, 1).ToUpperInvariant();
                    lblEmail.Text = "E-posta: " + user.Email;
                    lblRegDate.Text = "Kayıt Tarihi: " + user.RegistrationDate.ToString("dd.MM.yyyy HH:mm");
                }

                int playerLevel = ScoreManager.GetPlayerLevel(stats.TotalXP);
                string rankTitle = ScoreManager.GetRankTitle(stats.TotalXP);
                lblRankBadge.Text = string.Format("Seviye {0} • {1}", playerLevel, rankTitle);
                lblXpSummary.Text = string.Format("{0} XP  •  En İyi Skor: {1}  •  Başarı: %{2:0.0}",
                    stats.TotalXP, stats.BestScore, stats.SuccessPercentage);

                int percent = (int)Math.Round((stats.CompletedLevels / 4.0) * 100.0);
                lblProgressSummary.Text = string.Format("Tamamlanan Seviyeler: {0} / 4  (%{1})   •   Çözülen Soru: {2}",
                    stats.CompletedLevels, percent, stats.TotalQuestionsAnswered);
                progressFill.Width = (int)Math.Round(progressTrack.Width * (percent / 100.0));
                progressFill.BackColor = stats.CompletedLevels >= 4 ? ThemeManager.Success : ThemeManager.NeonBlue;

                int unlockedCount = achievements.Count(a => a.IsUnlocked);
                lblAchievementsCount.Text = string.Format("Kazanılan Rozet: {0} / {1}", unlockedCount, achievements.Count);

                RenderAchievementCards(achievements);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Profil bilgileri yüklenirken hata oluştu:\n" + ex.Message,
                    "BUG HUNTER", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenderAchievementCards(List<Achievement> achievements)
        {
            badgesHost.Controls.Clear();

            int cols = 3;
            int gapX = 18;
            int gapY = 18;
            int cardWidth = (badgesHost.Width - gapX * (cols - 1)) / cols;
            int cardHeight = 144;

            for (int i = 0; i < achievements.Count; i++)
            {
                Achievement badge = achievements[i];
                int col = i % cols;
                int row = i / cols;

                var card = new RoundedPanel
                {
                    Location = new Point(col * (cardWidth + gapX), row * (cardHeight + gapY)),
                    Size = new Size(cardWidth, cardHeight),
                    BackColor = badge.IsUnlocked ? ThemeManager.Surface : Color.FromArgb(16, 21, 36),
                    BorderColor = badge.IsUnlocked ? ThemeManager.Success : ThemeManager.Border,
                    AccentColor = badge.IsUnlocked ? ThemeManager.Success : ThemeManager.TextMuted,
                    AccentTopHeight = 3
                };

                var lblIcon = new Label
                {
                    Text = badge.IsUnlocked ? "★" : "🔒",
                    Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                    ForeColor = badge.IsUnlocked ? ThemeManager.Warning : ThemeManager.TextMuted,
                    Location = new Point(16, 16),
                    Size = new Size(38, 36),
                    TextAlign = ContentAlignment.MiddleCenter
                };

                var lblName = new Label
                {
                    Text = badge.Name,
                    Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                    ForeColor = badge.IsUnlocked ? ThemeManager.TextPrimary : ThemeManager.TextMuted,
                    Location = new Point(58, 22),
                    Size = new Size(cardWidth - 74, 24)
                };

                var lblDesc = new Label
                {
                    Text = badge.Description,
                    Font = ThemeManager.FontSmall,
                    ForeColor = badge.IsUnlocked ? ThemeManager.TextSecondary : ThemeManager.TextMuted,
                    Location = new Point(18, 60),
                    Size = new Size(cardWidth - 36, 44)
                };

                var lblState = new Label
                {
                    Text = badge.IsUnlocked && badge.UnlockDate.HasValue
                        ? string.Format("✔ Kazanıldı • {0:dd.MM.yyyy}", badge.UnlockDate.Value)
                        : "Henüz kilitli",
                    Font = ThemeManager.FontSmallBold,
                    ForeColor = badge.IsUnlocked ? ThemeManager.Success : ThemeManager.TextMuted,
                    Location = new Point(18, 110),
                    Size = new Size(cardWidth - 36, 20)
                };

                card.Controls.Add(lblIcon);
                card.Controls.Add(lblName);
                card.Controls.Add(lblDesc);
                card.Controls.Add(lblState);
                badgesHost.Controls.Add(card);
            }
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            List<GameResultExportItem> items = _statisticsService.GetExportableResults(_userId);
            string message;
            bool ok = _fileManager.ExportResultsWithDialog(this, _username, items, out message);
            if (!string.IsNullOrEmpty(message))
            {
                MessageBox.Show(message, "BUG HUNTER - CSV Dışa Aktarma",
                    MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
