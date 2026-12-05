namespace TheSingularityWorkshop.raWWar.Navigation;

/// <summary>Lifecycle of a host-neutral, grid-based actor locomotion request.</summary>
public enum ActorLocomotionStatus
{
    Moving,
    Arrived,
    Blocked,
    Interrupted
}

/// <summary>
/// Immutable progress through a previously planned route. Advancement is bounded to one cell
/// and revalidates that cell against the host's current walkability snapshot.
/// This is not time-based movement, collision response, or a character controller.
/// </summary>
public sealed class ActorLocomotionState
{
    private readonly NavigationCell[] _remainingSteps;

    private ActorLocomotionState(
        NavigationCell currentCell,
        NavigationCell destination,
        NavigationCell[] remainingSteps,
        ActorLocomotionStatus status)
    {
        CurrentCell = currentCell;
        Destination = destination;
        _remainingSteps = remainingSteps;
        RemainingSteps = Array.AsReadOnly(_remainingSteps);
        Status = status;
    }

    public NavigationCell CurrentCell { get; }
    public NavigationCell Destination { get; }
    public IReadOnlyList<NavigationCell> RemainingSteps { get; }
    public ActorLocomotionStatus Status { get; }
    public bool IsTerminal => Status != ActorLocomotionStatus.Moving;

    /// <summary>Creates movement state only when the route begins at the actor's current cell.</summary>
    public static bool TryBegin(
        NavigationGrid currentGrid,
        NavigationCell actorCell,
        NavigationPath path,
        out ActorLocomotionState? state)
    {
        ArgumentNullException.ThrowIfNull(currentGrid);
        ArgumentNullException.ThrowIfNull(path);
        state = null;

        if (!currentGrid.IsWalkable(actorCell) || path.Start != actorCell)
            return false;

        var previous = actorCell;
        foreach (var step in path.Steps)
        {
            var distance = Math.Abs(step.X - previous.X) + Math.Abs(step.Y - previous.Y);
            if (distance != 1 || !currentGrid.IsWalkable(step))
                return false;
            previous = step;
        }

        if (previous != path.Destination)
            return false;

        var steps = path.Steps.ToArray();
        state = new ActorLocomotionState(
            actorCell,
            path.Destination,
            steps,
            steps.Length == 0 ? ActorLocomotionStatus.Arrived : ActorLocomotionStatus.Moving);
        return true;
    }

    /// <summary>Advances at most one cell, revalidating against the latest supplied grid.</summary>
    public bool TryAdvance(NavigationGrid currentGrid, out ActorLocomotionState next)
    {
        ArgumentNullException.ThrowIfNull(currentGrid);
        if (Status != ActorLocomotionStatus.Moving)
        {
            next = this;
            return false;
        }

        var candidate = _remainingSteps[0];
        if (!currentGrid.IsWalkable(CurrentCell) || !currentGrid.IsWalkable(candidate))
        {
            next = new ActorLocomotionState(
                CurrentCell, Destination, _remainingSteps, ActorLocomotionStatus.Blocked);
            return true;
        }

        var remaining = _remainingSteps[1..];
        next = new ActorLocomotionState(
            candidate,
            Destination,
            remaining,
            remaining.Length == 0 ? ActorLocomotionStatus.Arrived : ActorLocomotionStatus.Moving);
        return true;
    }

    /// <summary>Stops the request without changing the actor's last committed cell.</summary>
    public ActorLocomotionState Interrupt() =>
        Status == ActorLocomotionStatus.Moving
            ? new ActorLocomotionState(CurrentCell, Destination, _remainingSteps, ActorLocomotionStatus.Interrupted)
            : this;
}
