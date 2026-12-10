using Microsoft.Extensions.DependencyInjection;
using Shared.Application.JobReading;
using Shared.Application.JobRunning;
using Shared.Application.Jobs;
using Shared.Application.JobScheduling;
using Shared.Contracts.Jobs;
using Shared.Infrastructure.Jobs;
using Shared.Infrastructure.Persistence.Jobs;

namespace Shared.Infrastructure;

internal static class SharedJobsExtensions
{
    public static IServiceCollection AddSharedJobs(this IServiceCollection services)
    {
        services.AddScoped<IScheduledJobRepository, ScheduledJobRepository>();
        services.AddScoped<IScheduledJobReadRepository, ScheduledJobReadRepository>();

        services.AddScoped<JobSchedulingService>();
        services.AddScoped<IJobScheduler>(provider => provider.GetRequiredService<JobSchedulingService>());
        services.AddScoped<JobRunningService>();
        services.AddScoped<JobRunningQueries>();
        services.AddScoped<JobReadingQueries>();

        services.AddHostedService<JobRunner>();

        return services;
    }
}
