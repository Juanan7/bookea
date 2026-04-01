using Bookea.Core.Entities;
using Bookea.Core.Models;

namespace Bookea.Core.Interfaces.Services;

public interface IExternalBookApiService
{
    Task<PagedResult<Book>> SearchAsync(string query, string? language, int page, int pageSize);
    Task<Book?> GetByExternalIdAsync(string externalId);
}
