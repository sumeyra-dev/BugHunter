using System;
using System.Collections.Generic;
using System.Data.SQLite;
using BugHunter.Database;
using BugHunter.Models;

namespace BugHunter.Services
{
    /// <summary>
    /// Liderlik tablosu, Hata Defterim, istatistikler ve CSV disa aktarma sorgularini yonetir.
    /// </summary>
    public class StatisticsService
    {
        private readonly DatabaseManager _dbManager;

        public StatisticsService(DatabaseManager dbManager)
        {
            _dbManager = dbManager;
        }

        /// <summary>
        /// Tum kullanicilari toplam XP'ye gore azalan sirada getirir.
        /// </summary>
        public List<LeaderboardEntry> GetLeaderboard()
        {
            var entries = new List<LeaderboardEntry>();

            using (var connection = _dbManager.CreateConnection())
            {
                const string sql = @"
SELECT u.UserId,
       u.Username,
       u.TotalXP,
       COUNT(CASE WHEN up.IsCompleted = 1 THEN 1 END) AS CompletedLevels
FROM Users u
LEFT JOIN UserProgress up ON up.UserId = u.UserId
GROUP BY u.UserId, u.Username, u.TotalXP
ORDER BY u.TotalXP DESC, CompletedLevels DESC, u.Username ASC;";

                using (var cmd = new SQLiteCommand(sql, connection))
                using (var reader = cmd.ExecuteReader())
                {
                    int rank = 1;
                    while (reader.Read())
                    {
                        int totalXp = reader.GetInt32(2);
                        entries.Add(new LeaderboardEntry
                        {
                            Rank = rank++,
                            UserId = reader.GetInt32(0),
                            Username = reader.GetString(1),
                            TotalXP = totalXp,
                            CompletedLevels = reader.GetInt32(3),
                            RankTitle = ScoreManager.GetRankTitle(totalXp)
                        });
                    }
                }
            }

            return entries;
        }

        /// <summary>
        /// Yalnizca giris yapmis kullanicinin yanlis cevapladigi sorulari getirir.
        /// </summary>
        public List<IncorrectAnswerItem> GetIncorrectAnswers(int userId, int? levelFilter = null)
        {
            var items = new List<IncorrectAnswerItem>();

            using (var connection = _dbManager.CreateConnection())
            {
                string sql = @"
SELECT ia.IncorrectAnswerId,
       ia.UserId,
       ia.QuestionId,
       q.LevelId,
       q.QuestionType,
       q.Category,
       q.QuestionText,
       q.CodeSnippet,
       ia.SelectedAnswer,
       q.OptionA,
       q.OptionB,
       q.OptionC,
       q.OptionD,
       q.CorrectAnswer,
       q.Explanation,
       ia.Date
FROM IncorrectAnswers ia
INNER JOIN Questions q ON q.QuestionId = ia.QuestionId
WHERE ia.UserId = @UserId";

                if (levelFilter.HasValue && levelFilter.Value >= 1 && levelFilter.Value <= 4)
                {
                    sql += " AND q.LevelId = @LevelId";
                }

                sql += " ORDER BY ia.Date DESC, ia.IncorrectAnswerId DESC;";

                using (var cmd = new SQLiteCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    if (levelFilter.HasValue && levelFilter.Value >= 1 && levelFilter.Value <= 4)
                    {
                        cmd.Parameters.AddWithValue("@LevelId", levelFilter.Value);
                    }

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var q = new Question
                            {
                                OptionA = reader.GetString(9),
                                OptionB = reader.GetString(10),
                                OptionC = reader.GetString(11),
                                OptionD = reader.GetString(12)
                            };

                            string selectedKey = reader.GetString(8);
                            string correctKey = reader.GetString(13);
                            DateTime date;
                            DateTime.TryParse(reader.GetString(15), out date);

                            items.Add(new IncorrectAnswerItem
                            {
                                IncorrectAnswerId = reader.GetInt32(0),
                                UserId = reader.GetInt32(1),
                                QuestionId = reader.GetInt32(2),
                                LevelId = reader.GetInt32(3),
                                QuestionType = reader.GetString(4),
                                Category = reader.GetString(5),
                                QuestionText = reader.GetString(6),
                                CodeSnippet = reader.IsDBNull(7) ? string.Empty : reader.GetString(7),
                                SelectedAnswerKey = selectedKey,
                                SelectedAnswerText = q.GetOptionText(selectedKey),
                                CorrectAnswerKey = correctKey,
                                CorrectAnswerText = q.GetOptionText(correctKey),
                                Explanation = reader.GetString(14),
                                Date = date
                            });
                        }
                    }
                }
            }

            return items;
        }

        /// <summary>
        /// Kullanicinin genel ve seviye bazli istatistiklerini SQLite'tan hesaplar.
        /// </summary>
        public UserStatistics GetUserStatistics(int userId)
        {
            var stats = new UserStatistics();

            using (var connection = _dbManager.CreateConnection())
            {
                using (var cmd = new SQLiteCommand("SELECT TotalXP FROM Users WHERE UserId = @UserId;", connection))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    object val = cmd.ExecuteScalar();
                    stats.TotalXP = val == null || val == DBNull.Value ? 0 : Convert.ToInt32(val);
                }

                const string totalsSql = @"
SELECT COUNT(*) AS Total,
       COALESCE(SUM(CASE WHEN IsCorrect = 1 THEN 1 ELSE 0 END), 0) AS Correct,
       COALESCE(SUM(CASE WHEN IsCorrect = 0 THEN 1 ELSE 0 END), 0) AS Incorrect
FROM GameResults
WHERE UserId = @UserId;";

                using (var cmd = new SQLiteCommand(totalsSql, connection))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            stats.TotalQuestionsAnswered = reader.GetInt32(0);
                            stats.CorrectAnswers = reader.GetInt32(1);
                            stats.IncorrectAnswers = reader.GetInt32(2);
                        }
                    }
                }

                stats.SuccessPercentage = stats.TotalQuestionsAnswered > 0
                    ? Math.Round((stats.CorrectAnswers * 100.0) / stats.TotalQuestionsAnswered, 1)
                    : 0.0;

                const string progressTotalsSql = @"
