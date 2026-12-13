using MisterTicket.Domain.Models;

namespace MisterTicket.Application.Interfaces
{
    public interface IUserDataRequest
    {
        Task<User?> GetUserByEmail(string email);
        Task<User?> GetUserById(int id);
        Task<bool> CheckUser(string email);
        Task AddUser(User user);
        Task SaveRefreshToken(User user);
        Task UpdateUser(User user);
    }
}
