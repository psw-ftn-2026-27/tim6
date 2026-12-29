using FluentAssertions;
using Shared.Domain.Exceptions;
using Social.Domain.Following;
using Social.Domain.Trips;
using Xunit;

namespace Social.Tests.Unit.Trips;

public class TripInviterTests
{
    private static readonly DateTime Now = new(2031, 5, 1, 12, 0, 0, DateTimeKind.Utc);

    private readonly Guid _creatorId = Guid.NewGuid();
    private readonly Guid _inviteeId = Guid.NewGuid();
    private readonly TripInviter _inviter = new();

    [Fact]
    public void User_followed_by_the_creator_who_does_not_follow_back_cannot_be_invited()
    {
        var trip = CreateTrip();
        var creatorFollowsInvitee = new Follow(_creatorId, _inviteeId);

        var invitation = () => _inviter.Invite(trip, _creatorId, _inviteeId, creatorFollowsInvitee, null, Now);

        invitation.Should().Throw<DomainException>();
        trip.Invitations.Should().BeEmpty();
    }

    [Fact]
    public void User_who_follows_the_creator_but_is_not_followed_back_cannot_be_invited()
    {
        var trip = CreateTrip();
        var inviteeFollowsCreator = new Follow(_inviteeId, _creatorId);

        var invitation = () => _inviter.Invite(trip, _creatorId, _inviteeId, null, inviteeFollowsCreator, Now);

        invitation.Should().Throw<DomainException>();
        trip.Invitations.Should().BeEmpty();
    }

    private Trip CreateTrip()
    {
        var today = DateOnly.FromDateTime(Now);
        var period = new TripPeriod(today, today.AddDays(3));
        return new Trip(_creatorId, "Prolećni Prag", new Destination("Prag", 50.0755, 14.4378), period, today);
    }
}
