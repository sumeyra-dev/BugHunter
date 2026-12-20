using System;

namespace BugHunter.Models
{
    public class IncorrectAnswerItem
    {
        public int IncorrectAnswerId { get; set; }
        public int UserId { get; set; }
        public int QuestionId { get; set; }
        public int LevelId { get; set; }
        public string QuestionType { get; set; }
        public string Category { get; set; }
        public string QuestionText { get; set; }
        public string CodeSnippet { get; set; }
        public string SelectedAnswerKey { get; set; }
        public string SelectedAnswerText { get; set; }
        public string CorrectAnswerKey { get; set; }
        public string CorrectAnswerText { get; set; }
        public string Explanation { get; set; }
        public DateTime Date { get; set; }
    }
}
