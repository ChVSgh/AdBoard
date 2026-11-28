using System;

namespace ModelsSpace
{
    public enum UserRole
    {
        User = 0,
        Moderator = 1,
        Admin = 2
    }

    public class User
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Salt { get; set; }
        public string PasswordHash { get; set; }
        public UserRole Role { get; set; }
        public bool IsBlocked { get; set; }
        public DateTime RegisteredAt { get; set; }

        public bool IsStaff()
        {
            return Role == UserRole.Moderator || Role == UserRole.Admin;
        }
    }
}
