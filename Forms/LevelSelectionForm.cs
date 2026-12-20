using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BugHunter.Models;
using BugHunter.Services;
using BugHunter.UI;

namespace BugHunter.Forms
{
    public partial class LevelSelectionForm : Form
    {
        private readonly int _userId;
        private readonly string _username;
        private readonly GameService _gameService;
        private readonly int _highlightLevelId;

        public LevelSelectionForm(int userId, string username, GameService gameService, int highlightLevelId)
        {
            _userId = userId;
            _username = username;
            _gameService = gameService;
            _highlightLevelId = highlightLevelId;

            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            ThemeManager.ApplyFormTheme(this);
            ThemeManager.StyleSecondaryButton(btnBack);
            headerPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(ThemeManager.Border, 1))
                {
                    e.Graphics.DrawLine(pen, 0, headerPanel.Height - 1, headerPanel.Width, headerPanel.Height - 1);
                }
            };
        }

        private void LevelSelectionForm_Load(object sender, EventArgs e)
        {
            if (_highlightLevelId > 0)
            {
                lblSubtitle.Text = string.Format("Önerilen aktif seviye: Level {0}. Oyun modunu seçip hemen başlayabilirsin.", _highlightLevelId);
            }
            RenderLevelCards();
        }

        private void ModeChanged(object sender, EventArgs e)
        {
            if (rbTimed.Checked)
            {
                lblModeHint.Text = "Her soru için 30 saniye! Süre biterse yanlış sayılır.";
                lblModeHint.ForeColor = ThemeManager.Warning;
            }
            else
            {
                lblModeHint.Text = "Süre sınırı olmadan rahatça çöz.";
                lblModeHint.ForeColor = ThemeManager.TextSecondary;
            }
        }

        private void RenderLevelCards()
        {
            levelsHost.Controls.Clear();
            List<LevelInfo> levels = _gameService.GetLevelsForUser(_userId);

            int cardWidth = 472;
            int cardHeight = 212;
            int gapX = 24;
            int gapY = 22;

            for (int i = 0; i < levels.Count; i++)
            {
                LevelInfo level = levels[i];
                int col = i % 2;
                int row = i / 2;

                var card = BuildLevelCard(level, cardWidth, cardHeight);
                card.Location = new Point(col * (cardWidth + gapX), row * (cardHeight + gapY));
                levelsHost.Controls.Add(card);
            }
        }

        private RoundedPanel BuildLevelCard(LevelInfo level, int width, int height)
        {
            bool isHighlighted = level.LevelId == _highlightLevelId && level.IsUnlocked;
            Color accent;
            if (!level.IsUnlocked)
                accent = ThemeManager.TextMuted;
            else if (level.IsCompleted)
                accent = ThemeManager.Success;
            else if (isHighlighted)
                accent = ThemeManager.NeonBlue;
            else
                accent = ThemeManager.Purple;

            var card = new RoundedPanel
            {
                Size = new Size(width, height),
                BackColor = level.IsUnlocked ? ThemeManager.Surface : Color.FromArgb(16, 21, 36),
                BorderColor = isHighlighted ? ThemeManager.NeonBlue : ThemeManager.Border,
                BorderThickness = isHighlighted ? 2 : 1,
                AccentColor = accent,
                AccentTopHeight = 4
            };

            var lblBadge = new Label
            {
                Text = level.IsCompleted
                    ? "✔ TAMAMLANDI"
                    : (level.IsUnlocked ? (isHighlighted ? "★ ÖNERİLEN" : "AÇIK") : "🔒 KİLİTLİ"),
                Font = ThemeManager.FontSmallBold,
                ForeColor = level.IsCompleted
                    ? ThemeManager.Success
                    : (level.IsUnlocked ? ThemeManager.NeonBlue : ThemeManager.TextMuted),
                Location = new Point(width - 148, 18),
                Size = new Size(128, 22),
                TextAlign = ContentAlignment.MiddleRight
            };

            var lblSub = new Label
            {
                Text = level.Subtitle,
                Font = ThemeManager.FontSmallBold,
                ForeColor = level.IsUnlocked ? ThemeManager.PurpleLight : ThemeManager.TextMuted,
                Location = new Point(22, 18),
                Size = new Size(280, 20)
            };

            var lblName = new Label
            {
                Text = level.Title,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = level.IsUnlocked ? ThemeManager.TextPrimary : ThemeManager.TextMuted,
                Location = new Point(22, 42),
                Size = new Size(width - 44, 28)
            };

            var lblTopics = new Label
            {
                Text = "Konular: " + level.Topics,
                Font = ThemeManager.FontSmall,
                ForeColor = ThemeManager.TextSecondary,
                Location = new Point(22, 76),
                Size = new Size(width - 44, 42)
            };

            var lblStats = new Label
            {
                Text = string.Format("Zorluk: {0}   •   Soru: {1}   •   En İyi Skor: {2}",
                    level.Difficulty, level.QuestionCount, level.BestScore),
                Font = ThemeManager.FontSmallBold,
                ForeColor = ThemeManager.TextSecondary,
                Location = new Point(22, 126),
                Size = new Size(width - 44, 20)
            };

            var btnPlay = new Button
            {
                Location = new Point(22, 154),
                Size = new Size(width - 44, 40),
                Text = level.IsUnlocked
                    ? (level.IsCompleted ? "Tekrar Oyna" : "Seviyeye Başla  →")
                    : string.Format("Önce Level {0} tamamlanmalı", level.LevelId - 1),
                Enabled = level.IsUnlocked,
                Tag = level.LevelId
            };

            if (level.IsUnlocked)
            {
                if (level.IsCompleted)
                    ThemeManager.StyleNeonButton(btnPlay);
                else
                    ThemeManager.StylePrimaryButton(btnPlay);

                btnPlay.Click += (s, e) => StartLevel((int)((Button)s).Tag);
            }
            else
            {
                ThemeManager.StyleSecondaryButton(btnPlay);
                btnPlay.ForeColor = ThemeManager.TextMuted;
                btnPlay.BackColor = Color.FromArgb(20, 26, 44);
                btnPlay.Cursor = Cursors.Default;
            }

            card.Controls.Add(lblBadge);
            card.Controls.Add(lblSub);
            card.Controls.Add(lblName);
            card.Controls.Add(lblTopics);
            card.Controls.Add(lblStats);
            card.Controls.Add(btnPlay);
            return card;
        }

        private void StartLevel(int levelId)
        {
            if (!_gameService.IsLevelUnlocked(_userId, levelId))
            {
                MessageBox.Show(
                    string.Format("Level {0} henüz kilitli. Önce Level {1} seviyesini tamamlamalısınız.", levelId, levelId - 1),
                    "BUG HUNTER - Kilitli Seviye",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            bool isTimedMode = rbTimed.Checked;
            int currentLevelId = levelId;

            while (currentLevelId >= 1 && currentLevelId <= 4)
            {
                Hide();
                LevelResultSummary summary;
                using (var gameForm = new GameForm(_userId, _username, currentLevelId, isTimedMode, _gameService))
                {
                    DialogResult gameDialog = gameForm.ShowDialog(this);
                    if (gameDialog != DialogResult.OK || gameForm.Summary == null)
                    {
                        break;
                    }
                    summary = gameForm.Summary;
                }

                using (var resultForm = new ResultForm(_userId, _username, summary, _gameService))
                {
                    resultForm.ShowDialog(this);
                    if (resultForm.ActionChoice == ResultAction.RetryLevel)
                    {
                        continue;
                    }
                    if (resultForm.ActionChoice == ResultAction.NextLevel && currentLevelId < 4)
                    {
                        currentLevelId++;
                        continue;
                    }
                    if (resultForm.ActionChoice == ResultAction.MainMenu)
                    {
                        Close();
                        return;
                    }
                    break;
                }
            }

            RenderLevelCards();
            Show();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
