using Games.Domain.Challenges;
using Games.Domain.ExplorerExperiences;
using Games.Domain.SpotSuggestions;
using Shared.Tests;

namespace Games.Tests.Integration.Seeds;

internal static class SpotSuggestionSeed
{
    // Every suggestion lies about 110 m north of the previous one, so none of them blocks another.
    public static readonly SpotSuggestion LevelTenExplorersPendingCourtyard;
    public static readonly SpotSuggestion LevelTenExplorersApprovedMural;
    public static readonly SpotSuggestion LevelTenExplorersRejectedShop;
    public static readonly SpotSuggestion SecondExplorersApprovedViewpoint;
    public static readonly SpotSuggestion SecondExplorersPendingHistoricSite;

    // Far from the first group, about 110 m apart. Each one misses exactly one of the filters text
    // "dvori", Courtyard, Pending and 1 to 6 December, except the one that matches through its description.
    public static readonly SpotSuggestion ExplorersPendingCourtyardFromNovember;
    public static readonly SpotSuggestion ExplorersPendingCourtyardWithoutTheTerm;
    public static readonly SpotSuggestion ExplorersApprovedCourtyard;
    public static readonly SpotSuggestion ExplorersPendingViewpointAboveACourtyard;
    public static readonly SpotSuggestion ExplorersPendingCourtyardNamedOnlyInItsDescription;

    // Further away again: a pending spot with approved spots 150 m and 250 m north of it, and the
    // quizzes of QuizSeed around it.
    public static readonly SpotSuggestion ExplorersPendingSpotAmidTheBank;
    public static readonly SpotSuggestion ExplorersApprovedSpot150MetersNorth;
    public static readonly SpotSuggestion ExplorersApprovedSpot250MetersNorth;

    public static readonly SpotSuggestion PendingSuggestionOfExplorerWithoutRecordedTotalXp;

    static SpotSuggestionSeed()
    {
        LevelTenExplorersPendingCourtyard = new(ExplorerExperienceSeed.ExplorerAtLevelTen, new Location(45.2510, 19.8600),
            new SpotContent("Dvorište sa lozom", "Skriveno dvorište sa starom vinovom lozom.", SpotCategory.Courtyard,
                ["/api/shared/images/dvoriste-1.jpg"],
                [new Clue("Potraži kapiju sa gvozdenim cvetom.", null), new Clue(null, "/api/shared/images/dvoriste-trag.jpg")]),
            new DateTime(2026, 12, 5, 10, 0, 0, DateTimeKind.Utc));

        // The award took the explorer to the total ExplorerExperienceSeed records.
        LevelTenExplorersApprovedMural = new(ExplorerExperienceSeed.ExplorerAtLevelTen, new Location(45.2520, 19.8600),
            new SpotContent("Mural sa pticama", "Mural na zadnjem zidu stare pekare.", SpotCategory.Mural,
                ["/api/shared/images/mural-1.jpg", "/api/shared/images/mural-2.jpg"],
                [new Clue("Iza pekare.", null), new Clue("Ptice gledaju ka reci.", null)]),
            new DateTime(2026, 12, 3, 10, 0, 0, DateTimeKind.Utc));
        LevelTenExplorersApprovedMural.Approve(new XpAward(SuggestionReviewer.ApprovalXp, 3250, 3300));

        LevelTenExplorersRejectedShop = new(ExplorerExperienceSeed.ExplorerAtLevelTen, new Location(45.2530, 19.8600),
            new SpotContent("Radionica satova", "Mala radionica satova u prolazu.", SpotCategory.LocalShop,
                ["/api/shared/images/satovi-1.jpg"],
                [new Clue("U prolazu.", null), new Clue("Čuje se kucanje.", null)]),
            new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc));
        LevelTenExplorersRejectedShop.Reject("The shop has closed.");

        SecondExplorersApprovedViewpoint = new(WellKnownUsers.SecondExplorer, new Location(45.2540, 19.8600),
            new SpotContent("Vidikovac na bedemu", "Mesto sa pogledom na ceo grad.", SpotCategory.Viewpoint,
                ["/api/shared/images/bedem-1.jpg"],
                [new Clue("Popni se uz stepenice.", null), new Clue(null, "/api/shared/images/bedem-trag.jpg")]),
            new DateTime(2026, 12, 2, 10, 0, 0, DateTimeKind.Utc));
        SecondExplorersApprovedViewpoint.Approve(new XpAward(SuggestionReviewer.ApprovalXp, 3200, 3250));

        SecondExplorersPendingHistoricSite = new(WellKnownUsers.SecondExplorer, new Location(45.2550, 19.8600),
            new SpotContent("Stara kapija", "Ostatak gradske kapije iz osamnaestog veka.", SpotCategory.HistoricSite,
                ["/api/shared/images/kapija-1.jpg"],
                [new Clue("Kamen sa grbom.", null), new Clue("Pored česme.", null)]),
            new DateTime(2026, 12, 4, 10, 0, 0, DateTimeKind.Utc));

