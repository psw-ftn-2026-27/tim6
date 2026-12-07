using Exploration.Domain.QuestionnaireAnswers;
using Exploration.Domain.Tours;
using Shared.Tests;

namespace Exploration.Tests.Integration.Seeds;

internal static class QuestionnaireAnswerSeed
{
    public static readonly QuestionnaireAnswer SecondExplorersCityToursAnswer = new(QuestionnaireSeed.PublishedCityToursWishes.Id, WellKnownUsers.SecondExplorer, [TourDifficulty.Easy], ["istorija", "arhitektura"], new Location(45.2551, 19.8451), TransportMode.Walking);

    public static QuestionnaireAnswer[] All => [SecondExplorersCityToursAnswer];
}
