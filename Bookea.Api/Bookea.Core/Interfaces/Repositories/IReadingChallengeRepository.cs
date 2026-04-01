using Bookea.Core.Entities;

namespace Bookea.Core.Interfaces.Repositories;

public interface IReadingChallengeRepository
{
    Task<ReadingChallenge?> GetByUserAndYearAsync(string userId, int year);
    Task<IEnumerable<ReadingChallenge>> GetByUserAsync(string userId);
    Task<int> UpsertAsync(ReadingChallenge challenge);
    Task DeleteAsync(string userId, int year);
}
