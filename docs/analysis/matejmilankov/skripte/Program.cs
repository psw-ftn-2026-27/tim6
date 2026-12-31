using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using Identity.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Payment.Application;
using Payment.Application.Cart;
using Payment.Application.Catalog;
using Payment.Application.GroupPurchasing;
using Payment.Application.Purchase;
using Payment.Application.SalesOverview;
using Payment.Domain.Carts;
using Payment.Infrastructure;
using Shared.Contracts.Jobs;

static Guid Id(string k) // same bytes as Postgres md5(k)::uuid
    => Guid.Parse(Convert.ToHexString(MD5.HashData(Encoding.UTF8.GetBytes(k))));

var cs = "Host=127.0.0.1;Port=55999;Database=perf;Username=postgres;Password=perf;Command Timeout=300";
var explain = args.Contains("explain");
if (explain) cs += ";Pooling=false;Options=-c auto_explain.log_min_duration=0 -c auto_explain.log_analyze=on -c auto_explain.log_buffers=on";
var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["ConnectionStrings:Database"] = cs }).Build();
var services = new ServiceCollection();
services.AddLogging();
services.AddPaymentModule(config);
services.AddSingleton<IIdentityApi, FakeIdentity>();
services.AddSingleton<IJobScheduler, FakeJobs>();
var root = services.BuildServiceProvider();
DiagnosticListener.AllListeners.Subscribe(new ListenerObserver());

if (args[0] == "migrate")
{
    using var s = root.CreateScope();
    await ((DbContext)s.ServiceProvider.GetRequiredService<IUnitOfWork>()).Database.MigrateAsync();
    Console.WriteLine("migrated"); return;
}
if (args[0] == "compare")
{
    foreach (var (page, only, order) in new[] { (1, false, false), (90, false, false), (1, true, false), (10, true, true), (1, false, true), (15, false, true), (16, false, true) })
    {
        var r = new string[2];
        for (var v = 0; v < 2; v++)
        {
            Environment.SetEnvironmentVariable("VARIANT", v.ToString());
            using var s = root.CreateScope();
            r[v] = System.Text.Json.JsonSerializer.Serialize(await s.ServiceProvider.GetRequiredService<CatalogQueries>().GetOfferAsync(page, 100, only, order));
        }
        Console.WriteLine($"page={page} onlyDiscounted={only} orderByDiscount={order} same={r[0] == r[1]} bytes={r[0].Length}");
    }
    return;
}
if (args[0] == "lostupdate")
{
    var user = Id("user4999");
    using var a = root.CreateScope(); using var b = root.CreateScope();
    var da = (DbContext)a.ServiceProvider.GetRequiredService<IUnitOfWork>();
    var db = (DbContext)b.ServiceProvider.GetRequiredService<IUnitOfWork>();
    var jobCart = await da.Set<Cart>().SingleAsync(c => c.UserId == user);
    var userCart = await db.Set<Cart>().SingleAsync(c => c.UserId == user);
    var before = userCart.Items.Count;
    userCart.AddItem(Id("ent8888"), "added by user", 5); await db.SaveChangesAsync();
    jobCart.ChangeItemPrice(Id("ent6"), 42); await da.SaveChangesAsync();
    using var c2 = root.CreateScope();
    var final = await ((DbContext)c2.ServiceProvider.GetRequiredService<IUnitOfWork>()).Set<Cart>().SingleAsync(c => c.UserId == user);
    Console.WriteLine($"before={before} expected={before + 1} actual={final.Items.Count} userItemPresent={final.Items.Any(i => i.EntityId == Id("ent8888"))}");
    return;
}

var list = new List<(string G, string Name, bool Write, Func<IServiceProvider, Task> Run)>
{
    ("offer","offer p1 by name", false, sp => sp.GetRequiredService<CatalogQueries>().GetOfferAsync(1, 20, false, false)),
    ("offer","offer p400 by name", false, sp => sp.GetRequiredService<CatalogQueries>().GetOfferAsync(400, 20, false, false)),
    ("offer","offer p1 onlyDiscounted", false, sp => sp.GetRequiredService<CatalogQueries>().GetOfferAsync(1, 20, true, false)),
    ("offer","offer p1 orderByDiscount", false, sp => sp.GetRequiredService<CatalogQueries>().GetOfferAsync(1, 20, false, true)),
    ("offer","current prices 100 ids", false, sp => sp.GetRequiredService<CatalogQueries>().GetCurrentPricesAsync(Enumerable.Range(1, 100).Select(i => Id("ent" + i)))),
    ("offer","sales overview 5000 sales", false, sp => sp.GetRequiredService<SalesOverviewQueries>().GetMineAsync(Id("user1"))),
};
foreach (var (u, d) in new[] { (1001, "5t/4p/0s"), (1002, "20t/20p/0s"), (1003, "50t/50p/0s"), (1005, "100t/100p/0s"), (1004, "50t/50p/50s") })
    list.Add(("cart", "cart GET " + d, false, sp => sp.GetRequiredService<CartQueries>().GetAsync(Id("user" + u))));
list.Add(("cart", "cart add product", true, sp => sp.GetRequiredService<CartService>().AddProductAsync(Id("user1001"), Id("ent7777"))));
foreach (var (u, d) in new[] { (2004, "small author"), (2001, "author 0t/0p/5000s"), (2002, "author 5t/5p/5000s"), (2003, "author 10t/10p/5000s") })
    list.Add(("purchase", "purchase " + d, true, sp => sp.GetRequiredService<PurchaseService>().PurchaseCartAsync(Id("user" + u))));
