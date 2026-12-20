using System;
using System.Data.SQLite;
using BugHunter.Database;

namespace BugHunter.Services
{
    /// <summary>
    /// XP hesaplama, seviye ilerlemesi, en yuksek skor ve odul tekrarini engelleme mantigini yonetir.
    /// </summary>
    public class ScoreManager
    {
        public const int CorrectAnswerXp = 10;
        public const int IncorrectAnswerXp = 0;
        public const int LevelCompletionBonusXp = 50;

        private readonly DatabaseManager _dbManager;

        public ScoreManager(DatabaseManager dbManager)
        {
            _dbManager = dbManager;
        }

        /// <summary>
        /// Verilen cevabi GameResults tablosuna kaydeder, gerekirse IncorrectAnswers tablosuna ekler
        /// ve dogruysa kullanicinin TotalXP degerini aninda gunceller.
        /// </summary>
        public int RecordAnswer(int userId, int questionId, string selectedAnswer, bool isCorrect, string gameMode)
        {
            int xpEarned = isCorrect ? CorrectAnswerXp : IncorrectAnswerXp;
            string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string storedSelection = string.IsNullOrEmpty(selectedAnswer) ? "TIMEOUT" : selectedAnswer.ToUpperInvariant();

            using (var connection = _dbManager.CreateConnection())
            using (var transaction = connection.BeginTransaction())
            {
                const string insertResultSql = @"
INSERT INTO GameResults (UserId, QuestionId, SelectedAnswer, IsCorrect, XP, AnswerDate, GameMode)
VALUES (@UserId, @QuestionId, @SelectedAnswer, @IsCorrect, @XP, @AnswerDate, @GameMode);";

                using (var cmd = new SQLiteCommand(insertResultSql, connection, transaction))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@QuestionId", questionId);
                    cmd.Parameters.AddWithValue("@SelectedAnswer", storedSelection);
                    cmd.Parameters.AddWithValue("@IsCorrect", isCorrect ? 1 : 0);
                    cmd.Parameters.AddWithValue("@XP", xpEarned);
                    cmd.Parameters.AddWithValue("@AnswerDate", now);
                    cmd.Parameters.AddWithValue("@GameMode", gameMode ?? "Süresiz");
                    cmd.ExecuteNonQuery();
                }

                if (isCorrect)
                {
                    const string updateXpSql = @"
UPDATE Users SET TotalXP = TotalXP + @XP WHERE UserId = @UserId;";
                    using (var cmd = new SQLiteCommand(updateXpSql, connection, transaction))
                    {
                        cmd.Parameters.AddWithValue("@XP", xpEarned);
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    const string insertIncorrectSql = @"
INSERT INTO IncorrectAnswers (UserId, QuestionId, SelectedAnswer, Date)
VALUES (@UserId, @QuestionId, @SelectedAnswer, @Date);";
                    using (var cmd = new SQLiteCommand(insertIncorrectSql, connection, transaction))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        cmd.Parameters.AddWithValue("@QuestionId", questionId);
                        cmd.Parameters.AddWithValue("@SelectedAnswer", storedSelection);
                        cmd.Parameters.AddWithValue("@Date", now);
                        cmd.ExecuteNonQuery();
                    }
                }

                transaction.Commit();
            }

            return xpEarned;
        }

        /// <summary>
        /// Seviye sonunda kullanici ilerlemesini kaydeder. Bonus XP (+50) ayni kullanici ve seviye icin
        /// yalnizca ilk tamamlanista verilir.
        /// </summary>
        public void FinalizeLevel(int userId, int levelId, int score, bool isPassed, out int bonusXpAwarded, out bool wasFirstCompletion, out int updatedTotalXp)
        {
            bonusXpAwarded = 0;
            wasFirstCompletion = false;
            string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            using (var connection = _dbManager.CreateConnection())
            using (var transaction = connection.BeginTransaction())
            {
                bool rowExists = false;
                bool alreadyCompleted = false;
                int existingBestScore = 0;

                const string selectSql = @"
SELECT IsCompleted, BestScore FROM UserProgress
WHERE UserId = @UserId AND LevelId = @LevelId
LIMIT 1;";

                using (var cmd = new SQLiteCommand(selectSql, connection, transaction))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    cmd.Parameters.AddWithValue("@LevelId", levelId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            rowExists = true;
                            alreadyCompleted = reader.GetInt32(0) == 1;
                            existingBestScore = reader.GetInt32(1);
                        }
                    }
                }

