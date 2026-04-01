using Bookea.Core.Entities;
using Bookea.Core.Enums;
using Bookea.Core.Models;

namespace Bookea.Core.Interfaces.Services;

public interface IUserBookService
{
    Task<PagedResult<UserBook>> GetByUserAsync(string userId, ReadingStatus? status, int page, int pageSize);
    Task<UserBook?> GetAsync(string userId, int bookId);
    Task<UserBook> AddAsync(string userId, int bookId, ReadingStatus status);
    Task<UserBook> UpdateStatusAsync(string userId, int bookId, ReadingStatus status, DateTime? startedAt, DateTime? finishedAt);
    Task DeleteAsync(string userId, int bookId);
}
