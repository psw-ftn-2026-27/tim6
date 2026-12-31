using Games.Domain.TeamOffers;
using Games.Domain.Teams;

namespace Games.Tests.Integration.Seeds;

internal static class TeamOfferSeed
{
    // The offer of the lake group, accepted only by LakeMemberWhoAccepted.
    public static readonly TeamOffer LakeOfferAcceptedByOneMember;

    // The offer of the vineyard group, accepted by all three members, and the team that formed from it.
    // VineyardMemberWhoLeftTheTeam joined the team and later left it, so two members remain.
    public static readonly TeamOffer VineyardOfferThatFormedATeam;
    public static readonly Team VineyardTeamThatOneMemberLeft;

    static TeamOfferSeed()
    {
        var run = GroupHuntRunSeed.LakeGroupWithOpenTeamOffer;
        LakeOfferAcceptedByOneMember = new(run, GroupHuntSeed.PublishedLakeForUpToThree.Name);
        LakeOfferAcceptedByOneMember.Accept(GroupHuntRunSeed.LakeMemberWhoAccepted, run.CompletedAt!.Value);

        var vineyardRun = GroupHuntRunSeed.VineyardGroupThatStayedATeam;
        var acceptedAt = vineyardRun.CompletedAt!.Value.AddMinutes(1);
        var former = new TeamFormer();
        VineyardOfferThatFormedATeam = new(vineyardRun, GroupHuntSeed.PublishedVineyardForUpToThree.Name);
        former.Accept(VineyardOfferThatFormedATeam, [], GroupHuntRunSeed.VineyardMemberInTeam, acceptedAt);
        VineyardTeamThatOneMemberLeft = former.Accept(VineyardOfferThatFormedATeam, [],
            GroupHuntRunSeed.VineyardSecondMemberInTeam, acceptedAt)!;
        former.Accept(VineyardOfferThatFormedATeam, [VineyardTeamThatOneMemberLeft],
            GroupHuntRunSeed.VineyardMemberWhoLeftTheTeam, acceptedAt);
        VineyardTeamThatOneMemberLeft.Leave(GroupHuntRunSeed.VineyardMemberWhoLeftTheTeam);
    }

    public static TeamOffer[] All => [LakeOfferAcceptedByOneMember, VineyardOfferThatFormedATeam];
}
