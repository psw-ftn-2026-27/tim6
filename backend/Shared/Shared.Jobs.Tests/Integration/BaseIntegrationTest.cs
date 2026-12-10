using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Shared.Infrastructure;
using Shared.Infrastructure.Persistence;
using Shared.Jobs.Tests.Integration.JobHandlers;
using Shared.Jobs.Tests.Integration.Seeds;
using Shared.Tests;
using Xunit;

namespace Shared.Jobs.Tests.Integration;

public sealed class SharedJobsApiFactory : ExplorerApiFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureServices(services =>
        {
            services.AddScoped<HandledJobs>();
            services.AddJobHandler<RecordingJobHandler>();
            services.AddJobHandler<FailingJobHandler>();
            services.AddJobHandler<PeriodicJobHandler>();
            services.AddJobHandler<UnscheduledPeriodicJobHandler>();
        });
    }
}

[CollectionDefinition("Integration")]
public sealed class IntegrationCollection : ICollectionFixture<SharedJobsApiFactory>;

[Collection("Integration")]
public abstract class BaseIntegrationTest
{
    protected static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    protected readonly SharedJobsApiFactory Factory;

    protected BaseIntegrationTest(SharedJobsApiFactory factory)
    {
        Factory = factory;
        Factory.Reseed<SharedDbContext>(SharedSeed.All);
    }
}
