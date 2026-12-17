namespace TheSingularityWorkshop.raWWar;

/// <summary>
/// Typed boundary between the Experience root and the host-resolved authoritative
/// world service. Event identity and payload conflict semantics use raWWar History V1.
/// </summary>
public interface IRaWWarWorldCapability
{
    ulong RuntimeId { get; }
    ulong WorldId { get; }
    long Revision { get; }
    RaWWarOrderResult IssueOrder(RaWWarOrderCommand command);
}

/// <summary>
/// A mission-order command. Event identity is derived by the authority from its configured
/// world seed/model/address plus EventOrdinal and the domain-defined logical-time key.
/// </summary>
public readonly record struct RaWWarOrderCommand(
    ulong CommanderId,
    ulong MissionId,
    ulong TargetId,
    RaWWarOrderKind Kind,
    ulong EventOrdinal,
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
    IdentityConflict,
    RevisionConflict,
    InvalidCommand
}

/// <summary>
/// Result of applying an order to the in-memory authoritative event history.
/// EventIdentity is the existing SimulationEventId V1 SHA-256 identity.
/// </summary>
public sealed record RaWWarOrderResult(
    RaWWarOrderStatus Status,
    long CurrentRevision,
    long? EventSequence,
    string? EventIdentity);
