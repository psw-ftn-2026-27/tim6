using Games.Domain.Challenges;
using Games.Domain.LocationChallenges;

namespace Social.Tests.Integration.Seeds;

internal static class LocationChallengeSeed
{
    public static readonly LocationChallenge PublishedFortressGate;
    public static readonly LocationChallenge PublishedRiversideBench;
    public static readonly LocationChallenge PublishedSquareFountain;

    static LocationChallengeSeed()
    {
        PublishedFortressGate = new("Kapija tvrđave", 100,
        [
            new HiddenPoint("/api/shared/images/kapija.jpg", new Location(45.2522, 19.8628))
        ], new ThemeAndDuration(ChallengeTheme.Sights, 30));
        PublishedFortressGate.PlaceAt(new Location(45.2517, 19.8619));
        PublishedFortressGate.Publish();

        PublishedRiversideBench = new("Klupa na keju", 80,
        [
            new HiddenPoint("/api/shared/images/klupa.jpg", new Location(45.2548, 19.8552))
        ], new ThemeAndDuration(ChallengeTheme.Sights, 30));
        PublishedRiversideBench.PlaceAt(new Location(45.2551, 19.8547));
        PublishedRiversideBench.Publish();

        PublishedSquareFountain = new("Fontana na trgu", 90,
        [
            new HiddenPoint("/api/shared/images/fontana.jpg", new Location(45.2553, 19.8449))
        ], new ThemeAndDuration(ChallengeTheme.Sights, 30));
        PublishedSquareFountain.PlaceAt(new Location(45.2556, 19.8452));
        PublishedSquareFountain.Publish();
    }

    public static LocationChallenge[] All => [PublishedFortressGate, PublishedRiversideBench, PublishedSquareFountain];
}
