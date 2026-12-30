namespace Exploration.Tests.Integration.Seeds;

internal static class ExplorationSeed
{
    public static object[] All =>
    [
        .. TourSeed.All,
        .. TourPreferenceSeed.All,
        .. ConversationSeed.All,
        .. TourExecutionSeed.All,
        .. QuestionnaireSeed.All,
        .. QuestionnaireAnswerSeed.All,
        .. TourExecutionSeed.All,
        .. RecordedPositionSeed.All,
        .. TourReviewSeed.All,
        .. LocationSearchSeed.All
    ];
}
