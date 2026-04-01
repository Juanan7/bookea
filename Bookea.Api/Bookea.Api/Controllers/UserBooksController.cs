using Bookea.Api.DTOs.UserBooks;
using Bookea.Api.Extensions;
using Bookea.Core.Enums;
using Bookea.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bookea.Api.Controllers;

[ApiController]
[Route("api/user-books")]
[Authorize]
public class UserBooksController : ControllerBase
{
    private readonly IUserBookService _userBookService;

    public UserBooksController(IUserBookService userBookService) => _userBookService = userBookService;

    [HttpGet]
    public async Task<IActionResult> GetMyBooks([FromQuery] byte? status,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var userId = User.GetUserId();
        var readingStatus = status.HasValue ? (ReadingStatus?)status.Value : null;
        var result = await _userBookService.GetByUserAsync(userId, readingStatus, page, pageSize);
        return Ok(result);
    }

    [HttpGet("{bookId:int}")]
    public async Task<IActionResult> Get(int bookId)
    {
        var entry = await _userBookService.GetAsync(User.GetUserId(), bookId);
        return entry == null ? NotFound() : Ok(entry);
    }

    [HttpPost]
    public async Task<IActionResult> Add([FromBody] AddUserBookRequestDto dto)
    {
        var entry = await _userBookService.AddAsync(User.GetUserId(), dto.BookId, (ReadingStatus)dto.Status);
        return CreatedAtAction(nameof(Get), new { bookId = entry.BookId }, entry);
    }

    [HttpPut("{bookId:int}")]
    public async Task<IActionResult> Update(int bookId, [FromBody] UpdateUserBookStatusDto dto)
    {
        var entry = await _userBookService.UpdateStatusAsync(
            User.GetUserId(), bookId, (ReadingStatus)dto.Status, dto.StartedAt, dto.FinishedAt);
        return Ok(entry);
    }

    [HttpDelete("{bookId:int}")]
    public async Task<IActionResult> Delete(int bookId)
    {
        await _userBookService.DeleteAsync(User.GetUserId(), bookId);
        return NoContent();
    }
}
