using FluentAssertions;
using Games.Domain.ChallengeProgresses;
using Games.Domain.Challenges;
using Games.Domain.GroupHuntRuns;
using Games.Domain.GroupHunts;
using Games.Domain.HuntWaitingRooms;
using Games.Domain.TeamInvitations;
using Games.Domain.Teams;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Unit.TeamInvitations;

public class TeamInviterTests
{
    private static readonly DateTime Now = new(2026, 12, 31, 10, 0, 0, DateTimeKind.Utc);
    private static readonly Guid Luka = Guid.NewGuid();
    private static readonly Guid Ana = Guid.NewGuid();
    private static readonly PlayerCommitments NoCommitments = new([], [], []);

    private readonly TeamInviter _inviter = new();

    private static GroupHunt CreateHunt()
    {
        var hunt = new GroupHunt("Vinogradi u grupi", "Potraga kroz vinograde.", "Kod podruma", 2, 2, 50);
        hunt.PlaceAt(new Location(45.16, 19.93));
        for (var number = 1; number <= 3; number++)
        {
            hunt.AddStation(new StationContent(new Location(45.16 + number * 0.001, 19.93), 20,
                $"/api/shared/images/stanica-{number}.jpg", [new Clue("Prvi.", null), new Clue("Drugi.", null)],
                new Clue("Pomoćni.", null)));
        }
        hunt.Publish();
        return hunt;
    }

    private static Team CreateTeam() => new(new TeamName("Ekipa"), [Luka, Ana], Now.AddDays(-1));

    [Fact]
    public void Free_explorer_has_no_reason_not_to_go()
    {
        var reason = _inviter.ReasonNotFree(Ana, null, NoCommitments, null, Now);

        reason.Should().BeNull();
    }

    [Fact]
    public void Explorer_who_plays_a_group_hunt_is_not_free()
    {
        var run = new GroupHuntRun(CreateHunt(), [Ana, Guid.NewGuid()], Now.AddMinutes(-10), new Random(1));

        var reason = _inviter.ReasonNotFree(Ana, null, new PlayerCommitments([run], [], []), null, Now);

        reason.Should().Be(NotFreeReason.PlayingHunt);
    }

    [Fact]
    public void Explorer_counted_in_a_waiting_room_is_not_free()
    {
        var room = new HuntWaitingRoom(CreateHunt());
        room.Join(Ana, Now.AddMinutes(-1));

        var reason = _inviter.ReasonNotFree(Ana, null, new PlayerCommitments([], [room], []), null, Now);

        reason.Should().Be(NotFreeReason.WaitingInRoom);
    }

    [Fact]
    public void Explorer_who_accepted_another_active_invitation_is_not_free()
    {
        var other = new TeamInvitation(new Team(new TeamName("Druga"), [Luka, Ana], Now.AddDays(-2)), CreateHunt(), Luka, Now.AddMinutes(-5));
        other.Accept(Ana, Now.AddMinutes(-4));

        var reason = _inviter.ReasonNotFree(Ana, Guid.NewGuid(), new PlayerCommitments([], [], [other]), null, Now);

        reason.Should().Be(NotFreeReason.AcceptedAnotherInvitation);
    }

    [Fact]
    public void Explorer_who_solved_the_hunt_cannot_go()
    {
        var progress = new ChallengeProgress(Guid.NewGuid(), Ana);
        progress.RecordResult(50, true, Now.AddDays(-3));

        var reason = _inviter.ReasonNotFree(Ana, null, NoCommitments, progress, Now);

        reason.Should().Be(NotFreeReason.SolvedHunt);
    }

    [Fact]
    public void Team_that_already_has_an_active_invitation_cannot_send_another()
    {
        var team = CreateTeam();
        var hunt = CreateHunt();
        var active = new TeamInvitation(team, hunt, Ana, Now.AddMinutes(-5));

        var invite = () => _inviter.Invite(team, hunt, Luka, active, NoCommitments, null, Now);

        invite.Should().Throw<DomainException>();
    }
}
