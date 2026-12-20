using System;

namespace BugHunter.Models
{
    public class UserProgress
    {
        public int ProgressId { get; set; }
        public int UserId { get; set; }
        public int LevelId { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletionDate { get; set; }
        public int BestScore { get; set; }
    }
}
