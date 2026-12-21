using Microsoft.Extensions.DependencyInjection;
using Shared.Contracts.Jobs;

namespace Shared.Infrastructure;

public static class JobHandlerExtensions
{
    public static IServiceCollection AddJobHandler<THandler>(this IServiceCollection services)
        where THandler : class, IJobHandler
    {
        return services.AddScoped<IJobHandler, THandler>();
    }
}
