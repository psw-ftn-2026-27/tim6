using FluentAssertions;
using Games.Domain.GroupHuntRuns;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Microsoft.EntityFrameworkCore;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Integration.TeamInviting;

// Two requests that load the same data at the same moment cannot be arranged reliably through HTTP, so
// these tests, unlike the others, load and save through two contexts, as ConcurrentAwardTests do.
public class ConcurrentInvitationAnswerTests : BaseIntegrationTest
{
    private static readonly Guid InvitationId = TeamInvitationSeed.InvitationOfTeamOfFourOneAnswerFromFull.Id;
    private static readonly Guid VineyardId = GroupHuntSeed.PublishedVineyardForUpToThree.Id;

    public ConcurrentInvitationAnswerTests(GamesApiFactory factory) : base(factory) { }

    // Each "Going" fills the largest group alone, so without the version both would set off as a run.
    [Fact]
    public async Task Second_of_two_simultaneous_answers_is_rejected_and_only_one_run_sets_off()
    {
        var now = DateTime.UtcNow;
        using var firstContext = Factory.CreateContext<GamesDbContext>();
        using var secondContext = Factory.CreateContext<GamesDbContext>();
        var firstInvitation = await firstContext.TeamInvitations.SingleAsync(invitation => invitation.Id == InvitationId);
        var secondInvitation = await secondContext.TeamInvitations.SingleAsync(invitation => invitation.Id == InvitationId);
        var firstHunt = await firstContext.GroupHunts.SingleAsync(hunt => hunt.Id == VineyardId);
        var secondHunt = await secondContext.GroupHunts.SingleAsync(hunt => hunt.Id == VineyardId);
        var runsBefore = await firstContext.GroupHuntRuns.CountAsync(run => run.HuntId == VineyardId);
        firstInvitation.Accept(TeamSeed.FirstLastInviteeInTeamOfFour, now);
        var firstRun = new GroupHuntRun(firstHunt, firstInvitation.CheckDeparture([], true, now).Members, now, new Random(1));
        firstContext.GroupHuntRuns.Add(firstRun);
        firstInvitation.RecordRun(firstRun.Id);
        secondInvitation.Accept(TeamSeed.SecondLastInviteeInTeamOfFour, now);
        var secondRun = new GroupHuntRun(secondHunt, secondInvitation.CheckDeparture([], true, now).Members, now, new Random(1));
        secondContext.GroupHuntRuns.Add(secondRun);
        secondInvitation.RecordRun(secondRun.Id);
        await firstContext.SaveChangesAsync();

        var secondSave = () => secondContext.SaveChangesAsync();

        await secondSave.Should().ThrowAsync<DomainException>();
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.GroupHuntRuns.Count(run => run.HuntId == VineyardId).Should().Be(runsBefore + 1);
        var stored = assertContext.TeamInvitations.AsNoTracking().Single(invitation => invitation.Id == InvitationId);
        stored.RunId.Should().Be(firstRun.Id);
        stored.HasAccepted(TeamSeed.FirstLastInviteeInTeamOfFour).Should().BeTrue();
        stored.HasAccepted(TeamSeed.SecondLastInviteeInTeamOfFour).Should().BeFalse();
    }
}