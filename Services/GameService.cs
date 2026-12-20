using System;
using System.Collections.Generic;
using System.Data.SQLite;
using BugHunter.Database;
using BugHunter.Models;

namespace BugHunter.Services
{
    /// <summary>
    /// Seviyeler, sorular, kilit kontrolleri ve oyun oturumu mantigini yonetir.
    /// </summary>
    public class GameService
    {
        public const int TimedModeSecondsPerQuestion = 30;
        public const double PassingRatio = 0.50;

        private readonly DatabaseManager _dbManager;
        private readonly ScoreManager _scoreManager;
        private readonly AchievementManager _achievementManager;

        public GameService(DatabaseManager dbManager, ScoreManager scoreManager, AchievementManager achievementManager)
        {
            _dbManager = dbManager;
            _scoreManager = scoreManager;
            _achievementManager = achievementManager;
        }

        public static string GetLevelTitle(int levelId)
        {
            switch (levelId)
            {
                case 1: return "LEVEL 1 – BEGINNER BUG HUNTER";
                case 2: return "LEVEL 2 – JUNIOR BUG HUNTER";
                case 3: return "LEVEL 3 – SENIOR BUG HUNTER";
                case 4: return "LEVEL 4 – MASTER BUG HUNTER";
                default: return "LEVEL " + levelId;
            }
        }

        public static string GetLevelShortTitle(int levelId)
        {
            switch (levelId)
            {
                case 1: return "Level 1: Beginner";
                case 2: return "Level 2: Junior";
                case 3: return "Level 3: Senior";
                case 4: return "Level 4: Master";
                default: return "Level " + levelId;
            }
        }

