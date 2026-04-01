using Bookea.Api.Extensions;
using Bookea.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookea.Api.Controllers;

[ApiController]
[Route("api/follows")]
[Authorize]
public class FollowsController : ControllerBase
{
    private readonly IFollowService _followService;

    public FollowsController(IFollowService followService) => _followService = followService;

    [HttpGet("followers")]
    public async Task<IActionResult> GetFollowers([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _followService.GetFollowersAsync(User.GetUserId(), page, pageSize);
        return Ok(result);
    }

    [HttpGet("following")]
    public async Task<IActionResult> GetFollowing([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _followService.GetFollowingAsync(User.GetUserId(), page, pageSize);
        return Ok(result);
    }

    [HttpGet("{userId}/status")]
    public async Task<IActionResult> GetFollowStatus(string userId)
    {
        var isFollowing = await _followService.IsFollowingAsync(User.GetUserId(), userId);
        return Ok(new { isFollowing });
    }

    [HttpPost("{userId}")]
    public async Task<IActionResult> Follow(string userId)
    {
        await _followService.FollowAsync(User.GetUserId(), userId);
        return NoContent();
    }

    [HttpDelete("{userId}")]
    public async Task<IActionResult> Unfollow(string userId)
    {
        await _followService.UnfollowAsync(User.GetUserId(), userId);
        return NoContent();
    }
}
