using Bookea.Api.DTOs.Users;
using Bookea.Api.Extensions;
using Bookea.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookea.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService) => _userService = userService;

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetMe()
    {
        var user = await _userService.GetByIdAsync(User.GetUserId());
        return user == null ? NotFound() : Ok(MapToDto(user));
    }

    [Authorize]
    [HttpPut("me")]
    public async Task<IActionResult> UpdateMe([FromBody] UpdateProfileRequestDto dto)
    {
        await _userService.UpdateProfileAsync(
            User.GetUserId(), dto.DisplayName, dto.Bio, dto.AvatarUrl, dto.FavoriteGenres);
        return NoContent();
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetById(string userId)
    {
        var user = await _userService.GetByIdAsync(userId);
        return user == null ? NotFound() : Ok(MapToDto(user));
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        if (string.IsNullOrWhiteSpace(q)) return BadRequest(new { error = "Query is required." });
        var result = await _userService.SearchAsync(q, page, pageSize);
        return Ok(result);
    }

    private static UserProfileDto MapToDto(Bookea.Core.Entities.ApplicationUser u) => new()
    {
        Id = u.Id, UserName = u.UserName, DisplayName = u.DisplayName,
        Bio = u.Bio, AvatarUrl = u.AvatarUrl, FavoriteGenres = u.FavoriteGenres,
        Email = u.Email, CreatedAt = u.CreatedAt
    };
}
