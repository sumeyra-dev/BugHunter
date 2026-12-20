using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using BugHunter.Models;
using BugHunter.Services;
using BugHunter.UI;

namespace BugHunter.Forms
{
    public partial class StatisticsForm : Form
    {
        private readonly int _userId;
        private readonly string _username;
        private readonly StatisticsService _statisticsService;
        private readonly FileManager _fileManager;

        public StatisticsForm(int userId, string username, StatisticsService statisticsService, FileManager fileManager)
        {
            _userId = userId;
            _username = username;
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

        private void StatisticsForm_Load(object sender, EventArgs e)
        {
            lblSubtitle.Text = string.Format("{0} kullanıcısının performans verileri SQLite'tan canlı olarak gösteriliyor.", _username);
            LoadStatistics();
        }

        private void LoadStatistics()
        {
            try
            {
                UserStatistics stats = _statisticsService.GetUserStatistics(_userId);
                RenderKpiCards(stats);
                RenderAccuracyChart(stats);
                RenderLevelChart(stats);
            }
            catch (Exception ex)
            {
                MessageBox.Show("İstatistikler yüklenirken hata oluştu:\n" + ex.Message,
                    "BUG HUNTER", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RenderKpiCards(UserStatistics stats)
        {
            kpiHost.Controls.Clear();

            var cards = new[]
            {
                new { Title = "TOPLAM SORU", Value = stats.TotalQuestionsAnswered.ToString(), Color = ThemeManager.NeonBlue },
                new { Title = "DOĞRU", Value = stats.CorrectAnswers.ToString(), Color = ThemeManager.Success },
                new { Title = "YANLIŞ", Value = stats.IncorrectAnswers.ToString(), Color = ThemeManager.Danger },
                new { Title = "BAŞARI %", Value = "%" + stats.SuccessPercentage.ToString("0.0"), Color = ThemeManager.PurpleLight },
                new { Title = "TOPLAM XP", Value = stats.TotalXP.ToString(), Color = ThemeManager.Warning },
                new { Title = "SEVİYE", Value = stats.CompletedLevels + " / 4", Color = ThemeManager.Success }
            };

            int gap = 14;
            int cardWidth = (kpiHost.Width - (gap * (cards.Length - 1))) / cards.Length;

            for (int i = 0; i < cards.Length; i++)
            {
                var panel = new RoundedPanel
                {
                    Location = new Point(i * (cardWidth + gap), 0),
                    Size = new Size(cardWidth, 94),
                    BackColor = ThemeManager.Surface,
                    BorderColor = ThemeManager.Border,
                    AccentColor = cards[i].Color,
                    AccentTopHeight = 3
                };

                var lblT = new Label
                {
                    Text = cards[i].Title,
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                    ForeColor = ThemeManager.TextSecondary,
                    Location = new Point(8, 16),
                    Size = new Size(cardWidth - 16, 18),
                    TextAlign = ContentAlignment.MiddleCenter
                };

                var lblV = new Label
                {
                    Text = cards[i].Value,
                    Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                    ForeColor = cards[i].Color,
                    Location = new Point(8, 40),
                    Size = new Size(cardWidth - 16, 38),
                    TextAlign = ContentAlignment.MiddleCenter
                };

                panel.Controls.Add(lblT);
                panel.Controls.Add(lblV);
                kpiHost.Controls.Add(panel);
            }
        }

        private void RenderAccuracyChart(UserStatistics stats)
        {
            chartAccuracy.BackColor = ThemeManager.Surface;
            chartAccuracy.Series.Clear();
            chartAccuracy.Titles.Clear();

            ChartArea area = chartAccuracy.ChartAreas[0];
            area.BackColor = ThemeManager.Surface;
            area.Area3DStyle.Enable3D = false;

            Legend legend = chartAccuracy.Legends[0];
            legend.BackColor = ThemeManager.Surface;
            legend.ForeColor = ThemeManager.TextPrimary;
            legend.Docking = Docking.Bottom;
            legend.Alignment = StringAlignment.Center;
            legend.Font = ThemeManager.FontSmallBold;

            var series = new Series("Dağılım")
            {
                ChartType = SeriesChartType.Doughnut,
                Font = ThemeManager.FontSmallBold,
                LabelForeColor = Color.White,
                IsValueShownAsLabel = true
            };
            series["DoughnutRadius"] = "48";

            if (stats.TotalQuestionsAnswered == 0)
            {
                int idx = series.Points.AddXY("Henüz Veri Yok", 1);
                series.Points[idx].Color = ThemeManager.Border;
                series.Points[idx].Label = "0";
            }
            else
            {
                if (stats.CorrectAnswers > 0)
                {
                    int idx = series.Points.AddXY("Doğru", stats.CorrectAnswers);
                    series.Points[idx].Color = ThemeManager.Success;
                }
                if (stats.IncorrectAnswers > 0)
                {
                    int idx = series.Points.AddXY("Yanlış", stats.IncorrectAnswers);
                    series.Points[idx].Color = ThemeManager.Danger;
                }
            }

            chartAccuracy.Series.Add(series);
        }

        private void RenderLevelChart(UserStatistics stats)
        {
            chartByLevel.BackColor = ThemeManager.Surface;
            chartByLevel.Series.Clear();

            ChartArea area = chartByLevel.ChartAreas[0];
            area.BackColor = ThemeManager.Surface;
            area.AxisX.LabelStyle.ForeColor = ThemeManager.TextPrimary;
            area.AxisX.LabelStyle.Font = ThemeManager.FontSmallBold;
            area.AxisX.LineColor = ThemeManager.Border;
            area.AxisX.MajorGrid.Enabled = false;

            int maxLevelCount = 0;
            foreach (LevelStatistics lvl in stats.LevelStats)
            {
                if (lvl.CorrectCount > maxLevelCount) maxLevelCount = lvl.CorrectCount;
                if (lvl.IncorrectCount > maxLevelCount) maxLevelCount = lvl.IncorrectCount;
            }

            area.AxisY.LabelStyle.ForeColor = ThemeManager.TextSecondary;
            area.AxisY.LabelStyle.Font = ThemeManager.FontSmall;
            area.AxisY.LabelStyle.Format = "0";
            area.AxisY.LineColor = ThemeManager.Border;
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(30, 41, 70);
            area.AxisY.Minimum = 0;
            if (maxLevelCount <= 6)
            {
                area.AxisY.Interval = 1;
                area.AxisY.Maximum = Math.Max(4, maxLevelCount + 1);
            }
            else
            {
                area.AxisY.Interval = double.NaN;
                area.AxisY.Maximum = double.NaN;
                area.AxisY.IntervalAutoMode = IntervalAutoMode.VariableCount;
            }

            Legend legend = chartByLevel.Legends[0];
            legend.BackColor = ThemeManager.Surface;
            legend.ForeColor = ThemeManager.TextPrimary;
            legend.Docking = Docking.Bottom;
            legend.Alignment = StringAlignment.Center;
            legend.Font = ThemeManager.FontSmallBold;

            var correctSeries = new Series("Doğru")
            {
                ChartType = SeriesChartType.Column,
                Color = ThemeManager.NeonBlue,
                IsValueShownAsLabel = true,
                LabelForeColor = ThemeManager.TextPrimary,
                Font = ThemeManager.FontSmallBold
            };

            var incorrectSeries = new Series("Yanlış")
            {
                ChartType = SeriesChartType.Column,
                Color = ThemeManager.Purple,
                IsValueShownAsLabel = true,
                LabelForeColor = ThemeManager.TextPrimary,
                Font = ThemeManager.FontSmallBold
            };

            foreach (LevelStatistics lvl in stats.LevelStats)
            {
                correctSeries.Points.AddXY(lvl.LevelName, lvl.CorrectCount);
                incorrectSeries.Points.AddXY(lvl.LevelName, lvl.IncorrectCount);
            }

            chartByLevel.Series.Add(correctSeries);
            chartByLevel.Series.Add(incorrectSeries);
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
