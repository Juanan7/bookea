using Bookea.Core.Entities;
using Bookea.Core.Enums;
using Bookea.Core.Interfaces.Repositories;
using Bookea.Core.Interfaces.Services;

namespace Bookea.Application.Services;

public class ReadingStatsService : IReadingStatsService
{
    private readonly IReadingStatsRepository _statsRepository;
    private readonly IUserBookRepository _userBookRepository;
    private readonly IReviewRepository _reviewRepository;

    public ReadingStatsService(IReadingStatsRepository statsRepository,
        IUserBookRepository userBookRepository, IReviewRepository reviewRepository)
    {
        _statsRepository = statsRepository;
        _userBookRepository = userBookRepository;
        _reviewRepository = reviewRepository;
    }

    public async Task<ReadingStats> GetByUserAsync(string userId)
    {
        var stats = await _statsRepository.GetByUserAsync(userId);
        if (stats == null || stats.LastCalculatedAt < DateTime.UtcNow.AddHours(-1))
            await RecalculateAsync(userId);

        return (await _statsRepository.GetByUserAsync(userId))!;
    }

    public async Task<IEnumerable<(int Year, int Count)>> GetByYearAsync(string userId) =>
        await _statsRepository.GetByYearAsync(userId);

    public async Task<IEnumerable<(string Genre, int Count)>> GetByGenreAsync(string userId) =>
        await _statsRepository.GetByGenreAsync(userId);

    public async Task<IEnumerable<(int Month, int Count)>> GetByMonthAsync(string userId, int year) =>
        await _statsRepository.GetByMonthAsync(userId, year);

    public async Task RecalculateAsync(string userId)
    {
        var readBooks = await _userBookRepository.GetByUserAsync(userId, ReadingStatus.Read, 1, int.MaxValue);
        var reviews = await _reviewRepository.GetByUserAsync(userId, 1, int.MaxValue);
        var now = DateTime.UtcNow;

        var avgRating = reviews.TotalCount > 0
            ? (decimal)reviews.Items.Average(r => r.Rating)
            : (decimal?)null;

        var booksThisYear = await _userBookRepository.CountReadByYearAsync(userId, now.Year);
        var booksThisMonth = readBooks.Items.Count(b =>
            b.FinishedAt.HasValue &&
            b.FinishedAt.Value.Year == now.Year &&
            b.FinishedAt.Value.Month == now.Month);

        var stats = new ReadingStats
        {
            UserId = userId,
            TotalBooksRead = readBooks.TotalCount,
            TotalReviews = reviews.TotalCount,
            AverageRating = avgRating,
            BooksThisYear = booksThisYear,
            BooksThisMonth = booksThisMonth,
            LastCalculatedAt = now
        };

        await _statsRepository.UpsertAsync(stats);
    }
}
