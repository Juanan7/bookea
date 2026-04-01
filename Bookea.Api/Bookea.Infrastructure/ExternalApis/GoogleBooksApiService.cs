using System.Text.Json;
using Bookea.Core.Entities;
using Bookea.Core.Interfaces.Services;
using Bookea.Core.Models;
using Bookea.Infrastructure.ExternalApis.Models;
using Microsoft.Extensions.Configuration;

namespace Bookea.Infrastructure.ExternalApis;

public class GoogleBooksApiService : IExternalBookApiService
{
    private readonly HttpClient _httpClient;
    private readonly string? _apiKey;

    public GoogleBooksApiService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["ExternalApis:GoogleBooks:ApiKey"];
    }

    public async Task<PagedResult<Book>> SearchAsync(string query, string? language, int page, int pageSize)
    {
        var startIndex = (page - 1) * pageSize;
        var url = $"volumes?q={Uri.EscapeDataString(query)}&startIndex={startIndex}&maxResults={pageSize}";
        if (!string.IsNullOrEmpty(language)) url += $"&langRestrict={language}";
        if (!string.IsNullOrEmpty(_apiKey)) url += $"&key={_apiKey}";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<GoogleBooksResponse>(content,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        var books = result?.Items?.Select(MapToBook).ToList() ?? [];

        return new PagedResult<Book>
        {
            Items = books,
            TotalCount = result?.TotalItems ?? 0,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<Book?> GetByExternalIdAsync(string externalId)
    {
        var url = $"volumes/{externalId}";
        if (!string.IsNullOrEmpty(_apiKey)) url += $"?key={_apiKey}";

        var response = await _httpClient.GetAsync(url);
        if (!response.IsSuccessStatusCode) return null;

        var content = await response.Content.ReadAsStringAsync();
        var item = JsonSerializer.Deserialize<GoogleBooksItem>(content,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return item == null ? null : MapToBook(item);
    }

    private static Book MapToBook(GoogleBooksItem item)
    {
        var info = item.VolumeInfo;
        var identifiers = info.IndustryIdentifiers ?? [];

        return new Book
        {
            ExternalId = item.Id,
            ExternalSource = "GoogleBooks",
            Title = info.Title,
            Subtitle = info.Subtitle,
            Authors = System.Text.Json.JsonSerializer.Serialize(info.Authors ?? []),
            Publisher = info.Publisher,
            PublishedDate = info.PublishedDate,
            Description = info.Description,
            PageCount = info.PageCount,
            Categories = System.Text.Json.JsonSerializer.Serialize(info.Categories ?? []),
            Language = info.Language,
            ThumbnailUrl = info.ImageLinks?.Thumbnail,
            Isbn10 = identifiers.FirstOrDefault(i => i.Type == "ISBN_10")?.Identifier,
            Isbn13 = identifiers.FirstOrDefault(i => i.Type == "ISBN_13")?.Identifier,
        };
    }
}
