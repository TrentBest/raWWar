using TheSingularityWorkshop.raWWar.Navigation;

namespace TheSingularityWorkshop.raWWar.ContractTests;

internal static class GridNavigationPlannerChecks
{
    public static void Run(Action<bool, string> check)
    {
        static NavigationGrid Grid(params string[] rows)
        {
            if (rows.Length == 0 || rows.Any(row => row.Length != rows[0].Length))
                throw new ArgumentException("Rows must form a non-empty rectangle.", nameof(rows));
            return new NavigationGrid(rows[0].Length, rows.Length,
                rows.SelectMany(row => row.Select(cell => cell == '.')));
        }

        var open = Grid(".....", ".....", ".....");
        check(GridNavigationPlanner.TryCreatePath(open, new(0, 1), new(4, 1), out var direct) &&
              direct is not null && direct.StepCount == 4 &&
              direct.Steps[^1] == new NavigationCell(4, 1),
            "Open navigation plane returns a shortest path ending at the requested destination");

        var obstacle = Grid(".....", ".###.", ".....");
        check(GridNavigationPlanner.TryCreatePath(obstacle, new(0, 1), new(4, 1), out var detour) &&
              detour is not null && detour.StepCount == 6 &&
              detour.Steps.All(obstacle.IsWalkable),
            "Navigation routes around blocked cells without crossing obstacles");

        var repeat = GridNavigationPlanner.TryCreatePath(obstacle, new(0, 1), new(4, 1), out var repeated);
        check(repeat && detour is not null && repeated is not null &&
              detour.Steps.SequenceEqual(repeated.Steps),
            "Equal navigation requests produce the same deterministic route");

        check(GridNavigationPlanner.TryCreatePath(open, new(2, 1), new(2, 1), out var stationary) &&
              stationary is not null && stationary.StepCount == 0 &&
              stationary.Start == stationary.Destination,
            "A destination equal to the actor cell produces a valid empty route");

        var disconnected = Grid(".....", "#####", ".....");
        check(!GridNavigationPlanner.TryCreatePath(disconnected, new(0, 0), new(4, 2), out var unreachable) &&
              unreachable is null,
            "Unreachable destinations fail closed without returning a partial route");

        check(!GridNavigationPlanner.TryCreatePath(obstacle, new(0, 0), new(2, 1), out _) &&
              !GridNavigationPlanner.TryCreatePath(obstacle, new(1, 1), new(0, 0), out _),
            "Blocked destinations and blocked actor origins are rejected");

        check(!GridNavigationPlanner.TryCreatePath(open, new(-1, 0), new(0, 0), out _) &&
              !GridNavigationPlanner.TryCreatePath(open, new(0, 0), new(5, 0), out _),
            "Out-of-bounds navigation coordinates are rejected");

        var invalidDimensionsRejected = false;
        try { _ = new NavigationGrid(0, 1, [true]); }
        catch (ArgumentOutOfRangeException) { invalidDimensionsRejected = true; }
        check(invalidDimensionsRejected, "Navigation plane rejects non-positive dimensions");

        var invalidCellCountRejected = false;
        try { _ = new NavigationGrid(2, 2, [true, true, true]); }
        catch (ArgumentException) { invalidCellCountRejected = true; }
        check(invalidCellCountRejected, "Navigation plane requires an exact row-major cell count");
    }
}
