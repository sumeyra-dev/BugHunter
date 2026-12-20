using System;

namespace BugHunter.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string PasswordSalt { get; set; }
        public int TotalXP { get; set; }
        public DateTime RegistrationDate { get; set; }
    }
}
