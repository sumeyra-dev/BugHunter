using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using BugHunter.Models;
using BugHunter.Services;
using BugHunter.UI;

namespace BugHunter.Forms
{
    public partial class IncorrectAnswersForm : Form
    {
        private readonly int _userId;
        private readonly string _username;
        private readonly StatisticsService _statisticsService;
        private List<IncorrectAnswerItem> _items = new List<IncorrectAnswerItem>();

        public IncorrectAnswersForm(int userId, string username, StatisticsService statisticsService)
        {
            _userId = userId;
            _username = username;
            _statisticsService = statisticsService;

            InitializeComponent();
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            ThemeManager.ApplyFormTheme(this);
            ThemeManager.StyleSecondaryButton(btnBack);
            ThemeManager.StyleDataGridView(dgvIncorrect);
            ThemeManager.StyleCodeBox(rtbDetailCode);

            headerPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(ThemeManager.Border, 1))
                {
                    e.Graphics.DrawLine(pen, 0, headerPanel.Height - 1, headerPanel.Width, headerPanel.Height - 1);
                }
            };
        }

        private void IncorrectAnswersForm_Load(object sender, EventArgs e)
        {
            lblSubtitle.Text = string.Format("{0} kullanıcısının yanlış cevapladığı sorular ve doğru çözümleri.", _username);
            cmbLevelFilter.Items.Clear();
            cmbLevelFilter.Items.Add("Tüm Seviyeler");
            cmbLevelFilter.Items.Add("Level 1 – Beginner");
            cmbLevelFilter.Items.Add("Level 2 – Junior");
            cmbLevelFilter.Items.Add("Level 3 – Senior");
            cmbLevelFilter.Items.Add("Level 4 – Master");
            cmbLevelFilter.SelectedIndex = 0;
        }

        private void cmbLevelFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            int? levelFilter = cmbLevelFilter.SelectedIndex > 0 ? (int?)cmbLevelFilter.SelectedIndex : null;
            LoadIncorrectAnswers(levelFilter);
        }

        private void LoadIncorrectAnswers(int? levelFilter)
        {
            try
            {
                _items = _statisticsService.GetIncorrectAnswers(_userId, levelFilter);

                dgvIncorrect.Columns.Clear();
                dgvIncorrect.Rows.Clear();

                dgvIncorrect.Columns.Add("Date", "Tarih");
                dgvIncorrect.Columns.Add("Level", "Seviye");
                dgvIncorrect.Columns.Add("Type", "Soru Türü");
                dgvIncorrect.Columns.Add("Question", "Soru");
                dgvIncorrect.Columns.Add("Selected", "Yanlış Cevap");
                dgvIncorrect.Columns.Add("Correct", "Doğru Cevap");

                dgvIncorrect.Columns["Date"].FillWeight = 16;
                dgvIncorrect.Columns["Level"].FillWeight = 10;
                dgvIncorrect.Columns["Type"].FillWeight = 14;
                dgvIncorrect.Columns["Question"].FillWeight = 34;
                dgvIncorrect.Columns["Selected"].FillWeight = 13;
                dgvIncorrect.Columns["Correct"].FillWeight = 13;

                foreach (IncorrectAnswerItem item in _items)
                {
                    string selectedLabel = item.SelectedAnswerKey == "TIMEOUT"
                        ? "Süre Doldu"
                        : item.SelectedAnswerKey;

                    dgvIncorrect.Rows.Add(
                        item.Date.ToString("dd.MM.yyyy HH:mm"),
                        "Level " + item.LevelId,
                        item.QuestionType,
                        item.QuestionText,
                        selectedLabel,
                        item.CorrectAnswerKey);
                }

                bool hasRows = _items.Count > 0;
                dgvIncorrect.Visible = hasRows;
                lblEmptyMessage.Visible = !hasRows;

                if (hasRows)
                {
                    dgvIncorrect.Rows[0].Selected = true;
                    ShowDetails(_items[0]);
                }
                else
                {
                    ClearDetails();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata defteri yüklenirken hata oluştu:\n" + ex.Message,
                    "BUG HUNTER", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvIncorrect_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvIncorrect.SelectedRows.Count == 0) return;
            int index = dgvIncorrect.SelectedRows[0].Index;
            if (index >= 0 && index < _items.Count)
            {
                ShowDetails(_items[index]);
            }
        }

        private void ShowDetails(IncorrectAnswerItem item)
        {
            lblDetailMeta.Text = string.Format("Level {0}  •  {1}  •  {2}  •  Tarih: {3:dd.MM.yyyy HH:mm}",
                item.LevelId, item.QuestionType, item.Category, item.Date);
            lblDetailQuestion.Text = item.QuestionText;

            if (!string.IsNullOrWhiteSpace(item.CodeSnippet))
            {
                rtbDetailCode.Visible = true;
                rtbDetailCode.Text = item.CodeSnippet;
                lblDetailQuestion.Height = 42;
            }
            else
            {
                rtbDetailCode.Visible = false;
                rtbDetailCode.Clear();
                lblDetailQuestion.Height = 140;
            }

            lblWrongAnswer.Text = item.SelectedAnswerKey == "TIMEOUT"
                ? "✖ Senin Cevabın: Süre Doldu"
                : string.Format("✖ Senin Cevabın: {0}) {1}", item.SelectedAnswerKey, item.SelectedAnswerText);
            lblCorrectAnswer.Text = string.Format("✔ Doğru Cevap: {0}) {1}", item.CorrectAnswerKey, item.CorrectAnswerText);
            lblExplanation.Text = "Açıklama: " + item.Explanation;
        }

        private void ClearDetails()
        {
            lblDetailMeta.Text = "Kayıt bulunamadı.";
            lblDetailQuestion.Text = "Yanlış cevapladığın sorular otomatik olarak burada listelenir.";
            rtbDetailCode.Visible = false;
            lblWrongAnswer.Text = "Senin Cevabın: -";
            lblCorrectAnswer.Text = "Doğru Cevap: -";
            lblExplanation.Text = "Açıklama: -";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
