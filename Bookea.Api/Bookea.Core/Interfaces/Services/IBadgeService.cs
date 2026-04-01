using Bookea.Core.Entities;

namespace Bookea.Core.Interfaces.Services;

public interface IBadgeService
{
    Task<IEnumerable<Badge>> GetAllAsync();
    Task<IEnumerable<UserBadge>> GetByUserAsync(string userId);
    Task CheckAndAwardAsync(string userId);
}
