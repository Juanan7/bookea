using Bookea.Api.Extensions;
using Bookea.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookea.Api.Controllers;

[ApiController]
[Route("api/recommendations")]
[Authorize]
public class RecommendationsController : ControllerBase
{
    private readonly IRecommendationService _recommendationService;

    public RecommendationsController(IRecommendationService recommendationService) =>
        _recommendationService = recommendationService;

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] int count = 20) =>
        Ok(await _recommendationService.GetForUserAsync(User.GetUserId(), count));

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh()
    {
        await _recommendationService.RefreshAsync(User.GetUserId());
        return NoContent();
    }
}
