using Bookea.Api.DTOs.Reviews;
using Bookea.Api.Extensions;
using Bookea.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookea.Api.Controllers;

[ApiController]
[Route("api/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewsController(IReviewService reviewService) => _reviewService = reviewService;

    [HttpGet("book/{bookId:int}")]
    public async Task<IActionResult> GetByBook(int bookId,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _reviewService.GetByBookAsync(bookId, page, pageSize);
        return Ok(result);
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUser(string userId,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var result = await _reviewService.GetByUserAsync(userId, page, pageSize);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var review = await _reviewService.GetByIdAsync(id);
        return review == null ? NotFound() : Ok(review);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReviewRequestDto dto)
    {
        var review = await _reviewService.CreateAsync(
            User.GetUserId(), dto.BookId, dto.Rating, dto.Body, dto.Spoiler);
        return CreatedAtAction(nameof(GetById), new { id = review.Id }, review);
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateReviewRequestDto dto)
    {
        var review = await _reviewService.UpdateAsync(User.GetUserId(), id, dto.Rating, dto.Body, dto.Spoiler);
        return Ok(review);
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _reviewService.DeleteAsync(User.GetUserId(), id);
        return NoContent();
    }

    [Authorize]
    [HttpPost("{id:int}/like")]
    public async Task<IActionResult> Like(int id)
    {
        await _reviewService.LikeAsync(User.GetUserId(), id);
        return NoContent();
    }

    [Authorize]
    [HttpDelete("{id:int}/like")]
    public async Task<IActionResult> Unlike(int id)
    {
        await _reviewService.UnlikeAsync(User.GetUserId(), id);
        return NoContent();
    }
}
