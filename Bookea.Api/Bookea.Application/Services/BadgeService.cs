using Bookea.Core.Entities;
using Bookea.Core.Interfaces.Repositories;
using Bookea.Core.Interfaces.Services;

namespace Bookea.Application.Services;

public class BadgeService : IBadgeService
{
    private readonly IBadgeRepository _badgeRepository;
    private readonly IUserBookRepository _userBookRepository;
    private readonly IReviewRepository _reviewRepository;
    private readonly IUserFollowRepository _followRepository;
    private readonly IReadingChallengeRepository _challengeRepository;

    public BadgeService(IBadgeRepository badgeRepository, IUserBookRepository userBookRepository,
        IReviewRepository reviewRepository, IUserFollowRepository followRepository,
        IReadingChallengeRepository challengeRepository)
    {
        _badgeRepository = badgeRepository;
        _userBookRepository = userBookRepository;
        _reviewRepository = reviewRepository;
        _followRepository = followRepository;
        _challengeRepository = challengeRepository;
    }

    public async Task<IEnumerable<Badge>> GetAllAsync() =>
        await _badgeRepository.GetAllAsync();

    public async Task<IEnumerable<UserBadge>> GetByUserAsync(string userId) =>
        await _badgeRepository.GetByUserAsync(userId);

    public async Task CheckAndAwardAsync(string userId)
    {
        var readBooks = await _userBookRepository.GetByUserAsync(userId, Core.Enums.ReadingStatus.Read, 1, int.MaxValue);
        var reviews = await _reviewRepository.GetByUserAsync(userId, 1, int.MaxValue);
        var follows = await _followRepository.GetFollowingAsync(userId, 1, int.MaxValue);
        var challenges = await _challengeRepository.GetByUserAsync(userId);

        var totalRead = readBooks.TotalCount;
        var totalReviews = reviews.TotalCount;
        var totalFollowing = follows.TotalCount;

        await TryAwardAsync(userId, "FIRST_CHALLENGE", challenges.Any());
        await TryAwardAsync(userId, "READ_5", totalRead >= 5);
        await TryAwardAsync(userId, "READ_10", totalRead >= 10);
        await TryAwardAsync(userId, "READ_25", totalRead >= 25);
        await TryAwardAsync(userId, "READ_50", totalRead >= 50);
        await TryAwardAsync(userId, "READ_100", totalRead >= 100);
        await TryAwardAsync(userId, "FIRST_REVIEW", totalReviews >= 1);
        await TryAwardAsync(userId, "REVIEWED_10", totalReviews >= 10);
        await TryAwardAsync(userId, "REVIEWED_25", totalReviews >= 25);
        await TryAwardAsync(userId, "FOLLOW_10", totalFollowing >= 10);

        var fiveStarCount = reviews.Items.Count(r => r.Rating == 5);
        await TryAwardAsync(userId, "FIVE_STAR_5", fiveStarCount >= 5);

        // Challenge completion
        var currentYear = DateTime.UtcNow.Year;
        var yearChallenge = challenges.FirstOrDefault(c => c.Year == currentYear);
        if (yearChallenge != null)
        {
            var booksThisYear = await _userBookRepository.CountReadByYearAsync(userId, currentYear);
            await TryAwardAsync(userId, "CHALLENGE_DONE", booksThisYear >= yearChallenge.GoalBooks);
        }
    }

    private async Task TryAwardAsync(string userId, string badgeCode, bool condition)
    {
        if (!condition) return;
        if (await _badgeRepository.HasBadgeAsync(userId, badgeCode)) return;

        var badge = await _badgeRepository.GetByCodeAsync(badgeCode);
        if (badge == null) return;

        await _badgeRepository.AwardAsync(userId, badge.Id);
    }
}
