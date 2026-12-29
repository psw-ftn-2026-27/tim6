using Social.Domain.ActivityProposals;

namespace Social.Tests.Integration.Seeds;

internal static class ActivityProposalSeed
{
    public static readonly ActivityProposal MonasteriesInNoviSadProposedAndVotedForByThirdDemoExplorer;
    public static readonly ActivityProposal DanubeParkInNoviSadWithoutVotes = new(TripSeed.SecondDemoExplorersNoviSadTripWithThirdDemoExplorerAsMember.Id, FollowSeed.SecondDemoExplorer, new ProposedLocation("Dunavski park", 45.2552, 19.8508));
    public static readonly ActivityProposal BakeryInParisWithoutAPoint = new(TripSeed.SecondDemoExplorersParisTripWithThirdDemoExplorerAsMember.Id, FollowSeed.SecondDemoExplorer, new ProposedLocation("Pekara iz vodiča", null, null));
    public static readonly ActivityProposal StrandInNoviSadVotedForByBothMembers;
    public static readonly ActivityProposal VitoshaOnEndedSofiaTripVotedForBySecondDemoExplorer;

    static ActivityProposalSeed()
    {
        MonasteriesInNoviSadProposedAndVotedForByThirdDemoExplorer = new(TripSeed.SecondDemoExplorersNoviSadTripWithThirdDemoExplorerAsMember.Id, FollowSeed.ThirdDemoExplorer, TourSeed.PublishedMonasteries.Id);
        MonasteriesInNoviSadProposedAndVotedForByThirdDemoExplorer.Vote(FollowSeed.ThirdDemoExplorer);

        StrandInNoviSadVotedForByBothMembers = new(TripSeed.SecondDemoExplorersNoviSadTripWithThirdDemoExplorerAsMember.Id, FollowSeed.ThirdDemoExplorer, new ProposedLocation("Štrand", 45.2360, 19.8480));
        StrandInNoviSadVotedForByBothMembers.Vote(FollowSeed.SecondDemoExplorer);
        StrandInNoviSadVotedForByBothMembers.Vote(FollowSeed.ThirdDemoExplorer);

        VitoshaOnEndedSofiaTripVotedForBySecondDemoExplorer = new(TripSeed.SecondDemoExplorersEndedSofiaTripWithThirdDemoExplorersInvitation.Id, FollowSeed.SecondDemoExplorer, new ProposedLocation("Vitoša", 42.5636, 23.2786));
        VitoshaOnEndedSofiaTripVotedForBySecondDemoExplorer.Vote(FollowSeed.SecondDemoExplorer);
    }

    public static ActivityProposal[] All =>
    [
        MonasteriesInNoviSadProposedAndVotedForByThirdDemoExplorer,
        DanubeParkInNoviSadWithoutVotes,
        BakeryInParisWithoutAPoint,
        StrandInNoviSadVotedForByBothMembers,
        VitoshaOnEndedSofiaTripVotedForBySecondDemoExplorer
    ];
}
