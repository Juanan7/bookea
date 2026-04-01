using Bookea.Core.Entities;
using Bookea.Core.Interfaces.Repositories;
using Bookea.Core.Interfaces.Services;
using Bookea.Core.Models;

namespace Bookea.Application.Services;

public class FollowService : IFollowService
{
    private readonly IUserFollowRepository _followRepository;
    private readonly IBadgeService _badgeService;

    public FollowService(IUserFollowRepository followRepository, IBadgeService badgeService)
    {
        _followRepository = followRepository;
        _badgeService = badgeService;
    }

    public async Task FollowAsync(string followerId, string followeeId)
    {
        if (followerId == followeeId)
            throw new InvalidOperationException("Cannot follow yourself.");

        if (await _followRepository.IsFollowingAsync(followerId, followeeId))
            return;

        await _followRepository.AddAsync(followerId, followeeId);
        await _badgeService.CheckAndAwardAsync(followerId);
    }

    public async Task UnfollowAsync(string followerId, string followeeId) =>
        await _followRepository.RemoveAsync(followerId, followeeId);

    public async Task<bool> IsFollowingAsync(string followerId, string followeeId) =>
        await _followRepository.IsFollowingAsync(followerId, followeeId);

    public async Task<PagedResult<UserFollow>> GetFollowersAsync(string userId, int page, int pageSize) =>
        await _followRepository.GetFollowersAsync(userId, page, pageSize);

    public async Task<PagedResult<UserFollow>> GetFollowingAsync(string userId, int page, int pageSize) =>
        await _followRepository.GetFollowingAsync(userId, page, pageSize);
}