                int newBestScore = Math.Max(existingBestScore, score);
                bool nowCompleted = alreadyCompleted || isPassed;

                if (isPassed && !alreadyCompleted)
                {
                    wasFirstCompletion = true;
                    bonusXpAwarded = LevelCompletionBonusXp;
                }

                if (!rowExists)
                {
                    const string insertSql = @"
INSERT INTO UserProgress (UserId, LevelId, IsCompleted, CompletionDate, BestScore)
VALUES (@UserId, @LevelId, @IsCompleted, @CompletionDate, @BestScore);";

                    using (var cmd = new SQLiteCommand(insertSql, connection, transaction))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        cmd.Parameters.AddWithValue("@LevelId", levelId);
                        cmd.Parameters.AddWithValue("@IsCompleted", nowCompleted ? 1 : 0);
                        cmd.Parameters.AddWithValue("@CompletionDate", nowCompleted ? (object)now : DBNull.Value);
                        cmd.Parameters.AddWithValue("@BestScore", newBestScore);
                        cmd.ExecuteNonQuery();
                    }
                }
                else
                {
                    const string updateSql = @"
UPDATE UserProgress
SET IsCompleted = @IsCompleted,
    CompletionDate = CASE WHEN @SetDate = 1 THEN @CompletionDate ELSE CompletionDate END,
    BestScore = @BestScore
WHERE UserId = @UserId AND LevelId = @LevelId;";

                    using (var cmd = new SQLiteCommand(updateSql, connection, transaction))
                    {
                        cmd.Parameters.AddWithValue("@IsCompleted", nowCompleted ? 1 : 0);
                        cmd.Parameters.AddWithValue("@SetDate", wasFirstCompletion ? 1 : 0);
                        cmd.Parameters.AddWithValue("@CompletionDate", now);
                        cmd.Parameters.AddWithValue("@BestScore", newBestScore);
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        cmd.Parameters.AddWithValue("@LevelId", levelId);
                        cmd.ExecuteNonQuery();
                    }
                }

                if (bonusXpAwarded > 0)
                {
                    const string updateXpSql = "UPDATE Users SET TotalXP = TotalXP + @Bonus WHERE UserId = @UserId;";
                    using (var cmd = new SQLiteCommand(updateXpSql, connection, transaction))
                    {
                        cmd.Parameters.AddWithValue("@Bonus", bonusXpAwarded);
                        cmd.Parameters.AddWithValue("@UserId", userId);
                        cmd.ExecuteNonQuery();
                    }
                }

                const string totalXpSql = "SELECT TotalXP FROM Users WHERE UserId = @UserId;";
                using (var cmd = new SQLiteCommand(totalXpSql, connection, transaction))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    updatedTotalXp = Convert.ToInt32(cmd.ExecuteScalar());
                }

                transaction.Commit();
            }
        }

        public int GetUserTotalXp(int userId)
        {
            using (var connection = _dbManager.CreateConnection())
            using (var cmd = new SQLiteCommand("SELECT TotalXP FROM Users WHERE UserId = @UserId;", connection))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                object result = cmd.ExecuteScalar();
                return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
            }
        }

        public static string GetRankTitle(int totalXp)
        {
            if (totalXp >= 650) return "Efsane Avcı";
            if (totalXp >= 450) return "Master Avcı";
            if (totalXp >= 250) return "Senior Avcı";
            if (totalXp >= 100) return "Junior Avcı";
            return "Çaylak Avcı";
        }

        public static int GetPlayerLevel(int totalXp)
        {
            if (totalXp >= 650) return 5;
            if (totalXp >= 450) return 4;
            if (totalXp >= 250) return 3;
            if (totalXp >= 100) return 2;
            return 1;
        }
    }
}
