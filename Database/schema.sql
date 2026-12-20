-- BUG HUNTER - SQLite Database Schema
-- Bu betik BugHunter.db veritabani tablolarini olusturur.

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
CREATE INDEX IF NOT EXISTS IX_IncorrectAnswers_UserId ON IncorrectAnswers(UserId);
