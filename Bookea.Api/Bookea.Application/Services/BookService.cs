using Bookea.Core.Entities;
using Bookea.Core.Interfaces.Repositories;
using Bookea.Core.Interfaces.Services;
using Bookea.Core.Models;

namespace Bookea.Application.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IExternalBookApiService _externalApi;

    public BookService(IBookRepository bookRepository, IExternalBookApiService externalApi)
    {
        _bookRepository = bookRepository;
        _externalApi = externalApi;
    }

    public async Task<PagedResult<Book>> SearchAsync(string query, string? language, int page, int pageSize)
    {
        var externalResults = await _externalApi.SearchAsync(query, language, page, pageSize);

        foreach (var book in externalResults.Items)
            await _bookRepository.UpsertAsync(book);

        return externalResults;
    }

    public async Task<Book?> GetByIdAsync(int id) =>
        await _bookRepository.GetByIdAsync(id);

    public async Task<Book?> GetOrFetchByExternalIdAsync(string source, string externalId)
    {
        var existing = await _bookRepository.GetByExternalIdAsync(externalId, source);
        if (existing != null) return existing;

        var fetched = await _externalApi.GetByExternalIdAsync(externalId);
        if (fetched == null) return null;

        var id = await _bookRepository.UpsertAsync(fetched);
        fetched.Id = id;
        return fetched;
    }

    public async Task<IEnumerable<Book>> GetTrendingAsync(int count = 20) =>
        await _bookRepository.GetTrendingAsync(count);
}
