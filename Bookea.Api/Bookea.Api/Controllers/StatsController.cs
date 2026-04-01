using Bookea.Api.Extensions;
using Bookea.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookea.Api.Controllers;

[ApiController]
[Route("api/stats")]
public class StatsController : ControllerBase
{
    private readonly IReadingStatsService _statsService;

    public StatsController(IReadingStatsService statsService) => _statsService = statsService;

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> GetMe() =>
        Ok(await _statsService.GetByUserAsync(User.GetUserId()));

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetByUser(string userId) =>
        Ok(await _statsService.GetByUserAsync(userId));

    [Authorize]
    [HttpGet("me/by-year")]
    public async Task<IActionResult> GetByYear()
    {
        var data = await _statsService.GetByYearAsync(User.GetUserId());
        return Ok(data.Select(x => new { year = x.Year, count = x.Count }));
    }

    [Authorize]
    [HttpGet("me/by-genre")]
    public async Task<IActionResult> GetByGenre()
    {
        var data = await _statsService.GetByGenreAsync(User.GetUserId());
        return Ok(data.Select(x => new { genre = x.Genre, count = x.Count }));
    }

    [Authorize]
    [HttpGet("me/by-month/{year:int}")]
    public async Task<IActionResult> GetByMonth(int year)
    {
        var data = await _statsService.GetByMonthAsync(User.GetUserId(), year);
        return Ok(data.Select(x => new { month = x.Month, count = x.Count }));
    }
}
