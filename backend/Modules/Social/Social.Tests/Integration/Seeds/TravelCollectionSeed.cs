using Shared.Tests;
using Social.Domain.TravelCollections;

namespace Social.Tests.Integration.Seeds;

internal static class TravelCollectionSeed
{
    public static readonly TravelCollection ExplorersPublishedSalashes = new(WellKnownUsers.Explorer, TourSeed.PublishedSalashes.Id, new CollectionContent("Salaši u jesen", [CollectionTag.Gastronomy, CollectionTag.Culture]));
    public static readonly TravelCollection ExplorersWithdrawnPalic;

    static TravelCollectionSeed()
    {
        ExplorersWithdrawnPalic = new(WellKnownUsers.Explorer, TourSeed.PublishedPalic.Id, new CollectionContent("Dan na Paliću", [CollectionTag.Nature, CollectionTag.Relaxation]));
        ExplorersWithdrawnPalic.Unpublish(WellKnownUsers.Explorer);
    }

    public static TravelCollection[] All => [ExplorersPublishedSalashes, ExplorersWithdrawnPalic];
}
