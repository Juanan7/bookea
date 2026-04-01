using Bookea.Core.Entities;
using Bookea.Core.Interfaces.Repositories;
using Bookea.Infrastructure.Data;
using Dapper;

namespace Bookea.Infrastructure.Repositories;

public class ReadingStatsRepository : BaseRepository, IReadingStatsRepository
{
    public ReadingStatsRepository(IDbConnectionFactory factory) : base(factory) { }

    public async Task<ReadingStats?> GetByUserAsync(string userId)
    {
        using var conn = OpenConnection();
        return await conn.QuerySingleOrDefaultAsync<ReadingStats>(
            "SELECT * FROM Bookea.ReadingStats WHERE UserId = @UserId",
            new { UserId = userId });
    }

    public async Task UpsertAsync(ReadingStats stats)
    {
        using var conn = OpenConnection();
        await conn.ExecuteAsync(@"
            MERGE Bookea.ReadingStats AS target
            USING (SELECT @UserId AS UserId) AS source ON target.UserId = source.UserId
            WHEN MATCHED THEN
                UPDATE SET TotalBooksRead = @TotalBooksRead, TotalPagesRead = @TotalPagesRead,
                           TotalReviews = @TotalReviews, AverageRating = @AverageRating,
                           CurrentStreak = @CurrentStreak, LongestStreak = @LongestStreak,
                           FavoriteGenre = @FavoriteGenre, BooksThisYear = @BooksThisYear,
                           BooksThisMonth = @BooksThisMonth, LastCalculatedAt = GETUTCDATE()
            WHEN NOT MATCHED THEN
                INSERT (UserId, TotalBooksRead, TotalPagesRead, TotalReviews, AverageRating,
                        CurrentStreak, LongestStreak, FavoriteGenre, BooksThisYear, BooksThisMonth)
                VALUES (@UserId, @TotalBooksRead, @TotalPagesRead, @TotalReviews, @AverageRating,
                        @CurrentStreak, @LongestStreak, @FavoriteGenre, @BooksThisYear, @BooksThisMonth);",
            stats);
    }

    public async Task<IEnumerable<(int Year, int Count)>> GetByYearAsync(string userId)
    {
        using var conn = OpenConnection();
        var result = await conn.QueryAsync(@"
            SELECT YEAR(FinishedAt) AS Year, COUNT(*) AS Count
            FROM Bookea.UserBooks
            WHERE UserId = @UserId AND Status = 3 AND FinishedAt IS NOT NULL
            GROUP BY YEAR(FinishedAt)
            ORDER BY Year DESC", new { UserId = userId });

        return result.Select(r => ((int)r.Year, (int)r.Count));
    }

    public async Task<IEnumerable<(string Genre, int Count)>> GetByGenreAsync(string userId)
    {
        using var conn = OpenConnection();
        var result = await conn.QueryAsync(@"
            SELECT b.Categories AS Genre, COUNT(*) AS Count
            FROM Bookea.UserBooks ub
            INNER JOIN Bookea.Books b ON b.Id = ub.BookId
            WHERE ub.UserId = @UserId AND ub.Status = 3 AND b.Categories IS NOT NULL
            GROUP BY b.Categories
            ORDER BY Count DESC", new { UserId = userId });

        return result.Select(r => ((string)r.Genre, (int)r.Count));
    }

    public async Task<IEnumerable<(int Month, int Count)>> GetByMonthAsync(string userId, int year)
    {
        using var conn = OpenConnection();
        var result = await conn.QueryAsync(@"
            SELECT MONTH(FinishedAt) AS Month, COUNT(*) AS Count
            FROM Bookea.UserBooks
            WHERE UserId = @UserId AND Status = 3
              AND YEAR(FinishedAt) = @Year AND FinishedAt IS NOT NULL
            GROUP BY MONTH(FinishedAt)
            ORDER BY Month", new { UserId = userId, Year = year });

        return result.Select(r => ((int)r.Month, (int)r.Count));
    }
}
