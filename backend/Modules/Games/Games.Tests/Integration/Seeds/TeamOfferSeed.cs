using Games.Domain.TeamOffers;

namespace Games.Tests.Integration.Seeds;

internal static class TeamOfferSeed
{
    // The offer of the lake group, accepted only by LakeMemberWhoAccepted.
    public static readonly TeamOffer LakeOfferAcceptedByOneMember;

    static TeamOfferSeed()
    {
        var run = GroupHuntRunSeed.LakeGroupWithOpenTeamOffer;
        LakeOfferAcceptedByOneMember = new(run, GroupHuntSeed.PublishedLakeForUpToThree.Name);
        LakeOfferAcceptedByOneMember.Accept(GroupHuntRunSeed.LakeMemberWhoAccepted, run.CompletedAt!.Value);
    }

    public static TeamOffer[] All => [LakeOfferAcceptedByOneMember];
}
