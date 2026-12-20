namespace BugHunter.Models
{
    public class Question
    {
        public int QuestionId { get; set; }
        public int LevelId { get; set; }
        public string QuestionType { get; set; }
        public string QuestionText { get; set; }
        public string CodeSnippet { get; set; }
        public string OptionA { get; set; }
        public string OptionB { get; set; }
        public string OptionC { get; set; }
        public string OptionD { get; set; }
        public string CorrectAnswer { get; set; }
        public string Explanation { get; set; }
        public string Difficulty { get; set; }
        public string Category { get; set; }

        public string GetOptionText(string key)
        {
            switch ((key ?? string.Empty).Trim().ToUpperInvariant())
            {
                case "A": return OptionA;
                case "B": return OptionB;
                case "C": return OptionC;
                case "D": return OptionD;
                case "TIMEOUT": return "Süre Doldu";
                default: return string.IsNullOrEmpty(key) ? "-" : key;
            }
        }
    }
}
