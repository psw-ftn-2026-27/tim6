using FluentAssertions;
using Games.Domain.Challenges;
using Games.Domain.GroupHunts;
using Games.Domain.TeamInvitations;
using Games.Domain.Teams;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.TeamInvitations;

public class TeamInvitationTests
{
    private static readonly DateTime SentAt = new(2026, 12, 31, 10, 0, 0, DateTimeKind.Utc);
    private static readonly Guid Luka = Guid.NewGuid();
    private static readonly Guid Ana = Guid.NewGuid();
    private static readonly Guid Mila = Guid.NewGuid();
    private static readonly Guid Petar = Guid.NewGuid();

    // A published hunt with three stations, each with as many clues as the largest group.
    private static GroupHunt CreateHunt(int minGroupSize, int maxGroupSize)
    {
        var hunt = new GroupHunt("Vinogradi u grupi", "Potraga kroz vinograde.", "Kod podruma", minGroupSize, maxGroupSize, 50);
        hunt.PlaceAt(new Location(45.16, 19.93));
        for (var number = 1; number <= 3; number++)
        {
            var clues = Enumerable.Range(1, maxGroupSize).Select(clue => new Clue($"Trag {clue}.", null)).ToList();
            hunt.AddStation(new StationContent(new Location(45.16 + number * 0.001, 19.93), 20,
                $"/api/shared/images/stanica-{number}.jpg", clues, new Clue("Pomoćni.", null)));
        }
        hunt.Publish();
        return hunt;
    }

    // Luka invites Ana, Mila and Petar to a hunt for groups of two to three.
    private static TeamInvitation CreateInvitation(int minGroupSize = 2, int maxGroupSize = 3)
    {
        var team = new Team(new TeamName("Ekipa"), [Luka, Ana, Mila, Petar], SentAt.AddDays(-1));
        return new TeamInvitation(team, CreateHunt(minGroupSize, maxGroupSize), Luka, SentAt);
    }

    [Fact]
    public void Answer_shortly_before_the_fifteen_minutes_run_out_is_recorded()
    {
        var invitation = CreateInvitation();

        invitation.Accept(Ana, SentAt.AddMinutes(15).AddSeconds(-1));

        invitation.HasAccepted(Ana).Should().BeTrue();
    }

    [Fact]
    public void Answer_when_the_fifteen_minutes_run_out_is_rejected()
    {
        var invitation = CreateInvitation();

        var accept = () => invitation.Accept(Ana, SentAt.AddMinutes(15));

        accept.Should().Throw<DomainException>();
    }

    [Fact]
    public void Second_answer_of_the_same_member_is_rejected()
    {
        var invitation = CreateInvitation();
        invitation.Decline(Ana, SentAt.AddMinutes(1));

        var accept = () => invitation.Accept(Ana, SentAt.AddMinutes(2));

        accept.Should().Throw<DomainException>();
        invitation.HasAccepted(Ana).Should().BeFalse();
    }

    [Fact]
    public void Answer_of_an_explorer_who_was_not_invited_is_rejected()
    {
        var invitation = CreateInvitation();

        var accept = () => invitation.Accept(Guid.NewGuid(), SentAt.AddMinutes(1));

        accept.Should().Throw<DomainException>();
    }

    [Fact]
    public void Answer_to_an_invitation_that_set_off_because_the_largest_group_filled_is_rejected()
    {
        var invitation = CreateInvitation(maxGroupSize: 2);
        invitation.Accept(Ana, SentAt.AddMinutes(1));
        invitation.CheckDeparture([], true, SentAt.AddMinutes(1));

        var accept = () => invitation.Accept(Mila, SentAt.AddMinutes(2));

        accept.Should().Throw<DomainException>();
    }

    [Fact]
    public void Answer_to_an_invitation_that_ended_without_setting_off_is_rejected()
    {
        var invitation = CreateInvitation();
        invitation.Cancel();

        var decline = () => invitation.Decline(Ana, SentAt.AddMinutes(1));

        decline.Should().Throw<DomainException>();
    }

