using Bookea.Api.Extensions;
using Bookea.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookea.Api.Controllers;

[ApiController]
[Route("api/badges")]
public class BadgesController : ControllerBase
{
    private readonly IBadgeService _badgeService;

    public BadgesController(IBadgeService badgeService) => _badgeService = badgeService;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _badgeService.GetAllAsync());

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUser(string userId) =>
        Ok(await _badgeService.GetByUserAsync(userId));

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetMine() =>
        Ok(await _badgeService.GetByUserAsync(User.GetUserId()));
}
