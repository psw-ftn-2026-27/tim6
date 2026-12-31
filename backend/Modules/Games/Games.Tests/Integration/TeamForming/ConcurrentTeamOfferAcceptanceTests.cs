using FluentAssertions;
using Games.Domain.TeamOffers;
using Games.Domain.Teams;
using Games.Infrastructure.Persistence;
using Games.Tests.Integration.Seeds;
using Microsoft.EntityFrameworkCore;
using Shared.Domain.Exceptions;
using Xunit;

namespace Games.Tests.Integration.TeamForming;

// Two requests that load the same data at the same moment cannot be arranged reliably through HTTP, so
// these tests, unlike the others, load and save through two contexts, as ConcurrentAwardTests do.
public class ConcurrentTeamOfferAcceptanceTests : BaseIntegrationTest
{
    private static readonly Guid OfferId = TeamOfferSeed.MillOfferAcceptedByFirstMember.Id;

    public ConcurrentTeamOfferAcceptanceTests(GamesApiFactory factory) : base(factory) { }

    private static Task<List<Team>> LoadTeamsOfAsync(GamesDbContext context, List<Guid> touristIds)
    {
        return context.Teams.Where(team => team.Members.Any(member => touristIds.Contains(member.TouristId))).ToListAsync();
    }

    // Each acceptance makes a pair with the first member, so without the version both would form a team.
    [Fact]
    public async Task Second_of_two_simultaneous_acceptances_is_rejected_and_only_one_team_forms()
    {
        var now = DateTime.UtcNow;
        var first = GroupHuntRunSeed.MillFirstMember;
        using var firstContext = Factory.CreateContext<GamesDbContext>();
        using var secondContext = Factory.CreateContext<GamesDbContext>();
        var firstOffer = await firstContext.TeamOffers.SingleAsync(offer => offer.Id == OfferId);
        var secondOffer = await secondContext.TeamOffers.SingleAsync(offer => offer.Id == OfferId);
        var firstTeams = await LoadTeamsOfAsync(firstContext, [first, GroupHuntRunSeed.MillSecondMember]);
        var secondTeams = await LoadTeamsOfAsync(secondContext, [first, GroupHuntRunSeed.MillThirdMember]);
        firstContext.Teams.Add(new TeamFormer().Accept(firstOffer, firstTeams, GroupHuntRunSeed.MillSecondMember, now)!);
        secondContext.Teams.Add(new TeamFormer().Accept(secondOffer, secondTeams, GroupHuntRunSeed.MillThirdMember, now)!);
        await firstContext.SaveChangesAsync();

        var secondSave = () => secondContext.SaveChangesAsync();

        await secondSave.Should().ThrowAsync<DomainException>();
        using var assertContext = Factory.CreateContext<GamesDbContext>();
        assertContext.Teams.Count(team => team.Members.Any(member => member.TouristId == first)).Should().Be(1);
        assertContext.TeamOffers.AsNoTracking().Single(offer => offer.Id == OfferId).AcceptorIds()
            .Should().BeEquivalentTo([first, GroupHuntRunSeed.MillSecondMember]);
    }
}