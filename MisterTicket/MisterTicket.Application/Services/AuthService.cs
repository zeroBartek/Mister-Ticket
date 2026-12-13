using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using MisterTicket.Application.Interfaces;
using MisterTicket.Domain.Dto;
using MisterTicket.Domain.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace MisterTicket.Application.Services
{
    public class AuthService : IAuthService
    {
        //récupérer les valeurs du appsettings.json comme la clé secrète JWT, l'Issuer et l'Audience
        private readonly IConfiguration configuration;

        private readonly IUserDataRequest userDataRequest;

        public AuthService(IConfiguration _configuration, IUserDataRequest _userDataRequest)
        {
            configuration = _configuration;
            userDataRequest = _userDataRequest;
        }
        public async Task<TokenResponseDto?> LoginAsync(UserDto request)
        {
            var user = await userDataRequest.GetUserByEmail(request.Email);

            if (user is null)
            {
                return null;
            }

            // Compare le mot de passe entré avec le mot de passe hashé enregistré dans la DB
            if (new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return await CreateTokenResponse(user);
        }

        private async Task<TokenResponseDto> CreateTokenResponse(User user)
        {
            return new TokenResponseDto
            { 
                AccessToken = CreateToken(user),
                RefreshToken = await GenerateAndSaveRefreshTokenAsync(user),
            };
        }

        public async Task<User?> RegisterAsync(UserDto request)
        {
            //si existe mail alors error
            if (await userDataRequest.CheckUser(request.Email))
            {
                return null;
            }
            
            var user = new User();

            //Transforme le mot de passe en hash
            var hashedPassword = new PasswordHasher<User>().HashPassword(user, request.Password);
            user.Name = request.Name;
            user.Email = request.Email;
            user.PasswordHash = hashedPassword;

            await userDataRequest.AddUser(user);
            return user;
        }

        // Valide RefreshToken quand l'AccessToken expire, pour vérifier que la session est encore valide avant de générer un nouveau token.
        private async Task<User?> ValidateRefreshToken(int userId, string refreshToken)
        {
            var user = await userDataRequest.GetUserById(userId);

            if(user is null || user.RefreshToken != refreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                return null;
            }
            return user;
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];

            //using = nettoye apres fini methode
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);

            return Convert.ToBase64String(randomNumber);
        }

        private async Task<string> GenerateAndSaveRefreshTokenAsync(User user)
        {
            var refreshToken = GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await userDataRequest.SaveRefreshToken(user);
            return refreshToken;
        }

        private string CreateToken(User user)
        {
            //liste de data sur le user dans le token
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            //clé secrète depuis appsettings.json
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration.GetValue<string>("AppSettings:Token")!));

            // signature du JWT
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            // Création du JWT
            var tokenDescriptor = new JwtSecurityToken
                //qui cree le token(MisterTicket API)
                (issuer: configuration.GetValue<string>("AppSettings:Issuer"),
                //Pour qui (React)
                audience: configuration.GetValue<string>("AppSettings:Audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                //signature
                signingCredentials: creds
                );

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }

        public async Task<TokenResponseDto?> RefreshTokenAsync(RefreshTokenRequestDto request)
        {
            var user = await ValidateRefreshToken(request.UserId, request.RefreshToken);
            if(user is null)
            {
                return null;
            }

            return await CreateTokenResponse(user);
        }

        public async Task<int> GetUserId(User user)
        {
            var u = await userDataRequest.GetUserById(user.Id);
            return u.Id;
        }

        public async Task<bool> ChangePasswordAsync(int userId,ChangePasswordDto request)
        {
            var user = await userDataRequest.GetUserById(userId);

            if (user == null)
            {
                return false;
            }

            var result = new PasswordHasher<User>().VerifyHashedPassword( user,user.PasswordHash,request.CurrentPassword);

            if (result == PasswordVerificationResult.Failed)
            {
                return false;
            }

            var newPasswordHash = new PasswordHasher<User>().HashPassword(user, request.NewPassword);

            user.PasswordHash = newPasswordHash;

            await userDataRequest.UpdateUser(user);

            return true;
        }
    }
}
