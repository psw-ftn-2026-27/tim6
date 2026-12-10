using Games.Domain.SpotBankEntries;

namespace Games.Tests.Integration.Seeds;

internal static class SpotBankEntrySeed
{
    // Every approved suggestion of SpotSuggestionSeed is in the bank, a day after it was submitted.
    public static readonly SpotBankEntry LevelTenExplorersMural;
    public static readonly SpotBankEntry SecondExplorersViewpoint;
    public static readonly SpotBankEntry ExplorersCourtyard;
    public static readonly SpotBankEntry ExplorersSpot150MetersNorth;
    public static readonly SpotBankEntry ExplorersSpot250MetersNorth;

    static SpotBankEntrySeed()
    {
        LevelTenExplorersMural = new(SpotSuggestionSeed.LevelTenExplorersApprovedMural,
            new DateTime(2026, 12, 4, 10, 0, 0, DateTimeKind.Utc));
        SecondExplorersViewpoint = new(SpotSuggestionSeed.SecondExplorersApprovedViewpoint,
            new DateTime(2026, 12, 3, 10, 0, 0, DateTimeKind.Utc));
        ExplorersCourtyard = new(SpotSuggestionSeed.ExplorersApprovedCourtyard,
            new DateTime(2026, 12, 5, 11, 0, 0, DateTimeKind.Utc));
        ExplorersSpot150MetersNorth = new(SpotSuggestionSeed.ExplorersApprovedSpot150MetersNorth,
            new DateTime(2026, 11, 11, 10, 0, 0, DateTimeKind.Utc));
        ExplorersSpot250MetersNorth = new(SpotSuggestionSeed.ExplorersApprovedSpot250MetersNorth,
            new DateTime(2026, 11, 12, 10, 0, 0, DateTimeKind.Utc));
    }

    public static SpotBankEntry[] All =>
        [LevelTenExplorersMural, SecondExplorersViewpoint, ExplorersCourtyard, ExplorersSpot150MetersNorth, ExplorersSpot250MetersNorth];
}
