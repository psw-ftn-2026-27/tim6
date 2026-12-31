using FluentAssertions;
using Games.Domain.Challenges;
using Games.Domain.GroupHuntRuns;
using Games.Domain.GroupHunts;
using Games.Domain.TeamOffers;
using Games.Domain.Teams;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.TeamOffers;

public class TeamOfferTests
{
    private static readonly DateTime FormedAt = new(2026, 12, 31, 10, 0, 0, DateTimeKind.Utc);
    private static readonly Guid Luka = Guid.NewGuid();
    private static readonly Guid Mila = Guid.NewGuid();

    // A run of Luka and Mila that found all three stations, all in one place; the hunt completed at the
    // returned moment.
    private static (TeamOffer Offer, DateTime CompletedAt) CreateOfferAfterCompletedRun()
    {
        var station = new Location(45.2561, 19.8432);
        var hunt = new GroupHunt("Centar u grupi", "Potraga po trgovima.", "Ispred katedrale", 2, 2, 100);
        hunt.PlaceAt(new Location(45.2553, 19.8449));
        for (var i = 0; i < 3; i++)
        {
            hunt.AddStation(new StationContent(station, 30, "/api/shared/images/stanica.jpg",
                [new Clue("Prvi trag.", null), new Clue("Drugi trag.", null)], new Clue("Pomoćni trag.", null)));
        }
        hunt.Publish();
        var run = new GroupHuntRun(hunt, [Luka, Mila], FormedAt, new Random(1));
        for (var i = 1; i <= 3; i++)
        {
            run.CheckIn(new CheckInRequest(Luka, station, FormedAt.AddMinutes(10 * i)), hunt, new Random(1));
            run.CheckIn(new CheckInRequest(Mila, station, FormedAt.AddMinutes(10 * i + 1)), hunt, new Random(1));
        }
        return (new TeamOffer(run, hunt.Name), run.CompletedAt!.Value);
    }

    [Fact]
    public void Member_accepting_exactly_ten_minutes_after_the_last_station_is_recorded()
    {
        var (offer, completedAt) = CreateOfferAfterCompletedRun();

        offer.Accept(Luka, completedAt.AddMinutes(10));

        offer.HasAccepted(Luka).Should().BeTrue();
    }

    [Fact]
    public void Member_accepting_more_than_ten_minutes_after_the_last_station_is_rejected()
    {
        var (offer, completedAt) = CreateOfferAfterCompletedRun();

        var accept = () => offer.Accept(Luka, completedAt.AddMinutes(10).AddSeconds(1));

        accept.Should().Throw<DomainException>();
    }

    [Fact]
    public void Explorer_who_did_not_play_the_hunt_is_rejected()
    {
        var (offer, completedAt) = CreateOfferAfterCompletedRun();

        var accept = () => offer.Accept(Guid.NewGuid(), completedAt.AddMinutes(1));

        accept.Should().Throw<DomainException>();
    }

    // Luka and Mila both accepted a minute after the hunt, so a team of the two formed.
    private static (TeamOffer Offer, Team Team, DateTime CompletedAt) CreateOfferWithFormedTeam()
    {
        var (offer, completedAt) = CreateOfferAfterCompletedRun();
        var former = new TeamFormer();
        former.Accept(offer, [], Luka, completedAt.AddMinutes(1));
        var team = former.Accept(offer, [], Mila, completedAt.AddMinutes(1))!;
        return (offer, team, completedAt);
    }

    private static List<Guid> MemberIds(Team team)
    {
        return team.Members.Select(member => member.TouristId).ToList();
    }

    [Fact]
    public void Member_who_has_not_accepted_can_accept_while_the_ten_minutes_last()
    {
        var (offer, completedAt) = CreateOfferAfterCompletedRun();

        var state = offer.StateFor(Mila, 0, null, completedAt.AddMinutes(5));

        state.Should().Be(TeamOfferState.CanAccept);
    }

    [Fact]
    public void Member_who_has_not_accepted_and_has_five_teams_sees_that_they_have_five()
    {
        var (offer, completedAt) = CreateOfferAfterCompletedRun();

        var state = offer.StateFor(Mila, Team.MaxTeamsPerTourist, null, completedAt.AddMinutes(5));

        state.Should().Be(TeamOfferState.HasFiveTeams);
    }

    [Fact]
    public void Member_who_has_not_accepted_sees_that_the_time_ran_out_after_ten_minutes()
    {
        var (offer, completedAt) = CreateOfferAfterCompletedRun();

        var state = offer.StateFor(Mila, 0, null, completedAt.AddMinutes(11));

        state.Should().Be(TeamOfferState.Expired);
    }

    [Fact]
    public void Member_who_accepted_alone_waits_while_the_ten_minutes_last()
    {
        var (offer, completedAt) = CreateOfferAfterCompletedRun();
        offer.Accept(Luka, completedAt.AddMinutes(1));

        var state = offer.StateFor(Luka, 0, null, completedAt.AddMinutes(5));

        state.Should().Be(TeamOfferState.Waiting);
    }

    [Fact]
    public void Member_who_accepted_alone_sees_that_nobody_else_accepted_after_ten_minutes()
    {
        var (offer, completedAt) = CreateOfferAfterCompletedRun();
        offer.Accept(Luka, completedAt.AddMinutes(1));

        var state = offer.StateFor(Luka, 0, null, completedAt.AddMinutes(11));

        state.Should().Be(TeamOfferState.NobodyElseAccepted);
    }

    [Fact]
    public void Member_who_accepted_sees_that_everyone_who_accepted_is_already_together()
    {
        var (offer, completedAt) = CreateOfferAfterCompletedRun();
        var together = new Team(new TeamName("Stara ekipa"), [Luka, Mila], completedAt.AddDays(-1));
        var former = new TeamFormer();
        former.Accept(offer, [together], Luka, completedAt.AddMinutes(1));
        former.Accept(offer, [together], Mila, completedAt.AddMinutes(2));

        var state = offer.StateFor(Luka, 1, null, completedAt.AddMinutes(5));

        state.Should().Be(TeamOfferState.AlreadyTogether);
    }

    [Fact]
    public void Member_of_the_team_that_formed_sees_the_team()
    {
        var (offer, team, completedAt) = CreateOfferWithFormedTeam();

        var state = offer.StateFor(Luka, 1, MemberIds(team), completedAt.AddMinutes(5));

        state.Should().Be(TeamOfferState.TeamFormed);
    }

    [Fact]
    public void Member_who_accepted_but_is_no_longer_in_the_team_that_formed_is_told_so()
    {
        var (offer, _, completedAt) = CreateOfferWithFormedTeam();

        var state = offer.StateFor(Luka, 0, [Mila, Guid.NewGuid()], completedAt.AddMinutes(5));

        state.Should().Be(TeamOfferState.NotInFormedTeam);
    }

    [Fact]
    public void Member_sees_that_the_team_that_formed_no_longer_exists()
    {
        var (offer, _, completedAt) = CreateOfferWithFormedTeam();

        var state = offer.StateFor(Luka, 0, null, completedAt.AddMinutes(5));

        state.Should().Be(TeamOfferState.TeamNoLongerExists);
    }

    [Fact]
    public void Repeated_acceptance_of_the_same_member_does_not_change_the_offer()
    {
        var (offer, completedAt) = CreateOfferAfterCompletedRun();
        offer.Accept(Luka, completedAt.AddMinutes(1));

        offer.Accept(Luka, completedAt.AddMinutes(2));

        offer.Acceptances.Should().Equal(new Acceptance(Luka, completedAt.AddMinutes(1)));
    }
}
