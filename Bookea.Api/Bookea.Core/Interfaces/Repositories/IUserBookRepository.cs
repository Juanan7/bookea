using Bookea.Core.Entities;
using Bookea.Core.Enums;
using Bookea.Core.Models;

namespace Bookea.Core.Interfaces.Repositories;

public interface IUserBookRepository
{
    Task<UserBook?> GetAsync(string userId, int bookId);
    Task<PagedResult<UserBook>> GetByUserAsync(string userId, ReadingStatus? status, int page, int pageSize);
    Task<int> AddAsync(UserBook userBook);
    Task UpdateAsync(UserBook userBook);
    Task DeleteAsync(string userId, int bookId);
    Task<int> CountReadByYearAsync(string userId, int year);
}
