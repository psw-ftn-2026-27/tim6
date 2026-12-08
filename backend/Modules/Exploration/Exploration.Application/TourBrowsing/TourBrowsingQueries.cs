using Exploration.Application.TourReviews;
using Exploration.Application.Tours;
using Identity.Contracts;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Exploration.Application.TourBrowsing;

public sealed class TourBrowsingQueries
{
    private readonly ITourReadRepository _tourReadRepository;
    private readonly ITourReviewReadRepository _tourReviewReadRepository;
    private readonly IIdentityApi _identityApi;

    public TourBrowsingQueries(
        ITourReadRepository tourReadRepository,
        ITourReviewReadRepository tourReviewReadRepository,
        IIdentityApi identityApi)
    {
        _tourReadRepository = tourReadRepository;
        _tourReviewReadRepository = tourReviewReadRepository;
        _identityApi = identityApi;
    }

    public Task<PageResult<TourDto>> GetPublishedAsync(int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        return _tourReadRepository.GetPublishedAsync(page, pageSize);
    }

    public async Task<TourPreviewDto> GetPreviewAsync(Guid tourId)
    {
        var preview = await _tourReadRepository.GetPublishedPreviewAsync(tourId);
        if (preview is null)
        {
            throw new NotFoundException($"Tour {tourId} does not exist.");
        }
        return preview;
    }

    public async Task<TourReviewSummaryDto> GetReviewSummaryAsync(Guid tourId)
    {
        await EnsurePublishedTourExistsAsync(tourId);

        return await _tourReviewReadRepository.GetSummaryAsync(tourId);
    }

    public async Task<PageResult<PublicTourReviewDto>> GetReviewsAsync(Guid tourId, TourReviewSort sort, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        await EnsurePublishedTourExistsAsync(tourId);

        var reviews = await _tourReviewReadRepository.GetByTourAsync(tourId, sort, page, pageSize);
        var users = await _identityApi.GetUsersByIdsAsync(reviews.Items.Select(review => review.TouristId));

        var items = reviews.Items
            .Select(review => review with
            {
                AuthorEmail = users.TryGetValue(review.TouristId, out var author) ? author.Email : null
            })
            .ToList();
        return new PageResult<PublicTourReviewDto>(items, reviews.TotalCount);
    }

    private async Task EnsurePublishedTourExistsAsync(Guid tourId)
    {
        if (!await _tourReadRepository.IsPublishedAsync(tourId))
        {
            throw new NotFoundException($"Tour {tourId} does not exist.");
        }
    }
}