        ExplorersPendingCourtyardFromNovember = new(WellKnownUsers.Explorer, new Location(45.2700, 19.8800),
            new SpotContent("Dvorište kod crkve", "Tiho dvorište iza crkve.", SpotCategory.Courtyard,
                ["/api/shared/images/crkva-1.jpg"], []),
            new DateTime(2026, 11, 20, 10, 0, 0, DateTimeKind.Utc));

        ExplorersPendingCourtyardWithoutTheTerm = new(WellKnownUsers.Explorer, new Location(45.2710, 19.8800),
            new SpotContent("Unutrašnji vrt", "Vrt sa fontanom iza zgrade.", SpotCategory.Courtyard,
                ["/api/shared/images/vrt-1.jpg"], []),
            new DateTime(2026, 12, 4, 10, 0, 0, DateTimeKind.Utc));

        ExplorersApprovedCourtyard = new(WellKnownUsers.Explorer, new Location(45.2720, 19.8800),
            new SpotContent("Dvorište sa bunarom", "Dvorište sa starim kamenim bunarom.", SpotCategory.Courtyard,
                ["/api/shared/images/bunar-1.jpg"], []),
            new DateTime(2026, 12, 4, 11, 0, 0, DateTimeKind.Utc));
        ExplorersApprovedCourtyard.Approve(new XpAward(SuggestionReviewer.ApprovalXp, 0, 50));

        ExplorersPendingViewpointAboveACourtyard = new(WellKnownUsers.Explorer, new Location(45.2730, 19.8800),
            new SpotContent("Pogled sa tavana", "Vidikovac iznad starog dvorišta.", SpotCategory.Viewpoint,
                ["/api/shared/images/tavan-1.jpg"], []),
            new DateTime(2026, 12, 4, 12, 0, 0, DateTimeKind.Utc));

        ExplorersPendingCourtyardNamedOnlyInItsDescription = new(WellKnownUsers.Explorer, new Location(45.2740, 19.8800),
            new SpotContent("Zeleni prolaz", "Prolaz kroz DVORIŠTE pun bršljana.", SpotCategory.Courtyard,
                ["/api/shared/images/prolaz-1.jpg"], []),
            new DateTime(2026, 12, 5, 12, 0, 0, DateTimeKind.Utc));

        ExplorersPendingSpotAmidTheBank = new(WellKnownUsers.Explorer, new Location(45.3000, 19.9000),
            new SpotContent("Vodenica na potoku", "Stara vodenica koja još melje.", SpotCategory.HistoricSite,
                ["/api/shared/images/vodenica-1.jpg"], [new Clue("Prati potok.", null)]),
            new DateTime(2026, 12, 6, 10, 0, 0, DateTimeKind.Utc));

        ExplorersApprovedSpot150MetersNorth = new(WellKnownUsers.Explorer, new Location(45.30135, 19.9000),
            new SpotContent("Klupa pod lipom", "Klupa sa pogledom na potok.", SpotCategory.Viewpoint,
                ["/api/shared/images/klupa-1.jpg"], []),
            new DateTime(2026, 11, 10, 10, 0, 0, DateTimeKind.Utc));
        ExplorersApprovedSpot150MetersNorth.Approve(new XpAward(SuggestionReviewer.ApprovalXp, 50, 100));

        ExplorersApprovedSpot250MetersNorth = new(WellKnownUsers.Explorer, new Location(45.30225, 19.9000),
            new SpotContent("Mural na silosu", "Mural preko celog silosa.", SpotCategory.Mural,
                ["/api/shared/images/silos-1.jpg"], []),
            new DateTime(2026, 11, 11, 10, 0, 0, DateTimeKind.Utc));
        ExplorersApprovedSpot250MetersNorth.Approve(new XpAward(SuggestionReviewer.ApprovalXp, 100, 150));

        PendingSuggestionOfExplorerWithoutRecordedTotalXp = new(ChallengeProgressSeed.ExplorerAtLevelTenWithoutRecordedTotalXp,
            new Location(45.2800, 19.8800),
            new SpotContent("Česma u parku", "Kamena česma skrivena u žbunju.", SpotCategory.HistoricSite,
                ["/api/shared/images/cesma-1.jpg"], []),
            new DateTime(2026, 12, 6, 11, 0, 0, DateTimeKind.Utc));
    }

    public static SpotSuggestion[] All =>
        [LevelTenExplorersPendingCourtyard, LevelTenExplorersApprovedMural, LevelTenExplorersRejectedShop,
        SecondExplorersApprovedViewpoint, SecondExplorersPendingHistoricSite,
        ExplorersPendingCourtyardFromNovember, ExplorersPendingCourtyardWithoutTheTerm, ExplorersApprovedCourtyard,
        ExplorersPendingViewpointAboveACourtyard, ExplorersPendingCourtyardNamedOnlyInItsDescription,
        ExplorersPendingSpotAmidTheBank, ExplorersApprovedSpot150MetersNorth, ExplorersApprovedSpot250MetersNorth,
        PendingSuggestionOfExplorerWithoutRecordedTotalXp];
}
