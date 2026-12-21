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

        _executionEnabled = bool.TryParse(configuration["Jobs:ExecutionEnabled"], out var executionEnabled)
            ? executionEnabled
            : true;
        _pollingInterval = TimeSpan.FromSeconds(
            int.TryParse(configuration["Jobs:PollingIntervalSeconds"], out var pollingIntervalSeconds)
                ? pollingIntervalSeconds
                : DefaultPollingIntervalSeconds);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_executionEnabled)
        {
            return;
        }

        var periodicJobsScheduled = false;
        while (!stoppingToken.IsCancellationRequested)
        {
            if (!periodicJobsScheduled)
            {
                periodicJobsScheduled = await SchedulePeriodicJobsAsync();
            }

            await RunDueJobsAsync();
            await Task.Delay(_pollingInterval, stoppingToken);
        }
    }

    private async Task<bool> SchedulePeriodicJobsAsync()
    {
        try
        {
            using var scope = _serviceProvider.CreateScope();
            await scope.ServiceProvider.GetRequiredService<JobRunningService>().SchedulePeriodicJobsAsync();
            return true;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Periodic jobs could not be scheduled.");
            return false;
        }
    }

    private async Task RunDueJobsAsync()
    {
        foreach (var jobId in await GetDueJobIdsAsync())
        {
            await RunAsync(jobId);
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