    [Fact]
    public void Invitation_sets_off_when_everyone_invited_answered()
    {
        var invitation = CreateInvitation();
        invitation.Accept(Ana, SentAt.AddMinutes(1));
        invitation.Decline(Mila, SentAt.AddMinutes(2));
        invitation.Decline(Petar, SentAt.AddMinutes(3));

        var outcome = invitation.CheckDeparture([], true, SentAt.AddMinutes(3));

        outcome.Members.Should().Equal(Luka, Ana);
        invitation.Status.Should().Be(TeamInvitationStatus.Departed);
    }

    [Fact]
    public void Invitation_sets_off_when_the_largest_group_fills()
    {
        var invitation = CreateInvitation();
        invitation.Accept(Ana, SentAt.AddMinutes(1));
        invitation.Accept(Mila, SentAt.AddMinutes(2));

        var outcome = invitation.CheckDeparture([], true, SentAt.AddMinutes(2));

        outcome.Members.Should().Equal(Luka, Ana, Mila);
    }

    [Fact]
    public void Invitation_stays_active_while_someone_has_not_answered_and_the_group_is_not_full()
    {
        var invitation = CreateInvitation();
        invitation.Accept(Ana, SentAt.AddMinutes(1));
        invitation.Decline(Mila, SentAt.AddMinutes(2));

        var outcome = invitation.CheckDeparture([], true, SentAt.AddMinutes(2));

        outcome.Should().Be(DepartureOutcome.Unchanged);
        invitation.Status.Should().Be(TeamInvitationStatus.Active);
    }

    [Fact]
    public void When_more_free_members_accepted_than_the_largest_group_the_first_by_accepting_set_off()
    {
        var invitation = CreateInvitation(maxGroupSize: 2);
        invitation.Accept(Ana, SentAt.AddMinutes(1));
        invitation.CheckDeparture([Ana], true, SentAt.AddMinutes(1));
        invitation.Accept(Mila, SentAt.AddMinutes(2));

        var outcome = invitation.CheckDeparture([], true, SentAt.AddMinutes(2));

        outcome.Members.Should().Equal(Luka, Ana);
    }

    [Fact]
    public void At_the_deadline_the_invitation_sets_off_when_exactly_the_smallest_group_accepted_counting_the_inviter()
    {
        var invitation = CreateInvitation(minGroupSize: 3);
        invitation.Accept(Ana, SentAt.AddMinutes(1));
        invitation.Accept(Mila, SentAt.AddMinutes(2));

        var outcome = invitation.CheckDeparture([], true, SentAt.AddMinutes(15));

        outcome.Members.Should().Equal(Luka, Ana, Mila);
    }

    [Fact]
    public void At_the_deadline_the_invitation_ends_without_setting_off_with_one_fewer_than_the_smallest_group()
    {
        var invitation = CreateInvitation(minGroupSize: 3);
        invitation.Accept(Ana, SentAt.AddMinutes(1));

        var outcome = invitation.CheckDeparture([], true, SentAt.AddMinutes(15));

        outcome.Should().Be(DepartureOutcome.EndedWithoutDeparture);
        invitation.Status.Should().Be(TeamInvitationStatus.EndedWithoutDeparture);
    }

    [Fact]
    public void Busy_member_who_accepted_does_not_set_off()
    {
        var invitation = CreateInvitation();
        invitation.Accept(Ana, SentAt.AddMinutes(1));
        invitation.Accept(Mila, SentAt.AddMinutes(2));

        var outcome = invitation.CheckDeparture([Mila], true, SentAt.AddMinutes(15));

        outcome.Members.Should().Equal(Luka, Ana);
    }

    [Fact]
    public void Invitation_ends_without_setting_off_when_a_busy_member_leaves_fewer_than_the_smallest_group()
    {
        var invitation = CreateInvitation();
        invitation.Accept(Ana, SentAt.AddMinutes(1));

        var outcome = invitation.CheckDeparture([Ana], true, SentAt.AddMinutes(15));

        outcome.Should().Be(DepartureOutcome.EndedWithoutDeparture);
    }

