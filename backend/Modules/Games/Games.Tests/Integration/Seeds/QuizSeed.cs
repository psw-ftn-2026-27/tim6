using Games.Domain.Challenges;
using Games.Domain.Quizzes;

namespace Games.Tests.Integration.Seeds;

internal static class QuizSeed
{
    public static readonly Quiz DraftFortressHistory = new("Istorija tvrđave", "Prošetajte tvrđavom i odgovorite na pitanja o njenoj prošlosti.", 90,
    [
        new Question("Koje godine je počela izgradnja tvrđave?", [new AnswerOption("1692", true), new AnswerOption("1780", false), new AnswerOption("1848", false)]),
        new Question("Kako se zove čuveni sat na tvrđavi?", [new AnswerOption("Pijani sat", true), new AnswerOption("Zlatni sat", false)])
    ], new ThemeAndDuration(ChallengeTheme.Sights, 45));

    public static readonly Quiz DraftCityCenter = new("Centar grada", "Pronađite odgovore šetajući kroz centar grada.", 80,
    [
        new Question("Koja ulica je glavna pešačka zona?", [new AnswerOption("Zmaj Jovina", true), new AnswerOption("Bulevar oslobođenja", false), new AnswerOption("Futoška", false), new AnswerOption("Kisačka", false)])
    ], new ThemeAndDuration(ChallengeTheme.Food, 30));

    public static readonly Quiz LocatedDraftDanubeBridges;
    public static readonly Quiz PublishedOldTown;
    public static readonly Quiz RetiredRiversideParks;
    public static readonly Quiz ArchivedWinterFair;
    public static readonly Quiz PublishedFortressGates;
    public static readonly Quiz PublishedMuseumStreet;
    public static readonly Quiz ArchivedFortressLegends;
    public static readonly Quiz PublishedCathedralSquare;
    public static readonly Quiz PublishedSynagogueYard;
    // Around SpotSuggestionSeed.ExplorersPendingSpotAmidTheBank: 150 m east, 150 m south and 250 m west of it.
    public static readonly Quiz LocatedDraftNearSuggestedSpot;
    public static readonly Quiz ArchivedNearSuggestedSpot;
    public static readonly Quiz RetiredBeyondSuggestedSpot;

