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

    // The offer of the orchard group, accepted by its first two members, who formed a team; the third
    // member can still join it.
    public static readonly TeamOffer OrchardOfferWithTeamOfFirstTwo;
    public static readonly Team OrchardTeamOfFirstTwo;

    // The offer of the mill group, accepted only by its first member; the other two have no team together.
    public static readonly TeamOffer MillOfferAcceptedByFirstMember;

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

        var orchardRun = GroupHuntRunSeed.OrchardGroupWithTeamOfFirstTwo;
        var orchardCompletedAt = orchardRun.CompletedAt!.Value;
        OrchardOfferWithTeamOfFirstTwo = new(orchardRun, GroupHuntSeed.PublishedOrchardForUpToThree.Name);
        former.Accept(OrchardOfferWithTeamOfFirstTwo, [], GroupHuntRunSeed.OrchardFirstMember, orchardCompletedAt);
        OrchardTeamOfFirstTwo = former.Accept(OrchardOfferWithTeamOfFirstTwo, [],
            GroupHuntRunSeed.OrchardSecondMember, orchardCompletedAt)!;

        var millRun = GroupHuntRunSeed.MillGroupWithOfferAcceptedByOne;
        MillOfferAcceptedByFirstMember = new(millRun, GroupHuntSeed.PublishedMillForUpToThree.Name);
        MillOfferAcceptedByFirstMember.Accept(GroupHuntRunSeed.MillFirstMember, millRun.CompletedAt!.Value);
    }

    public static TeamOffer[] All =>
        [LakeOfferAcceptedByOneMember, VineyardOfferThatFormedATeam, OrchardOfferWithTeamOfFirstTwo, MillOfferAcceptedByFirstMember];
}
