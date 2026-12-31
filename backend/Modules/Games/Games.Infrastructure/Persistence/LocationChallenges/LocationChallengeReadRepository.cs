using Games.Application.Challenges;
using Games.Application.GamePlanning;
using Games.Application.LocationChallengeAuthoring;
using Games.Application.LocationChallengeSolving;
using Games.Application.LocationChallenges;
using Games.Application.SpotSuggestionReviewing;
using Games.Domain.Challenges;
using Games.Domain.LocationChallenges;
using Microsoft.EntityFrameworkCore;
using Shared.Domain;

namespace Games.Infrastructure.Persistence.LocationChallenges;

internal sealed class LocationChallengeReadRepository : ILocationChallengeReadRepository
{
    private readonly GamesDbContext _dbContext;

    public LocationChallengeReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<LocationChallengeDto>> GetAllAsync()
    {
        return _dbContext.LocationChallenges
            .AsNoTracking()
            .OrderByDescending(challenge => challenge.CreatedAt)
            .ThenBy(challenge => challenge.Id)
            .Select(challenge => new LocationChallengeDto(
                challenge.Id,
                challenge.Name,
                challenge.Xp,
                challenge.Status,
                challenge.HiddenPoints
                    .OrderBy(point => point.Id)
                    .Select(point => new HiddenPointDto(
                        point.Image,
                        new LocationDto(point.Location.Latitude, point.Location.Longitude)))
                    .ToList(),
                challenge.Location == null
                    ? null
                    : new LocationDto(challenge.Location.Latitude, challenge.Location.Longitude),
                challenge.CreatedAt,
                ThemeAndDurationDto.From(challenge.ThemeAndDuration)))
            .ToListAsync();
    }

    public Task<List<ChallengeForPlanDto>> GetPublishedForPlanAsync(Guid explorerId)
    {
        return _dbContext.LocationChallenges
            .Where(challenge => challenge.Status == ChallengeStatus.Published && challenge.ThemeAndDuration != null)
            .Select(challenge => new ChallengeForPlanDto(
                challenge.Id,
                ChallengeKind.LocationChallenge,
                challenge.Name,
                new LocationDto(challenge.Location!.Latitude, challenge.Location.Longitude),
                challenge.ThemeAndDuration!.Theme,
                challenge.ThemeAndDuration.DurationInMinutes,
                _dbContext.ChallengeProgresses.Any(progress =>
                    progress.ChallengeId == challenge.Id && progress.TouristId == explorerId && progress.SolvedAt != null)))
            .ToListAsync();
    }

    // Published challenges with the explorer's state on each, without hidden point locations (P10).
    // A solved challenge stays in the list; its state comes from the explorer's progress, as for quizzes.
    // The search, the state and the order apply before the page is cut, so the total counts only the matches.
    public async Task<PageResult<AvailableLocationChallengeDto>> GetAvailableAsync(Guid explorerId,
        AvailableLocationChallengeQuery query)
    {
        var available = _dbContext.LocationChallenges
            .Where(challenge => challenge.Status == ChallengeStatus.Published);
        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            var term = query.SearchTerm.Trim().ToLower();
            available = available.Where(challenge => challenge.Name.ToLower().Contains(term));
        }
        available = FilterByState(available, explorerId, query.State);

        var totalCount = await available.CountAsync();
        var items = await Order(available, query.Sort)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(challenge => new AvailableLocationChallengeDto(
                challenge.Id,
                challenge.Name,
                new LocationDto(challenge.Location!.Latitude, challenge.Location.Longitude),
                challenge.Xp,
                _dbContext.LocationChallengeAttempts.Any(attempt =>
                    attempt.LocationChallengeId == challenge.Id
                    && attempt.ExplorerId == explorerId
                    && attempt.CompletedAt == null),
                _dbContext.ChallengeProgresses.Any(progress =>
                    progress.ChallengeId == challenge.Id && progress.TouristId == explorerId && progress.SolvedAt != null),
                _dbContext.LocationChallengeAttempts
                    .Where(attempt => attempt.LocationChallengeId == challenge.Id && attempt.ExplorerId == explorerId)
                    .Select(attempt => attempt.RevealedHiddenPointIds.Count)
                    .FirstOrDefault(),
                challenge.HiddenPoints.Count))
            .ToListAsync();

