using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using BugHunter.Models;

namespace BugHunter.Database
{
    /// <summary>
    /// SQLite veritabani baglantisini, tablo olusturma islemlerini ve baslangic verilerini yonetir.
    /// </summary>
    public class DatabaseManager
    {
        public string DatabasePath { get; private set; }
        public string ConnectionString { get; private set; }

        public DatabaseManager()
            : this(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "BugHunter.db"))
        {
        }

        public DatabaseManager(string databasePath)
        {
            DatabasePath = databasePath;
            ConnectionString = string.Format("Data Source={0};Version=3;Foreign Keys=True;", DatabasePath);
        }

        /// <summary>
        /// Yeni bir SQLite baglantisi olusturur ve yabanci anahtar kisitlamalarini aktif eder.
        /// </summary>
        public SQLiteConnection CreateConnection()
        {
            var connection = new SQLiteConnection(ConnectionString);
            connection.Open();
            using (var pragma = new SQLiteCommand("PRAGMA foreign_keys = ON;", connection))
            {
                pragma.ExecuteNonQuery();
            }
            return connection;
        }

        /// <summary>
        /// Veritabani dosyasini, tablolari ve ornek sorulari/basarimlari otomatik olarak olusturur.
        /// </summary>
        public void InitializeDatabase()
        {
            string directory = Path.GetDirectoryName(DatabasePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            if (!File.Exists(DatabasePath))
            {
                SQLiteConnection.CreateFile(DatabasePath);
            }

            using (var connection = CreateConnection())
            {
                CreateTables(connection);
                SeedQuestionsIfEmpty(connection);
                SeedAchievements(connection);
            }
        }

        private void CreateTables(SQLiteConnection connection)
        {
            string schemaPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database", "schema.sql");
            string sql = File.Exists(schemaPath) ? File.ReadAllText(schemaPath) : GetFallbackSchemaSql();

            using (var command = new SQLiteCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }
        }

        private void SeedQuestionsIfEmpty(SQLiteConnection connection)
        {
            using (var countCmd = new SQLiteCommand("SELECT COUNT(*) FROM Questions;", connection))
            {
                long count = Convert.ToInt64(countCmd.ExecuteScalar());
                if (count > 0)
                {
                    return;
                }
            }

            List<Question> questions = QuestionSeedData.GetInitialQuestions();
            const string insertSql = @"
INSERT INTO Questions
    (LevelId, QuestionType, QuestionText, CodeSnippet, OptionA, OptionB, OptionC, OptionD, CorrectAnswer, Explanation, Difficulty, Category)
VALUES
    (@LevelId, @QuestionType, @QuestionText, @CodeSnippet, @OptionA, @OptionB, @OptionC, @OptionD, @CorrectAnswer, @Explanation, @Difficulty, @Category);";

            using (var transaction = connection.BeginTransaction())
            {
                using (var command = new SQLiteCommand(insertSql, connection, transaction))
                {
                    foreach (Question q in questions)
                    {
                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@LevelId", q.LevelId);
                        command.Parameters.AddWithValue("@QuestionType", q.QuestionType);
                        command.Parameters.AddWithValue("@QuestionText", q.QuestionText);
                        command.Parameters.AddWithValue("@CodeSnippet", q.CodeSnippet ?? string.Empty);
                        command.Parameters.AddWithValue("@OptionA", q.OptionA);
                        command.Parameters.AddWithValue("@OptionB", q.OptionB);
                        command.Parameters.AddWithValue("@OptionC", q.OptionC);
                        command.Parameters.AddWithValue("@OptionD", q.OptionD);
                        command.Parameters.AddWithValue("@CorrectAnswer", q.CorrectAnswer);
                        command.Parameters.AddWithValue("@Explanation", q.Explanation);
                        command.Parameters.AddWithValue("@Difficulty", q.Difficulty);
                        command.Parameters.AddWithValue("@Category", q.Category);
                        command.ExecuteNonQuery();
                    }
                }
                transaction.Commit();
            }
        }

        private void SeedAchievements(SQLiteConnection connection)
        {
            List<Achievement> achievements = QuestionSeedData.GetInitialAchievements();
            const string insertSql = @"
INSERT OR IGNORE INTO Achievements (Name, Description)
VALUES (@Name, @Description);";

            using (var transaction = connection.BeginTransaction())
            {
                using (var command = new SQLiteCommand(insertSql, connection, transaction))
                {
                    foreach (Achievement achievement in achievements)
                    {
                        command.Parameters.Clear();
                        command.Parameters.AddWithValue("@Name", achievement.Name);
                        command.Parameters.AddWithValue("@Description", achievement.Description);
                        command.ExecuteNonQuery();
                    }
                }
                transaction.Commit();
            }
        }

        private string GetFallbackSchemaSql()
        {
            return @"
PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS Users (
    UserId INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT NOT NULL UNIQUE COLLATE NOCASE,
    Email TEXT NOT NULL UNIQUE COLLATE NOCASE,
    PasswordHash TEXT NOT NULL,
    PasswordSalt TEXT NOT NULL,
    TotalXP INTEGER NOT NULL DEFAULT 0 CHECK (TotalXP >= 0),
    RegistrationDate TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Questions (
    QuestionId INTEGER PRIMARY KEY AUTOINCREMENT,
    LevelId INTEGER NOT NULL CHECK (LevelId BETWEEN 1 AND 4),
    QuestionType TEXT NOT NULL,
    QuestionText TEXT NOT NULL,
    CodeSnippet TEXT NOT NULL DEFAULT '',
    OptionA TEXT NOT NULL,
    OptionB TEXT NOT NULL,
    OptionC TEXT NOT NULL,
    OptionD TEXT NOT NULL,
    CorrectAnswer TEXT NOT NULL CHECK (CorrectAnswer IN ('A', 'B', 'C', 'D')),
    Explanation TEXT NOT NULL,
    Difficulty TEXT NOT NULL,
    Category TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS GameResults (
    ResultId INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL,
    QuestionId INTEGER NOT NULL,
    SelectedAnswer TEXT NOT NULL,
    IsCorrect INTEGER NOT NULL CHECK (IsCorrect IN (0, 1)),
    XP INTEGER NOT NULL DEFAULT 0 CHECK (XP >= 0),
    AnswerDate TEXT NOT NULL,
    GameMode TEXT NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE,
    FOREIGN KEY (QuestionId) REFERENCES Questions(QuestionId) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS UserProgress (
    ProgressId INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL,
    LevelId INTEGER NOT NULL CHECK (LevelId BETWEEN 1 AND 4),
    IsCompleted INTEGER NOT NULL DEFAULT 0 CHECK (IsCompleted IN (0, 1)),
    CompletionDate TEXT NULL,
    BestScore INTEGER NOT NULL DEFAULT 0 CHECK (BestScore >= 0),
    UNIQUE (UserId, LevelId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Achievements (
    AchievementId INTEGER PRIMARY KEY AUTOINCREMENT,
    Name TEXT NOT NULL UNIQUE,
    Description TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS UserAchievements (
    UserAchievementId INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL,
    AchievementId INTEGER NOT NULL,
    UnlockDate TEXT NOT NULL,
    UNIQUE (UserId, AchievementId),
    FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE,
    FOREIGN KEY (AchievementId) REFERENCES Achievements(AchievementId) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS IncorrectAnswers (
    IncorrectAnswerId INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId INTEGER NOT NULL,
    QuestionId INTEGER NOT NULL,
    SelectedAnswer TEXT NOT NULL,
    Date TEXT NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(UserId) ON DELETE CASCADE,
    FOREIGN KEY (QuestionId) REFERENCES Questions(QuestionId) ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS IX_Questions_LevelId ON Questions(LevelId);
CREATE INDEX IF NOT EXISTS IX_GameResults_UserId ON GameResults(UserId);
CREATE INDEX IF NOT EXISTS IX_GameResults_QuestionId ON GameResults(QuestionId);
CREATE INDEX IF NOT EXISTS IX_UserProgress_UserId ON UserProgress(UserId);
CREATE INDEX IF NOT EXISTS IX_UserAchievements_UserId ON UserAchievements(UserId);
CREATE INDEX IF NOT EXISTS IX_IncorrectAnswers_UserId ON IncorrectAnswers(UserId);";
        }
    }
}
