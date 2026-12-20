using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BugHunter.Models;
using BugHunter.Services;
using BugHunter.UI;

namespace BugHunter.Forms
{
    public partial class GameForm : Form
    {
        private readonly int _userId;
        private readonly string _username;
        private readonly int _levelId;
        private readonly bool _isTimedMode;
        private readonly string _gameModeLabel;
        private readonly GameService _gameService;

        private List<Question> _questions;
        private int _currentIndex = 0;
        private int _correctCount = 0;
        private int _incorrectCount = 0;
        private int _sessionXp = 0;
        private int _remainingSeconds = GameService.TimedModeSecondsPerQuestion;
        private bool _questionAnswered = false;
        private bool _sessionFinished = false;

        public LevelResultSummary Summary { get; private set; }

        public GameForm(int userId, string username, int levelId, bool isTimedMode, GameService gameService)
        {
            _userId = userId;
            _username = username;
            _levelId = levelId;
            _isTimedMode = isTimedMode;
            _gameModeLabel = isTimedMode ? "Süreli" : "Süresiz";
            _gameService = gameService;

            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            ThemeManager.ApplyFormTheme(this);
            ThemeManager.StyleDangerButton(btnQuit);
            ThemeManager.StyleCodeBox(rtbCode);
            ThemeManager.StylePrimaryButton(btnNext);

            headerPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(ThemeManager.Border, 1))
                {
                    e.Graphics.DrawLine(pen, 0, headerPanel.Height - 1, headerPanel.Width, headerPanel.Height - 1);
                }
            };

            codeContainer.Paint += (s, e) =>
            {
                using (var pen = new Pen(ThemeManager.Border, 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, codeContainer.Width - 1, codeContainer.Height - 1);
                }
            };

