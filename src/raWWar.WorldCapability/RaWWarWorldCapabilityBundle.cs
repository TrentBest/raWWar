using TheSingularityWorkshop.MicroBundleDomain;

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

/// <summary>
/// The portable raWWar-owned world authority. Its initial journal is runtime-local;
/// durable storage and cross-host replication remain explicit host responsibilities.
/// </summary>
public sealed class RaWWarWorldCapabilityBundle : IPortableMicroBundle, IRaWWarWorldCapability
{
    public const ulong BundleId = 3302;
    public const ulong WorldId = 330_100;
    public const ulong RuntimeIdentity = 3311;
    public const string Version = "1.0.0";
    public const string Ontology = "rawwar/world-capability";
    public const string ProviderId = "rawwar.world-authority";
    public const string ContractVersion = "1.0.0";
    public static readonly byte[] Configuration = [1, 0, 0];

    private readonly object _gate = new();
    private readonly Dictionary<Guid, long> _committedCommands = [];

    public MicroBundleDescriptor Descriptor { get; } =
        new(BundleId, Version, providers: [new MicroBundleProvider(ProviderId, ContractVersion)]);

    public ulong Id => Descriptor.Id;
    public IReadOnlyList<MicroBundleDependencyRequest> Dependencies => [];
    public PortableMicroBundleReference PortableIdentity { get; } = new(Ontology, Version);
    public IReadOnlyList<PortableMicroBundleDependency> PortableDependencies => [];
    ulong IRaWWarWorldCapability.RuntimeId => RuntimeIdentity;
    ulong IRaWWarWorldCapability.WorldId => WorldId;
    long IRaWWarWorldCapability.Revision => Revision;
    public long Revision { get; private set; }
    public bool Loaded { get; private set; }

    public void Load(IMicroBundleLoadContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (context.RuntimeId != RuntimeIdentity)
            throw new InvalidOperationException("The world authority received an unexpected runtime identity.");
        Loaded = true;
    }

    public RaWWarOrderResult IssueOrder(RaWWarOrderCommand command)
    {
        lock (_gate)
        {
            if (command.CommandId == Guid.Empty ||
                command.CommanderId == 0 ||
                command.MissionId == 0 ||
                command.TargetId == 0 ||
                !Enum.IsDefined(command.Kind) ||
                command.ExpectedRevision < 0)
            {
                return new(RaWWarOrderStatus.InvalidCommand, Revision, null, command.CommandId);
            }

            if (_committedCommands.TryGetValue(command.CommandId, out var priorSequence))
                return new(RaWWarOrderStatus.Duplicate, Revision, priorSequence, command.CommandId);

            if (command.ExpectedRevision != Revision)
                return new(RaWWarOrderStatus.RevisionConflict, Revision, null, command.CommandId);

            var sequence = checked(Revision + 1);
            _committedCommands.Add(command.CommandId, sequence);
            Revision = sequence;
            return new(RaWWarOrderStatus.Accepted, Revision, sequence, command.CommandId);
        }
    }

    public bool Arbitrate(IMicroBundleArbitrationContext context, int roundIndex)
    {
        ArgumentNullException.ThrowIfNull(context);
        return false;
    }
}
