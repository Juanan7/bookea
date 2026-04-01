using Bookea.Core.Entities;
using Bookea.Core.Interfaces.Repositories;
using Bookea.Core.Interfaces.Services;
using Bookea.Core.Models;

namespace Bookea.Application.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviewRepository;
    private readonly IBookRepository _bookRepository;
    private readonly IBadgeService _badgeService;

    public ReviewService(IReviewRepository reviewRepository, IBookRepository bookRepository, IBadgeService badgeService)
    {
        _reviewRepository = reviewRepository;
        _bookRepository = bookRepository;
        _badgeService = badgeService;
    }

    public async Task<PagedResult<Review>> GetByBookAsync(int bookId, int page, int pageSize) =>
        await _reviewRepository.GetByBookAsync(bookId, page, pageSize);

    public async Task<PagedResult<Review>> GetByUserAsync(string userId, int page, int pageSize) =>
        await _reviewRepository.GetByUserAsync(userId, page, pageSize);

    public async Task<Review?> GetByIdAsync(int id) =>
        await _reviewRepository.GetByIdAsync(id);

    public async Task<Review> CreateAsync(string userId, int bookId, byte rating, string? body, bool spoiler)
    {
        var existing = await _reviewRepository.GetByUserAndBookAsync(userId, bookId);
        if (existing != null)
            throw new InvalidOperationException("You have already reviewed this book.");

        var review = new Review
        {
            UserId = userId,
            BookId = bookId,
            Rating = rating,
            Body = body,
            Spoiler = spoiler
        };

        review.Id = await _reviewRepository.AddAsync(review);
        await RefreshBookRatingAsync(bookId);
        await _badgeService.CheckAndAwardAsync(userId);
        return review;
    }

    public async Task<Review> UpdateAsync(string userId, int reviewId, byte rating, string? body, bool spoiler)
    {
        var review = await _reviewRepository.GetByIdAsync(reviewId)
            ?? throw new InvalidOperationException("Review not found.");

        if (review.UserId != userId)
            throw new UnauthorizedAccessException("Cannot edit another user's review.");

        review.Rating = rating;
        review.Body = body;
        review.Spoiler = spoiler;

        await _reviewRepository.UpdateAsync(review);
        await RefreshBookRatingAsync(review.BookId);
        return review;
    }

    public async Task DeleteAsync(string userId, int reviewId)
    {
        var review = await _reviewRepository.GetByIdAsync(reviewId)
            ?? throw new InvalidOperationException("Review not found.");

        if (review.UserId != userId)
            throw new UnauthorizedAccessException("Cannot delete another user's review.");

        await _reviewRepository.DeleteAsync(reviewId);
        await RefreshBookRatingAsync(review.BookId);
    }

    public async Task LikeAsync(string userId, int reviewId)
    {
        if (await _reviewRepository.HasLikedAsync(reviewId, userId))
            return;
        await _reviewRepository.AddLikeAsync(reviewId, userId);
    }

    public async Task UnlikeAsync(string userId, int reviewId)
    {
        if (!await _reviewRepository.HasLikedAsync(reviewId, userId))
            return;
        await _reviewRepository.RemoveLikeAsync(reviewId, userId);
    }

    private async Task RefreshBookRatingAsync(int bookId)
    {
        var (average, count) = await _reviewRepository.GetRatingStatsAsync(bookId);
        await _bookRepository.UpdateRatingAsync(bookId, average, count);
    }
}
