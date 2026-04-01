using Bookea.Core.Entities;
using Bookea.Core.Models;

namespace Bookea.Core.Interfaces.Repositories;

public interface IBookRepository
{
    Task<Book?> GetByIdAsync(int id);
    Task<Book?> GetByExternalIdAsync(string externalId, string source);
    Task<PagedResult<Book>> SearchAsync(string query, string? language, int page, int pageSize);
    Task<IEnumerable<Book>> GetTrendingAsync(int count);
    Task<int> UpsertAsync(Book book);
    Task UpdateRatingAsync(int bookId, decimal averageRating, int ratingsCount);
}
