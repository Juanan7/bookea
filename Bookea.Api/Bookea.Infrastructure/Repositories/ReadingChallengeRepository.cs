using Bookea.Core.Entities;
using Bookea.Core.Interfaces.Repositories;
using Bookea.Infrastructure.Data;
using Dapper;

namespace Bookea.Infrastructure.Repositories;

public class ReadingChallengeRepository : BaseRepository, IReadingChallengeRepository
{
    public ReadingChallengeRepository(IDbConnectionFactory factory) : base(factory) { }

    public async Task<ReadingChallenge?> GetByUserAndYearAsync(string userId, int year)
    {
        using var conn = OpenConnection();
        return await conn.QuerySingleOrDefaultAsync<ReadingChallenge>(
            "SELECT * FROM Bookea.ReadingChallenges WHERE UserId = @UserId AND Year = @Year",
            new { UserId = userId, Year = year });
    }

    public async Task<IEnumerable<ReadingChallenge>> GetByUserAsync(string userId)
    {
        using var conn = OpenConnection();
        return await conn.QueryAsync<ReadingChallenge>(
            "SELECT * FROM Bookea.ReadingChallenges WHERE UserId = @UserId ORDER BY Year DESC",
            new { UserId = userId });
    }

    public async Task<int> UpsertAsync(ReadingChallenge challenge)
    {
        using var conn = OpenConnection();
        return await conn.ExecuteScalarAsync<int>(@"
            MERGE Bookea.ReadingChallenges AS target
            USING (SELECT @UserId AS UserId, @Year AS Year) AS source
            ON target.UserId = source.UserId AND target.Year = source.Year
            WHEN MATCHED THEN
                UPDATE SET GoalBooks = @GoalBooks, UpdatedAt = GETUTCDATE()
            WHEN NOT MATCHED THEN
                INSERT (UserId, Year, GoalBooks) VALUES (@UserId, @Year, @GoalBooks)
            OUTPUT inserted.Id;", challenge);
    }

    public async Task DeleteAsync(string userId, int year)
    {
        using var conn = OpenConnection();
        await conn.ExecuteAsync(
            "DELETE FROM Bookea.ReadingChallenges WHERE UserId = @UserId AND Year = @Year",
            new { UserId = userId, Year = year });
    }
}
