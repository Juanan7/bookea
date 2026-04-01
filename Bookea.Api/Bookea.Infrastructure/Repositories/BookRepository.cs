using Bookea.Core.Entities;
using Bookea.Core.Interfaces.Repositories;
using Bookea.Core.Models;
using Bookea.Infrastructure.Data;
using Dapper;

namespace Bookea.Infrastructure.Repositories;

public class BookRepository : BaseRepository, IBookRepository
{
    public BookRepository(IDbConnectionFactory factory) : base(factory) { }

    public async Task<Book?> GetByIdAsync(int id)
    {
        using var conn = OpenConnection();
        return await conn.QuerySingleOrDefaultAsync<Book>(
            "SELECT * FROM Bookea.Books WHERE Id = @Id", new { Id = id });
    }

    public async Task<Book?> GetByExternalIdAsync(string externalId, string source)
    {
        using var conn = OpenConnection();
        return await conn.QuerySingleOrDefaultAsync<Book>(
            "SELECT * FROM Bookea.Books WHERE ExternalId = @ExternalId AND ExternalSource = @Source",
            new { ExternalId = externalId, Source = source });
    }

    public async Task<PagedResult<Book>> SearchAsync(string query, string? language, int page, int pageSize)
    {
        using var conn = OpenConnection();
        var offset = (page - 1) * pageSize;
        var langFilter = language != null ? "AND Language = @Language" : string.Empty;

        var sql = $@"
            SELECT COUNT(*) FROM Bookea.Books
            WHERE (Title LIKE @Query OR Authors LIKE @Query) {langFilter};

            SELECT * FROM Bookea.Books
            WHERE (Title LIKE @Query OR Authors LIKE @Query) {langFilter}
            ORDER BY RatingsCount DESC
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

        using var multi = await conn.QueryMultipleAsync(sql,
            new { Query = $"%{query}%", Language = language, Offset = offset, PageSize = pageSize });

        var total = await multi.ReadSingleAsync<int>();
        var items = await multi.ReadAsync<Book>();

        return new PagedResult<Book>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<IEnumerable<Book>> GetTrendingAsync(int count)
    {
        using var conn = OpenConnection();
        return await conn.QueryAsync<Book>(@"
            SELECT TOP (@Count) b.*
            FROM Bookea.Books b
            INNER JOIN Bookea.Reviews r ON r.BookId = b.Id
            WHERE r.CreatedAt >= DATEADD(DAY, -30, GETUTCDATE())
            GROUP BY b.Id, b.ExternalId, b.ExternalSource, b.Title, b.Subtitle,
                     b.Authors, b.Publisher, b.PublishedDate, b.Description,
                     b.PageCount, b.Categories, b.Language, b.ThumbnailUrl,
                     b.Isbn10, b.Isbn13, b.AverageRating, b.RatingsCount,
                     b.CreatedAt, b.UpdatedAt
            ORDER BY AVG(CAST(r.Rating AS FLOAT)) DESC, COUNT(r.Id) DESC",
            new { Count = count });
    }

    public async Task<int> UpsertAsync(Book book)
    {
        using var conn = OpenConnection();
        return await conn.ExecuteScalarAsync<int>(@"
            MERGE Bookea.Books AS target
            USING (SELECT @ExternalId AS ExternalId, @ExternalSource AS ExternalSource) AS source
            ON target.ExternalId = source.ExternalId AND target.ExternalSource = source.ExternalSource
            WHEN MATCHED THEN
                UPDATE SET Title = @Title, Subtitle = @Subtitle, Authors = @Authors,
                           Publisher = @Publisher, PublishedDate = @PublishedDate,
                           Description = @Description, PageCount = @PageCount,
                           Categories = @Categories, Language = @Language,
                           ThumbnailUrl = @ThumbnailUrl, Isbn10 = @Isbn10, Isbn13 = @Isbn13,
                           UpdatedAt = GETUTCDATE()
            WHEN NOT MATCHED THEN
                INSERT (ExternalId, ExternalSource, Title, Subtitle, Authors, Publisher,
                        PublishedDate, Description, PageCount, Categories, Language,
                        ThumbnailUrl, Isbn10, Isbn13)
                VALUES (@ExternalId, @ExternalSource, @Title, @Subtitle, @Authors, @Publisher,
                        @PublishedDate, @Description, @PageCount, @Categories, @Language,
                        @ThumbnailUrl, @Isbn10, @Isbn13)
            OUTPUT inserted.Id;", book);
    }

    public async Task UpdateRatingAsync(int bookId, decimal averageRating, int ratingsCount)
    {
        using var conn = OpenConnection();
        await conn.ExecuteAsync(
            "UPDATE Bookea.Books SET AverageRating = @AverageRating, RatingsCount = @RatingsCount, UpdatedAt = GETUTCDATE() WHERE Id = @Id",
            new { Id = bookId, AverageRating = averageRating, RatingsCount = ratingsCount });
    }
}
