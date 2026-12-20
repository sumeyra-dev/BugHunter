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
    public partial class LeaderboardForm : Form
    {
        private readonly int _userId;
        private readonly string _username;
        private readonly StatisticsService _statisticsService;

        public LeaderboardForm(int userId, string username, StatisticsService statisticsService)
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
            ThemeManager.StyleNeonButton(btnRefresh);
            ThemeManager.StyleSecondaryButton(btnBack);
            ThemeManager.StyleDataGridView(dgvLeaderboard);

            headerPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(ThemeManager.Border, 1))
                {
                    e.Graphics.DrawLine(pen, 0, headerPanel.Height - 1, headerPanel.Width, headerPanel.Height - 1);
                }
            };
        }

        private void LeaderboardForm_Load(object sender, EventArgs e)
        {
            LoadLeaderboard();
        }

        private void LoadLeaderboard()
        {
            try
            {
                List<LeaderboardEntry> entries = _statisticsService.GetLeaderboard();

                dgvLeaderboard.Columns.Clear();
                dgvLeaderboard.Rows.Clear();

                dgvLeaderboard.Columns.Add("Rank", "Sıra");
                dgvLeaderboard.Columns.Add("Username", "Kullanıcı Adı");
                dgvLeaderboard.Columns.Add("RankTitle", "Ünvan");
                dgvLeaderboard.Columns.Add("TotalXP", "Toplam XP");
                dgvLeaderboard.Columns.Add("CompletedLevels", "Tamamlanan Seviye");

                dgvLeaderboard.Columns["Rank"].FillWeight = 12;
                dgvLeaderboard.Columns["Username"].FillWeight = 28;
                dgvLeaderboard.Columns["RankTitle"].FillWeight = 24;
                dgvLeaderboard.Columns["TotalXP"].FillWeight = 18;
                dgvLeaderboard.Columns["CompletedLevels"].FillWeight = 18;

                foreach (LeaderboardEntry entry in entries)
                {
                    string rankLabel = entry.Rank == 1
                        ? "🥇 #1"
                        : (entry.Rank == 2 ? "🥈 #2" : (entry.Rank == 3 ? "🥉 #3" : "#" + entry.Rank));

                    string displayName = entry.UserId == _userId
                        ? entry.Username + " (Sen)"
                        : entry.Username;

                    int rowIndex = dgvLeaderboard.Rows.Add(
                        rankLabel,
                        displayName,
                        entry.RankTitle,
                        entry.TotalXP + " XP",
                        entry.CompletedLevels + " / 4");

                    if (entry.UserId == _userId)
                    {
                        DataGridViewRow row = dgvLeaderboard.Rows[rowIndex];
                        row.DefaultCellStyle.BackColor = Color.FromArgb(30, 58, 110);
                        row.DefaultCellStyle.ForeColor = ThemeManager.NeonBlue;
                        row.DefaultCellStyle.Font = ThemeManager.FontBodyBold;
                    }
                }

                LeaderboardEntry me = entries.FirstOrDefault(e => e.UserId == _userId);
                lblMyRank.Text = me != null
                    ? string.Format("{0} — Sıralaman: #{1}  •  {2} XP  •  {3}/4 Seviye", _username, me.Rank, me.TotalXP, me.CompletedLevels)
                    : string.Format("{0} — Henüz sıralamada yer almıyor.", _username);
                lblTotalPlayers.Text = string.Format("Toplam Kayıtlı Oyuncu: {0}", entries.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Liderlik tablosu yüklenirken hata oluştu:\n" + ex.Message,
                    "BUG HUNTER", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadLeaderboard();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
