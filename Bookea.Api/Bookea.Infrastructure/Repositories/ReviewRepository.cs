using Bookea.Core.Entities;
using Bookea.Core.Interfaces.Repositories;
using Bookea.Core.Models;
using Bookea.Infrastructure.Data;
using Dapper;

namespace Bookea.Infrastructure.Repositories;

public class ReviewRepository : BaseRepository, IReviewRepository
{
    public ReviewRepository(IDbConnectionFactory factory) : base(factory) { }

    public async Task<Review?> GetByIdAsync(int id)
    {
        using var conn = OpenConnection();
        return await conn.QuerySingleOrDefaultAsync<Review>(
            "SELECT * FROM Bookea.Reviews WHERE Id = @Id", new { Id = id });
    }

    public async Task<Review?> GetByUserAndBookAsync(string userId, int bookId)
    {
        using var conn = OpenConnection();
        return await conn.QuerySingleOrDefaultAsync<Review>(
            "SELECT * FROM Bookea.Reviews WHERE UserId = @UserId AND BookId = @BookId",
            new { UserId = userId, BookId = bookId });
    }

    public async Task<PagedResult<Review>> GetByBookAsync(int bookId, int page, int pageSize)
    {
        using var conn = OpenConnection();
        var offset = (page - 1) * pageSize;
        using var multi = await conn.QueryMultipleAsync(@"
            SELECT COUNT(*) FROM Bookea.Reviews WHERE BookId = @BookId;
            SELECT * FROM Bookea.Reviews WHERE BookId = @BookId
            ORDER BY CreatedAt DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;",
            new { BookId = bookId, Offset = offset, PageSize = pageSize });

        return new PagedResult<Review>
        {
            TotalCount = await multi.ReadSingleAsync<int>(),
            Items = await multi.ReadAsync<Review>(),
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<PagedResult<Review>> GetByUserAsync(string userId, int page, int pageSize)
    {
        using var conn = OpenConnection();
        var offset = (page - 1) * pageSize;
        using var multi = await conn.QueryMultipleAsync(@"
            SELECT COUNT(*) FROM Bookea.Reviews WHERE UserId = @UserId;
            SELECT * FROM Bookea.Reviews WHERE UserId = @UserId
            ORDER BY CreatedAt DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;",
            new { UserId = userId, Offset = offset, PageSize = pageSize });

        return new PagedResult<Review>
        {
            TotalCount = await multi.ReadSingleAsync<int>(),
            Items = await multi.ReadAsync<Review>(),
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<int> AddAsync(Review review)
    {
        using var conn = OpenConnection();
        return await conn.ExecuteScalarAsync<int>(@"
            INSERT INTO Bookea.Reviews (UserId, BookId, Rating, Body, Spoiler)
            OUTPUT inserted.Id
            VALUES (@UserId, @BookId, @Rating, @Body, @Spoiler)", review);
    }

    public async Task UpdateAsync(Review review)
    {
        using var conn = OpenConnection();
        await conn.ExecuteAsync(@"
            UPDATE Bookea.Reviews
            SET Rating = @Rating, Body = @Body, Spoiler = @Spoiler, UpdatedAt = GETUTCDATE()
            WHERE Id = @Id AND UserId = @UserId", review);
    }

    public async Task DeleteAsync(int id)
    {
        using var conn = OpenConnection();
        await conn.ExecuteAsync("DELETE FROM Bookea.Reviews WHERE Id = @Id", new { Id = id });
    }

    public async Task<bool> HasLikedAsync(int reviewId, string userId)
    {
        using var conn = OpenConnection();
        return await conn.ExecuteScalarAsync<bool>(
            "SELECT CAST(COUNT(1) AS BIT) FROM Bookea.ReviewLikes WHERE ReviewId = @ReviewId AND UserId = @UserId",
            new { ReviewId = reviewId, UserId = userId });
    }

    public async Task AddLikeAsync(int reviewId, string userId)
    {
        using var conn = OpenConnection();
        await conn.ExecuteAsync(@"
            INSERT INTO Bookea.ReviewLikes (ReviewId, UserId) VALUES (@ReviewId, @UserId);
            UPDATE Bookea.Reviews SET LikesCount = LikesCount + 1 WHERE Id = @ReviewId;",
            new { ReviewId = reviewId, UserId = userId });
    }

    public async Task RemoveLikeAsync(int reviewId, string userId)
    {
        using var conn = OpenConnection();
        await conn.ExecuteAsync(@"
            DELETE FROM Bookea.ReviewLikes WHERE ReviewId = @ReviewId AND UserId = @UserId;
            UPDATE Bookea.Reviews SET LikesCount = LikesCount - 1 WHERE Id = @ReviewId;",
            new { ReviewId = reviewId, UserId = userId });
    }

    public async Task<(decimal Average, int Count)> GetRatingStatsAsync(int bookId)
    {
        using var conn = OpenConnection();
        var result = await conn.QuerySingleAsync<(decimal, int)>(
            "SELECT AVG(CAST(Rating AS DECIMAL(3,2))), COUNT(*) FROM Bookea.Reviews WHERE BookId = @BookId",
            new { BookId = bookId });
        return result;
    }
}
