using MisterTicket.Domain.Enums;


namespace MisterTicket.Domain.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }
        public UserRole Role { get; set; } = UserRole.Client;

        public List<Reservation> Reservations { get; set; } = new();

        public User(string name, string email)
        {
            Name = name;
            Email = email;
        }

        public User()
        {
        }
    }
}

