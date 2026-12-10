using Games.Domain.Challenges;
using Games.Domain.ExplorerExperiences;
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
        dbContext.SpotSuggestions.AddRange(CreateDemoSpotSuggestions());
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
    private static List<SpotSuggestion> CreateDemoSpotSuggestions()
    {
        var now = DateTime.UtcNow;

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
        approvedMural.Approve();

        var rejectedShop = new SpotSuggestion(LevelTenExplorer, new Location(45.2530, 19.8600),
            new SpotContent("Radionica satova", "Mala radionica satova u prolazu.", SpotCategory.LocalShop,
                [DemoImage],
                []),
            now.AddDays(-5));
        rejectedShop.Reject("The shop has closed, so the spot can no longer be found.");

        return [pendingCourtyard, approvedMural, rejectedShop];
    }
}
