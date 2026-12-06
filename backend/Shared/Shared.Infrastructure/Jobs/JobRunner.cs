using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Shared.Application.JobRunning;

namespace Shared.Infrastructure.Jobs;

internal sealed class JobRunner : BackgroundService
{
    private const int DefaultPollingIntervalSeconds = 5;

    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<JobRunner> _logger;
    private readonly bool _executionEnabled;
    private readonly TimeSpan _pollingInterval;

    public JobRunner(IServiceProvider serviceProvider, IConfiguration configuration, ILogger<JobRunner> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;

        var executionEnabled = configuration["Jobs:ExecutionEnabled"];
        _executionEnabled = executionEnabled is null || bool.Parse(executionEnabled);

        var pollingIntervalSeconds = configuration["Jobs:PollingIntervalSeconds"];
        _pollingInterval = TimeSpan.FromSeconds(pollingIntervalSeconds is null
            ? DefaultPollingIntervalSeconds
            : int.Parse(pollingIntervalSeconds));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_executionEnabled)
        {
            return;
        }

        using (var scope = _serviceProvider.CreateScope())
        {
            await scope.ServiceProvider.GetRequiredService<JobRunningService>().SchedulePeriodicJobsAsync();
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            foreach (var jobId in await GetDueJobIdsAsync())
            {
                await RunAsync(jobId);
            }

            await Task.Delay(_pollingInterval);
        }
    }

    private async Task<List<Guid>> GetDueJobIdsAsync()
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            return await scope.ServiceProvider.GetRequiredService<JobRunningQueries>().GetDueJobIdsAsync();
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Due scheduled jobs could not be read.");
            return [];
        }
    }

    private async Task RunAsync(Guid jobId)
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            await scope.ServiceProvider.GetRequiredService<JobRunningService>().RunAsync(jobId);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Scheduled job {JobId} could not be run.", jobId);
        }
    }
}
