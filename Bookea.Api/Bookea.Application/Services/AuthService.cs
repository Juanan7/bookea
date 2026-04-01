using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Bookea.Core.Entities;
using Bookea.Core.Interfaces.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Bookea.Application.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IConfiguration _configuration;

    public AuthService(UserManager<ApplicationUser> userManager, IConfiguration configuration)
    {
        _userManager = userManager;
        _configuration = configuration;
    }

    public async Task<(bool Success, string? Token, string? RefreshToken, string? Error)> RegisterAsync(
        string email, string userName, string password, string? displayName)
    {
        var user = new ApplicationUser
        {
            UserName = userName,
            Email = email,
            DisplayName = displayName ?? userName,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
            return (false, null, null, string.Join("; ", result.Errors.Select(e => e.Description)));

        var (token, refreshToken) = await GenerateTokensAsync(user);
        return (true, token, refreshToken, null);
    }

    public async Task<(bool Success, string? Token, string? RefreshToken, string? Error)> LoginAsync(
        string email, string password)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null || !await _userManager.CheckPasswordAsync(user, password))
            return (false, null, null, "Invalid email or password.");

        var (token, refreshToken) = await GenerateTokensAsync(user);
        return (true, token, refreshToken, null);
    }

    public async Task<(bool Success, string? Token, string? RefreshToken, string? Error)> RefreshTokenAsync(
        string refreshToken)
    {
        var users = _userManager.Users.ToList();
        ApplicationUser? user = null;

        foreach (var u in users)
        {
            var storedToken = await _userManager.GetAuthenticationTokenAsync(u, "Bookea", "RefreshToken");
            if (storedToken == refreshToken)
            {
                user = u;
                break;
            }
        }

        if (user == null)
            return (false, null, null, "Invalid refresh token.");

        var (token, newRefreshToken) = await GenerateTokensAsync(user);
        return (true, token, newRefreshToken, null);
    }

    public async Task<bool> LogoutAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;
        await _userManager.RemoveAuthenticationTokenAsync(user, "Bookea", "RefreshToken");
        return true;
    }

    public async Task<bool> ConfirmEmailAsync(string userId, string token)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;
        var result = await _userManager.ConfirmEmailAsync(user, token);
        return result.Succeeded;
    }

    public async Task<bool> ForgotPasswordAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return true; // Don't reveal user existence
        // Token generation — email sending is out of scope here
        await _userManager.GeneratePasswordResetTokenAsync(user);
        return true;
    }

    public async Task<bool> ResetPasswordAsync(string email, string token, string newPassword)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null) return false;
        var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
        return result.Succeeded;
    }

    private async Task<(string Token, string RefreshToken)> GenerateTokensAsync(ApplicationUser user)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new("displayName", user.DisplayName ?? user.UserName ?? string.Empty)
        };

        var expires = DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpiresInMinutes"]!));
        var jwt = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        var token = new JwtSecurityTokenHandler().WriteToken(jwt);

        var refreshToken = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        await _userManager.SetAuthenticationTokenAsync(user, "Bookea", "RefreshToken", refreshToken);

        return (token, refreshToken);
    }
}