SELECT COUNT(CASE WHEN IsCompleted = 1 THEN 1 END),
       COALESCE(MAX(BestScore), 0)
FROM UserProgress
WHERE UserId = @UserId;";

                using (var cmd = new SQLiteCommand(progressTotalsSql, connection))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            stats.CompletedLevels = reader.GetInt32(0);
                            stats.BestScore = reader.GetInt32(1);
                        }
                    }
                }

                using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM UserAchievements WHERE UserId = @UserId;", connection))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    stats.UnlockedAchievements = Convert.ToInt32(cmd.ExecuteScalar());
                }

                var levelStatsMap = new Dictionary<int, LevelStatistics>();
                for (int level = 1; level <= 4; level++)
                {
                    levelStatsMap[level] = new LevelStatistics
                    {
                        LevelId = level,
                        LevelName = "Level " + level
                    };
                }

                const string perLevelSql = @"
SELECT q.LevelId,
       COUNT(*) AS Total,
       COALESCE(SUM(CASE WHEN gr.IsCorrect = 1 THEN 1 ELSE 0 END), 0) AS Correct,
       COALESCE(SUM(CASE WHEN gr.IsCorrect = 0 THEN 1 ELSE 0 END), 0) AS Incorrect
FROM GameResults gr
INNER JOIN Questions q ON q.QuestionId = gr.QuestionId
WHERE gr.UserId = @UserId
GROUP BY q.LevelId;";

                using (var cmd = new SQLiteCommand(perLevelSql, connection))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int lvl = reader.GetInt32(0);
                            if (levelStatsMap.ContainsKey(lvl))
                            {
                                levelStatsMap[lvl].TotalAnswered = reader.GetInt32(1);
                                levelStatsMap[lvl].CorrectCount = reader.GetInt32(2);
                                levelStatsMap[lvl].IncorrectCount = reader.GetInt32(3);
                            }
                        }
                    }
                }

                const string levelProgressSql = @"
SELECT LevelId, IsCompleted, BestScore
FROM UserProgress
WHERE UserId = @UserId;";

                using (var cmd = new SQLiteCommand(levelProgressSql, connection))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int lvl = reader.GetInt32(0);
                            if (levelStatsMap.ContainsKey(lvl))
                            {
                                levelStatsMap[lvl].IsCompleted = reader.GetInt32(1) == 1;
                                levelStatsMap[lvl].BestScore = reader.GetInt32(2);
                            }
                        }
                    }
                }

                for (int level = 1; level <= 4; level++)
                {
                    stats.LevelStats.Add(levelStatsMap[level]);
                }
            }

            return stats;
        }

        /// <summary>
        /// CSV disa aktarimi icin kullanicinin tum oyun sonuclarini getirir.
        /// </summary>
        public List<GameResultExportItem> GetExportableResults(int userId)
        {
            var items = new List<GameResultExportItem>();

            using (var connection = _dbManager.CreateConnection())
            {
                const string sql = @"
SELECT gr.ResultId,
       q.LevelId,
       q.QuestionText,
       gr.SelectedAnswer,
       q.OptionA,
       q.OptionB,
       q.OptionC,
       q.OptionD,
       q.CorrectAnswer,
       gr.IsCorrect,
       gr.XP,
       gr.GameMode,
       gr.AnswerDate
FROM GameResults gr
INNER JOIN Questions q ON q.QuestionId = gr.QuestionId
WHERE gr.UserId = @UserId
ORDER BY gr.AnswerDate DESC, gr.ResultId DESC;";

                using (var cmd = new SQLiteCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var q = new Question
                            {
                                OptionA = reader.GetString(4),
                                OptionB = reader.GetString(5),
                                OptionC = reader.GetString(6),
                                OptionD = reader.GetString(7)
                            };

                            string selectedKey = reader.GetString(3);
                            string correctKey = reader.GetString(8);
                            DateTime dt;
                            DateTime.TryParse(reader.GetString(12), out dt);

                            items.Add(new GameResultExportItem
                            {
                                ResultId = reader.GetInt32(0),
                                LevelId = reader.GetInt32(1),
                                QuestionText = reader.GetString(2),
                                SelectedAnswer = selectedKey == "TIMEOUT"
                                    ? "Süre Doldu"
                                    : string.Format("{0}) {1}", selectedKey, q.GetOptionText(selectedKey)),
                                CorrectAnswer = string.Format("{0}) {1}", correctKey, q.GetOptionText(correctKey)),
                                IsCorrect = reader.GetInt32(9) == 1,
                                XP = reader.GetInt32(10),
                                GameMode = reader.GetString(11),
                                AnswerDate = dt
                            });
                        }
                    }
                }
            }

            return items;
        }
    }
}
