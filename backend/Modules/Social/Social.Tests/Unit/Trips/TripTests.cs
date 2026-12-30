using FluentAssertions;
using Shared.Domain.Exceptions;
using Shared.Tests;
using Social.Domain.Trips;
using Xunit;

namespace Social.Tests.Unit.Trips;

public class TripTests
{
    private static readonly DateOnly Today = new(2031, 5, 1);
    private static readonly DateTime Now = new(2031, 5, 1, 12, 0, 0, DateTimeKind.Utc);
    private static readonly Guid MemberId = WellKnownUsers.SecondExplorer;
    private static readonly Guid InviteeId = Guid.NewGuid();
    private static readonly Destination Prague = new("Prag", 50.0755, 14.4378);

    private static Trip CreateTrip(DateOnly startDate, DateOnly endDate) =>
        new(WellKnownUsers.Explorer, "Prolećni Prag", Prague, new TripPeriod(startDate, endDate), Today);

    private static Trip CreateTripWithInvitation()
    {
        var trip = CreateTrip(Today, Today.AddDays(3));
        trip.Invite(WellKnownUsers.Explorer, InviteeId, Now);
        return trip;
    }

    private static Trip CreateTripWithMember()
    {
        var trip = CreateTrip(Today, Today.AddDays(3));
        trip.Invite(WellKnownUsers.Explorer, MemberId, Now);
        trip.AcceptInvitation(MemberId, Today);
        return trip;
    }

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

    [Fact]
    public void Member_other_than_the_creator_cannot_invite_a_user()
    {
        var trip = CreateTripWithMember();

        var invitation = () => trip.Invite(MemberId, InviteeId, Now);

        invitation.Should().Throw<DomainException>();
    }

    [Fact]
    public void Member_of_the_trip_cannot_be_invited()
    {
        var trip = CreateTripWithMember();

        var invitation = () => trip.Invite(WellKnownUsers.Explorer, MemberId, Now);

        invitation.Should().Throw<DomainException>();
    }

    [Fact]
    public void User_with_a_pending_invitation_cannot_be_invited_again()
    {
        var trip = CreateTripWithInvitation();

        var invitation = () => trip.Invite(WellKnownUsers.Explorer, InviteeId, Now);

        invitation.Should().Throw<DomainException>();
    }

    [Fact]
    public void User_cannot_be_invited_to_a_trip_that_has_ended()
    {
        var trip = CreateTrip(Today, Today.AddDays(3));

        var invitation = () => trip.Invite(WellKnownUsers.Explorer, InviteeId, Now.AddDays(4));

        invitation.Should().Throw<DomainException>();
    }

    [Fact]
    public void User_without_an_invitation_cannot_accept_one()
    {
        var trip = CreateTrip(Today, Today.AddDays(3));

        var acceptance = () => trip.AcceptInvitation(InviteeId, Today);

        acceptance.Should().Throw<DomainException>();
    }

    [Fact]
    public void User_who_declined_an_invitation_can_be_invited_again()
    {
        var trip = CreateTripWithInvitation();
        trip.DeclineInvitation(InviteeId);

        trip.Invite(WellKnownUsers.Explorer, InviteeId, Now);

        trip.Invitations.Should().ContainSingle().Which.UserId.Should().Be(InviteeId);
    }

    [Fact]
    public void Creator_cannot_leave_their_own_trip()
    {
        var trip = CreateTripWithMember();

        var leaving = () => trip.Leave(WellKnownUsers.Explorer);

        leaving.Should().Throw<DomainException>();
    }

    [Fact]
    public void Invitation_can_be_accepted_on_the_last_day_of_the_trip()
    {
        var trip = CreateTripWithInvitation();

        trip.AcceptInvitation(InviteeId, trip.Period.EndDate);

        trip.Members.Should().Contain(member => member.UserId == InviteeId);
        trip.Invitations.Should().BeEmpty();
    }

    [Fact]
    public void Invitation_cannot_be_accepted_after_the_last_day_of_the_trip()
    {
        var trip = CreateTripWithInvitation();

        var acceptance = () => trip.AcceptInvitation(InviteeId, trip.Period.EndDate.AddDays(1));

        acceptance.Should().Throw<DomainException>();
    }

    [Fact]
    public void User_who_is_not_a_member_cannot_plan_activities()
    {
        var trip = CreateTrip(Today, Today.AddDays(3));

        var planning = () => trip.EnsureCanPlan(WellKnownUsers.SecondExplorer, Today);

        planning.Should().Throw<DomainException>();
    }

    [Fact]
    public void Activities_can_be_planned_on_the_last_day_of_the_trip()
    {
        var trip = CreateTripWithMember();

        var planning = () => trip.EnsureCanPlan(MemberId, trip.Period.EndDate);

        planning.Should().NotThrow();
    }

    [Fact]
    public void Activities_cannot_be_planned_after_the_last_day_of_the_trip()
    {
        var trip = CreateTripWithMember();

        var planning = () => trip.EnsureCanPlan(MemberId, trip.Period.EndDate.AddDays(1));

        planning.Should().Throw<DomainException>();
    }
}
