using System;

namespace BugHunter.Models
{
    public class GameResultExportItem
    {
        public int ResultId { get; set; }
        public int LevelId { get; set; }
        public string QuestionText { get; set; }
        public string SelectedAnswer { get; set; }
        public string CorrectAnswer { get; set; }
        public bool IsCorrect { get; set; }
        public int XP { get; set; }
        public string GameMode { get; set; }
        public DateTime AnswerDate { get; set; }
    }
}
