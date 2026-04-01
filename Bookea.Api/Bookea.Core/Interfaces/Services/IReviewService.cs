using Bookea.Core.Entities;
using Bookea.Core.Models;

namespace Bookea.Core.Interfaces.Services;

public interface IReviewService
{
    Task<PagedResult<Review>> GetByBookAsync(int bookId, int page, int pageSize);
    Task<PagedResult<Review>> GetByUserAsync(string userId, int page, int pageSize);
    Task<Review?> GetByIdAsync(int id);
    Task<Review> CreateAsync(string userId, int bookId, byte rating, string? body, bool spoiler);
    Task<Review> UpdateAsync(string userId, int reviewId, byte rating, string? body, bool spoiler);
    Task DeleteAsync(string userId, int reviewId);
    Task LikeAsync(string userId, int reviewId);
    Task UnlikeAsync(string userId, int reviewId);
}
