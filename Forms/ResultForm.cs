using System;
using System.Windows.Forms;
using BugHunter.Models;
using BugHunter.Services;
using BugHunter.UI;

namespace BugHunter.Forms
{
    public enum ResultAction
    {
        MainMenu,
        RetryLevel,
        NextLevel
    }

    public partial class ResultForm : Form
    {
        private readonly int _userId;
        private readonly string _username;
        private readonly LevelResultSummary _summary;
        private readonly GameService _gameService;

        public ResultAction ActionChoice { get; private set; }

        public ResultForm(int userId, string username, LevelResultSummary summary, GameService gameService)
        {
            _userId = userId;
            _username = username;
            _summary = summary;
            _gameService = gameService;
            ActionChoice = ResultAction.MainMenu;

            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            ThemeManager.ApplyFormTheme(this);
            ThemeManager.StyleSecondaryButton(btnMainMenu);
            ThemeManager.StyleNeonButton(btnRetry);
            ThemeManager.StylePrimaryButton(btnNextLevel);
        }

        private void ResultForm_Load(object sender, EventArgs e)
        {
            lblLevelName.Text = string.Format("{0}  •  Mod: {1}", _summary.LevelTitle, _summary.GameMode);
            lblCorrectValue.Text = _summary.CorrectAnswers.ToString();
            lblIncorrectValue.Text = _summary.IncorrectAnswers.ToString();
            lblScoreValue.Text = _summary.Score.ToString();
            lblXpEarnedValue.Text = "+" + _summary.TotalXpEarned;

            if (_summary.IsLevelCompleted)
            {
                bannerCard.AccentColor = ThemeManager.Success;
                bannerCard.BorderColor = ThemeManager.Success;
                lblStatusIcon.ForeColor = ThemeManager.Success;
                lblStatusIcon.Text = "★";
                lblStatusTitle.Text = "Tebrikler! Seviye Tamamlandı";

                if (_summary.NextLevelUnlocked)
                {
                    lblStatusSub.Text = string.Format("Level {0} kilidi açıldı! Yeni rozetlerini aşağıdan görebilirsin.", _summary.LevelId + 1);
                }
                else if (_summary.LevelId == 4)
                {
                    lblStatusSub.Text = "Harika iş! Final seviyesini başarıyla tamamladın.";
                }
                else
                {
                    lblStatusSub.Text = "Bu seviyeyi tekrar başarıyla tamamladın. (Tamamlama bonusu yalnızca ilk seferde verilir.)";
                }
            }
            else
            {
                bannerCard.AccentColor = ThemeManager.Warning;
                bannerCard.BorderColor = ThemeManager.Warning;
                lblStatusIcon.ForeColor = ThemeManager.Warning;
                lblStatusIcon.Text = "!";
                lblStatusTitle.Text = "Seviye Henüz Tamamlanmadı";
                lblStatusSub.Text = "Seviyeyi geçmek için en az %50 doğru yanıt vermelisin. Hata Defterim'den yanlışlarına göz atabilirsin.";
            }

            if (_summary.BonusXpEarned > 0)
            {
                lblBonusInfo.ForeColor = ThemeManager.Warning;
                lblBonusInfo.Text = string.Format("Seviye Tamamlama Bonusu: +{0} XP (Soru XP: +{1})", _summary.BonusXpEarned, _summary.QuestionXpEarned);
            }
            else if (_summary.IsLevelCompleted && !_summary.WasFirstCompletion)
            {
                lblBonusInfo.ForeColor = ThemeManager.TextSecondary;
                lblBonusInfo.Text = string.Format("Soru XP: +{0} XP (İlk tamamlama bonusu daha önce alındı.)", _summary.QuestionXpEarned);
            }
            else
            {
                lblBonusInfo.ForeColor = ThemeManager.TextSecondary;
                lblBonusInfo.Text = string.Format("Soru XP: +{0} XP (Seviye bonusu için en az %50 başarı gerekir.)", _summary.QuestionXpEarned);
            }

            lblTotalXpInfo.Text = string.Format("Oyuncu: {0}   •   Güncel Toplam XP: {1} XP   •   Ünvan: {2}",
                _username, _summary.UpdatedTotalXp, ScoreManager.GetRankTitle(_summary.UpdatedTotalXp));

            lstAchievements.Items.Clear();
            if (_summary.NewlyUnlockedAchievements != null && _summary.NewlyUnlockedAchievements.Count > 0)
            {
                foreach (Achievement badge in _summary.NewlyUnlockedAchievements)
                {
                    lstAchievements.Items.Add(string.Format("★ {0} — {1}", badge.Name, badge.Description));
                }
            }
            else
            {
                lstAchievements.Items.Add("Bu oturumda yeni rozet kazanılmadı. Tüm rozetler için Profilim sayfasına göz at.");
            }

            bool canGoNext = _summary.LevelId < 4 && _gameService.IsLevelUnlocked(_userId, _summary.LevelId + 1);
            btnNextLevel.Enabled = canGoNext;
            if (!canGoNext)
            {
                ThemeManager.StyleSecondaryButton(btnNextLevel);
                btnNextLevel.ForeColor = ThemeManager.TextMuted;
                btnNextLevel.Text = _summary.LevelId == 4 ? "Son Seviyedesin" : "Sonraki Seviye Kilitli";
            }
        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            ActionChoice = ResultAction.MainMenu;
            Close();
        }

        private void btnRetry_Click(object sender, EventArgs e)
        {
            ActionChoice = ResultAction.RetryLevel;
            Close();
        }

        private void btnNextLevel_Click(object sender, EventArgs e)
        {
            ActionChoice = ResultAction.NextLevel;
            Close();
        }
    }
}
