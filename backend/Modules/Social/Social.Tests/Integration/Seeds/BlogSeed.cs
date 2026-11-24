using Shared.Tests;
using Social.Domain.Blogs;

namespace Social.Tests.Integration.Seeds;

internal static class BlogSeed
{
    public static readonly Guid IdentityDemoExplorer = Guid.Parse("20000000-0000-0000-0000-000000000001");
    public const string IdentityDemoExplorerEmail = "explorer1@explorer.dev";

    public static readonly Blog FortressImpressions = new(WellKnownUsers.Explorer, "Utisci sa tvrđave", "Obilazak Petrovaradinske tvrđave ostavio je snažan utisak: podzemne galerije, Sahat kula i pogled na Dunav.", ["https://example.com/tvrdjava.jpg"]);
    public static readonly Blog CityNotes = new(WellKnownUsers.Explorer, "Beleške iz grada", "Kratke beleške sa šetnje centrom grada.", ["https://example.com/centar.jpg"]);
    public static readonly Blog SecondExplorersDiary = new(WellKnownUsers.SecondExplorer, "Tuđi dnevnik", "Beleške drugog autora, vidljive samo njemu.", ["https://example.com/dnevnik.jpg"]);
    public static readonly Blog PublishedRiverbank;
    public static readonly Blog CommentedMuseumVisit;
    public static readonly Blog ArchivedLakeTrip;
    public static readonly Blog DemoExplorerCommentedBridgeWalk;
    public static readonly Blog VotedCastleTour;
    public static readonly Blog DemoExplorerPublishedParkWalk;

    static BlogSeed()
    {
        PublishedRiverbank = new(WellKnownUsers.Explorer, "Zalasci na keju", "Fotografije i utisci sa večernje šetnje novosadskim kejom.", ["https://example.com/kej.jpg"]);
        PublishedRiverbank.Publish();

        CommentedMuseumVisit = new(WellKnownUsers.Explorer, "Poseta muzeju", "Utisci sa stalne postavke Muzeja Vojvodine.", ["https://example.com/muzej.jpg"]);
        CommentedMuseumVisit.Publish();
        CommentedMuseumVisit.AddComment(WellKnownUsers.Administrator, "Odlična preporuka!");

        ArchivedLakeTrip = new(WellKnownUsers.Explorer, "Izlet na jezero", "Završen opis izleta na Palićko jezero.", ["https://example.com/jezero.jpg"]);
        ArchivedLakeTrip.Publish();
        ArchivedLakeTrip.Archive();

        DemoExplorerCommentedBridgeWalk = new(WellKnownUsers.Explorer, "Šetnja preko mosta", "Utisci sa šetnje preko Mosta slobode.", ["https://example.com/most.jpg"]);
        DemoExplorerCommentedBridgeWalk.Publish();
        DemoExplorerCommentedBridgeWalk.AddComment(IdentityDemoExplorer, "Divan pogled sa mosta!");

        VotedCastleTour = new(WellKnownUsers.SecondExplorer, "Obilazak zamka", "Utisci sa obilaska dvorca Fantast.", ["https://example.com/zamak.jpg"]);
        VotedCastleTour.Publish();
        VotedCastleTour.CastVote(WellKnownUsers.Administrator, VoteSign.Up, DateTime.UtcNow);
        VotedCastleTour.CastVote(WellKnownUsers.Explorer, VoteSign.Up, DateTime.UtcNow);
        VotedCastleTour.CastVote(WellKnownUsers.SecondExplorer, VoteSign.Down, DateTime.UtcNow);

        DemoExplorerPublishedParkWalk = new(IdentityDemoExplorer, "Šetnja kroz park", "Utisci sa jutarnje šetnje Dunavskim parkom.", ["https://example.com/park.jpg"]);
        DemoExplorerPublishedParkWalk.Publish();
    }

    public static Blog[] All => [FortressImpressions, CityNotes, SecondExplorersDiary, PublishedRiverbank, CommentedMuseumVisit, ArchivedLakeTrip, DemoExplorerCommentedBridgeWalk, VotedCastleTour, DemoExplorerPublishedParkWalk];
}
