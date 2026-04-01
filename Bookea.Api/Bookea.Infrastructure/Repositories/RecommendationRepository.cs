using Bookea.Core.Entities;
using Bookea.Core.Interfaces.Repositories;
using Bookea.Infrastructure.Data;
using Dapper;

namespace Bookea.Infrastructure.Repositories;

public class RecommendationRepository : BaseRepository, IRecommendationRepository
{
    public RecommendationRepository(IDbConnectionFactory factory) : base(factory) { }

    public async Task<IEnumerable<Recommendation>> GetByUserAsync(string userId, int count)
    {
        using var conn = OpenConnection();
        return await conn.QueryAsync<Recommendation>(@"
            SELECT TOP (@Count) * FROM Bookea.Recommendations
            WHERE UserId = @UserId ORDER BY Score DESC",
            new { UserId = userId, Count = count });
    }

    public async Task ReplaceAsync(string userId, IEnumerable<Recommendation> recommendations)
    {
        using var conn = OpenConnection();
        await conn.ExecuteAsync(
            "DELETE FROM Bookea.Recommendations WHERE UserId = @UserId",
            new { UserId = userId });

        foreach (var rec in recommendations)
        {
            await conn.ExecuteAsync(@"
                INSERT INTO Bookea.Recommendations (UserId, BookId, Score, Reason)
                VALUES (@UserId, @BookId, @Score, @Reason)", rec);
        }
    }
}
