using Exploration.Application.CompletedTourSharing;
using Exploration.Application.KeyPointAuthoring;
using Exploration.Application.TourBrowsing;
using Exploration.Domain.Tours;
using Shared.Domain;

namespace Exploration.Application.Tours;

public interface ITourReadRepository
{
    Task<List<TourDto>> GetByAuthorAsync(Guid authorId);
    Task<PageResult<TourDto>> GetPublishedAsync(int page, int pageSize);
    Task<TourKeyPointsDto?> GetKeyPointsAsync(Guid tourId, Guid authorId);
    Task<DemandZonePositionDto?> GetDemandZoneAsync(Guid tourId);
    Task<TourPreviewDto?> GetPublishedPreviewAsync(Guid tourId);
    Task<bool> IsPublishedAsync(Guid tourId);
    Task<List<Guid>> GetPublishedIdsByAuthorAsync(Guid authorId);
    Task<List<TourCardDto>> GetCardsAsync(List<Guid> tourIds);
    Task<PageResult<TourCardDto>> SearchPublishedByNameAsync(string nameFragment, int page, int pageSize);
    Task<List<TourStartDto>> GetPublishedStartingWithinAsync(double minLatitude, double maxLatitude, double minLongitude, double maxLongitude);
    Task<List<TourBasicsDto>> GetBasicsAsync(List<Guid> tourIds);
    Task<List<PublishedTourLocationsDto>> GetPublishedLocationsAsync(
        double minLatitude, double maxLatitude, double minLongitude, double maxLongitude,
        List<TourDifficulty> difficulties, List<string> tags);
}
