using Bookea.Core.Entities;

namespace Bookea.Core.Interfaces.Repositories;

public interface IBadgeRepository
{
    Task<IEnumerable<Badge>> GetAllAsync();
    Task<IEnumerable<UserBadge>> GetByUserAsync(string userId);
    Task<bool> HasBadgeAsync(string userId, string badgeCode);
    Task AwardAsync(string userId, int badgeId);
    Task<Badge?> GetByCodeAsync(string code);
}
