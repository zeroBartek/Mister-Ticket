using MisterTicket.Domain.Dto;
using MisterTicket.Domain.Models;

namespace MisterTicket.Application.Interfaces
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(UserDto request);
        Task<TokenResponseDto?> LoginAsync(UserDto request);
        Task<TokenResponseDto?> RefreshTokenAsync(RefreshTokenRequestDto request);
        Task<int> GetUserId(User user);
        Task<bool> ChangePasswordAsync(int userId, ChangePasswordDto request);
    }
}
