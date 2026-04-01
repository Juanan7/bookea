using Bookea.Core.Entities;
using Bookea.Core.Models;

namespace Bookea.Core.Interfaces.Repositories;

public interface IReviewRepository
{
    Task<Review?> GetByIdAsync(int id);
    Task<Review?> GetByUserAndBookAsync(string userId, int bookId);
    Task<PagedResult<Review>> GetByBookAsync(int bookId, int page, int pageSize);
    Task<PagedResult<Review>> GetByUserAsync(string userId, int page, int pageSize);
    Task<int> AddAsync(Review review);
    Task UpdateAsync(Review review);
    Task DeleteAsync(int id);
    Task<bool> HasLikedAsync(int reviewId, string userId);
    Task AddLikeAsync(int reviewId, string userId);
    Task RemoveLikeAsync(int reviewId, string userId);
    Task<(decimal Average, int Count)> GetRatingStatsAsync(int bookId);
}
