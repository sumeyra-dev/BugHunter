using System;
using System.Collections.Generic;
using System.Data.SQLite;
using BugHunter.Database;
using BugHunter.Models;

namespace BugHunter.Services
{
    /// <summary>
    /// Kullanicilarin kazandigi rozet/basarimlari kontrol eder ve tekrar kaydi onleyerek SQLite'a yazar.
    /// </summary>
    public class AchievementManager
    {
        private readonly DatabaseManager _dbManager;

        public AchievementManager(DatabaseManager dbManager)
        {
            _dbManager = dbManager;
        }

        /// <summary>
        /// Kullanicinin tum basarim kosullarini kontrol eder ve yeni acilan rozetleri dondurur.
        /// </summary>
        public List<Achievement> EvaluateAndUnlockAchievements(int userId, bool perfectLevelJustCompleted)
        {
            var newlyUnlocked = new List<Achievement>();

            using (var connection = _dbManager.CreateConnection())
            {
                bool level1Completed = IsLevelCompleted(connection, userId, 1);
                int completedLevelsCount = GetCompletedLevelsCount(connection, userId);
                int totalCorrect = GetTotalCorrectAnswers(connection, userId);
                int timedCorrect = GetTimedCorrectAnswers(connection, userId);
                int findBugCorrect = GetFindBugCorrectAnswers(connection, userId);

                if (level1Completed)
                    TryUnlock(connection, userId, "First Hunt", newlyUnlocked);

                if (totalCorrect >= 10)
                    TryUnlock(connection, userId, "Bug Finder", newlyUnlocked);

                if (perfectLevelJustCompleted)
                    TryUnlock(connection, userId, "Perfect Hunter", newlyUnlocked);

                if (timedCorrect >= 1)
                    TryUnlock(connection, userId, "Fast Coder", newlyUnlocked);

                if (completedLevelsCount >= 4)
                    TryUnlock(connection, userId, "Master Hunter", newlyUnlocked);

                if (findBugCorrect >= 5)
                    TryUnlock(connection, userId, "Bug Debugger", newlyUnlocked);
            }

            return newlyUnlocked;
        }

        /// <summary>
        /// Tum basarimlari ve kullanici icin acilma durumlarini getirir.
        /// </summary>
        public List<Achievement> GetUserAchievements(int userId)
        {
            var list = new List<Achievement>();

            using (var connection = _dbManager.CreateConnection())
            {
                const string sql = @"
SELECT a.AchievementId, a.Name, a.Description, ua.UnlockDate
FROM Achievements a
LEFT JOIN UserAchievements ua
    ON ua.AchievementId = a.AchievementId AND ua.UserId = @UserId
ORDER BY a.AchievementId ASC;";

                using (var cmd = new SQLiteCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime unlockDate;
                            DateTime? parsedDate = null;
                            if (!reader.IsDBNull(3) && DateTime.TryParse(reader.GetString(3), out unlockDate))
                            {
                                parsedDate = unlockDate;
                            }

                            list.Add(new Achievement
                            {
                                AchievementId = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                Description = reader.GetString(2),
                                IsUnlocked = !reader.IsDBNull(3),
                                UnlockDate = parsedDate
                            });
                        }
                    }
                }
            }

            return list;
        }

        private void TryUnlock(SQLiteConnection connection, int userId, string achievementName, List<Achievement> newlyUnlocked)
        {
            int achievementId = -1;
            string description = string.Empty;

            using (var cmd = new SQLiteCommand("SELECT AchievementId, Description FROM Achievements WHERE Name = @Name LIMIT 1;", connection))
            {
                cmd.Parameters.AddWithValue("@Name", achievementName);
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return;
                    achievementId = reader.GetInt32(0);
                    description = reader.GetString(1);
                }
            }

            DateTime now = DateTime.Now;
            const string insertSql = @"
INSERT OR IGNORE INTO UserAchievements (UserId, AchievementId, UnlockDate)
VALUES (@UserId, @AchievementId, @UnlockDate);";

            using (var cmd = new SQLiteCommand(insertSql, connection))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@AchievementId", achievementId);
                cmd.Parameters.AddWithValue("@UnlockDate", now.ToString("yyyy-MM-dd HH:mm:ss"));
                int affected = cmd.ExecuteNonQuery();

                if (affected > 0)
                {
                    newlyUnlocked.Add(new Achievement
                    {
                        AchievementId = achievementId,
                        Name = achievementName,
                        Description = description,
                        IsUnlocked = true,
                        UnlockDate = now
                    });
                }
            }
        }

        private bool IsLevelCompleted(SQLiteConnection connection, int userId, int levelId)
        {
            const string sql = "SELECT COUNT(*) FROM UserProgress WHERE UserId = @UserId AND LevelId = @LevelId AND IsCompleted = 1;";
            using (var cmd = new SQLiteCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@LevelId", levelId);
                return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
            }
        }

        private int GetCompletedLevelsCount(SQLiteConnection connection, int userId)
        {
            const string sql = "SELECT COUNT(*) FROM UserProgress WHERE UserId = @UserId AND IsCompleted = 1;";
            using (var cmd = new SQLiteCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private int GetTotalCorrectAnswers(SQLiteConnection connection, int userId)
        {
            const string sql = "SELECT COUNT(*) FROM GameResults WHERE UserId = @UserId AND IsCorrect = 1;";
            using (var cmd = new SQLiteCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private int GetTimedCorrectAnswers(SQLiteConnection connection, int userId)
        {
            const string sql = "SELECT COUNT(*) FROM GameResults WHERE UserId = @UserId AND IsCorrect = 1 AND GameMode = 'Süreli';";
            using (var cmd = new SQLiteCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private int GetFindBugCorrectAnswers(SQLiteConnection connection, int userId)
        {
            const string sql = @"
SELECT COUNT(*)
FROM GameResults gr
INNER JOIN Questions q ON q.QuestionId = gr.QuestionId
WHERE gr.UserId = @UserId AND gr.IsCorrect = 1 AND q.QuestionType = 'Hata Bul';";
            using (var cmd = new SQLiteCommand(sql, connection))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}
