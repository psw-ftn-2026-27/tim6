using FluentAssertions;
using Games.Domain.Challenges;
using Games.Domain.GroupHuntRuns;
using Games.Domain.GroupHunts;
using Games.Domain.TeamOffers;
using Games.Domain.Teams;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.TeamOffers;

public class TeamFormerTests
{
    private static readonly DateTime FormedAt = new(2026, 12, 31, 10, 0, 0, DateTimeKind.Utc);
    // The run below finds its last station at this moment.
    private static readonly DateTime CompletedAt = FormedAt.AddMinutes(31);
    private static readonly Guid Luka = Guid.NewGuid();
    private static readonly Guid Mila = Guid.NewGuid();
    private static readonly Guid Ana = Guid.NewGuid();

    private readonly TeamFormer _former = new();

    // A run of Luka, Mila and Ana that found all three stations, all in one place, the last at CompletedAt.
    private static TeamOffer CreateOffer()
    {
        var station = new Location(45.2561, 19.8432);
        var hunt = new GroupHunt("Centar u grupi", "Potraga po trgovima.", "Ispred katedrale", 2, 3, 100);
        hunt.PlaceAt(new Location(45.2553, 19.8449));
        for (var i = 0; i < 3; i++)
        {
            hunt.AddStation(new StationContent(station, 30, "/api/shared/images/stanica.jpg",
                [new Clue("Prvi trag.", null), new Clue("Drugi trag.", null), new Clue("Treći trag.", null)],
                new Clue("Pomoćni trag.", null)));
        }
        hunt.Publish();
        var run = new GroupHuntRun(hunt, [Luka, Mila, Ana], FormedAt, new Random(1));
        for (var i = 1; i <= 3; i++)
        {
            run.CheckIn(new CheckInRequest(Luka, station, FormedAt.AddMinutes(10 * i)), hunt, new Random(1));
            run.CheckIn(new CheckInRequest(Mila, station, FormedAt.AddMinutes(10 * i + 1)), hunt, new Random(1));
        }
        return new TeamOffer(run, hunt.Name);
    }

    private static List<Team> TeamsOf(Guid touristId, int count)
    {
        return Enumerable.Range(0, count)
            .Select(_ => new Team(new TeamName("Druga ekipa"), [touristId, Guid.NewGuid()], FormedAt))
            .ToList();
    }

    [Fact]
    public void Second_acceptance_forms_a_team_of_everyone_who_accepted()
    {
        var offer = CreateOffer();
        _former.Accept(offer, [], Luka, CompletedAt.AddMinutes(1));

        var team = _former.Accept(offer, [], Mila, CompletedAt.AddMinutes(2));

        team!.Members.Select(member => member.TouristId).Should().BeEquivalentTo([Luka, Mila]);
        team.Name.Should().Be(new TeamName("Team: Centar u grupi"));
        offer.TeamId.Should().Be(team.Id);
    }

    [Fact]
    public void Third_acceptance_adds_the_member_to_the_team_that_formed()
    {
        var offer = CreateOffer();
        _former.Accept(offer, [], Luka, CompletedAt.AddMinutes(1));
        var team = _former.Accept(offer, [], Mila, CompletedAt.AddMinutes(2))!;

        _former.Accept(offer, [team], Ana, CompletedAt.AddMinutes(3));

        team.Members.Select(member => member.TouristId).Should().BeEquivalentTo([Luka, Mila, Ana]);
    }

    [Fact]
    public void No_team_forms_when_everyone_who_accepted_is_already_together_in_a_team()
    {
        var offer = CreateOffer();
        var together = new Team(new TeamName("Stara ekipa"), [Luka, Mila, Guid.NewGuid()], FormedAt);
        _former.Accept(offer, [together], Luka, CompletedAt.AddMinutes(1));

        var team = _former.Accept(offer, [together], Mila, CompletedAt.AddMinutes(2));

        team.Should().BeNull();
        offer.AcceptorsAlreadyTogether.Should().BeTrue();
    }

    [Fact]
    public void Team_of_everyone_forms_once_someone_who_is_not_together_with_the_others_accepts()
    {
        var offer = CreateOffer();
        var together = new Team(new TeamName("Stara ekipa"), [Luka, Mila], FormedAt);
        _former.Accept(offer, [together], Luka, CompletedAt.AddMinutes(1));
        _former.Accept(offer, [together], Mila, CompletedAt.AddMinutes(2));

        var team = _former.Accept(offer, [together], Ana, CompletedAt.AddMinutes(3));

        team!.Members.Select(member => member.TouristId).Should().BeEquivalentTo([Luka, Mila, Ana]);
        offer.AcceptorsAlreadyTogether.Should().BeFalse();
    }

    [Fact]
    public void Explorer_who_has_five_teams_cannot_accept()
    {
        var offer = CreateOffer();

        var accept = () => _former.Accept(offer, TeamsOf(Ana, 5), Ana, CompletedAt.AddMinutes(1));

        accept.Should().Throw<DomainException>();
        offer.HasAccepted(Ana).Should().BeFalse();
    }

    [Fact]
    public void Acceptor_who_reached_five_teams_in_the_meantime_is_left_out_so_no_team_forms_of_one()
    {
        var offer = CreateOffer();
        _former.Accept(offer, TeamsOf(Luka, 4), Luka, CompletedAt.AddMinutes(1));

        var team = _former.Accept(offer, TeamsOf(Luka, 5), Mila, CompletedAt.AddMinutes(2));

        team.Should().BeNull();
        offer.TeamId.Should().BeNull();
    }

    [Fact]
    public void Acceptance_is_rejected_when_the_team_from_the_offer_no_longer_exists()
    {
        var offer = CreateOffer();
        _former.Accept(offer, [], Luka, CompletedAt.AddMinutes(1));
        _former.Accept(offer, [], Mila, CompletedAt.AddMinutes(2));

        var accept = () => _former.Accept(offer, [], Ana, CompletedAt.AddMinutes(3));

        accept.Should().Throw<DomainException>();
    }
}
