using Games.Domain.Challenges;
using Games.Domain.ExplorerExperiences;
using Games.Domain.SpotBankEntries;
using Games.Domain.SpotSuggestions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Games.Infrastructure.Persistence;

internal sealed class GamesModuleInitializer : IHostedService
{
    // Demo explorers that Identity creates in the Development environment.
    private static readonly Guid LevelTenExplorer = Guid.Parse("20000000-0000-0000-0000-000000000001");
    private static readonly Guid LevelNineExplorer = Guid.Parse("20000000-0000-0000-0000-000000000002");
    private static readonly Guid SecondLevelTenExplorer = Guid.Parse("20000000-0000-0000-0000-000000000003");
    private const int LevelTenXp = 3300;
    private const int LevelNineXp = 2600;
    private const string DemoImage = "/api/shared/images/explorer-demo.jpg";

    private readonly IServiceProvider _serviceProvider;
    private readonly IHostEnvironment _environment;

    public GamesModuleInitializer(IServiceProvider serviceProvider, IHostEnvironment environment)
    {
        _serviceProvider = serviceProvider;
        _environment = environment;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<GamesDbContext>();
        await dbContext.Database.MigrateAsync();

        if (!_environment.IsDevelopment() || await dbContext.SpotSuggestions.AnyAsync())
        {
            return;
        }

        await RaiseExperienceAsync(dbContext, LevelTenExplorer, LevelTenXp);
        await RaiseExperienceAsync(dbContext, LevelNineExplorer, LevelNineXp);
        await RaiseExperienceAsync(dbContext, SecondLevelTenExplorer, LevelTenXp);
        var now = DateTime.UtcNow;
        AddDemoSpotSuggestions(dbContext, now);
        AddMoreSuggestionsOfTheFirstExplorer(dbContext, now);
        AddSuggestionsOfTheSecondExplorer(dbContext, now);
        await dbContext.SaveChangesAsync();
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    // An explorer may already have earned XP by playing, so the demo only adds what is missing;
    // XP never goes down, so an explorer already above the target stays where they are.
    private static async Task RaiseExperienceAsync(GamesDbContext dbContext, Guid explorerId, int targetXp)
    {
        var experience = await dbContext.ExplorerExperiences
            .FirstOrDefaultAsync(candidate => candidate.TouristId == explorerId);
        if (experience is null)
        {
            dbContext.ExplorerExperiences.Add(new ExplorerExperience(explorerId, targetXp));
        }
        else if (experience.TotalXp < targetXp)
        {
            experience.Award(targetXp - experience.TotalXp);
        }
    }

    // The level ten explorer's suggestions in every state, about 110 m apart, so none blocks another.
    // They were submitted a few days apart, newest first, so the list shows them in a clear order.
    // The approved one carries the award its author got and is in the spot bank.
    private static void AddDemoSpotSuggestions(GamesDbContext dbContext, DateTime now)
    {
        var pendingCourtyard = new SpotSuggestion(LevelTenExplorer, new Location(45.2510, 19.8600),
            new SpotContent("Dvorište sa lozom", "Skriveno dvorište sa starom vinovom lozom.", SpotCategory.Courtyard,
                [DemoImage],
                [new Clue("Potraži kapiju sa gvozdenim cvetom.", null), new Clue("Loza se vidi tek iz prolaza.", null)]),
            now.AddDays(-1));

        var approvedMural = new SpotSuggestion(LevelTenExplorer, new Location(45.2520, 19.8600),
            new SpotContent("Mural sa pticama", "Mural na zadnjem zidu stare pekare.", SpotCategory.Mural,
                [DemoImage],
                [new Clue("Iza pekare.", null), new Clue("Ptice gledaju ka reci.", null)]),
            now.AddDays(-3));
        approvedMural.Approve(new XpAward(SuggestionReviewer.ApprovalXp, LevelTenXp - SuggestionReviewer.ApprovalXp, LevelTenXp));

        var rejectedShop = new SpotSuggestion(LevelTenExplorer, new Location(45.2530, 19.8600),
            new SpotContent("Radionica satova", "Mala radionica satova u prolazu.", SpotCategory.LocalShop,
                [DemoImage],
                []),
            now.AddDays(-5));
        rejectedShop.Reject("The shop has closed, so the spot can no longer be found.");

        dbContext.SpotSuggestions.AddRange(pendingCourtyard, approvedMural, rejectedShop);
        dbContext.SpotBankEntries.Add(new SpotBankEntry(approvedMural, now.AddDays(-2)));
    }

    // Two more pending suggestions, so the first explorer reaches the limit of three. The bench lies
    // about 150 m from the approved mural, so the detail map shows a spot bank entry around it; the
    // map shop was submitted two weeks ago, for the period filter.
    private static void AddMoreSuggestionsOfTheFirstExplorer(GamesDbContext dbContext, DateTime now)
    {
        var benchByTheCanal = new SpotSuggestion(LevelTenExplorer, new Location(45.2512, 19.8615),
            new SpotContent("Klupa uz kanal", "Klupa sa pogledom na stari kanal i čamce.", SpotCategory.Viewpoint,
                [DemoImage], [new Clue("Prati kanal do druge ćuprije.", null)]),
            now.AddHours(-6));

        var oldMapShop = new SpotSuggestion(LevelTenExplorer, new Location(45.2600, 19.8350),
            new SpotContent("Prodavnica starih mapa", "Mala prodavnica sa mapama grada iz prošlog veka.",
                SpotCategory.LocalShop, [DemoImage], []),
            now.AddDays(-14));

        dbContext.SpotSuggestions.AddRange(benchByTheCanal, oldMapShop);
    }

    // Three pending suggestions of the second level ten explorer, spread over the city. The gate lies
    // about 160 m from the approved mural, so its detail map shows the spot bank entry as well.
    private static void AddSuggestionsOfTheSecondExplorer(GamesDbContext dbContext, DateTime now)
    {
        var gateWithACrest = new SpotSuggestion(SecondLevelTenExplorer, new Location(45.2532, 19.8612),
            new SpotContent("Kapija sa grbom", "Kamena kapija sa grbom porodice koja je ovde živela.",
                SpotCategory.HistoricSite, [DemoImage], [new Clue("Grb je iznad vrata, ne pored njih.", null)]),
            now.AddHours(-2));

        var substationGraffiti = new SpotSuggestion(SecondLevelTenExplorer, new Location(45.2450, 19.8450),
            new SpotContent("Grafit na trafo-stanici", "Ceo zid trafo-stanice pretvoren u podvodni svet.",
                SpotCategory.Mural, [DemoImage], []),
            now.AddDays(-2));

        var chessBench = new SpotSuggestion(SecondLevelTenExplorer, new Location(45.2380, 19.8420),
            new SpotContent("Klupa sa šahovskom tablom", "Kamena klupa sa urezanom šahovskom tablom.",
                SpotCategory.Other, [DemoImage], [new Clue("Kod najstarijeg kestena u parku.", null)]),
            now.AddDays(-4));

        dbContext.SpotSuggestions.AddRange(gateWithACrest, substationGraffiti, chessBench);
    }
}
