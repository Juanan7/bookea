using Bookea.Api.DTOs.Auth;
using Bookea.Api.Extensions;
using Bookea.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookea.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService) => _authService = authService;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
    {
        var (success, token, refreshToken, error) =
            await _authService.RegisterAsync(dto.Email, dto.UserName, dto.Password, dto.DisplayName);

        if (!success) return BadRequest(new { error });
        return Ok(new AuthResponseDto { Token = token!, RefreshToken = refreshToken! });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
    {
        var (success, token, refreshToken, error) =
            await _authService.LoginAsync(dto.Email, dto.Password);

        if (!success) return Unauthorized(new { error });
        return Ok(new AuthResponseDto { Token = token!, RefreshToken = refreshToken! });
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] string refreshToken)
    {
        var (success, token, newRefreshToken, error) =
            await _authService.RefreshTokenAsync(refreshToken);

        if (!success) return Unauthorized(new { error });
        return Ok(new AuthResponseDto { Token = token!, RefreshToken = newRefreshToken! });
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _authService.LogoutAsync(User.GetUserId());
        return NoContent();
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] string email)
    {
        await _authService.ForgotPasswordAsync(email);
        return Ok(new { message = "If the email exists, a reset link was sent." });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDto dto)
    {
        var success = await _authService.ResetPasswordAsync(dto.Email, dto.Token, dto.NewPassword);
        if (!success) return BadRequest(new { error = "Invalid token or email." });
        return Ok();
    }
}

public class ResetPasswordRequestDto
{
    public string Email { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
}
