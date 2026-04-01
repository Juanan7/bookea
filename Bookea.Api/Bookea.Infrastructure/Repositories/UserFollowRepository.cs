using Bookea.Core.Entities;
using Bookea.Core.Interfaces.Repositories;
using Bookea.Core.Models;
using Bookea.Infrastructure.Data;
using Dapper;

namespace Bookea.Infrastructure.Repositories;

public class UserFollowRepository : BaseRepository, IUserFollowRepository
{
    public UserFollowRepository(IDbConnectionFactory factory) : base(factory) { }

    public async Task<bool> IsFollowingAsync(string followerId, string followeeId)
    {
        using var conn = OpenConnection();
        return await conn.ExecuteScalarAsync<bool>(
            "SELECT CAST(COUNT(1) AS BIT) FROM Bookea.UserFollows WHERE FollowerId = @FollowerId AND FolloweeId = @FolloweeId",
            new { FollowerId = followerId, FolloweeId = followeeId });
    }

    public async Task AddAsync(string followerId, string followeeId)
    {
        using var conn = OpenConnection();
        await conn.ExecuteAsync(
            "INSERT INTO Bookea.UserFollows (FollowerId, FolloweeId) VALUES (@FollowerId, @FolloweeId)",
            new { FollowerId = followerId, FolloweeId = followeeId });
    }

    public async Task RemoveAsync(string followerId, string followeeId)
    {
        using var conn = OpenConnection();
        await conn.ExecuteAsync(
            "DELETE FROM Bookea.UserFollows WHERE FollowerId = @FollowerId AND FolloweeId = @FolloweeId",
            new { FollowerId = followerId, FolloweeId = followeeId });
    }

    public async Task<PagedResult<UserFollow>> GetFollowersAsync(string userId, int page, int pageSize)
    {
        using var conn = OpenConnection();
        var offset = (page - 1) * pageSize;
        using var multi = await conn.QueryMultipleAsync(@"
            SELECT COUNT(*) FROM Bookea.UserFollows WHERE FolloweeId = @UserId;
            SELECT * FROM Bookea.UserFollows WHERE FolloweeId = @UserId
            ORDER BY CreatedAt DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;",
            new { UserId = userId, Offset = offset, PageSize = pageSize });

        return new PagedResult<UserFollow>
        {
            TotalCount = await multi.ReadSingleAsync<int>(),
            Items = await multi.ReadAsync<UserFollow>(),
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<PagedResult<UserFollow>> GetFollowingAsync(string userId, int page, int pageSize)
    {
        using var conn = OpenConnection();
        var offset = (page - 1) * pageSize;
        using var multi = await conn.QueryMultipleAsync(@"
            SELECT COUNT(*) FROM Bookea.UserFollows WHERE FollowerId = @UserId;
            SELECT * FROM Bookea.UserFollows WHERE FollowerId = @UserId
            ORDER BY CreatedAt DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;",
            new { UserId = userId, Offset = offset, PageSize = pageSize });

        return new PagedResult<UserFollow>
        {
            TotalCount = await multi.ReadSingleAsync<int>(),
            Items = await multi.ReadAsync<UserFollow>(),
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<(int Followers, int Following)> GetCountsAsync(string userId)
    {
        using var conn = OpenConnection();
        using var multi = await conn.QueryMultipleAsync(@"
            SELECT COUNT(*) FROM Bookea.UserFollows WHERE FolloweeId = @UserId;
            SELECT COUNT(*) FROM Bookea.UserFollows WHERE FollowerId = @UserId;",
            new { UserId = userId });

        return (await multi.ReadSingleAsync<int>(), await multi.ReadSingleAsync<int>());
    }
}
