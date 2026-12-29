using Exploration.Application.TourExecutions;
using Exploration.Application.Tours;
using Exploration.Contracts;
using Exploration.Domain.Tours;

namespace Exploration.Application.CompletedTourSharing;

public sealed class CompletedTourSharingQueries
{
    private const double KilometersPerDegree = 111.32;

    private readonly ITourExecutionReadRepository _executionReadRepository;
    private readonly ITourReadRepository _tourReadRepository;

    public CompletedTourSharingQueries(ITourExecutionReadRepository executionReadRepository, ITourReadRepository tourReadRepository)
    {
        _executionReadRepository = executionReadRepository;
        _tourReadRepository = tourReadRepository;
    }

    public async Task<Dictionary<Guid, List<CompletedTourSummary>>> GetCompletedToursByUsersAsync(IEnumerable<Guid> userIds)
    {
        var completedTours = await _executionReadRepository.GetCompletedToursByUsersAsync(userIds.ToList());

        return completedTours
            .GroupBy(completed => completed.TouristId)
            .ToDictionary(
                group => group.Key,
                group => group.Select(completed => new CompletedTourSummary(
                    completed.TourId, completed.Name, completed.Tags, completed.AuthorId, completed.CompletedAt)).ToList());
    }

    public async Task<Dictionary<Guid, List<CompletedTourSummary>>> GetCompletedToursByTagsAsync(IEnumerable<string> tags)
    {
        var userIds = await _executionReadRepository.GetUserIdsWithCompletedTourTaggedAsync(tags.ToList());
        return await GetCompletedToursByUsersAsync(userIds);
    }

    public Task<List<Guid>> GetPublishedTourIdsByAuthorAsync(Guid authorId)
    {
        return _tourReadRepository.GetPublishedIdsByAuthorAsync(authorId);
    }

    public async Task<Dictionary<Guid, TourCardSummary>> GetTourCardsAsync(IEnumerable<Guid> tourIds)
    {
        var cards = await _tourReadRepository.GetCardsAsync(tourIds.ToList());

        return cards.ToDictionary(card => card.TourId, ToSummary);
    }

    public async Task<PublishedTourPage> SearchPublishedToursByNameAsync(string nameFragment, int page, int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var found = await _tourReadRepository.SearchPublishedByNameAsync(nameFragment.Trim(), page, pageSize);

        return new PublishedTourPage(found.Items.Select(ToSummary).ToList(), found.TotalCount);
    }

    public async Task<Dictionary<Guid, TourActivitySummary>> GetTourActivityByUsersAsync(Guid tourId, IEnumerable<Guid> userIds)
    {
        var activities = await _executionReadRepository.GetActivityByUsersAsync(tourId, userIds.ToList());

        return activities.ToDictionary(
            activity => activity.TouristId,
            activity => new TourActivitySummary(activity.LastStartedAt, activity.LastCompletedAt));
    }

    public async Task<List<NearbyTour>> GetPublishedToursNearAsync(double latitude, double longitude, double radiusInKilometers)
    {
        var center = new Location(latitude, longitude);
        var latitudeDelta = radiusInKilometers / KilometersPerDegree;
        var longitudeDelta = radiusInKilometers / (KilometersPerDegree * Math.Max(Math.Cos(latitude * Math.PI / 180), 0.01));

        var candidates = await _tourReadRepository.GetPublishedStartingWithinAsync(
            latitude - latitudeDelta, latitude + latitudeDelta, longitude - longitudeDelta, longitude + longitudeDelta);

        return candidates
            .Where(tour => center.DistanceTo(new Location(tour.StartLatitude, tour.StartLongitude)) <= radiusInKilometers * 1000)
            .Select(tour => new NearbyTour(
                tour.TourId,
                tour.Name,
                tour.Difficulty.ToString(),
                tour.LengthInKilometers,
                tour.PublicKeyPoints
                    .Select(keyPoint => new NearbyTourKeyPoint(keyPoint.Name, keyPoint.Latitude, keyPoint.Longitude))
                    .ToList()))
            .ToList();
    }

    public async Task<Dictionary<Guid, TourSummary>> GetToursByIdsAsync(IEnumerable<Guid> tourIds)
    {
        var tours = await _tourReadRepository.GetBasicsAsync(tourIds.ToList());

        return tours.ToDictionary(
            tour => tour.TourId,
            tour => new TourSummary(
                tour.TourId,
                tour.Name,
                tour.Difficulty.ToString(),
                tour.LengthInKilometers,
                tour.FirstPublicKeyPoint?.Latitude,
                tour.FirstPublicKeyPoint?.Longitude));
    }

    private static TourCardSummary ToSummary(TourCardDto card)
    {
        return new TourCardSummary(card.TourId, card.Name, card.Description, card.IsPublished, card.UnpublishedAt);
    }
}
