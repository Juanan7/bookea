using Bookea.Core.Entities;
using Bookea.Core.Enums;
using Bookea.Core.Interfaces.Repositories;
using Bookea.Core.Interfaces.Services;

namespace Bookea.Application.Services;

public class RecommendationService : IRecommendationService
{
    private readonly IRecommendationRepository _recommendationRepository;
    private readonly IUserBookRepository _userBookRepository;
    private readonly IReviewRepository _reviewRepository;
    private readonly IExternalBookApiService _externalApi;
    private readonly IBookRepository _bookRepository;

    public RecommendationService(IRecommendationRepository recommendationRepository,
        IUserBookRepository userBookRepository, IReviewRepository reviewRepository,
        IExternalBookApiService externalApi, IBookRepository bookRepository)
    {
        _recommendationRepository = recommendationRepository;
        _userBookRepository = userBookRepository;
        _reviewRepository = reviewRepository;
        _externalApi = externalApi;
        _bookRepository = bookRepository;
    }

    public async Task<IEnumerable<Recommendation>> GetForUserAsync(string userId, int count = 20) =>
        await _recommendationRepository.GetByUserAsync(userId, count);

    public async Task RefreshAsync(string userId)
    {
        // Get user's highly-rated books (4-5 stars)
        var reviews = await _reviewRepository.GetByUserAsync(userId, 1, int.MaxValue);
        var highRatedReviews = reviews.Items.Where(r => r.Rating >= 4).ToList();

        var userBooks = await _userBookRepository.GetByUserAsync(userId, null, 1, int.MaxValue);
        var userBookIds = userBooks.Items.Select(b => b.BookId).ToHashSet();

        var recommendations = new List<Recommendation>();

        // Search for books based on categories from highly rated books
        foreach (var review in highRatedReviews.Take(5))
        {
            var book = await _bookRepository.GetByIdAsync(review.BookId);
            if (book?.Categories == null) continue;

            var searchResults = await _externalApi.SearchAsync(book.Categories, null, 1, 10);

            foreach (var candidate in searchResults.Items.Where(b => !userBookIds.Contains(b.Id)))
            {
                var id = await _bookRepository.UpsertAsync(candidate);
                if (userBookIds.Contains(id)) continue;

                recommendations.Add(new Recommendation
                {
                    UserId = userId,
                    BookId = id,
                    Score = (decimal)(review.Rating / 5.0),
                    Reason = book.Categories
                });
            }
        }

        var distinct = recommendations
            .GroupBy(r => r.BookId)
            .Select(g => g.OrderByDescending(r => r.Score).First())
            .Take(20)
            .ToList();

        await _recommendationRepository.ReplaceAsync(userId, distinct);
    }
}
