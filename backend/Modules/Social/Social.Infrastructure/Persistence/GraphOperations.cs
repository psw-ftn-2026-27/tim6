namespace Social.Infrastructure.Persistence;

/// <summary>
/// The graph writes a command has recorded but not yet applied. One instance per scope, shared by the
/// graph repositories that record and the <see cref="GraphOperationsInterceptor"/> that applies.
/// Each operation is an idempotent Cypher statement, so applying it again after a failure is safe.
/// </summary>
internal sealed class GraphOperations
{
    private readonly List<GraphOperation> _operations = [];

    public IReadOnlyList<GraphOperation> Recorded => _operations;

    public void Record(string cypher, object parameters)
    {
        _operations.Add(new GraphOperation(cypher, parameters));
    }

    public void Clear()
    {
        _operations.Clear();
    }
}

internal sealed record GraphOperation(string Cypher, object Parameters);
