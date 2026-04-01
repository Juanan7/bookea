using Bookea.Core.Entities;

namespace Bookea.Core.Interfaces.Repositories;

public interface IRecommendationRepository
{
    Task<IEnumerable<Recommendation>> GetByUserAsync(string userId, int count);
    Task ReplaceAsync(string userId, IEnumerable<Recommendation> recommendations);
}
