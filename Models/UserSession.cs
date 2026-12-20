namespace BugHunter.Models
{
    public class UserSession
    {
        public int UserId { get; set; }
        public string Username { get; set; }

        public UserSession(int userId, string username)
        {
            UserId = userId;
            Username = username;
        }
    }
}
