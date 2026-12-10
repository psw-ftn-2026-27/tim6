using Games.Application.ChallengeMap;
using Games.Application.Challenges;
using Games.Application.SocialChallengeAuthoring;
using Games.Application.SocialChallenges;
using Games.Application.SpotSuggestionReviewing;
using Games.Domain.Challenges;
using Microsoft.EntityFrameworkCore;

namespace Games.Infrastructure.Persistence.SocialChallenges;

internal sealed class SocialChallengeReadRepository : ISocialChallengeReadRepository
{
    private readonly GamesDbContext _dbContext;

    public SocialChallengeReadRepository(GamesDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<List<SocialChallengeDto>> GetAllAsync()
    {
        return _dbContext.SocialChallenges
            .OrderByDescending(challenge => challenge.CreatedAt)
            .ThenBy(challenge => challenge.Id)
            .Select(challenge => new SocialChallengeDto(
                challenge.Id,
                challenge.Name,
                challenge.Status,
                new DailyTimeWindowDto(challenge.TimeWindow.Start, challenge.TimeWindow.End),
                challenge.RequiredPeople,
                challenge.RangeInMeters,
                challenge.Xp,
                challenge.ExitMessage,
                challenge.Location == null
                    ? null
                    : new LocationDto(challenge.Location.Latitude, challenge.Location.Longitude),
                challenge.CreatedAt))
            .ToListAsync();
    }

    public Task<List<SocialChallengeOnMapDto>> GetPublishedForMapAsync(Guid touristId)
    {
        return _dbContext.SocialChallenges
            .Where(challenge => challenge.Status == ChallengeStatus.Published)
            .Select(challenge => new SocialChallengeOnMapDto(
                challenge.Id,
                challenge.Name,
                challenge.Xp,
                new LocationDto(challenge.Location!.Latitude, challenge.Location.Longitude),
                challenge.RangeInMeters,
                challenge.TimeWindow.Start,
                challenge.TimeWindow.End,
                _dbContext.ChallengeProgresses.Any(progress =>
                    progress.ChallengeId == challenge.Id && progress.TouristId == touristId && progress.SolvedAt != null)))
            .ToListAsync();
    }

    // Drafts included, so the administrator sees what is planned around a suggested spot.
    public Task<List<NearbyChallengeDto>> GetAroundAsync(Location location, double radiusInMeters)
    {
        var box = CoordinateBox.Around(location, radiusInMeters);

        return _dbContext.SocialChallenges
            .Where(challenge => challenge.Status != ChallengeStatus.Archived
                && challenge.Location != null
                && challenge.Location.Latitude >= box.MinLatitude
                && challenge.Location.Latitude <= box.MaxLatitude
                && challenge.Location.Longitude >= box.MinLongitude
                && challenge.Location.Longitude <= box.MaxLongitude)
            .Select(challenge => new NearbyChallengeDto(
                challenge.Id,
                ChallengeKind.SocialChallenge,
                challenge.Name,
                challenge.Status,
                new LocationDto(challenge.Location!.Latitude, challenge.Location.Longitude)))
            .ToListAsync();
    }
}
