using Bookea.Core.Entities;
using Bookea.Core.Models;

namespace Bookea.Core.Interfaces.Services;

public interface IBookService
{
    Task<PagedResult<Book>> SearchAsync(string query, string? language, int page, int pageSize);
    Task<Book?> GetByIdAsync(int id);
    Task<Book?> GetOrFetchByExternalIdAsync(string source, string externalId);
    Task<IEnumerable<Book>> GetTrendingAsync(int count = 20);
}