    static QuizSeed()
    {
        LocatedDraftDanubeBridges = new("Mostovi na Dunavu", "Prošetajte kejom i odgovorite na pitanja o mostovima.", 100,
        [
            new Question("Koji most povezuje centar sa tvrđavom?", [new AnswerOption("Varadinski most", true), new AnswerOption("Most slobode", false)])
        ], new ThemeAndDuration(ChallengeTheme.Calm, 40));
        LocatedDraftDanubeBridges.PlaceAt(new Location(45.2532, 19.8636));

        PublishedOldTown = new("Stari grad", "Obiđite stari grad i odgovorite na pitanja.", 100,
        [
            new Question("Kako se zove glavni trg?", [new AnswerOption("Trg slobode", true), new AnswerOption("Trg mladenaca", false)])
        ], new ThemeAndDuration(ChallengeTheme.Sights, 60));
        PublishedOldTown.PlaceAt(new Location(45.2551, 19.8451));
        PublishedOldTown.Publish();

        RetiredRiversideParks = new("Parkovi uz reku", "Prošetajte parkovima i odgovorite na pitanja.", 90,
        [
            new Question("Koji park je najstariji u gradu?", [new AnswerOption("Dunavski park", true), new AnswerOption("Limanski park", false)])
        ], new ThemeAndDuration(ChallengeTheme.Calm, 50));
        RetiredRiversideParks.PlaceAt(new Location(45.2541, 19.8509));
        RetiredRiversideParks.Publish();
        RetiredRiversideParks.Retire();

        ArchivedWinterFair = new("Zimski sajam", "Obiđite sajam i odgovorite na pitanja.", 60,
        [
            new Question("Gde se održava zimski sajam?", [new AnswerOption("Na trgu", true), new AnswerOption("Na keju", false)])
        ], new ThemeAndDuration(ChallengeTheme.Food, 25));
        ArchivedWinterFair.PlaceAt(new Location(45.2557, 19.8448));
        ArchivedWinterFair.Publish();
        ArchivedWinterFair.Retire();
        ArchivedWinterFair.Archive();

        PublishedFortressGates = new("Kapije tvrđave", "Prođite kroz kapije tvrđave i odgovorite na pitanja.", 100,
        [
            new Question("Koliko kapija ima tvrđava?", [new AnswerOption("Dvanaest", true), new AnswerOption("Tri", false)]),
            new Question("Kako se zove glavna kapija?", [new AnswerOption("Leopoldova kapija", true), new AnswerOption("Zlatna kapija", false)])
        ], new ThemeAndDuration(ChallengeTheme.Action, 35));
        PublishedFortressGates.PlaceAt(new Location(45.2520, 19.8610));
        PublishedFortressGates.Publish();

        PublishedMuseumStreet = new("Ulica muzeja", "Prošetajte ulicom muzeja i odgovorite na pitanje.", 70,
        [
            new Question("Koji muzej je u ulici?", [new AnswerOption("Muzej Vojvodine", true), new AnswerOption("Muzej grada", false)])
        ], new ThemeAndDuration(ChallengeTheme.Sights, 20));
        PublishedMuseumStreet.PlaceAt(new Location(45.2560, 19.8470));
        PublishedMuseumStreet.Publish();

        // Solved by the second explorer before it was retired and archived, see ChallengeProgressSeed.
        ArchivedFortressLegends = new("Legende tvrđave", "Istražite tvrđavu i odgovorite na pitanje o njenim legendama.", 95,
        [
            new Question("Koja legenda se vezuje za tvrđavu?", [new AnswerOption("Legenda o Pijanom satu", true), new AnswerOption("Legenda o zlatnom mostu", false)])
        ], new ThemeAndDuration(ChallengeTheme.Action, 30));
        ArchivedFortressLegends.PlaceAt(new Location(45.2525, 19.8625));
        ArchivedFortressLegends.Publish();
        ArchivedFortressLegends.Retire();
        ArchivedFortressLegends.Archive();

        PublishedCathedralSquare = new("Trg kod katedrale", "Obiđite trg kod katedrale i odgovorite na pitanja.", 60,
        [
            new Question("Kako se zove katedrala na trgu?", [new AnswerOption("Crkva imena Marijinog", true), new AnswerOption("Saborna crkva", false)])
        ], new ThemeAndDuration(ChallengeTheme.Sights, 15));
        PublishedCathedralSquare.PlaceAt(new Location(45.2556, 19.8457));
        PublishedCathedralSquare.Publish();

        PublishedSynagogueYard = new("Dvorište sinagoge", "Obiđite dvorište sinagoge i odgovorite na pitanja.", 80,
        [
            new Question("Koje godine je sagrađena sinagoga?", [new AnswerOption("1909", true), new AnswerOption("1859", false)]),
            new Question("Ko je projektovao sinagogu?", [new AnswerOption("Lipot Baumhorn", true), new AnswerOption("Đorđe Tabaković", false)])
        ], new ThemeAndDuration(ChallengeTheme.Sights, 25));
        PublishedSynagogueYard.PlaceAt(new Location(45.2539, 19.8411));
        PublishedSynagogueYard.Publish();

        LocatedDraftNearSuggestedSpot = new("Kraj sela", "Obiđite kraj sela i odgovorite na pitanje.", 50,
        [
            new Question("Šta stoji na kraju sela?", [new AnswerOption("Vodenica", true), new AnswerOption("Kula", false)])
        ], new ThemeAndDuration(ChallengeTheme.Calm, 20));
        LocatedDraftNearSuggestedSpot.PlaceAt(new Location(45.3000, 19.90192));

        ArchivedNearSuggestedSpot = new("Stari bunar", "Pronađite stari bunar i odgovorite na pitanje.", 50,
        [
            new Question("Koliko je dubok bunar?", [new AnswerOption("Dvadeset metara", true), new AnswerOption("Dva metra", false)])
        ], new ThemeAndDuration(ChallengeTheme.Sights, 20));
        ArchivedNearSuggestedSpot.PlaceAt(new Location(45.29865, 19.9000));
        ArchivedNearSuggestedSpot.Publish();
        ArchivedNearSuggestedSpot.Retire();
        ArchivedNearSuggestedSpot.Archive();

        RetiredBeyondSuggestedSpot = new("Seoska crkva", "Obiđite seosku crkvu i odgovorite na pitanje.", 50,
        [
            new Question("Koje boje je zvonik?", [new AnswerOption("Bele", true), new AnswerOption("Crvene", false)])
        ], new ThemeAndDuration(ChallengeTheme.Sights, 20));
        RetiredBeyondSuggestedSpot.PlaceAt(new Location(45.3000, 19.89680));
        RetiredBeyondSuggestedSpot.Publish();
        RetiredBeyondSuggestedSpot.Retire();
    }

    public static Quiz[] All => [DraftFortressHistory, DraftCityCenter, LocatedDraftDanubeBridges, PublishedOldTown, RetiredRiversideParks, ArchivedWinterFair, PublishedFortressGates, PublishedMuseumStreet, ArchivedFortressLegends, PublishedCathedralSquare, PublishedSynagogueYard,
        LocatedDraftNearSuggestedSpot, ArchivedNearSuggestedSpot, RetiredBeyondSuggestedSpot];
}
