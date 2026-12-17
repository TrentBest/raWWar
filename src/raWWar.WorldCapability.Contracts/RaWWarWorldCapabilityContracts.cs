namespace TheSingularityWorkshop.raWWar;

/// <summary>
/// Typed boundary between the Experience root and its authoritative world state.
/// This contract is raWWar-owned; generic runtime and physics services remain owned
/// by their respective Workshop domains.
/// </summary>
public interface IRaWWarWorldCapability
{
    ulong RuntimeId { get; }
    ulong WorldId { get; }
    long Revision { get; }
    RaWWarOrderResult IssueOrder(RaWWarOrderCommand command);
}

/// <summary>A deterministic command submitted to the raWWar world authority.</summary>
public readonly record struct RaWWarOrderCommand(
    Guid CommandId,
    ulong CommanderId,
    ulong MissionId,
    ulong TargetId,
    RaWWarOrderKind Kind,
    long ExpectedRevision);

public enum RaWWarOrderKind
{
    Hold = 1,
    Advance = 2,
    Withdraw = 3,
    SecureObjective = 4
}

public enum RaWWarOrderStatus
{
    Accepted,
    Duplicate,
    RevisionConflict,
    InvalidCommand
}

/// <summary>
/// A journal result. Sequence and command identity are stable; no wall-clock value
/// is introduced into the deterministic domain transition.
/// </summary>
public sealed record RaWWarOrderResult(
    RaWWarOrderStatus Status,
    long CurrentRevision,
    long? EventSequence,
    Guid CommandId);
