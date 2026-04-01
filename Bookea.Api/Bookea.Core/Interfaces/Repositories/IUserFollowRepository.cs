using Bookea.Core.Entities;
using Bookea.Core.Models;

namespace Bookea.Core.Interfaces.Repositories;

public interface IUserFollowRepository
{
    Task<bool> IsFollowingAsync(string followerId, string followeeId);
    Task AddAsync(string followerId, string followeeId);
    Task RemoveAsync(string followerId, string followeeId);
    Task<PagedResult<UserFollow>> GetFollowersAsync(string userId, int page, int pageSize);
    Task<PagedResult<UserFollow>> GetFollowingAsync(string userId, int page, int pageSize);
    Task<(int Followers, int Following)> GetCountsAsync(string userId);
}
