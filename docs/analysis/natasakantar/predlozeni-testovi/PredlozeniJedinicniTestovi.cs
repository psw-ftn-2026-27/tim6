using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Social.Domain.Trips;
using Xunit;

namespace Social.Tests.Unit.Trips;

public class PredlozeniJedinicniTestovi
{
    private static readonly DateOnly Today = new(2031, 5, 1);
    private static readonly Destination Prague = new("Prag", 50.0755, 14.4378);
    private static Trip CreateTrip(DateOnly s, DateOnly e) => new(WellKnownUsers.Explorer, "Prolećni Prag", Prague, new TripPeriod(s, e), Today);

    [Fact]
    public void User_who_is_not_a_member_cannot_leave_the_trip()
    {
        var trip = CreateTrip(Today, Today.AddDays(3));

        var leaving = () => trip.Leave(WellKnownUsers.SecondExplorer);

        leaving.Should().Throw<DomainException>();
    }

    [Fact]
    public void Upcoming_trip_can_be_moved_to_start_today()
    {
        var trip = CreateTrip(Today.AddDays(5), Today.AddDays(8));
        var newPeriod = new TripPeriod(Today, Today.AddDays(8));

        trip.Update(WellKnownUsers.Explorer, "Prolećni Prag", newPeriod, Today);

        trip.Period.Should().Be(newPeriod);
    }

    [Fact]
    public void Trip_in_progress_can_be_shortened_to_end_today()
    {
        var trip = CreateTrip(Today, Today.AddDays(5));
        var newPeriod = new TripPeriod(Today, Today.AddDays(2));

        trip.Update(WellKnownUsers.Explorer, "Prolećni Prag", newPeriod, Today.AddDays(2));

        trip.Period.Should().Be(newPeriod);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Trip_with_a_blank_name_has_no_name(string name)
    {
        var trip = new Trip(WellKnownUsers.Explorer, name, Prague, new TripPeriod(Today, Today.AddDays(3)), Today);

        trip.Name.Should().BeNull();
    }

    [Theory]
    [InlineData(90, 180)]
    [InlineData(-90, -180)]
    public void Destination_can_be_at_the_edge_of_the_coordinate_range(double latitude, double longitude)
    {
        var creation = () => new Destination("Ivica mape", latitude, longitude);

        creation.Should().NotThrow();
    }

    [Fact]
    public void Trip_name_cannot_exceed_two_hundred_characters()
    {
        var creation = () => new Trip(WellKnownUsers.Explorer, new string('a', 201), Prague, new TripPeriod(Today, Today.AddDays(3)), Today);

        creation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Destination_name_cannot_exceed_two_hundred_characters()
    {
        var creation = () => new Destination(new string('a', 201), 1, 1);

        creation.Should().Throw<DomainException>();
    }
}
