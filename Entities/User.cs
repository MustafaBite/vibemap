using System;

namespace VibeMap.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string CreatedAt { get; set; }
        public string ProfilePicturePath { get; set; }
        public string DisplayName { get; set; }
    }
}
