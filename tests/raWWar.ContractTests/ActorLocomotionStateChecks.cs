using TheSingularityWorkshop.raWWar.Navigation;

namespace TheSingularityWorkshop.raWWar.ContractTests;

internal static class ActorLocomotionStateChecks
{
    public static void Run(Action<bool, string> check)
    {
        static NavigationGrid Grid(params string[] rows) =>
            new(rows[0].Length, rows.Length, rows.SelectMany(row => row.Select(cell => cell == '.')));

        var open = Grid(".....");
        var planned = GridNavigationPlanner.TryCreatePath(open, new(0, 0), new(3, 0), out var path);
        check(planned && path is not null &&
              ActorLocomotionState.TryBegin(open, new(0, 0), path!, out var state) &&
              state is not null && state.Status == ActorLocomotionStatus.Moving &&
              state.CurrentCell == new NavigationCell(0, 0) && state.RemainingSteps.Count == 3,
            "Actor locomotion begins only from the route origin and retains immutable route progress");

        if (path is not null && ActorLocomotionState.TryBegin(open, new(0, 0), path, out var moving) && moving is not null)
        {
            check(moving.TryAdvance(open, out var first) &&
                  first.CurrentCell == new NavigationCell(1, 0) &&
                  first.RemainingSteps.Count == 2 &&
                  first.Status == ActorLocomotionStatus.Moving,
                "A locomotion tick advances at most one validated grid cell");

            var advancedSecond = first.TryAdvance(open, out var second);
            var advancedArrival = second.TryAdvance(open, out var arrived);
            check(advancedSecond &&
                  second.CurrentCell == new NavigationCell(2, 0) &&
                  advancedArrival &&
                  arrived.CurrentCell == new NavigationCell(3, 0) &&
                  arrived.Status == ActorLocomotionStatus.Arrived &&
                  arrived.RemainingSteps.Count == 0,
                "Actor locomotion reaches the destination and enters a terminal arrived state");

            var interrupted = first.Interrupt();
            check(interrupted.Status == ActorLocomotionStatus.Interrupted &&
                  interrupted.CurrentCell == first.CurrentCell &&
                  !interrupted.TryAdvance(open, out var unchanged) &&
                  ReferenceEquals(interrupted, unchanged),
                "Interruption preserves the last committed cell and prevents further advancement");

            var changedWorld = Grid("..#..");
            check(first.TryAdvance(changedWorld, out var blocked) &&
                  blocked.Status == ActorLocomotionStatus.Blocked &&
                  blocked.CurrentCell == first.CurrentCell &&
                  blocked.RemainingSteps.SequenceEqual(first.RemainingSteps),
                "A newly blocked next cell stops movement without moving the actor");

            var actorNoLongerWalkable = Grid(".#...");
            check(first.TryAdvance(actorNoLongerWalkable, out var invalidated) &&
                  invalidated.Status == ActorLocomotionStatus.Blocked &&
                  invalidated.CurrentCell == first.CurrentCell,
                "A newly invalidated actor cell also stops movement");

            check(!arrived.TryAdvance(open, out var terminalUnchanged) &&
                  ReferenceEquals(arrived, terminalUnchanged),
                "Terminal locomotion states cannot advance");
        }

        check(path is not null &&
              !ActorLocomotionState.TryBegin(open, new(1, 0), path, out _) &&
              !ActorLocomotionState.TryBegin(Grid("..#.."), new(0, 0), path, out _),
            "Locomotion rejects a mismatched origin or a route invalidated before movement begins");

        var stationaryGrid = Grid("...");
        check(GridNavigationPlanner.TryCreatePath(stationaryGrid, new(1, 0), new(1, 0), out var stationaryPath) &&
              stationaryPath is not null &&
              ActorLocomotionState.TryBegin(stationaryGrid, new(1, 0), stationaryPath, out var stationary) &&
              stationary is not null && stationary.Status == ActorLocomotionStatus.Arrived &&
              stationary.RemainingSteps.Count == 0,
            "A stationary request begins already arrived without a phantom movement tick");
    }
}
