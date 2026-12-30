using Exploration.Application.CompletedTourSharing;
using Exploration.Application.KeyPointAuthoring;
using Exploration.Application.TourBrowsing;
using Exploration.Application.Tours;
using Exploration.Domain.Tours;
using Microsoft.EntityFrameworkCore;
using Shared.Domain;

namespace Exploration.Infrastructure.Persistence.Tours;

internal sealed class TourReadRepository : ITourReadRepository
{
    private readonly ExplorationDbContext _dbContext;

    public TourReadRepository(ExplorationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<TourDto>> GetByAuthorAsync(Guid authorId)
    {
        return ProjectToDtos(_dbContext.Tours.Where(tour => tour.AuthorId == authorId)).ToListAsync();
    }

    public async Task<PageResult<TourDto>> GetPublishedAsync(int page, int pageSize)
    {
        var published = _dbContext.Tours
            .Where(tour => tour.Status == TourStatus.Published)
            .OrderByDescending(tour => tour.PublishedAt);

        var totalCount = await published.CountAsync();
        var items = await ProjectToDtos(published)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PageResult<TourDto>(items, totalCount);
    }

    public Task<List<Guid>> GetPublishedIdsByAuthorAsync(Guid authorId)
    {
        return _dbContext.Tours
            .Where(tour => tour.AuthorId == authorId && tour.Status == TourStatus.Published)
            .OrderByDescending(tour => tour.PublishedAt)
            .Select(tour => tour.Id)
            .ToListAsync();
    }

    public Task<List<TourCardDto>> GetCardsAsync(List<Guid> tourIds)
    {
        return ProjectToCards(_dbContext.Tours.Where(tour => tourIds.Contains(tour.Id))).ToListAsync();
    }

    public async Task<PageResult<TourCardDto>> SearchPublishedByNameAsync(string nameFragment, int page, int pageSize)
    {
        var lowerFragment = nameFragment.ToLower();
        var found = _dbContext.Tours
            .Where(tour => tour.Status == TourStatus.Published && tour.Name.ToLower().Contains(lowerFragment))
            .OrderBy(tour => tour.Name);

        var totalCount = await found.CountAsync();
        var items = await ProjectToCards(found)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PageResult<TourCardDto>(items, totalCount);
    }

    public Task<List<TourStartDto>> GetPublishedStartingWithinAsync(double minLatitude, double maxLatitude, double minLongitude, double maxLongitude)
    {
        return _dbContext.Tours
            .Where(tour => tour.Status == TourStatus.Published && tour.KeyPoints.Any())
            .Select(tour => new
            {
                Tour = tour,
                Start = tour.KeyPoints.OrderBy(keyPoint => keyPoint.Order).First().Location
            })
            .Where(candidate => candidate.Start.Latitude >= minLatitude && candidate.Start.Latitude <= maxLatitude
                && candidate.Start.Longitude >= minLongitude && candidate.Start.Longitude <= maxLongitude)
            .Select(candidate => new TourStartDto(
                candidate.Tour.Id,
                candidate.Tour.Name,
                candidate.Tour.Difficulty,
                candidate.Tour.Length.Kilometers,
                candidate.Start.Latitude,
                candidate.Start.Longitude,
                candidate.Tour.KeyPoints
                    .Where(keyPoint => keyPoint.IsVisibleWithoutPurchase)
                    .OrderBy(keyPoint => keyPoint.Order)
                    .Select(keyPoint => new PublicKeyPointDto(keyPoint.Name, keyPoint.Location.Latitude, keyPoint.Location.Longitude))
                    .ToList()))
            .ToListAsync();
    }

    public Task<List<TourBasicsDto>> GetBasicsAsync(List<Guid> tourIds)
    {
        return _dbContext.Tours
            .Where(tour => tourIds.Contains(tour.Id))
            .Select(tour => new TourBasicsDto(
                tour.Id,
                tour.Name,
                tour.Difficulty,
                tour.Length.Kilometers,
                tour.KeyPoints
                    .Where(keyPoint => keyPoint.IsVisibleWithoutPurchase)
                    .OrderBy(keyPoint => keyPoint.Order)
                    .Select(keyPoint => new PublicKeyPointDto(keyPoint.Name, keyPoint.Location.Latitude, keyPoint.Location.Longitude))
                    .FirstOrDefault()))
            .ToListAsync();
    }

    public Task<List<PublishedTourLocationsDto>> GetPublishedLocationsAsync(
        double minLatitude, double maxLatitude, double minLongitude, double maxLongitude,
        List<TourDifficulty> difficulties, List<string> tags)
    {
        var published = _dbContext.Tours.Where(tour => tour.Status == TourStatus.Published
            && tour.KeyPoints.Any(keyPoint =>
                keyPoint.Location.Latitude >= minLatitude && keyPoint.Location.Latitude <= maxLatitude
                && keyPoint.Location.Longitude >= minLongitude && keyPoint.Location.Longitude <= maxLongitude));
        if (difficulties.Count > 0)
        {
            published = published.Where(tour => difficulties.Contains(tour.Difficulty));
        }
        if (tags.Count > 0)
        {
            var requestedTags = tags.Select(tag => tag.Trim().ToLower()).ToList();
            published = published.Where(tour => tour.Tags.Any(tourTag => requestedTags.Contains(tourTag.Trim().ToLower())));
        }

        return published
            .Select(tour => new PublishedTourLocationsDto(
                tour.Id,
                tour.Name,
                tour.Difficulty,
                tour.Tags,
                tour.KeyPoints
                    .Select(keyPoint => new LocationDto(keyPoint.Location.Latitude, keyPoint.Location.Longitude))
                    .ToList()))
            .ToListAsync();
    }

    public Task<TourKeyPointsDto?> GetKeyPointsAsync(Guid tourId, Guid authorId)
    {
        return _dbContext.Tours
            .Where(tour => tour.Id == tourId && tour.AuthorId == authorId)
            .Select(tour => new TourKeyPointsDto(
                tour.Status,
                tour.KeyPoints
                    .OrderBy(keyPoint => keyPoint.Order)
                    .Select(keyPoint => new KeyPointDto(
                        keyPoint.Id,
                        keyPoint.Order,
                        keyPoint.Name,
                        keyPoint.Description,
                        keyPoint.Image,
                        keyPoint.Secret,
                        new LocationDto(keyPoint.Location.Latitude, keyPoint.Location.Longitude),
                        keyPoint.IsVisibleWithoutPurchase))
                    .ToList(),
                tour.Length.Kilometers,
                tour.QuestionnaireId,
                null))
            .FirstOrDefaultAsync();
    }

    public Task<DemandZonePositionDto?> GetDemandZoneAsync(Guid tourId)
    {
        return _dbContext.Tours
            .Where(tour => tour.Id == tourId && tour.DemandZone != null)
            .Select(tour => new DemandZonePositionDto(tour.DemandZone!.Row, tour.DemandZone.Column))
            .FirstOrDefaultAsync();
    }

    public Task<TourPreviewDto?> GetPublishedPreviewAsync(Guid tourId)
    {
        return _dbContext.Tours
            .Where(tour => tour.Id == tourId && tour.Status == TourStatus.Published)
            .Select(tour => new TourPreviewDto(
                tour.Id,
                tour.Name,
                tour.Description,
                tour.Difficulty,
                tour.Tags,
                new RecommendedGroupSizeDto(tour.RecommendedGroupSize.Min, tour.RecommendedGroupSize.Max),
                tour.Length.Kilometers,
                tour.TransportTimes
                    .Select(time => new TransportTimeDto(time.Transport, time.Minutes))
                    .ToList(),
                tour.KeyPoints
                    .Where(keyPoint => keyPoint.IsVisibleWithoutPurchase)
                    .OrderBy(keyPoint => keyPoint.Order)
                    .Select(keyPoint => new KeyPointPreviewDto(
                        keyPoint.Id,
                        keyPoint.Name,
                        keyPoint.Description,
                        keyPoint.Image,
                        new LocationDto(keyPoint.Location.Latitude, keyPoint.Location.Longitude)))
                    .ToList()))
            .FirstOrDefaultAsync();
    }

    public Task<bool> IsPublishedAsync(Guid tourId)
    {
        return _dbContext.Tours.AnyAsync(tour => tour.Id == tourId && tour.Status == TourStatus.Published);
    }

    private static IQueryable<TourDto> ProjectToDtos(IQueryable<Tour> tours)
    {
        return tours
            .Select(tour => new TourDto(
                tour.Id,
                tour.AuthorId,
                tour.Name,
                tour.Description,
                tour.Difficulty,
                tour.Tags,
                tour.Status,
                tour.PublishedAt,
                tour.ArchivedAt,
                tour.TransportTimes
                    .Select(time => new TransportTimeDto(time.Transport, time.Minutes))
                    .ToList(),
                new RecommendedGroupSizeDto(tour.RecommendedGroupSize.Min, tour.RecommendedGroupSize.Max)));
    }

    private static IQueryable<TourCardDto> ProjectToCards(IQueryable<Tour> tours)
    {
        return tours.Select(tour => new TourCardDto(
            tour.Id,
            tour.Name,
            tour.Description,
            tour.Status == TourStatus.Published,
            tour.ArchivedAt));
    }
}
