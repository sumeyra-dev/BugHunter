namespace BugHunter.Models
{
    public class LevelInfo
    {
        public int LevelId { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string Topics { get; set; }
        public string Difficulty { get; set; }
        public int QuestionCount { get; set; }
        public bool IsUnlocked { get; set; }
        public bool IsCompleted { get; set; }
        public int BestScore { get; set; }
    }
}
