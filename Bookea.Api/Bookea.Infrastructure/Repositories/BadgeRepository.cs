using Bookea.Core.Entities;
using Bookea.Core.Interfaces.Repositories;
using Bookea.Infrastructure.Data;
using Dapper;

namespace Bookea.Infrastructure.Repositories;

public class BadgeRepository : BaseRepository, IBadgeRepository
{
    public BadgeRepository(IDbConnectionFactory factory) : base(factory) { }

    public async Task<IEnumerable<Badge>> GetAllAsync()
    {
        using var conn = OpenConnection();
        return await conn.QueryAsync<Badge>("SELECT * FROM Bookea.Badges ORDER BY Tier, Name");
    }

    public async Task<IEnumerable<UserBadge>> GetByUserAsync(string userId)
    {
        using var conn = OpenConnection();
        return await conn.QueryAsync<UserBadge>(
            "SELECT * FROM Bookea.UserBadges WHERE UserId = @UserId ORDER BY EarnedAt DESC",
            new { UserId = userId });
    }

    public async Task<bool> HasBadgeAsync(string userId, string badgeCode)
    {
        using var conn = OpenConnection();
        return await conn.ExecuteScalarAsync<bool>(@"
            SELECT CAST(COUNT(1) AS BIT)
            FROM Bookea.UserBadges ub
            INNER JOIN Bookea.Badges b ON b.Id = ub.BadgeId
            WHERE ub.UserId = @UserId AND b.Code = @BadgeCode",
            new { UserId = userId, BadgeCode = badgeCode });
    }

    public async Task AwardAsync(string userId, int badgeId)
    {
        using var conn = OpenConnection();
        await conn.ExecuteAsync(
            "INSERT INTO Bookea.UserBadges (UserId, BadgeId) VALUES (@UserId, @BadgeId)",
            new { UserId = userId, BadgeId = badgeId });
    }

    public async Task<Badge?> GetByCodeAsync(string code)
    {
        using var conn = OpenConnection();
        return await conn.QuerySingleOrDefaultAsync<Badge>(
            "SELECT * FROM Bookea.Badges WHERE Code = @Code", new { Code = code });
    }
}
