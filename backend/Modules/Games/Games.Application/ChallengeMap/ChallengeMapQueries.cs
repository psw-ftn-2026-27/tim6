using Games.Application.Challenges;
using Games.Application.GroupHunts;
using Games.Application.Quizzes;
using Games.Application.SocialChallenges;
using Games.Domain.Challenges;
using Games.Domain.GroupHunts;
using Games.Domain.Quizzes;
using Games.Domain.SocialChallenges;

namespace Games.Application.ChallengeMap;

public sealed class ChallengeMapQueries
{
    private readonly IQuizReadRepository _quizReadRepository;
    private readonly ISocialChallengeReadRepository _challengeReadRepository;
    private readonly IGroupHuntReadRepository _huntReadRepository;

    public ChallengeMapQueries(
        IQuizReadRepository quizReadRepository,
        ISocialChallengeReadRepository challengeReadRepository,
        IGroupHuntReadRepository huntReadRepository)
    {
        _quizReadRepository = quizReadRepository;
        _challengeReadRepository = challengeReadRepository;
        _huntReadRepository = huntReadRepository;
    }

    // The position is known only when both coordinates are given.
    public async Task<List<ChallengeOnMapDto>> GetChallengeMapAsync(Guid touristId, double? latitude, double? longitude)
    {
        var position = latitude is null || longitude is null ? null : new Location(latitude.Value, longitude.Value);
        var now = DateTime.UtcNow;

        var quizzes = await _quizReadRepository.GetPublishedForMapAsync(touristId);
        var socialChallenges = await _challengeReadRepository.GetPublishedForMapAsync(touristId);

        var quizzesOnMap = quizzes.Select(quiz =>
        {
            var location = ToLocation(quiz.Location);
            return new ChallengeOnMapDto(
                quiz.Id,
                ChallengeKind.Quiz,
                quiz.Name,
                quiz.Xp,
                quiz.Location,
                Quiz.ActivationRadius,
                quiz.IsSolved,
                position?.DistanceTo(location),
                Quiz.CanBeActivated(location, position, quiz.IsSolved));
        });
        var socialChallengesOnMap = socialChallenges.Select(challenge =>
        {
            var location = ToLocation(challenge.Location);
            var check = new ActivationCheck(
                location,
                challenge.RangeInMeters,
                new DailyTimeWindow(challenge.WindowStart, challenge.WindowEnd),
                challenge.IsSolved,
                position,
                now);
            return new ChallengeOnMapDto(
                challenge.Id,
                ChallengeKind.SocialChallenge,
                challenge.Name,
                challenge.Xp,
                challenge.Location,
                challenge.RangeInMeters,
                challenge.IsSolved,
                position?.DistanceTo(location),
                SocialChallenge.CanBeActivated(check));
        });

        var hunts = await _huntReadRepository.GetPublishedForMapAsync();
        var huntsOnMap = hunts.Select(hunt => ToGroupHuntOnMap(hunt, position));

        return quizzesOnMap.Concat(socialChallengesOnMap).Concat(huntsOnMap).ToList();
    }

    // A group hunt is placed at its meeting point. Until the waiting room exists, nobody can start
    // or solve one, so it is never solved and never activatable.
    private static ChallengeOnMapDto ToGroupHuntOnMap(GroupHuntOnMapDto hunt, Location? position)
    {
        return new ChallengeOnMapDto(
            hunt.Id,
            ChallengeKind.GroupHunt,
            hunt.Name,
            hunt.Xp,
            hunt.MeetingPoint,
            GroupHunt.ActivationRadius,
            false,
            position?.DistanceTo(ToLocation(hunt.MeetingPoint)),
            false);
    }

    private static Location ToLocation(LocationDto location)
    {
        return new Location(location.Latitude, location.Longitude);
    }
}