foreach (var (g, d) in new[] { (1, "5 x 5t/4p/0s"), (2, "5 x 20t/20p/20s"), (3, "5 small, author 10/10/5000") })
{
    var org = g == 1 ? 3001 : g == 2 ? 3011 : 3021;
    list.Add(("group", "group GET " + d, false, sp => sp.GetRequiredService<GroupPurchasingQueries>().GetByIdAsync(Id("user" + org), Id("gp" + g))));
    list.Add(("group", "group COMPLETE " + d, true, sp => sp.GetRequiredService<GroupPurchasingService>().CompleteAsync(Id("user" + org), Id("gp" + g))));
}
foreach (var (d, n) in new[] { (1, "few carts"), (2, "5k carts"), (3, "25k carts") })
{
    list.Add(("jobs", "job start " + n, true, sp => sp.GetRequiredService<CartService>().StartDiscountInCartsAsync(Id("disc" + d))));
}
list.Add(("jobs", "job end 5k carts", true, sp => sp.GetRequiredService<CartService>().EndDiscountInCartsAsync(Id("disc2"))));

Console.WriteLine($"{"scenario",-40}{"n",4}{"p50ms",9}{"maxms",9}{"cmds",6}{"rows",9}{"affected",9}{"allocMB",9}");
foreach (var sc in list.Where(x => (args[0] == "all" || args[0].Split((char)44).Contains(x.G)) || (Environment.GetEnvironmentVariable("ONLY") is { } o && x.Name.Contains(o))))
{
    async Task<double> Once()
    {
        using var scope = root.CreateScope();
        var ctx = (DbContext)scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        await ctx.Database.OpenConnectionAsync();
        // Writes run in a transaction that is rolled back, so every run sees the same data (commit cost excluded).
        await using var tx = sc.Write ? await ctx.Database.BeginTransactionAsync() : null;
        Stats.Reset();
        var sw = Stopwatch.StartNew();
        await sc.Run(scope.ServiceProvider);
        var ms = sw.Elapsed.TotalMilliseconds;
        if (tx is not null) await tx.RollbackAsync();
        return ms;
    }
    try
    {
        if (explain) { Console.WriteLine("## " + sc.Name); await Once(); continue; }
        for (var w = 0; w < 2; w++) await Once();
        var t = new List<double>(); var budget = Stopwatch.StartNew(); double alloc = 0;
        while (t.Count < 3 || (t.Count < 20 && budget.ElapsedMilliseconds < 2500))
        {
            var a0 = GC.GetTotalAllocatedBytes(); t.Add(await Once()); alloc = (GC.GetTotalAllocatedBytes() - a0) / 1048576.0;
        }
        t.Sort();
        Console.WriteLine($"{sc.Name,-40}{t.Count,4}{t[t.Count / 2],9:F1}{t[^1],9:F1}{Stats.Commands,6}{Stats.Rows,9}{Stats.Affected,9}{alloc,9:F1}");
    }
    catch (Exception e) { Console.WriteLine($"{sc.Name,-40} FAILED {e.GetType().Name}: {e.Message}"); }
}

static class Stats
{
    public static int Commands, Rows, Affected;
    public static void Reset() { Commands = Rows = Affected = 0; }
}
sealed class ListenerObserver : IObserver<DiagnosticListener>, IObserver<KeyValuePair<string, object?>>
{
    public void OnNext(DiagnosticListener l) { if (l.Name == "Microsoft.EntityFrameworkCore") l.Subscribe(this); }
    public void OnNext(KeyValuePair<string, object?> e)
    {
        if (e.Value is CommandExecutedEventData) Interlocked.Increment(ref Stats.Commands);
        if (e.Value is DataReaderDisposingEventData d) { Stats.Rows += d.ReadCount; if (d.RecordsAffected > 0) Stats.Affected += d.RecordsAffected; }
    }
    public void OnCompleted() { } public void OnError(Exception e) { }
}
sealed class FakeIdentity : IIdentityApi
{
    public Task<UserSummaryDto?> GetUserByIdAsync(Guid id) => Task.FromResult<UserSummaryDto?>(new(id, "a@b"));
    public Task<Dictionary<Guid, UserSummaryDto>> GetUsersByIdsAsync(IEnumerable<Guid> ids) => Task.FromResult(ids.Distinct().ToDictionary(i => i, i => new UserSummaryDto(i, "a@b")));
    public Task<UserSummaryDto?> GetUserByEmailAsync(string e) => Task.FromResult<UserSummaryDto?>(null);
    public Task<Dictionary<string, UserSummaryDto>> GetUsersByEmailsAsync(IEnumerable<string> e) => Task.FromResult(new Dictionary<string, UserSummaryDto>());
    public Task<UserSearchPageDto> SearchUsersAsync(string s, int p, int z) => Task.FromResult(new UserSearchPageDto([], 0));
}
sealed class FakeJobs : IJobScheduler
{
    public Task ScheduleAsync(string n, Guid e, DateTime d) => Task.CompletedTask;
    public Task CancelAsync(string n, Guid e) => Task.CompletedTask;
}
