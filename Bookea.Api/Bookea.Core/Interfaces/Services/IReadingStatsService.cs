using Bookea.Core.Entities;

namespace Bookea.Core.Interfaces.Services;

public interface IReadingStatsService
{
    Task<ReadingStats> GetByUserAsync(string userId);
    Task<IEnumerable<(int Year, int Count)>> GetByYearAsync(string userId);
    Task<IEnumerable<(string Genre, int Count)>> GetByGenreAsync(string userId);
    Task<IEnumerable<(int Month, int Count)>> GetByMonthAsync(string userId, int year);
    Task RecalculateAsync(string userId);
}
