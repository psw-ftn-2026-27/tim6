using Games.Application.Challenges;
using Games.Application.GroupHunts;
using Games.Application.HuntWaitingRooms;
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
    private readonly IHuntWaitingRoomRepository _roomRepository;

    public ChallengeMapQueries(
        IQuizReadRepository quizReadRepository,
        ISocialChallengeReadRepository challengeReadRepository,
        IGroupHuntReadRepository huntReadRepository,
        IHuntWaitingRoomRepository roomRepository)
    {
        _quizReadRepository = quizReadRepository;
        _challengeReadRepository = challengeReadRepository;
        _huntReadRepository = huntReadRepository;
        _roomRepository = roomRepository;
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

        var huntsOnMap = await GetGroupHuntsOnMapAsync(touristId, position, now);

        return quizzesOnMap.Concat(socialChallengesOnMap).Concat(huntsOnMap).ToList();
    }

    // The waiting count and whether the explorer is counted come from the loaded rooms, so the rule
    // of two minutes exists only in the domain (P9). A hunt nobody joined has no room yet.
    private async Task<IEnumerable<ChallengeOnMapDto>> GetGroupHuntsOnMapAsync(Guid touristId, Location? position,
        DateTime now)
    {
        var hunts = await _huntReadRepository.GetPublishedForMapAsync();
        var rooms = await _roomRepository.GetByHuntIdsAsync(hunts.Select(hunt => hunt.Id).ToList());

        return hunts.Select(hunt =>
        {
            var room = rooms.FirstOrDefault(candidate => candidate.HuntId == hunt.Id);
            return ToGroupHuntOnMap(hunt, position, room?.CountWaiting(now) ?? 0, room?.IsCounted(touristId, now) ?? false);
        });
    }

    // A group hunt is placed at its meeting point and its waiting room is entered within the
    // activation radius; the server checks the other rules on joining. Until the game of the group
    // hunt exists, nobody completes one, so it is never solved.
    private static ChallengeOnMapDto ToGroupHuntOnMap(GroupHuntOnMapDto hunt, Location? position, int waitingCount,
        bool isWaiting)
    {
        var meetingPoint = ToLocation(hunt.MeetingPoint);
        return new ChallengeOnMapDto(
            hunt.Id,
            ChallengeKind.GroupHunt,
            hunt.Name,
            hunt.Xp,
            hunt.MeetingPoint,
            GroupHunt.ActivationRadius,
            false,
            position?.DistanceTo(meetingPoint),
            Challenge.IsWithinRadius(meetingPoint, GroupHunt.ActivationRadius, position),
            new GroupHuntOnMapSectionDto(hunt.Description, hunt.MeetingPointDescription, hunt.MinGroupSize,
                hunt.MaxGroupSize, waitingCount, isWaiting));
    }

    private static Location ToLocation(LocationDto location)
    {
        return new Location(location.Latitude, location.Longitude);
    }
}
