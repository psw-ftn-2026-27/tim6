using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Neo4j.Driver;
using Social.Domain.Blogs;

namespace Social.Infrastructure.Persistence;

internal sealed class SocialModuleInitializer : IHostedService
{
    private static readonly Guid FirstExplorer = Guid.Parse("20000000-0000-0000-0000-000000000001");
    private static readonly Guid SecondExplorer = Guid.Parse("20000000-0000-0000-0000-000000000002");
    private static readonly Guid ThirdExplorer = Guid.Parse("20000000-0000-0000-0000-000000000003");

    private const string DemoImage = "/api/shared/images/explorer-demo.jpg";

    private readonly IServiceProvider _serviceProvider;
    private readonly IHostEnvironment _environment;

    public SocialModuleInitializer(IServiceProvider serviceProvider, IHostEnvironment environment)
    {
        _serviceProvider = serviceProvider;
        _environment = environment;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<SocialDbContext>();
        var graph = scope.ServiceProvider.GetRequiredService<IDriver>();
        await EnsureUniqueUsersAsync(graph);
        await CopyFollowsToGraphAsync(dbContext, graph);
        await dbContext.Database.MigrateAsync();

        if (_environment.IsDevelopment() && !await dbContext.Blogs.AnyAsync())
        {
            dbContext.Blogs.AddRange(CreateDemoBlogs());
            await dbContext.SaveChangesAsync();
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    /// <summary>
    /// One node per user, so MERGE never creates a second node for the same user, even when two
    /// commands run at once. The constraint also indexes the lookup by id.
    /// </summary>
    private static async Task EnsureUniqueUsersAsync(IDriver graph)
    {
        await graph.ExecutableQuery(
                "CREATE CONSTRAINT user_id_unique IF NOT EXISTS FOR (user:User) REQUIRE user.id IS UNIQUE")
            .ExecuteAsync();
    }

    /// <summary>
    /// Follows used to live in the PostgreSQL table <c>Follows</c>. While that table exists, its rows are
    /// copied to the graph, and the EF migration that runs next drops it, so this step runs once per
    /// environment. MERGE makes the copy idempotent: an interrupted copy completes on the next start
    /// without duplicating follows. The rows have no creation time, so they get the time of the copy.
    /// </summary>
    private static async Task CopyFollowsToGraphAsync(SocialDbContext dbContext, IDriver graph)
    {
        if (!await dbContext.Database.CanConnectAsync())
        {
            return;
        }

        var followsTableExists = await dbContext.Database
            .SqlQueryRaw<bool>("""SELECT to_regclass('social."Follows"') IS NOT NULL AS "Value" """)
            .SingleAsync();
        if (!followsTableExists)
        {
            return;
        }

        var follows = await dbContext.Database
            .SqlQueryRaw<FollowRow>("""SELECT "FollowerId", "FollowedUserId" FROM social."Follows" """)
            .ToListAsync();

        await graph.ExecutableQuery("""
                UNWIND $follows AS follow
                MERGE (follower:User {id: follow.followerId})
                MERGE (followed:User {id: follow.followedUserId})
                MERGE (follower)-[follows:FOLLOWS]->(followed)
                ON CREATE SET follows.createdAt = $migratedAt
                """)
            .WithParameters(new
            {
                follows = follows.Select(follow => new Dictionary<string, object>
                {
                    ["followerId"] = follow.FollowerId.ToString(),
                    ["followedUserId"] = follow.FollowedUserId.ToString()
                }).ToList(),
                migratedAt = DateTime.UtcNow
            })
            .ExecuteAsync();
    }

    private static List<Blog> CreateDemoBlogs()
    {
        var domain = new Blog(SecondExplorer, "Šta je Explorer",
            "Explorer je platforma za istraživanje turističkih tura. Autori sastavljaju ture od ključnih tačaka, a istraživači ih prolaze, igraju igre na mapi i dele utiske u zajednici.",
            [DemoImage]);
        domain.Publish();
        domain.AddComment(FirstExplorer, "Savet: pre kodiranja pročitajte opis svog modula i njegovih veza sa drugim modulima.");
        domain.AddComment(SecondExplorer, "Sinergije između modula su najzanimljiviji deo projekta. Srećno!");
        domain.AddComment(ThirdExplorer, "Razgovarajte sa timom koji radi modul od kog zavisite što ranije.");

        var server = new Blog(SecondExplorer, "Kako je organizovan server",
            "Server je modularni monolit na ASP.NET Core platformi. Svaki modul ima svoju šemu u bazi, svoje slojeve i svoj javni ugovor prema drugim modulima.",
            [DemoImage]);
        server.Publish();
        server.AddComment(FirstExplorer, "Savet: poslovna pravila idu u agregat, a ne u servis ili kontroler.");
        server.AddComment(SecondExplorer, "Pokrenite integracione testove pre svakog slanja izmena. Srećno sa migracijama!");
        server.AddComment(ThirdExplorer, "Kad kompajler odbije referencu između projekata, to je namerno.");

        var client = new Blog(ThirdExplorer, "Kako je organizovan klijent",
            "Klijent je Angular aplikacija čiji moduli prate module servera. Tipovi za komunikaciju sa serverom se pišu ručno, kao verni odraz DTO-ova sa servera.",
            [DemoImage]);
        client.Publish();
        client.AddComment(FirstExplorer, "Savet: držite se strukture referentnog modula, čak i kad deluje jednostavno.");
        client.AddComment(SecondExplorer, "Frontend nije strašan koliko izgleda. Srećno!");
        client.AddComment(ThirdExplorer, "Kad menjate DTO na serveru, u istoj izmeni ažurirajte i njegov tip na klijentu.");

        var knowledgeBase = new Blog(ThirdExplorer, "Baza znanja kursa",
            "U direktorijumu docs/knowledge-base se nalaze lekcije koje objašnjavaju svaki koncept koji projekat koristi, od arhitekture modula do migracija baze.",
            [DemoImage]);
        knowledgeBase.Publish();
        knowledgeBase.AddComment(FirstExplorer, "Savet: krenite od INDEX.md i pratite preduslove svake lekcije.");
        knowledgeBase.AddComment(SecondExplorer, "Primeri u lekcijama su pojednostavljeni i namerno se razlikuju od projekta.");
        knowledgeBase.AddComment(ThirdExplorer, "Pročitajte lekciju pre nego što pitate. Srećno sa učenjem!");

        return [domain, server, client, knowledgeBase];
    }

    private sealed class FollowRow
    {
        public Guid FollowerId { get; set; }
        public Guid FollowedUserId { get; set; }
    }
}
