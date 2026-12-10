using Exploration.Domain.Questionnaires;
using Shared.Tests;

namespace Exploration.Tests.Integration.Seeds;

internal static class QuestionnaireSeed
{
    public static readonly Questionnaire DraftHikingWishes = new(WellKnownUsers.Explorer, "Želje za planinarenje", "Koje planinarske ture biste voleli da obiđete na Fruškoj gori?");
    public static readonly Questionnaire PublishedCityToursWishes;
    public static readonly Questionnaire ClosedWineToursWishes;
    public static readonly Questionnaire ClosedFortressToursWishesWithFiveAnswers;
    public static readonly Questionnaire SecondExplorersDraftFoodWishes = new(WellKnownUsers.SecondExplorer, "Želje za gastro ture", "Koja jela biste voleli da probate na turi?");
    public static readonly Questionnaire SecondExplorersPublishedMuseumWishes;

    static QuestionnaireSeed()
    {
        PublishedCityToursWishes = new(WellKnownUsers.Explorer, "Želje za gradske ture", "Koje delove Novog Sada biste voleli da upoznate kroz turu?");
        PublishedCityToursWishes.Publish();

        ClosedWineToursWishes = new(WellKnownUsers.Explorer, "Želje za vinske ture", "Koje vinarije Sremskih Karlovaca biste voleli da posetite?");
        ClosedWineToursWishes.Publish();
        ClosedWineToursWishes.Close();

        ClosedFortressToursWishesWithFiveAnswers = new(WellKnownUsers.Explorer, "Želje za ture po tvrđavi", "Koje delove Petrovaradinske tvrđave biste voleli da obiđete?");
        ClosedFortressToursWishesWithFiveAnswers.Publish();
        ClosedFortressToursWishesWithFiveAnswers.Close();

        SecondExplorersPublishedMuseumWishes = new(WellKnownUsers.SecondExplorer, "Želje za muzejske ture", "Koje muzeje Novog Sada biste voleli da posetite?");
        SecondExplorersPublishedMuseumWishes.Publish();
    }

    public static Questionnaire[] All => [DraftHikingWishes, PublishedCityToursWishes, ClosedWineToursWishes, ClosedFortressToursWishesWithFiveAnswers, SecondExplorersDraftFoodWishes, SecondExplorersPublishedMuseumWishes];
}
