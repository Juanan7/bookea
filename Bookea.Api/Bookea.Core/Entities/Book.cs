namespace Bookea.Core.Entities;

public class Book
{
    public int Id { get; set; }
    public string ExternalId { get; set; } = string.Empty;
    public string ExternalSource { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string Authors { get; set; } = string.Empty;
    public string? Publisher { get; set; }
    public string? PublishedDate { get; set; }
    public string? Description { get; set; }
    public int? PageCount { get; set; }
    public string? Categories { get; set; }
    public string? Language { get; set; }
    public string? ThumbnailUrl { get; set; }
    public string? Isbn10 { get; set; }
    public string? Isbn13 { get; set; }
    public decimal? AverageRating { get; set; }
    public int RatingsCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