        return new PageResult<AvailableLocationChallengeDto>(items, totalCount);
    }

    // The same states the list shows: solved is Completed, started and not solved is In progress,
    // and every other published challenge is Available (P3).
    private IQueryable<LocationChallenge> FilterByState(IQueryable<LocationChallenge> challenges, Guid explorerId,
        AvailableLocationChallengeState state)
    {
        return state switch
        {
            AvailableLocationChallengeState.Available => OnlyAvailable(challenges, explorerId),
            AvailableLocationChallengeState.InProgress => OnlyInProgress(challenges, explorerId),
            AvailableLocationChallengeState.Completed => OnlyCompleted(challenges, explorerId),
            _ => challenges
        };
    }

    private IQueryable<LocationChallenge> OnlyAvailable(IQueryable<LocationChallenge> challenges, Guid explorerId)
    {
        var started = IdsWithOpenAttempt(explorerId);
        var solved = IdsSolved(explorerId);
        return challenges.Where(challenge => !started.Contains(challenge.Id) && !solved.Contains(challenge.Id));
    }

    private IQueryable<LocationChallenge> OnlyInProgress(IQueryable<LocationChallenge> challenges, Guid explorerId)
    {
        var started = IdsWithOpenAttempt(explorerId);
        var solved = IdsSolved(explorerId);
        return challenges.Where(challenge => started.Contains(challenge.Id) && !solved.Contains(challenge.Id));
    }

    private IQueryable<LocationChallenge> OnlyCompleted(IQueryable<LocationChallenge> challenges, Guid explorerId)
    {
        var solved = IdsSolved(explorerId);
        return challenges.Where(challenge => solved.Contains(challenge.Id));
    }

    private IQueryable<Guid> IdsWithOpenAttempt(Guid explorerId)
    {
        return _dbContext.LocationChallengeAttempts
            .Where(attempt => attempt.ExplorerId == explorerId && attempt.CompletedAt == null)
            .Select(attempt => attempt.LocationChallengeId);
    }

    private IQueryable<Guid> IdsSolved(Guid explorerId)
    {
        return _dbContext.ChallengeProgresses
            .Where(progress => progress.TouristId == explorerId && progress.SolvedAt != null)
            .Select(progress => progress.ChallengeId);
    }

    private static IQueryable<LocationChallenge> Order(IQueryable<LocationChallenge> challenges,
        AvailableLocationChallengeSort sort)
    {
        return sort switch
        {
            AvailableLocationChallengeSort.HighestXp => challenges
                .OrderByDescending(challenge => challenge.Xp)
                .ThenBy(challenge => challenge.Name)
                .ThenBy(challenge => challenge.Id),
            _ => challenges
                .OrderBy(challenge => challenge.Name)
                .ThenBy(challenge => challenge.Id)
        };
    }

    public Task<int> SumPublishedXpAsync()
    {
        return _dbContext.LocationChallenges
            .Where(challenge => challenge.Status == ChallengeStatus.Published)
            .SumAsync(challenge => challenge.Xp);
    }

    // Drafts included, so the administrator sees what is planned around a suggested spot.
    public Task<List<NearbyChallengeDto>> GetAroundAsync(Location location, double radiusInMeters)
    {
        var box = CoordinateBox.Around(location, radiusInMeters);

        return _dbContext.LocationChallenges
            .NearbyWithin(box)
            .Select(challenge => new NearbyChallengeDto(
                challenge.Id,
                ChallengeKind.LocationChallenge,
                challenge.Name,
                challenge.Status,
                new LocationDto(challenge.Location!.Latitude, challenge.Location.Longitude)))
            .ToListAsync();
    }
}
