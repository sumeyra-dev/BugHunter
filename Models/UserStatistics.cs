using System.Collections.Generic;

namespace BugHunter.Models
{
    public class LevelStatistics
    {
        public int LevelId { get; set; }
        public string LevelName { get; set; }
        public int TotalAnswered { get; set; }
        public int CorrectCount { get; set; }
        public int IncorrectCount { get; set; }
        public int BestScore { get; set; }
        public bool IsCompleted { get; set; }
    }

    public class UserStatistics
    {
        public int TotalQuestionsAnswered { get; set; }
        public int CorrectAnswers { get; set; }
        public int IncorrectAnswers { get; set; }
        public double SuccessPercentage { get; set; }
        public int TotalXP { get; set; }
        public int CompletedLevels { get; set; }
        public int BestScore { get; set; }
        public int UnlockedAchievements { get; set; }
        public List<LevelStatistics> LevelStats { get; set; }

        public UserStatistics()
        {
            LevelStats = new List<LevelStatistics>();
        }
    }
}