    [Fact]
    public void Invitation_to_a_hunt_that_no_longer_accepts_players_ends_without_setting_off()
    {
        var invitation = CreateInvitation();
        invitation.Accept(Ana, SentAt.AddMinutes(1));
        invitation.Accept(Mila, SentAt.AddMinutes(2));

        var outcome = invitation.CheckDeparture([], false, SentAt.AddMinutes(2));

        outcome.Should().Be(DepartureOutcome.EndedWithoutDeparture);
        invitation.RunId.Should().BeNull();
    }

    [Fact]
    public void Departure_check_of_an_invitation_that_already_set_off_changes_nothing()
    {
        var invitation = CreateInvitation();
        invitation.Accept(Ana, SentAt.AddMinutes(1));
        invitation.Accept(Mila, SentAt.AddMinutes(2));
        invitation.CheckDeparture([], true, SentAt.AddMinutes(2));

        var outcome = invitation.CheckDeparture([], true, SentAt.AddMinutes(15));

        outcome.Should().Be(DepartureOutcome.Unchanged);
        invitation.Status.Should().Be(TeamInvitationStatus.Departed);
    }

    [Fact]
    public void Departure_check_of_an_invitation_that_ended_changes_nothing()
    {
        var invitation = CreateInvitation();
        invitation.Cancel();

        var outcome = invitation.CheckDeparture([], true, SentAt.AddMinutes(15));

        outcome.Should().Be(DepartureOutcome.Unchanged);
        invitation.Status.Should().Be(TeamInvitationStatus.EndedWithoutDeparture);
    }

    [Fact]
    public void Member_who_leaves_the_team_after_accepting_can_no_longer_go()
    {
        var invitation = CreateInvitation();
        invitation.Accept(Ana, SentAt.AddMinutes(1));

        invitation.Withdraw(Ana, SentAt.AddMinutes(2));

        invitation.HasAccepted(Ana).Should().BeFalse();
        invitation.Responses.Should().ContainSingle(response => response.TouristId == Ana && !response.IsGoing);
    }

    [Fact]
    public void Inviter_who_leaves_the_team_can_no_longer_go()
    {
        var invitation = CreateInvitation();

        invitation.Withdraw(Luka, SentAt.AddMinutes(1));

        invitation.AcceptorIds().Should().BeEmpty();
    }

    [Fact]
    public void Member_who_was_not_invited_leaving_the_team_does_not_change_the_invitation()
    {
        var invitation = CreateInvitation();

        invitation.Withdraw(Guid.NewGuid(), SentAt.AddMinutes(1));

        invitation.Responses.Should().ContainSingle(response => response.TouristId == Luka && response.IsGoing);
    }

    [Fact]
    public void Invitation_of_a_team_that_stopped_existing_ends_without_setting_off()
    {
        var invitation = CreateInvitation();

        invitation.Cancel();

        invitation.Status.Should().Be(TeamInvitationStatus.EndedWithoutDeparture);
    }

    [Fact]
    public void Team_smaller_than_the_smallest_group_cannot_be_invited()
    {
        var team = new Team(new TeamName("Ekipa"), [Luka, Ana], SentAt.AddDays(-1));

        var invite = () => new TeamInvitation(team, CreateHunt(3, 3), Luka, SentAt);

        invite.Should().Throw<DomainException>();
    }

    [Fact]
    public void Team_exactly_the_size_of_the_smallest_group_can_be_invited_and_the_inviter_goes()
    {
        var team = new Team(new TeamName("Ekipa"), [Luka, Ana, Mila], SentAt.AddDays(-1));

        var invitation = new TeamInvitation(team, CreateHunt(3, 3), Luka, SentAt);

        invitation.InvitedIds.Should().BeEquivalentTo([Ana, Mila]);
        invitation.AcceptorIds().Should().Equal(Luka);
    }
}
