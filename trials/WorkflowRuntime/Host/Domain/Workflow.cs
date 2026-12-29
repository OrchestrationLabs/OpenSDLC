using OpenSDLC.SharedKernel;

namespace OpenSDLC.Trials.WorkflowRuntime.Domain;

/// <summary>One published version of an operator's columns. The route is linear and visits every column once.</summary>
public sealed class Workflow
{
    private readonly Dictionary<string, Column> _columns;

    private Workflow(int version, string first, IReadOnlyList<Column> columns)
    {
        Version = version;
        First = columns.Single(column => column.Name == first);
        Columns = columns;
        _columns = columns.ToDictionary(column => column.Name, StringComparer.Ordinal);
    }

    public int Version { get; }

    public Column First { get; }

    public IReadOnlyList<Column> Columns { get; }

    /// <summary>Checks the columns and the route from the first one.</summary>
    public static Result<Workflow, WorkflowRefusal> Create(int version, string first, IReadOnlyList<Column> columns)
    {
        if (columns.DistinctBy(column => column.Name, StringComparer.Ordinal).Count() < columns.Count)
        {
            return WorkflowRefusal.RepeatedColumn;
        }

        if (columns.Any(column => column.Agents < 1))
        {
            return WorkflowRefusal.NoAgent;
        }

        if (columns.Any(column => column.Timeout <= TimeSpan.Zero))
        {
            return WorkflowRefusal.NoTimeout;
        }

        return RouteRefusal(first, columns) is { } refusal ? refusal : new Workflow(version, first, columns);
    }

    public Column Find(string name) => _columns[name];

    private static WorkflowRefusal? RouteRefusal(string first, IReadOnlyList<Column> columns)
    {
        var visited = new HashSet<string>(StringComparer.Ordinal);

        for (var next = first; next is not null;)
        {
            if (columns.FirstOrDefault(column => column.Name == next) is not { } column)
            {
                return WorkflowRefusal.UnknownDestination;
            }

            if (!visited.Add(column.Name))
            {
                return WorkflowRefusal.Loop;
            }

            next = column.Next;
        }

        return visited.Count < columns.Count ? WorkflowRefusal.UnreachableColumn : null;
    }
}
