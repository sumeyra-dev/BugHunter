using System;

namespace BugHunter.Models
{
    public class GameResult
    {
        public int ResultId { get; set; }
        public int UserId { get; set; }
        public int QuestionId { get; set; }
        public string SelectedAnswer { get; set; }
        public bool IsCorrect { get; set; }
        public int XP { get; set; }
        public DateTime AnswerDate { get; set; }
        public string GameMode { get; set; }
    }
}
