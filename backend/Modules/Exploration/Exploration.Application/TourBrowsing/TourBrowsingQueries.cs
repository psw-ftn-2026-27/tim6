using Exploration.Application.TourReviews;
using Exploration.Application.Tours;
using Exploration.Domain.LocationSearches;
using Exploration.Domain.Tours;
using Identity.Contracts;
using Payment.Contracts;
using Shared.Domain;
using Shared.Domain.Exceptions;

namespace Exploration.Application.TourBrowsing;

public sealed class TourBrowsingQueries
{
    private const double KilometersPerDegree = 111.32;

    private readonly ITourReadRepository _tourReadRepository;
    private readonly ITourReviewReadRepository _tourReviewReadRepository;
    private readonly IIdentityApi _identityApi;
    private readonly IPaymentApi _paymentApi;

    public TourBrowsingQueries(
        ITourReadRepository tourReadRepository,
        ITourReviewReadRepository tourReviewReadRepository,
        IIdentityApi identityApi,
        IPaymentApi paymentApi)
    {
        _tourReadRepository = tourReadRepository;
        _tourReviewReadRepository = tourReviewReadRepository;
        _identityApi = identityApi;
        _paymentApi = paymentApi;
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

    public async Task<PageResult<TourNearLocationDto>> SearchByLocationAsync(LocationSearchDto search, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var center = new Location(search.Latitude, search.Longitude);
        var radius = new SearchRadius(search.RadiusKilometers);
        var filters = new SearchFilters(search.Difficulties, search.Tags, new PriceRange(search.MinPrice, search.MaxPrice));

        var latitudeDelta = radius.Kilometers / KilometersPerDegree;
        var longitudeDelta = radius.Kilometers / (KilometersPerDegree * Math.Max(Math.Cos(center.Latitude * Math.PI / 180), 0.01));
        var tours = await _tourReadRepository.GetPublishedLocationsAsync(
            center.Latitude - latitudeDelta, center.Latitude + latitudeDelta,
            center.Longitude - longitudeDelta, center.Longitude + longitudeDelta,
            filters.Difficulties, filters.Tags);
        var toursInCircle = tours
            .Select(tour => ToTourNearLocation(tour, center))
            .Where(tour => radius.Covers(tour.DistanceInMeters))
            .ToList();
        var prices = await _paymentApi.GetCurrentProductPricesAsync(toursInCircle.Select(tour => tour.Id));

        var results = toursInCircle
            .Select(tour => tour with { Price = prices.TryGetValue(tour.Id, out var price) ? price : null })
            .Where(tour => filters.PriceRange.Includes(tour.Price))
            .OrderBy(tour => tour.DistanceInMeters)
            .ToList();
        var items = results
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
        return new PageResult<TourNearLocationDto>(items, results.Count);
    }

    private static TourNearLocationDto ToTourNearLocation(PublishedTourLocationsDto tour, Location center)
    {
        var nearestKeyPoint = tour.KeyPointLocations
            .Select(location => new Location(location.Latitude, location.Longitude))
            .MinBy(center.DistanceTo)!;

        return new TourNearLocationDto(
            tour.Id,
            tour.Name,
            tour.Difficulty,
            tour.Tags,
            null,
            center.DistanceTo(nearestKeyPoint),
            new LocationDto(nearestKeyPoint.Latitude, nearestKeyPoint.Longitude));
    }

    private async Task EnsurePublishedTourExistsAsync(Guid tourId)
    {
        if (!await _tourReadRepository.IsPublishedAsync(tourId))
        {
            throw new NotFoundException($"Tour {tourId} does not exist.");
        }
    }
}
