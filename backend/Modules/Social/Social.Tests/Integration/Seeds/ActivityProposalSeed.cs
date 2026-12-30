using Social.Domain.ActivityProposals;

namespace Social.Tests.Integration.Seeds;

internal static class ActivityProposalSeed
{
    public static readonly ActivityProposal MonasteriesInNoviSadProposedAndVotedForByThirdDemoExplorer;
    public static readonly ActivityProposal DanubeParkInNoviSadWithoutVotes = new(TripSeed.SecondDemoExplorersNoviSadTripWithThirdDemoExplorerAsMember.Id, FollowSeed.SecondDemoExplorer, new ProposedLocation("Dunavski park", 45.2552, 19.8508));
    public static readonly ActivityProposal BakeryInParisWithoutAPoint = new(TripSeed.SecondDemoExplorersParisTripWithThirdDemoExplorerAsMember.Id, FollowSeed.SecondDemoExplorer, new ProposedLocation("Pekara iz vodiča", null, null));
    public static readonly ActivityProposal BermetTastingInKarlovciWithoutAPoint = new(TripSeed.SecondDemoExplorersKarlovciTripWithThirdDemoExplorerAsMember.Id, FollowSeed.SecondDemoExplorer, new ProposedLocation("Degustacija bermeta", null, null));
    public static readonly ActivityProposal GymnasiumInKarlovciWithoutVotes = new(TripSeed.SecondDemoExplorersKarlovciTripWithThirdDemoExplorerAsMember.Id, FollowSeed.SecondDemoExplorer, new ProposedLocation("Karlovačka gimnazija", 45.2026, 19.9345));
    public static readonly ActivityProposal StrandInNoviSadVotedForByBothMembers;
    public static readonly ActivityProposal VitoshaOnEndedSofiaTripVotedForBySecondDemoExplorer;
    public static readonly ActivityProposal CastleInLjubljanaVotedForByTwoFormerMembers;
    public static readonly ActivityProposal MarketInLjubljanaVotedForByTheOnlyMember;
    public static readonly ActivityProposal VineyardsInKarlovciVotedForByBothMembers;
    public static readonly ActivityProposal FountainInKarlovciVotedForByThirdDemoExplorer;
    public static readonly ActivityProposal ChapelInKarlovciVotedForByBothMembers;

    static ActivityProposalSeed()
    {
        MonasteriesInNoviSadProposedAndVotedForByThirdDemoExplorer = new(TripSeed.SecondDemoExplorersNoviSadTripWithThirdDemoExplorerAsMember.Id, FollowSeed.ThirdDemoExplorer, TourSeed.PublishedMonasteries.Id);
        MonasteriesInNoviSadProposedAndVotedForByThirdDemoExplorer.Vote(FollowSeed.ThirdDemoExplorer);

        StrandInNoviSadVotedForByBothMembers = new(TripSeed.SecondDemoExplorersNoviSadTripWithThirdDemoExplorerAsMember.Id, FollowSeed.ThirdDemoExplorer, new ProposedLocation("Štrand", 45.2360, 19.8480));
        StrandInNoviSadVotedForByBothMembers.Vote(FollowSeed.SecondDemoExplorer);
        StrandInNoviSadVotedForByBothMembers.Vote(FollowSeed.ThirdDemoExplorer);

        VitoshaOnEndedSofiaTripVotedForBySecondDemoExplorer = new(TripSeed.SecondDemoExplorersEndedSofiaTripWithThirdDemoExplorersInvitation.Id, FollowSeed.SecondDemoExplorer, new ProposedLocation("Vitoša", 42.5636, 23.2786));
        VitoshaOnEndedSofiaTripVotedForBySecondDemoExplorer.Vote(FollowSeed.SecondDemoExplorer);

        CastleInLjubljanaVotedForByTwoFormerMembers = new(TripSeed.SecondDemoExplorersLjubljanaTripThatTwoMembersLeft.Id, FollowSeed.ThirdDemoExplorer, new ProposedLocation("Ljubljanski grad", 46.0489, 14.5086));
        CastleInLjubljanaVotedForByTwoFormerMembers.Vote(FollowSeed.ThirdDemoExplorer);
        CastleInLjubljanaVotedForByTwoFormerMembers.Vote(FollowSeed.DemoExplorer);

        MarketInLjubljanaVotedForByTheOnlyMember = new(TripSeed.SecondDemoExplorersLjubljanaTripThatTwoMembersLeft.Id, FollowSeed.SecondDemoExplorer, new ProposedLocation("Centralna pijaca", 46.0510, 14.5097));
        MarketInLjubljanaVotedForByTheOnlyMember.Vote(FollowSeed.SecondDemoExplorer);

        VineyardsInKarlovciVotedForByBothMembers = new(TripSeed.SecondDemoExplorersKarlovciTripWithThirdDemoExplorerAsMember.Id, FollowSeed.ThirdDemoExplorer, TourSeed.PublishedVineyards.Id);
        VineyardsInKarlovciVotedForByBothMembers.Vote(FollowSeed.SecondDemoExplorer);
        VineyardsInKarlovciVotedForByBothMembers.Vote(FollowSeed.ThirdDemoExplorer);

        FountainInKarlovciVotedForByThirdDemoExplorer = new(TripSeed.SecondDemoExplorersKarlovciTripWithThirdDemoExplorerAsMember.Id, FollowSeed.SecondDemoExplorer, new ProposedLocation("Česma Četiri lava", 45.2029, 19.9334));
        FountainInKarlovciVotedForByThirdDemoExplorer.Vote(FollowSeed.ThirdDemoExplorer);

        ChapelInKarlovciVotedForByBothMembers = new(TripSeed.SecondDemoExplorersKarlovciTripWithThirdDemoExplorerAsMember.Id, FollowSeed.SecondDemoExplorer, new ProposedLocation("Kapela mira", 45.1991, 19.9381));
        ChapelInKarlovciVotedForByBothMembers.Vote(FollowSeed.SecondDemoExplorer);
        ChapelInKarlovciVotedForByBothMembers.Vote(FollowSeed.ThirdDemoExplorer);
    }

    public static ActivityProposal[] All =>
    [
        MonasteriesInNoviSadProposedAndVotedForByThirdDemoExplorer,
        DanubeParkInNoviSadWithoutVotes,
        BakeryInParisWithoutAPoint,
        BermetTastingInKarlovciWithoutAPoint,
        GymnasiumInKarlovciWithoutVotes,
        StrandInNoviSadVotedForByBothMembers,
        VitoshaOnEndedSofiaTripVotedForBySecondDemoExplorer,
        CastleInLjubljanaVotedForByTwoFormerMembers,
        MarketInLjubljanaVotedForByTheOnlyMember,
        VineyardsInKarlovciVotedForByBothMembers,
        FountainInKarlovciVotedForByThirdDemoExplorer,
        ChapelInKarlovciVotedForByBothMembers
    ];
}
