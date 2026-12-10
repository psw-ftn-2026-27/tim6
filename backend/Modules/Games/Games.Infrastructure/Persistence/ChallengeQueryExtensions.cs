using Games.Domain.Challenges;

namespace Games.Infrastructure.Persistence;

internal static class ChallengeQueryExtensions
{
    // The challenges that are not archived and have a location inside the box. Only the filter is
    // shared: the projection to NearbyChallengeDto needs the challenge's Name, which each kind of
    // challenge declares itself and Challenge does not have, so every repository keeps its own Select.
    public static IQueryable<TChallenge> NearbyWithin<TChallenge>(this IQueryable<TChallenge> challenges,
        CoordinateBox box)
        where TChallenge : Challenge
    {
        return challenges.Where(challenge => challenge.Status != ChallengeStatus.Archived
            && challenge.Location != null
            && challenge.Location.Latitude >= box.MinLatitude
            && challenge.Location.Latitude <= box.MaxLatitude
            && challenge.Location.Longitude >= box.MinLongitude
            && challenge.Location.Longitude <= box.MaxLongitude);
    }
}
