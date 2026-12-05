namespace TheSingularityWorkshop.raWWar.Navigation;

/// <summary>A cell in a caller-defined, axis-aligned navigation plane.</summary>
public readonly record struct NavigationCell(int X, int Y);

/// <summary>
/// Immutable walkability snapshot for a bounded navigation plane.
/// Cells are indexed row-major from the upper-left: index = Y * Width + X.
/// This is a coarse navigation contract, not collision geometry or a physics world.
/// </summary>
public sealed class NavigationGrid
{
    private readonly bool[] _walkable;

    public NavigationGrid(int width, int height, IEnumerable<bool> walkable)
    {
        ArgumentNullException.ThrowIfNull(walkable);
        if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
        if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));
        var cells = walkable.ToArray();
        if (cells.Length != checked(width * height))
            throw new ArgumentException("Walkability data must contain exactly width × height cells.", nameof(walkable));
        Width = width;
        Height = height;
        _walkable = cells;
    }

    public int Width { get; }
    public int Height { get; }

    public bool Contains(NavigationCell cell) =>
        cell.X >= 0 && cell.Y >= 0 && cell.X < Width && cell.Y < Height;

    public bool IsWalkable(NavigationCell cell) =>
        Contains(cell) && _walkable[cell.Y * Width + cell.X];
}

/// <summary>A deterministic route through walkable cells, excluding the starting cell.</summary>
public sealed class NavigationPath
{
    internal NavigationPath(NavigationCell start, NavigationCell destination, NavigationCell[] steps)
    {
        Start = start;
        Destination = destination;
        Steps = Array.AsReadOnly(steps);
    }

    public NavigationCell Start { get; }
    public NavigationCell Destination { get; }
    public IReadOnlyList<NavigationCell> Steps { get; }
    public int StepCount => Steps.Count;
}

/// <summary>
/// Deterministic four-neighbour breadth-first navigation over an immutable walkability snapshot.
/// Neighbor order is north, west, east, south, making equal-length route selection repeatable.
/// The planner proposes a route; it does not move an actor or authorize a world interaction.
/// </summary>
public static class GridNavigationPlanner
{
    private static readonly (int X, int Y)[] NeighborOffsets =
    [
        (0, -1),
        (-1, 0),
        (1, 0),
        (0, 1)
    ];

    public static bool TryCreatePath(
        NavigationGrid grid,
        NavigationCell start,
        NavigationCell destination,
        out NavigationPath? path)
    {
        ArgumentNullException.ThrowIfNull(grid);
        path = null;

        if (!grid.IsWalkable(start) || !grid.IsWalkable(destination))
            return false;

        if (start == destination)
        {
            path = new NavigationPath(start, destination, []);
            return true;
        }

        var queue = new Queue<NavigationCell>();
        var visited = new HashSet<NavigationCell> { start };
        var parent = new Dictionary<NavigationCell, NavigationCell>();
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            foreach (var offset in NeighborOffsets)
            {
                var next = new NavigationCell(current.X + offset.X, current.Y + offset.Y);
                if (!grid.IsWalkable(next) || !visited.Add(next))
                    continue;

                parent.Add(next, current);
                if (next == destination)
                {
                    path = Reconstruct(start, destination, parent);
                    return true;
                }

                queue.Enqueue(next);
            }
        }

        return false;
    }

    private static NavigationPath Reconstruct(
        NavigationCell start,
        NavigationCell destination,
        IReadOnlyDictionary<NavigationCell, NavigationCell> parent)
    {
        var reverse = new List<NavigationCell>();
        var cursor = destination;
        while (cursor != start)
        {
            reverse.Add(cursor);
            cursor = parent[cursor];
        }

        reverse.Reverse();
        return new NavigationPath(start, destination, [.. reverse]);
    }
}
