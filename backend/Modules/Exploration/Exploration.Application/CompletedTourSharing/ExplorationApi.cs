using Exploration.Contracts;

namespace Exploration.Application.CompletedTourSharing;

public sealed class ExplorationApi : IExplorationApi
{
    private readonly CompletedTourSharingQueries _completedTourSharingQueries;

    public ExplorationApi(CompletedTourSharingQueries completedTourSharingQueries)
    {
        _completedTourSharingQueries = completedTourSharingQueries;
    }

    public Task<Dictionary<Guid, List<CompletedTourSummary>>> GetCompletedToursByUsersAsync(IEnumerable<Guid> userIds)
    {
        return _completedTourSharingQueries.GetCompletedToursByUsersAsync(userIds);
    }

    public Task<Dictionary<Guid, List<CompletedTourSummary>>> GetCompletedToursByTagsAsync(IEnumerable<string> tags)
    {
        return _completedTourSharingQueries.GetCompletedToursByTagsAsync(tags);
    }

    public Task<List<Guid>> GetPublishedTourIdsByAuthorAsync(Guid authorId)
    {
        return _completedTourSharingQueries.GetPublishedTourIdsByAuthorAsync(authorId);
    }

    public Task<Dictionary<Guid, TourCardSummary>> GetTourCardsAsync(IEnumerable<Guid> tourIds)
    {
        return _completedTourSharingQueries.GetTourCardsAsync(tourIds);
    }

    public Task<PublishedTourPage> SearchPublishedToursByNameAsync(string nameFragment, int page, int pageSize)
    {
        return _completedTourSharingQueries.SearchPublishedToursByNameAsync(nameFragment, page, pageSize);
    }

    public Task<Dictionary<Guid, TourActivitySummary>> GetTourActivityByUsersAsync(Guid tourId, IEnumerable<Guid> userIds)
    {
        return _completedTourSharingQueries.GetTourActivityByUsersAsync(tourId, userIds);
    }

    public Task<List<NearbyTour>> GetPublishedToursNearAsync(double latitude, double longitude, double radiusInKilometers)
    {
        return _completedTourSharingQueries.GetPublishedToursNearAsync(latitude, longitude, radiusInKilometers);
    }

    public Task<Dictionary<Guid, TourSummary>> GetToursByIdsAsync(IEnumerable<Guid> tourIds)
    {
        return _completedTourSharingQueries.GetToursByIdsAsync(tourIds);
    }
}
