using Bookea.Core.Entities;
using Bookea.Core.Interfaces.Repositories;
using Bookea.Core.Interfaces.Services;

namespace Bookea.Application.Services;

public class ChallengeService : IChallengeService
{
    private readonly IReadingChallengeRepository _challengeRepository;
    private readonly IUserBookRepository _userBookRepository;
    private readonly IBadgeService _badgeService;

    public ChallengeService(IReadingChallengeRepository challengeRepository,
        IUserBookRepository userBookRepository, IBadgeService badgeService)
    {
        _challengeRepository = challengeRepository;
        _userBookRepository = userBookRepository;
        _badgeService = badgeService;
    }

    public async Task<IEnumerable<ReadingChallenge>> GetByUserAsync(string userId) =>
        await _challengeRepository.GetByUserAsync(userId);

    public async Task<ReadingChallenge?> GetByYearAsync(string userId, int year) =>
        await _challengeRepository.GetByUserAndYearAsync(userId, year);

    public async Task<ReadingChallenge> UpsertAsync(string userId, int year, int goalBooks)
    {
        var challenge = new ReadingChallenge
        {
            UserId = userId,
            Year = (short)year,
            GoalBooks = goalBooks
        };

        challenge.Id = await _challengeRepository.UpsertAsync(challenge);
        await _badgeService.CheckAndAwardAsync(userId);
        return challenge;
    }

    public async Task DeleteAsync(string userId, int year) =>
        await _challengeRepository.DeleteAsync(userId, year);

    public async Task<(int Goal, int Current, double Percentage)> GetProgressAsync(string userId, int year)
    {
        var challenge = await _challengeRepository.GetByUserAndYearAsync(userId, year);
        if (challenge == null) return (0, 0, 0);

        var current = await _userBookRepository.CountReadByYearAsync(userId, year);
        var percentage = challenge.GoalBooks > 0
            ? Math.Min(100.0, (double)current / challenge.GoalBooks * 100)
            : 0;

        return (challenge.GoalBooks, current, percentage);
    }
}
