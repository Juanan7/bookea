using Bookea.Api.DTOs.Challenges;
using Bookea.Api.Extensions;
using Bookea.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookea.Api.Controllers;

[ApiController]
[Route("api/challenges")]
[Authorize]
public class ChallengesController : ControllerBase
{
    private readonly IChallengeService _challengeService;

    public ChallengesController(IChallengeService challengeService) => _challengeService = challengeService;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var challenges = await _challengeService.GetByUserAsync(User.GetUserId());
        return Ok(challenges);
    }

    [HttpGet("{year:int}")]
    public async Task<IActionResult> GetByYear(int year)
    {
        var challenge = await _challengeService.GetByYearAsync(User.GetUserId(), year);
        return challenge == null ? NotFound() : Ok(challenge);
    }

    [HttpPost]
    public async Task<IActionResult> Upsert([FromBody] UpsertChallengeRequestDto dto)
    {
        var challenge = await _challengeService.UpsertAsync(User.GetUserId(), dto.Year, dto.GoalBooks);
        return Ok(challenge);
    }

    [HttpDelete("{year:int}")]
    public async Task<IActionResult> Delete(int year)
    {
        await _challengeService.DeleteAsync(User.GetUserId(), year);
        return NoContent();
    }

    [HttpGet("{year:int}/progress")]
    public async Task<IActionResult> GetProgress(int year)
    {
        var (goal, current, percentage) = await _challengeService.GetProgressAsync(User.GetUserId(), year);
        return Ok(new ReadingChallengeDto
        {
            Year = year, GoalBooks = goal, BooksRead = current, ProgressPercentage = percentage
        });
    }
}
