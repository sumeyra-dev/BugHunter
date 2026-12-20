using System.Collections.Generic;

namespace BugHunter.Models
{
    public class LevelResultSummary
    {
        public int LevelId { get; set; }
        public string LevelTitle { get; set; }
        public string GameMode { get; set; }
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public int IncorrectAnswers { get; set; }
        public int Score { get; set; }
        public int QuestionXpEarned { get; set; }
        public int BonusXpEarned { get; set; }
        public int TotalXpEarned
        {
            get { return QuestionXpEarned + BonusXpEarned; }
        }
        public bool IsLevelCompleted { get; set; }
        public bool WasFirstCompletion { get; set; }
        public bool NextLevelUnlocked { get; set; }
        public int UpdatedTotalXp { get; set; }
        public List<Achievement> NewlyUnlockedAchievements { get; set; }

        public LevelResultSummary()
        {
            NewlyUnlockedAchievements = new List<Achievement>();
        }
    }
}
