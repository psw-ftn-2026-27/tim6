namespace Exploration.Contracts;

public interface IExplorationApi
{
    Task<Dictionary<Guid, List<CompletedTourSummary>>> GetCompletedToursByUsersAsync(IEnumerable<Guid> userIds);
    Task<Dictionary<Guid, List<CompletedTourSummary>>> GetCompletedToursByTagsAsync(IEnumerable<string> tags);
    Task<List<Guid>> GetPublishedTourIdsByAuthorAsync(Guid authorId);
    Task<Dictionary<Guid, TourCardSummary>> GetTourCardsAsync(IEnumerable<Guid> tourIds);
    Task<PublishedTourPage> SearchPublishedToursByNameAsync(string nameFragment, int page, int pageSize);
    Task<Dictionary<Guid, TourActivitySummary>> GetTourActivityByUsersAsync(Guid tourId, IEnumerable<Guid> userIds);
    Task<List<NearbyTour>> GetPublishedToursNearAsync(double latitude, double longitude, double radiusInKilometers);
    Task<Dictionary<Guid, TourSummary>> GetToursByIdsAsync(IEnumerable<Guid> tourIds);
}
