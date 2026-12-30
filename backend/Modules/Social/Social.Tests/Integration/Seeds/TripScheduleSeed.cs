using Social.Domain.TripSchedules;

namespace Social.Tests.Integration.Seeds;

internal static class TripScheduleSeed
{
    // The activities are added out of order, so the order in the response comes from the query.
    public static readonly TripSchedule KarlovciWithTwoActivitiesOnTheFirstDayAndOneOnTheSecond;
    public static readonly TripSchedule EndedSofiaWithVitosha;

    static TripScheduleSeed()
    {
        KarlovciWithTwoActivitiesOnTheFirstDayAndOneOnTheSecond = new(TripSeed.SecondDemoExplorersKarlovciTripWithThirdDemoExplorerAsMember.Id);
        KarlovciWithTwoActivitiesOnTheFirstDayAndOneOnTheSecond.Schedule(ActivityProposalSeed.VineyardsInKarlovciVotedForByBothMembers.Id, new ActivityStart(new DateOnly(2031, 8, 21), new TimeOnly(9, 0)), TripSeed.SecondDemoExplorersKarlovciTripWithThirdDemoExplorerAsMember.Period);
        KarlovciWithTwoActivitiesOnTheFirstDayAndOneOnTheSecond.Schedule(ActivityProposalSeed.BermetTastingInKarlovciWithoutAPoint.Id, new ActivityStart(new DateOnly(2031, 8, 20), new TimeOnly(18, 30)), TripSeed.SecondDemoExplorersKarlovciTripWithThirdDemoExplorerAsMember.Period);
        KarlovciWithTwoActivitiesOnTheFirstDayAndOneOnTheSecond.Schedule(ActivityProposalSeed.ChapelInKarlovciVotedForByBothMembers.Id, new ActivityStart(new DateOnly(2031, 8, 20), new TimeOnly(10, 0)), TripSeed.SecondDemoExplorersKarlovciTripWithThirdDemoExplorerAsMember.Period);

        EndedSofiaWithVitosha = new(TripSeed.SecondDemoExplorersEndedSofiaTripWithThirdDemoExplorersInvitation.Id);
        EndedSofiaWithVitosha.Schedule(ActivityProposalSeed.VitoshaOnEndedSofiaTripVotedForBySecondDemoExplorer.Id, new ActivityStart(new DateOnly(2026, 12, 5), new TimeOnly(11, 0)), TripSeed.SecondDemoExplorersEndedSofiaTripWithThirdDemoExplorersInvitation.Period);
    }

    public static TripSchedule[] All =>
    [
        KarlovciWithTwoActivitiesOnTheFirstDayAndOneOnTheSecond,
        EndedSofiaWithVitosha
    ];
}
