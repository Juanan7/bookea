using Bookea.Core.Entities;

namespace Bookea.Core.Interfaces.Services;

public interface IRecommendationService
{
    Task<IEnumerable<Recommendation>> GetForUserAsync(string userId, int count = 20);
    Task RefreshAsync(string userId);
}
