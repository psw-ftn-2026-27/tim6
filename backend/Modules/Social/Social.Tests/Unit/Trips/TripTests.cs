using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Social.Domain.Trips;
using Xunit;

namespace Social.Tests.Unit.Trips;

public class TripTests
{
    private static readonly DateOnly Today = new(2031, 5, 1);
    private static readonly Destination Prague = new("Prag", 50.0755, 14.4378);

    private static Trip CreateTrip(DateOnly startDate, DateOnly endDate) =>
        new(WellKnownUsers.Explorer, "Prolećni Prag", Prague, new TripPeriod(startDate, endDate), Today);

    [Fact]
    public void Trip_without_a_name_can_be_created()
    {
        var trip = new Trip(WellKnownUsers.Explorer, null, Prague, new TripPeriod(Today, Today.AddDays(3)), Today);

        trip.Name.Should().BeNull();
    }

    [Fact]
    public void Trip_cannot_start_in_the_past()
    {
        var creation = () => new Trip(WellKnownUsers.Explorer, "Prolećni Prag", Prague, new TripPeriod(Today.AddDays(-1), Today.AddDays(3)), Today);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Creator_is_a_member_of_the_trip_from_its_creation()
    {
        var trip = CreateTrip(Today, Today.AddDays(3));

        trip.Members.Should().ContainSingle().Which.UserId.Should().Be(WellKnownUsers.Explorer);
    }

    [Fact]
    public void Creator_changes_a_trip_in_progress_although_its_start_has_passed()
    {
        var trip = CreateTrip(Today, Today.AddDays(3));
        var newPeriod = new TripPeriod(Today, Today.AddDays(5));

        trip.Update(WellKnownUsers.Explorer, "Produženi Prag", newPeriod, Today.AddDays(2));

        trip.Name.Should().Be("Produženi Prag");
        trip.Period.Should().Be(newPeriod);
    }

    [Fact]
    public void Trip_cannot_be_moved_to_start_in_the_past()
    {
        var trip = CreateTrip(Today.AddDays(5), Today.AddDays(8));

        var update = () => trip.Update(WellKnownUsers.Explorer, "Prolećni Prag", new TripPeriod(Today.AddDays(1), Today.AddDays(8)), Today.AddDays(2));

        update.Should().Throw<DomainException>();
    }

    [Fact]
    public void Start_of_a_trip_that_has_started_cannot_be_changed()
    {
        var trip = CreateTrip(Today, Today.AddDays(5));

        var update = () => trip.Update(WellKnownUsers.Explorer, "Prolećni Prag", new TripPeriod(Today.AddDays(3), Today.AddDays(5)), Today);

        update.Should().Throw<DomainException>();
    }

    [Fact]
    public void Trip_in_progress_cannot_be_moved_to_end_in_the_past()
    {
        var trip = CreateTrip(Today, Today.AddDays(5));

        var update = () => trip.Update(WellKnownUsers.Explorer, "Prolećni Prag", new TripPeriod(Today, Today.AddDays(1)), Today.AddDays(2));

        update.Should().Throw<DomainException>();
    }

    [Fact]
    public void Trip_that_has_ended_cannot_be_changed()
    {
        var trip = CreateTrip(Today, Today.AddDays(3));

        var update = () => trip.Update(WellKnownUsers.Explorer, "Produženi Prag", new TripPeriod(Today, Today.AddDays(5)), Today.AddDays(4));

        update.Should().Throw<DomainException>();
    }

    [Fact]
    public void User_other_than_the_creator_cannot_change_the_trip()
    {
        var trip = CreateTrip(Today, Today.AddDays(3));

        var update = () => trip.Update(WellKnownUsers.SecondExplorer, "Tuđi Prag", new TripPeriod(Today, Today.AddDays(5)), Today);

        update.Should().Throw<DomainException>();
    }

    [Fact]
    public void User_other_than_the_creator_cannot_delete_the_trip()
    {
        var trip = CreateTrip(Today, Today.AddDays(3));

        var deletion = () => trip.Delete(WellKnownUsers.SecondExplorer);

        deletion.Should().Throw<DomainException>();
    }
}
