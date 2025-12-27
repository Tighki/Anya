namespace ProjectManagementSystem.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public int FailedAttempts { get; set; }
        public DateTime? BlockedUntil { get; set; }

        public Role? Role { get; set; }
    }
}

