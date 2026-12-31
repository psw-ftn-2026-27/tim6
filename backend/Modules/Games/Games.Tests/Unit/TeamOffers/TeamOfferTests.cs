using FluentAssertions;
using Games.Domain.Challenges;
using Games.Domain.GroupHuntRuns;
using Games.Domain.GroupHunts;
using Games.Domain.TeamOffers;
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

    [Fact]
    public void Repeated_acceptance_of_the_same_member_does_not_change_the_offer()
    {
        var (offer, completedAt) = CreateOfferAfterCompletedRun();
        offer.Accept(Luka, completedAt.AddMinutes(1));

        offer.Accept(Luka, completedAt.AddMinutes(2));

        offer.Acceptances.Should().Equal(new Acceptance(Luka, completedAt.AddMinutes(1)));
    }
}
