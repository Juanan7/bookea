namespace Bookea.Core.Entities;

public class ReadingStats
{
    public string UserId { get; set; } = string.Empty;
    public int TotalBooksRead { get; set; }
    public int TotalPagesRead { get; set; }
    public int TotalReviews { get; set; }
    public decimal? AverageRating { get; set; }
    public int CurrentStreak { get; set; }
    public int LongestStreak { get; set; }
    public string? FavoriteGenre { get; set; }
    public int BooksThisYear { get; set; }
    public int BooksThisMonth { get; set; }
    public DateTime LastCalculatedAt { get; set; }
}
