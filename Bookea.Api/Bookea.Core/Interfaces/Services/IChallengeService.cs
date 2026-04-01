using Bookea.Core.Entities;

namespace Bookea.Core.Interfaces.Services;

public interface IChallengeService
{
    Task<IEnumerable<ReadingChallenge>> GetByUserAsync(string userId);
    Task<ReadingChallenge?> GetByYearAsync(string userId, int year);
    Task<ReadingChallenge> UpsertAsync(string userId, int year, int goalBooks);
    Task DeleteAsync(string userId, int year);
    Task<(int Goal, int Current, double Percentage)> GetProgressAsync(string userId, int year);
}
