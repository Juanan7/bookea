using Bookea.Api.DTOs.Books;
using Bookea.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Bookea.Api.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService) => _bookService = bookService;

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string q, [FromQuery] string? lang,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        if (string.IsNullOrWhiteSpace(q)) return BadRequest(new { error = "Query is required." });
        var result = await _bookService.SearchAsync(q, lang, page, pageSize);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var book = await _bookService.GetByIdAsync(id);
        return book == null ? NotFound() : Ok(MapToDto(book));
    }

    [HttpGet("external/{source}/{externalId}")]
    public async Task<IActionResult> GetExternal(string source, string externalId)
    {
        var book = await _bookService.GetOrFetchByExternalIdAsync(source, externalId);
        return book == null ? NotFound() : Ok(MapToDto(book));
    }

    [HttpGet("trending")]
    public async Task<IActionResult> Trending([FromQuery] int count = 20)
    {
        var books = await _bookService.GetTrendingAsync(count);
        return Ok(books.Select(MapToDto));
    }

    private static BookDto MapToDto(Bookea.Core.Entities.Book b) => new()
    {
        Id = b.Id, ExternalId = b.ExternalId, ExternalSource = b.ExternalSource,
        Title = b.Title, Subtitle = b.Subtitle, Authors = b.Authors,
        Publisher = b.Publisher, PublishedDate = b.PublishedDate,
        Description = b.Description, PageCount = b.PageCount,
        Categories = b.Categories, Language = b.Language,
        ThumbnailUrl = b.ThumbnailUrl, Isbn13 = b.Isbn13,
        AverageRating = b.AverageRating, RatingsCount = b.RatingsCount
    };
}
