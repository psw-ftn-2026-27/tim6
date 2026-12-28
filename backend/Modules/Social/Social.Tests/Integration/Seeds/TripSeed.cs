using Shared.Tests;
using Social.Domain.Trips;

namespace Social.Tests.Integration.Seeds;

internal static class TripSeed
{
    private static readonly DateOnly CreatedOn = new(2026, 12, 1);

    public static readonly Trip NamedViennaTrip = new(WellKnownUsers.Explorer, "Advent u Beču", new Destination("Beč", 48.2082, 16.3738), new TripPeriod(new DateOnly(2031, 12, 10), new DateOnly(2031, 12, 14)), CreatedOn);
    public static readonly Trip UnnamedPragueTrip = new(WellKnownUsers.Explorer, null, new Destination("Prag", 50.0755, 14.4378), new TripPeriod(new DateOnly(2031, 5, 1), new DateOnly(2031, 5, 4)), CreatedOn);
    public static readonly Trip SecondExplorersBudapestTrip = new(WellKnownUsers.SecondExplorer, "Vikend u Budimpešti", new Destination("Budimpešta", 47.4979, 19.0402), new TripPeriod(new DateOnly(2031, 9, 5), new DateOnly(2031, 9, 7)), CreatedOn);

    public static Trip[] All => [NamedViennaTrip, UnnamedPragueTrip, SecondExplorersBudapestTrip];
}
