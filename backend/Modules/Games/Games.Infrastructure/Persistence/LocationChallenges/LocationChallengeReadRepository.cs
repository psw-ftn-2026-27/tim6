using Games.Application.Challenges;
using Games.Application.LocationChallengeAuthoring;
using Games.Application.LocationChallengeSolving;
using Games.Application.LocationChallenges;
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
                challenge.CreatedAt))
            .ToListAsync();
    }

    // Published challenges with the explorer's state on each, without hidden point locations (P10).
    // A solved challenge stays in the list; its state comes from the explorer's progress, as for quizzes.
    // The search, the state and the order apply before the page is cut, so the total counts only the matches.
    public async Task<PageResult<AvailableLocationChallengeDto>> GetAvailableAsync(Guid explorerId, string? searchTerm,
        AvailableLocationChallengeState state, AvailableLocationChallengeSort sort, int page, int pageSize)
    {
        var available = _dbContext.LocationChallenges
            .Where(challenge => challenge.Status == ChallengeStatus.Published);
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim().ToLower();
            available = available.Where(challenge => challenge.Name.ToLower().Contains(term));
        }
        available = FilterByState(available, explorerId, state);

        var totalCount = await available.CountAsync();
        var items = await Order(available, sort)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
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
            AvailableLocationChallengeState.Available => challenges.Where(challenge =>
                !_dbContext.LocationChallengeAttempts.Any(attempt =>
                    attempt.LocationChallengeId == challenge.Id && attempt.ExplorerId == explorerId && attempt.CompletedAt == null)
                && !_dbContext.ChallengeProgresses.Any(progress =>
                    progress.ChallengeId == challenge.Id && progress.TouristId == explorerId && progress.SolvedAt != null)),
            AvailableLocationChallengeState.InProgress => challenges.Where(challenge =>
                _dbContext.LocationChallengeAttempts.Any(attempt =>
                    attempt.LocationChallengeId == challenge.Id && attempt.ExplorerId == explorerId && attempt.CompletedAt == null)
                && !_dbContext.ChallengeProgresses.Any(progress =>
                    progress.ChallengeId == challenge.Id && progress.TouristId == explorerId && progress.SolvedAt != null)),
            AvailableLocationChallengeState.Completed => challenges.Where(challenge =>
                _dbContext.ChallengeProgresses.Any(progress =>
                    progress.ChallengeId == challenge.Id && progress.TouristId == explorerId && progress.SolvedAt != null)),
            _ => challenges
        };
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
}
