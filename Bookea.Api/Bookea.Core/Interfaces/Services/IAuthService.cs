using Bookea.Core.Entities;

namespace Bookea.Core.Interfaces.Services;

public interface IAuthService
{
    Task<(bool Success, string? Token, string? RefreshToken, string? Error)> RegisterAsync(string email, string userName, string password, string? displayName);
    Task<(bool Success, string? Token, string? RefreshToken, string? Error)> LoginAsync(string email, string password);
    Task<(bool Success, string? Token, string? RefreshToken, string? Error)> RefreshTokenAsync(string refreshToken);
    Task<bool> LogoutAsync(string userId);
    Task<bool> ConfirmEmailAsync(string userId, string token);
    Task<bool> ForgotPasswordAsync(string email);
    Task<bool> ResetPasswordAsync(string email, string token, string newPassword);
}
