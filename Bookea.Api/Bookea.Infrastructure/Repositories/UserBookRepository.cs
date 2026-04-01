using Bookea.Core.Entities;
using Bookea.Core.Enums;
using Bookea.Core.Interfaces.Repositories;
using Bookea.Core.Models;
using Bookea.Infrastructure.Data;
using Dapper;

namespace Bookea.Infrastructure.Repositories;

public class UserBookRepository : BaseRepository, IUserBookRepository
{
    public UserBookRepository(IDbConnectionFactory factory) : base(factory) { }

    public async Task<UserBook?> GetAsync(string userId, int bookId)
    {
        using var conn = OpenConnection();
        return await conn.QuerySingleOrDefaultAsync<UserBook>(
            "SELECT * FROM Bookea.UserBooks WHERE UserId = @UserId AND BookId = @BookId",
            new { UserId = userId, BookId = bookId });
    }

    public async Task<PagedResult<UserBook>> GetByUserAsync(string userId, ReadingStatus? status, int page, int pageSize)
    {
        using var conn = OpenConnection();
        var offset = (page - 1) * pageSize;
        var statusFilter = status.HasValue ? "AND Status = @Status" : string.Empty;

        var sql = $@"
            SELECT COUNT(*) FROM Bookea.UserBooks WHERE UserId = @UserId {statusFilter};
            SELECT * FROM Bookea.UserBooks WHERE UserId = @UserId {statusFilter}
            ORDER BY UpdatedAt DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

        using var multi = await conn.QueryMultipleAsync(sql,
            new { UserId = userId, Status = (byte?)status, Offset = offset, PageSize = pageSize });

        return new PagedResult<UserBook>
        {
            TotalCount = await multi.ReadSingleAsync<int>(),
            Items = await multi.ReadAsync<UserBook>(),
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<int> AddAsync(UserBook userBook)
    {
        using var conn = OpenConnection();
        return await conn.ExecuteScalarAsync<int>(@"
            INSERT INTO Bookea.UserBooks (UserId, BookId, Status, StartedAt, FinishedAt)
            OUTPUT inserted.Id
            VALUES (@UserId, @BookId, @Status, @StartedAt, @FinishedAt)", userBook);
    }

    public async Task UpdateAsync(UserBook userBook)
    {
        using var conn = OpenConnection();
        await conn.ExecuteAsync(@"
            UPDATE Bookea.UserBooks
            SET Status = @Status, StartedAt = @StartedAt, FinishedAt = @FinishedAt, UpdatedAt = GETUTCDATE()
            WHERE UserId = @UserId AND BookId = @BookId", userBook);
    }

    public async Task DeleteAsync(string userId, int bookId)
    {
        using var conn = OpenConnection();
        await conn.ExecuteAsync(
            "DELETE FROM Bookea.UserBooks WHERE UserId = @UserId AND BookId = @BookId",
            new { UserId = userId, BookId = bookId });
    }

    public async Task<int> CountReadByYearAsync(string userId, int year)
    {
        using var conn = OpenConnection();
        return await conn.ExecuteScalarAsync<int>(@"
            SELECT COUNT(*) FROM Bookea.UserBooks
            WHERE UserId = @UserId AND Status = 3 AND YEAR(FinishedAt) = @Year",
            new { UserId = userId, Year = year });
    }
}
