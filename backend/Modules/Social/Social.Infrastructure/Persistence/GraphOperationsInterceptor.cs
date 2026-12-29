using Microsoft.EntityFrameworkCore.Diagnostics;
using Neo4j.Driver;

namespace Social.Infrastructure.Persistence;

/// <summary>
/// Applies the recorded graph operations, in order, before EF writes to PostgreSQL, so the
/// <see cref="SocialDbContext"/> stays the module's single unit of work. If the graph write fails,
/// nothing reaches PostgreSQL. If PostgreSQL fails afterwards, the graph change is not undone;
/// the operations are idempotent, so the user's retry completes the command.
/// </summary>
internal sealed class GraphOperationsInterceptor : SaveChangesInterceptor
{
    private readonly IDriver _graph;
    private readonly GraphOperations _operations;

    public GraphOperationsInterceptor(IDriver graph, GraphOperations operations)
    {
        _graph = graph;
        _operations = operations;
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        foreach (var operation in _operations.Recorded)
        {
            await _graph.ExecutableQuery(operation.Cypher).WithParameters(operation.Parameters).ExecuteAsync();
        }

        _operations.Clear();
        return result;
    }
}