        /// <summary>
        /// Kullanici icin 4 seviyenin kilit, tamamlanma ve en yuksek skor bilgilerini dondurur.
        /// </summary>
        public List<LevelInfo> GetLevelsForUser(int userId)
        {
            var progressMap = new Dictionary<int, UserProgress>();
            var questionCounts = new Dictionary<int, int>();

            using (var connection = _dbManager.CreateConnection())
            {
                using (var cmd = new SQLiteCommand("SELECT LevelId, COUNT(*) FROM Questions GROUP BY LevelId;", connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        questionCounts[reader.GetInt32(0)] = reader.GetInt32(1);
                    }
                }

                const string progressSql = @"
SELECT ProgressId, UserId, LevelId, IsCompleted, CompletionDate, BestScore
FROM UserProgress
WHERE UserId = @UserId;";

                using (var cmd = new SQLiteCommand(progressSql, connection))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime dt;
                            DateTime? parsed = !reader.IsDBNull(4) && DateTime.TryParse(reader.GetString(4), out dt)
                                ? (DateTime?)dt
                                : null;

                            var p = new UserProgress
                            {
                                ProgressId = reader.GetInt32(0),
                                UserId = reader.GetInt32(1),
                                LevelId = reader.GetInt32(2),
                                IsCompleted = reader.GetInt32(3) == 1,
                                CompletionDate = parsed,
                                BestScore = reader.GetInt32(5)
                            };
                            progressMap[p.LevelId] = p;
                        }
                    }
                }
            }

            var levels = new List<LevelInfo>
            {
                new LevelInfo
                {
                    LevelId = 1,
                    Title = "BEGINNER BUG HUNTER",
                    Subtitle = "Seviye 1 • Başlangıç",
                    Topics = "Değişkenler, Veri Tipleri, Console.WriteLine, Operatörler, if-else",
                    Difficulty = "Kolay"
                },
                new LevelInfo
                {
                    LevelId = 2,
                    Title = "JUNIOR BUG HUNTER",
                    Subtitle = "Seviye 2 • Orta",
                    Topics = "for / while Döngüleri, Diziler, Stringler, Metotlar, Mantıksal İşlemler",
                    Difficulty = "Orta"
                },
                new LevelInfo
                {
                    LevelId = 3,
                    Title = "SENIOR BUG HUNTER",
                    Subtitle = "Seviye 3 • İleri",
                    Topics = "Sınıflar, Constructor, Kalıtım, Kapsülleme, Polimorfizm (OOP)",
                    Difficulty = "Zor"
                },
                new LevelInfo
                {
                    LevelId = 4,
                    Title = "MASTER BUG HUNTER",
                    Subtitle = "Seviye 4 • Uzman",
                    Topics = "Debugging, Algoritma Mantığı, Çoklu Hatalar, Döngü-Koşul Kombinasyonu",
                    Difficulty = "Uzman"
                }
            };

            for (int i = 0; i < levels.Count; i++)
            {
                LevelInfo level = levels[i];
                UserProgress progress;
                if (progressMap.TryGetValue(level.LevelId, out progress))
                {
                    level.IsCompleted = progress.IsCompleted;
                    level.BestScore = progress.BestScore;
                }

                level.QuestionCount = questionCounts.ContainsKey(level.LevelId) ? questionCounts[level.LevelId] : 0;

                if (level.LevelId == 1)
                {
                    level.IsUnlocked = true;
                }
                else
                {
                    UserProgress prevProgress;
                    level.IsUnlocked = progressMap.TryGetValue(level.LevelId - 1, out prevProgress) && prevProgress.IsCompleted;
                }
            }

            return levels;
        }

        public bool IsLevelUnlocked(int userId, int levelId)
        {
            if (levelId <= 1) return true;

            using (var connection = _dbManager.CreateConnection())
            using (var cmd = new SQLiteCommand(
                "SELECT COUNT(*) FROM UserProgress WHERE UserId = @UserId AND LevelId = @PrevLevel AND IsCompleted = 1;",
                connection))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@PrevLevel", levelId - 1);
                return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
            }
        }

        /// <summary>
        /// Belirtilen seviyeye ait tum sorulari SQLite'tan getirir.
        /// </summary>
        public List<Question> GetQuestionsByLevel(int levelId)
        {
            var questions = new List<Question>();

            using (var connection = _dbManager.CreateConnection())
            {
                const string sql = @"
SELECT QuestionId, LevelId, QuestionType, QuestionText, CodeSnippet,
       OptionA, OptionB, OptionC, OptionD, CorrectAnswer, Explanation, Difficulty, Category
FROM Questions
WHERE LevelId = @LevelId
ORDER BY QuestionId ASC;";

                using (var cmd = new SQLiteCommand(sql, connection))
                {
                    cmd.Parameters.AddWithValue("@LevelId", levelId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            questions.Add(new Question
                            {
                                QuestionId = reader.GetInt32(0),
                                LevelId = reader.GetInt32(1),
                                QuestionType = reader.GetString(2),
                                QuestionText = reader.GetString(3),
                                CodeSnippet = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                                OptionA = reader.GetString(5),
                                OptionB = reader.GetString(6),
                                OptionC = reader.GetString(7),
                                OptionD = reader.GetString(8),
                                CorrectAnswer = reader.GetString(9).Trim().ToUpperInvariant(),
                                Explanation = reader.GetString(10),
                                Difficulty = reader.GetString(11),
                                Category = reader.GetString(12)
                            });
                        }
                    }
                }
            }

            return questions;
        }

        /// <summary>
        /// Oyuncunun tek bir soruya verdigi cevabi degerlendirir ve veritabanina kaydeder.
        /// </summary>
        public int SubmitAnswer(int userId, Question question, string selectedAnswer, string gameMode, out bool isCorrect)
        {
            string normalized = (selectedAnswer ?? string.Empty).Trim().ToUpperInvariant();
            isCorrect = string.Equals(normalized, question.CorrectAnswer, StringComparison.OrdinalIgnoreCase);
            return _scoreManager.RecordAnswer(userId, question.QuestionId, normalized, isCorrect, gameMode);
        }

        /// <summary>
        /// Seviye bittiginde gecis durumunu, bonus XP'yi ve basarimlari hesaplar.
        /// </summary>
        public LevelResultSummary CompleteLevelSession(
            int userId,
            int levelId,
            string gameMode,
            int totalQuestions,
            int correctAnswers,
            int incorrectAnswers,
            int questionXpEarned)
        {
            int requiredCorrect = (int)Math.Ceiling(totalQuestions * PassingRatio);
            bool isPassed = totalQuestions > 0 && correctAnswers >= requiredCorrect;
            bool isPerfect = totalQuestions > 0 && incorrectAnswers == 0 && correctAnswers == totalQuestions;

            int bonusXp;
            bool wasFirstCompletion;
            int updatedTotalXp;

            _scoreManager.FinalizeLevel(userId, levelId, questionXpEarned, isPassed, out bonusXp, out wasFirstCompletion, out updatedTotalXp);

            List<Achievement> newBadges = _achievementManager.EvaluateAndUnlockAchievements(userId, isPerfect);

            return new LevelResultSummary
            {
                LevelId = levelId,
                LevelTitle = GetLevelTitle(levelId),
                GameMode = gameMode,
                TotalQuestions = totalQuestions,
                CorrectAnswers = correctAnswers,
                IncorrectAnswers = incorrectAnswers,
                Score = questionXpEarned,
                QuestionXpEarned = questionXpEarned,
                BonusXpEarned = bonusXp,
                IsLevelCompleted = isPassed,
                WasFirstCompletion = wasFirstCompletion,
                NextLevelUnlocked = wasFirstCompletion && levelId < 4,
                UpdatedTotalXp = updatedTotalXp,
                NewlyUnlockedAchievements = newBadges
            };
        }
    }
}
