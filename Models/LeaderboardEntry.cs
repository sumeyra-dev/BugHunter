namespace BugHunter.Models
{
    public class LeaderboardEntry
    {
        public int Rank { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public int TotalXP { get; set; }
        public int CompletedLevels { get; set; }
        public string RankTitle { get; set; }
    }
}
