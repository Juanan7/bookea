using Bookea.Core.Entities;
using Bookea.Core.Models;

namespace Bookea.Core.Interfaces.Services;

public interface IFollowService
{
    Task FollowAsync(string followerId, string followeeId);
    Task UnfollowAsync(string followerId, string followeeId);
    Task<bool> IsFollowingAsync(string followerId, string followeeId);
    Task<PagedResult<UserFollow>> GetFollowersAsync(string userId, int page, int pageSize);
    Task<PagedResult<UserFollow>> GetFollowingAsync(string userId, int page, int pageSize);
}
