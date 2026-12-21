using Shared.Tests;
using Social.Domain.Experiences;

namespace Social.Tests.Integration.Seeds;

internal static class ExperienceSeed
{
    public static readonly Experience ExplorersSalashes = new(WellKnownUsers.Explorer, TourSeed.PublishedSalashes.Id, TourSeed.PublishedSalashes.Name, new ExperienceContent("Fijaker, stari zanati i ručak na poslednjem salašu.", new Rating(4), []), new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Utc));
    public static readonly Experience ExplorersVineyardsWithMoments = new(WellKnownUsers.Explorer, TourSeed.PublishedVineyards.Id, TourSeed.PublishedVineyards.Name, new ExperienceContent("Bermet u porodičnom podrumu i pogled na vinograde.", new Rating(5), [new ExperienceMoment("/api/shared/images/podrum.jpg", "Degustacija u podrumu.")]), new DateTime(2026, 11, 2, 0, 0, 0, DateTimeKind.Utc));
    public static readonly Experience SecondExplorersVineyards = new(WellKnownUsers.SecondExplorer, TourSeed.PublishedVineyards.Id, TourSeed.PublishedVineyards.Name, new ExperienceContent("Lepa tura, ali prekratka.", new Rating(3), []), new DateTime(2026, 11, 3, 0, 0, 0, DateTimeKind.Utc));
    public static readonly Experience SecondExplorersSalashesRatedAsVineyards = new(WellKnownUsers.SecondExplorer, TourSeed.PublishedSalashes.Id, TourSeed.PublishedSalashes.Name, new ExperienceContent("Fijaker je bio lep, ali ručak je kasnio.", new Rating(3), []), new DateTime(2026, 11, 4, 0, 0, 0, DateTimeKind.Utc));

    public static Experience[] All => [ExplorersSalashes, ExplorersVineyardsWithMoments, SecondExplorersVineyards, SecondExplorersSalashesRatedAsVineyards];
}
