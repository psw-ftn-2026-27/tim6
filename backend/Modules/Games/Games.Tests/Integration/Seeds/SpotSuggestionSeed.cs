using Games.Domain.Challenges;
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

    static SpotSuggestionSeed()
    {
        LevelTenExplorersPendingCourtyard = new(ExplorerExperienceSeed.ExplorerAtLevelTen, "Dvorište sa lozom",
            "Skriveno dvorište sa starom vinovom lozom.", SpotCategory.Courtyard, new Location(45.2510, 19.8600),
            ["/api/shared/images/dvoriste-1.jpg"],
            [new Clue("Potraži kapiju sa gvozdenim cvetom.", null), new Clue(null, "/api/shared/images/dvoriste-trag.jpg")]);

        LevelTenExplorersApprovedMural = new(ExplorerExperienceSeed.ExplorerAtLevelTen, "Mural sa pticama",
            "Mural na zadnjem zidu stare pekare.", SpotCategory.Mural, new Location(45.2520, 19.8600),
            ["/api/shared/images/mural-1.jpg", "/api/shared/images/mural-2.jpg"],
            [new Clue("Iza pekare.", null), new Clue("Ptice gledaju ka reci.", null)]);
        LevelTenExplorersApprovedMural.Approve();

        LevelTenExplorersRejectedShop = new(ExplorerExperienceSeed.ExplorerAtLevelTen, "Radionica satova",
            "Mala radionica satova u prolazu.", SpotCategory.LocalShop, new Location(45.2530, 19.8600),
            ["/api/shared/images/satovi-1.jpg"],
            [new Clue("U prolazu.", null), new Clue("Čuje se kucanje.", null)]);
        LevelTenExplorersRejectedShop.Reject("The shop has closed.");

        SecondExplorersApprovedViewpoint = new(WellKnownUsers.SecondExplorer, "Vidikovac na bedemu",
            "Mesto sa pogledom na ceo grad.", SpotCategory.Viewpoint, new Location(45.2540, 19.8600),
            ["/api/shared/images/bedem-1.jpg"],
            [new Clue("Popni se uz stepenice.", null), new Clue(null, "/api/shared/images/bedem-trag.jpg")]);
        SecondExplorersApprovedViewpoint.Approve();

        SecondExplorersPendingHistoricSite = new(WellKnownUsers.SecondExplorer, "Stara kapija",
            "Ostatak gradske kapije iz osamnaestog veka.", SpotCategory.HistoricSite, new Location(45.2550, 19.8600),
            ["/api/shared/images/kapija-1.jpg"],
            [new Clue("Kamen sa grbom.", null), new Clue("Pored česme.", null)]);
    }

    public static SpotSuggestion[] All =>
        [LevelTenExplorersPendingCourtyard, LevelTenExplorersApprovedMural, LevelTenExplorersRejectedShop,
        SecondExplorersApprovedViewpoint, SecondExplorersPendingHistoricSite];
}
