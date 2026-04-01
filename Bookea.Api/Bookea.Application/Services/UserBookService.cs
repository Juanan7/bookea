using Bookea.Core.Entities;
using Bookea.Core.Enums;
using Bookea.Core.Interfaces.Repositories;
using Bookea.Core.Interfaces.Services;
using Bookea.Core.Models;

namespace Bookea.Application.Services;

public class UserBookService : IUserBookService
{
    private readonly IUserBookRepository _userBookRepository;
    private readonly IBadgeService _badgeService;

    public UserBookService(IUserBookRepository userBookRepository, IBadgeService badgeService)
    {
        _userBookRepository = userBookRepository;
        _badgeService = badgeService;
    }

    public async Task<PagedResult<UserBook>> GetByUserAsync(string userId, ReadingStatus? status, int page, int pageSize) =>
        await _userBookRepository.GetByUserAsync(userId, status, page, pageSize);

    public async Task<UserBook?> GetAsync(string userId, int bookId) =>
        await _userBookRepository.GetAsync(userId, bookId);

    public async Task<UserBook> AddAsync(string userId, int bookId, ReadingStatus status)
    {
        var userBook = new UserBook
        {
            UserId = userId,
            BookId = bookId,
            Status = status,
            StartedAt = status == ReadingStatus.CurrentlyReading ? DateTime.UtcNow : null,
            FinishedAt = status == ReadingStatus.Read ? DateTime.UtcNow : null
        };

        userBook.Id = await _userBookRepository.AddAsync(userBook);
        await _badgeService.CheckAndAwardAsync(userId);
        return userBook;
    }

    public async Task<UserBook> UpdateStatusAsync(string userId, int bookId, ReadingStatus status,
        DateTime? startedAt, DateTime? finishedAt)
    {
        var userBook = await _userBookRepository.GetAsync(userId, bookId)
            ?? throw new InvalidOperationException("Book not found in user's list.");

        userBook.Status = status;
        userBook.StartedAt = startedAt ?? (status == ReadingStatus.CurrentlyReading ? DateTime.UtcNow : userBook.StartedAt);
        userBook.FinishedAt = finishedAt ?? (status == ReadingStatus.Read ? DateTime.UtcNow : null);

        await _userBookRepository.UpdateAsync(userBook);

        if (status == ReadingStatus.Read)
            await _badgeService.CheckAndAwardAsync(userId);

        return userBook;
    }

    public async Task DeleteAsync(string userId, int bookId) =>
        await _userBookRepository.DeleteAsync(userId, bookId);
}
