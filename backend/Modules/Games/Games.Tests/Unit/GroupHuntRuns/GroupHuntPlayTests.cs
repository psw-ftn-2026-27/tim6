using FluentAssertions;
using Games.Domain.ChallengeProgresses;
using Games.Domain.Challenges;
using Games.Domain.CoinAccounts;
using Games.Domain.ExplorerExperiences;
using Games.Domain.GroupHuntRuns;
using Games.Domain.GroupHunts;
using Xunit;

namespace Games.Tests.Unit.GroupHuntRuns;

public class GroupHuntPlayTests
{
    private static readonly DateTime FormedAt = new(2026, 12, 11, 10, 0, 0, DateTimeKind.Utc);
    private static readonly Guid First = Guid.NewGuid();
    private static readonly Guid Second = Guid.NewGuid();
    private static readonly Location StationLocation = new(45.2561, 19.8432);
    private const int HuntXp = 100;

    private readonly GroupHuntPlay _play = new(new ExperienceAwarding());

    // All three stations are at the same place, so the members find them by arriving there.
    private static GroupHunt CreatePublishedHunt()
    {
        var hunt = new GroupHunt("Centar u grupi", "Potraga po trgovima.", "Ispred katedrale", 2, 2, HuntXp);
        hunt.PlaceAt(new Location(45.2553, 19.8449));
        for (var i = 0; i < 3; i++)
        {
            hunt.AddStation(new StationContent(StationLocation, 30, "/api/shared/images/stanica.jpg",
                [new Clue("Prvi trag.", null), new Clue("Drugi trag.", null)], new Clue("Pomoćni trag.", null)));
        }
        hunt.Publish();
        return hunt;
    }

    // The members find the first two stations, so the run waits only for the last one.
    private static GroupHuntRun CreateRunAtLastStation(GroupHunt hunt)
    {
        var run = new GroupHuntRun(hunt, [First, Second], FormedAt, new Random(7));
        for (var minute = 10; minute <= 20; minute += 10)
        {
            run.CheckIn(new CheckInRequest(First, StationLocation, FormedAt.AddMinutes(minute)), hunt, new Random(7));
            run.CheckIn(new CheckInRequest(Second, StationLocation, FormedAt.AddMinutes(minute + 1)), hunt, new Random(7));
        }
        run.CheckIn(new CheckInRequest(First, StationLocation, FormedAt.AddMinutes(30)), hunt, new Random(7));
        return run;
    }

    [Fact]
    public void Every_member_of_a_group_that_completes_the_hunt_solves_it_and_gets_its_xp_and_as_many_coins()
    {
        var hunt = CreatePublishedHunt();
        var run = CreateRunAtLastStation(hunt);
        ChallengeProgress[] progresses = [new(hunt.Id, First), new(hunt.Id, Second)];
        ExplorerExperience[] experiences = [new(First, 200), new(Second, 0)];
        CoinAccount[] accounts = [new(First, 200), new(Second, 0)];

        _play.CheckIn(run, hunt, progresses, experiences, accounts, new CheckInRequest(Second, StationLocation, FormedAt.AddMinutes(31)), new Random(7));

        progresses.Should().OnlyContain(progress => progress.IsSolved());
        experiences.Select(experience => experience.TotalXp).Should().Equal(200 + HuntXp, HuntXp);
        accounts.Select(account => account.Balance()).Should().Equal(200 + HuntXp, HuntXp);
    }

    [Fact]
    public void Member_who_already_solved_the_hunt_with_another_group_is_skipped_and_the_others_are_still_rewarded()
    {
        var hunt = CreatePublishedHunt();
        var run = CreateRunAtLastStation(hunt);
        var solvedEarlier = new ChallengeProgress(hunt.Id, First);
        new ExperienceAwarding().Award(solvedEarlier, new ExplorerExperience(First, 0),
            new CoinAccount(First, 0), hunt.Name, HuntXp, true, FormedAt);
        ChallengeProgress[] progresses = [solvedEarlier, new(hunt.Id, Second)];
        ExplorerExperience[] experiences = [new(First, 200), new(Second, 0)];
        CoinAccount[] accounts = [new(First, 200), new(Second, 0)];

        var result = _play.CheckIn(run, hunt, progresses, experiences, accounts, new CheckInRequest(Second, StationLocation, FormedAt.AddMinutes(31)), new Random(7));

        result.Should().Be(CheckInResult.HuntCompleted);
        solvedEarlier.SolvedAt.Should().Be(FormedAt);
        progresses[1].IsSolved().Should().BeTrue();
        experiences.Select(experience => experience.TotalXp).Should().Equal(200, HuntXp);
        accounts.Select(account => account.Balance()).Should().Equal(200, HuntXp);
    }

    [Fact]
    public void Nobody_gets_anything_while_the_hunt_is_not_completed()
    {
        var hunt = CreatePublishedHunt();
        var run = new GroupHuntRun(hunt, [First, Second], FormedAt, new Random(7));
        ChallengeProgress[] progresses = [new(hunt.Id, First), new(hunt.Id, Second)];
        ExplorerExperience[] experiences = [new(First, 200), new(Second, 0)];
        CoinAccount[] accounts = [new(First, 200), new(Second, 0)];
        run.CheckIn(new CheckInRequest(First, StationLocation, FormedAt.AddMinutes(10)), hunt, new Random(7));

        _play.CheckIn(run, hunt, progresses, experiences, accounts, new CheckInRequest(Second, StationLocation, FormedAt.AddMinutes(11)), new Random(7));

        progresses.Should().OnlyContain(progress => !progress.IsSolved());
        experiences.Select(experience => experience.TotalXp).Should().Equal(200, 0);
        accounts.Select(account => account.Balance()).Should().Equal(200, 0);
    }
}
