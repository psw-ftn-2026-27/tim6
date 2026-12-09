using Exploration.Domain.QuestionnaireAnswers;
using Exploration.Domain.Tours;
using Shared.Tests;

namespace Exploration.Tests.Integration.Seeds;

internal static class QuestionnaireAnswerSeed
{
    public static readonly QuestionnaireAnswer SecondExplorersCityToursAnswer = new(QuestionnaireSeed.PublishedCityToursWishes.Id, WellKnownUsers.SecondExplorer, [TourDifficulty.Easy], ["istorija", "arhitektura"], new Location(45.2551, 19.8451), TransportMode.Walking);
    public static readonly QuestionnaireAnswer SecondExplorersWineToursAnswer = new(QuestionnaireSeed.ClosedWineToursWishes.Id, WellKnownUsers.SecondExplorer, [TourDifficulty.Moderate], ["vino", "vinarije"], new Location(45.2026, 19.9311), TransportMode.Car);
    public static readonly QuestionnaireAnswer FirstTouristsFortressToursAnswer = new(QuestionnaireSeed.ClosedFortressToursWishesWithFiveAnswers.Id, Guid.NewGuid(), [TourDifficulty.Moderate, TourDifficulty.Easy], ["tvrđava", "istorija", "pogled"], new Location(45.2517, 19.8622), TransportMode.Walking);
    public static readonly QuestionnaireAnswer SecondTouristsFortressToursAnswer = new(QuestionnaireSeed.ClosedFortressToursWishesWithFiveAnswers.Id, Guid.NewGuid(), [TourDifficulty.Moderate], ["tvrđava", "istorija", "muzej"], new Location(45.2520, 19.8630), TransportMode.Walking);
    public static readonly QuestionnaireAnswer ThirdTouristsFortressToursAnswer = new(QuestionnaireSeed.ClosedFortressToursWishesWithFiveAnswers.Id, Guid.NewGuid(), [TourDifficulty.Moderate, TourDifficulty.Hard], ["tvrđava", "pogled"], new Location(45.2510, 19.8615), TransportMode.Bicycle);
    public static readonly QuestionnaireAnswer FourthTouristsFortressToursAnswer = new(QuestionnaireSeed.ClosedFortressToursWishesWithFiveAnswers.Id, Guid.NewGuid(), [TourDifficulty.Easy], ["tvrđava", "istorija"], new Location(45.2525, 19.8640), null);
    public static readonly QuestionnaireAnswer FifthTouristsFortressToursAnswer = new(QuestionnaireSeed.ClosedFortressToursWishesWithFiveAnswers.Id, Guid.NewGuid(), [TourDifficulty.Moderate], ["tvrđava", "istorija", "pogled"], new Location(45.2515, 19.8625), TransportMode.Walking);

    public static QuestionnaireAnswer[] All =>
    [
        SecondExplorersCityToursAnswer,
        SecondExplorersWineToursAnswer,
        FirstTouristsFortressToursAnswer,
        SecondTouristsFortressToursAnswer,
        ThirdTouristsFortressToursAnswer,
        FourthTouristsFortressToursAnswer,
        FifthTouristsFortressToursAnswer
    ];
}