            foreach (Button btn in GetOptionButtons())
            {
                StyleDefaultOption(btn);
            }
        }

        private Button[] GetOptionButtons()
        {
            return new[] { btnOptionA, btnOptionB, btnOptionC, btnOptionD };
        }

        private void StyleDefaultOption(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = ThemeManager.Border;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(35, 48, 86);
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(49, 46, 129);
            btn.BackColor = ThemeManager.SurfaceAlt;
            btn.ForeColor = ThemeManager.TextPrimary;
            btn.Font = new Font("Consolas", 9.75F, FontStyle.Regular);
            btn.Padding = new Padding(12, 4, 10, 4);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
            btn.Enabled = true;
        }

        private void GameForm_Load(object sender, EventArgs e)
        {
            lblLevelTitle.Text = GameService.GetLevelTitle(_levelId);
            lblModeBadge.Text = _isTimedMode
                ? string.Format("Oyuncu: {0}  •  Mod: Süreli ({1} sn/soru)", _username, GameService.TimedModeSecondsPerQuestion)
                : string.Format("Oyuncu: {0}  •  Mod: Süresiz", _username);

            _questions = _gameService.GetQuestionsByLevel(_levelId);
            if (_questions == null || _questions.Count == 0)
            {
                MessageBox.Show("Bu seviye için soru bulunamadı.", "BUG HUNTER", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            ShowCurrentQuestion();
        }

        private void ShowCurrentQuestion()
        {
            Question q = _questions[_currentIndex];
            _questionAnswered = false;

            lblQuestionCounter.Text = string.Format("Soru {0} / {1}", _currentIndex + 1, _questions.Count);
            lblLiveXp.Text = string.Format("+{0} XP", _sessionXp);

            int progressWidth = (int)Math.Round(progressTrack.Width * ((_currentIndex + 1) / (double)_questions.Count));
            progressFill.Width = Math.Max(0, Math.Min(progressTrack.Width, progressWidth));

            lblTypeBadge.Text = q.QuestionType;
            lblCategoryBadge.Text = q.Category;
            lblDifficultyBadge.Text = q.Difficulty;
            lblQuestionText.Text = q.QuestionText;

            bool hasCode = !string.IsNullOrWhiteSpace(q.CodeSnippet);
            codeContainer.Visible = hasCode;
            if (hasCode)
            {
                rtbCode.Text = q.CodeSnippet;
                questionCard.Height = 268;
                lblQuestionText.Height = 48;
            }
            else
            {
                rtbCode.Clear();
                questionCard.Height = 268;
                lblQuestionText.Height = 180;
            }

            btnOptionA.Text = "A)  " + q.OptionA;
            btnOptionB.Text = "B)  " + q.OptionB;
            btnOptionC.Text = "C)  " + q.OptionC;
            btnOptionD.Text = "D)  " + q.OptionD;

            foreach (Button btn in GetOptionButtons())
            {
                StyleDefaultOption(btn);
            }

            explanationCard.Visible = false;
            btnNext.Text = _currentIndex == _questions.Count - 1 ? "Sonuçları Gör →" : "Sonraki Soru →";

            if (_isTimedMode)
            {
                timerCard.Visible = true;
                _remainingSeconds = GameService.TimedModeSecondsPerQuestion;
                UpdateTimerDisplay();
                questionTimer.Start();
            }
            else
            {
                timerCard.Visible = true;
                lblTimerText.Text = "Süresiz Mod";
                lblTimerText.ForeColor = ThemeManager.TextSecondary;
                timerFill.Width = timerTrack.Width;
                timerFill.BackColor = ThemeManager.Purple;
                questionTimer.Stop();
            }
        }

        private void UpdateTimerDisplay()
        {
            lblTimerText.Text = string.Format("Süre: {0} sn", _remainingSeconds);
            double ratio = _remainingSeconds / (double)GameService.TimedModeSecondsPerQuestion;
            timerFill.Width = (int)Math.Max(0, Math.Round(timerTrack.Width * ratio));

            if (_remainingSeconds <= 7)
            {
                lblTimerText.ForeColor = ThemeManager.Danger;
                timerFill.BackColor = ThemeManager.Danger;
            }
            else if (_remainingSeconds <= 15)
            {
                lblTimerText.ForeColor = ThemeManager.Warning;
                timerFill.BackColor = ThemeManager.Warning;
            }
            else
            {
                lblTimerText.ForeColor = ThemeManager.NeonBlue;
                timerFill.BackColor = ThemeManager.NeonBlue;
            }
        }

        private void questionTimer_Tick(object sender, EventArgs e)
        {
            if (_questionAnswered)
            {
                questionTimer.Stop();
                return;
            }

            _remainingSeconds--;
            UpdateTimerDisplay();

            if (_remainingSeconds <= 0)
            {
                questionTimer.Stop();
                ProcessAnswer("TIMEOUT");
            }
        }

        private void OptionButton_Click(object sender, EventArgs e)
        {
            if (_questionAnswered) return;
            var btn = sender as Button;
            if (btn == null) return;
            ProcessAnswer(Convert.ToString(btn.Tag));
        }

        private void ProcessAnswer(string selectedKey)
        {
            if (_questionAnswered) return;
            _questionAnswered = true;
            questionTimer.Stop();

            Question q = _questions[_currentIndex];
            bool isCorrect;
            int xpEarned;

            try
            {
                xpEarned = _gameService.SubmitAnswer(_userId, q, selectedKey, _gameModeLabel, out isCorrect);
            }
            catch (Exception ex)
            {
                _questionAnswered = false;
                if (_isTimedMode && _remainingSeconds > 0)
                {
                    questionTimer.Start();
                }
                MessageBox.Show("Cevap kaydedilirken hata oluştu:\n" + ex.Message,
                    "BUG HUNTER", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (isCorrect)
            {
                _correctCount++;
                _sessionXp += xpEarned;
            }
            else
            {
                _incorrectCount++;
            }

            lblLiveXp.Text = string.Format("+{0} XP", _sessionXp);

            foreach (Button btn in GetOptionButtons())
            {
                string key = Convert.ToString(btn.Tag);
                btn.Enabled = false;

                if (string.Equals(key, q.CorrectAnswer, StringComparison.OrdinalIgnoreCase))
                {
                    btn.BackColor = ThemeManager.SuccessDark;
                    btn.FlatAppearance.BorderColor = ThemeManager.Success;
                    btn.FlatAppearance.BorderSize = 2;
                    btn.ForeColor = Color.FromArgb(167, 243, 208);
                }
                else if (string.Equals(key, selectedKey, StringComparison.OrdinalIgnoreCase) && !isCorrect)
                {
                    btn.BackColor = ThemeManager.DangerDark;
                    btn.FlatAppearance.BorderColor = ThemeManager.Danger;
                    btn.FlatAppearance.BorderSize = 2;
                    btn.ForeColor = Color.FromArgb(254, 202, 202);
                }
                else
                {
                    btn.BackColor = Color.FromArgb(17, 23, 42);
                    btn.ForeColor = ThemeManager.TextMuted;
                }
            }

            if (selectedKey == "TIMEOUT")
            {
                lblFeedbackTitle.ForeColor = ThemeManager.Warning;
                lblFeedbackTitle.Text = string.Format("⏱ Süre Doldu! Doğru Cevap: {0}  (+0 XP)", q.CorrectAnswer);
                explanationCard.BorderColor = ThemeManager.Warning;
            }
            else if (isCorrect)
            {
                lblFeedbackTitle.ForeColor = ThemeManager.Success;
                lblFeedbackTitle.Text = string.Format("✔ Doğru Cevap! (+{0} XP)", xpEarned);
                explanationCard.BorderColor = ThemeManager.Success;
            }
            else
            {
                lblFeedbackTitle.ForeColor = ThemeManager.Danger;
                lblFeedbackTitle.Text = string.Format("✖ Yanlış Cevap! Doğru Cevap: {0}  (+0 XP • Hata Defterine Eklendi)", q.CorrectAnswer);
                explanationCard.BorderColor = ThemeManager.Danger;
            }

            lblExplanation.Text = "Açıklama: " + q.Explanation;
            explanationCard.Visible = true;
            btnNext.Focus();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (!_questionAnswered) return;

            if (_currentIndex < _questions.Count - 1)
            {
                _currentIndex++;
                ShowCurrentQuestion();
            }
            else
            {
                FinishLevel();
            }
        }

        private void FinishLevel()
        {
            questionTimer.Stop();
            _sessionFinished = true;

            try
            {
                Summary = _gameService.CompleteLevelSession(
                    _userId,
                    _levelId,
                    _gameModeLabel,
                    _questions.Count,
                    _correctCount,
                    _incorrectCount,
                    _sessionXp);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Seviye sonucu kaydedilirken hata oluştu:\n" + ex.Message,
                    "BUG HUNTER", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            DialogResult confirm = MessageBox.Show(
                "Bu seviyeden çıkmak istiyor musunuz?\nÇözülmüş soruların XP'si kaydedilmiş olarak kalır, ancak seviye tamamlanmamış sayılır.",
                "BUG HUNTER - Seviyeden Çık",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                questionTimer.Stop();
                _sessionFinished = true;
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (!_questionAnswered)
            {
                if (e.KeyCode == Keys.A || e.KeyCode == Keys.D1) { ProcessAnswer("A"); e.Handled = true; e.SuppressKeyPress = true; }
                else if (e.KeyCode == Keys.B || e.KeyCode == Keys.D2) { ProcessAnswer("B"); e.Handled = true; e.SuppressKeyPress = true; }
                else if (e.KeyCode == Keys.C || e.KeyCode == Keys.D3) { ProcessAnswer("C"); e.Handled = true; e.SuppressKeyPress = true; }
                else if (e.KeyCode == Keys.D || e.KeyCode == Keys.D4) { ProcessAnswer("D"); e.Handled = true; e.SuppressKeyPress = true; }
            }
            else if ((e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) && ActiveControl != btnNext && ActiveControl != btnQuit)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                btnNext_Click(sender, EventArgs.Empty);
            }
        }

        private void GameForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            questionTimer.Stop();
            if (!_sessionFinished && DialogResult == DialogResult.None)
            {
                DialogResult = DialogResult.Cancel;
            }
        }
    }
}
