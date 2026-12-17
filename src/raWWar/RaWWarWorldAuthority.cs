#if WORKSHOP_USE_REPOSITORY_SOURCES
using System.Buffers.Binary;
using TheSingularityWorkshop.raWWar.History;

namespace TheSingularityWorkshop.raWWar;

/// <summary>
/// Host-resolved raWWar world authority. It extends the existing SimulationEventId V1
/// and InMemoryEventHistory contracts; it does not create a parallel command GUID system.
/// The current ledger is volatile and runtime-local, not durable storage.
/// </summary>
public sealed class RaWWarWorldAuthority : IRaWWarWorldCapability
{
    public const string EventDomain = "mission.order-issued";
    private static readonly byte[] PayloadMagic = "RWMO"u8.ToArray();
    private readonly object _gate = new();
    private readonly ulong _worldSeed;
    private readonly string _simulationModelVersion;
    private readonly byte[] _canonicalAddress;
    private readonly InMemoryEventHistory _history;
    private long _revision;

    public RaWWarWorldAuthority(
        ulong runtimeId,
        ulong worldId,
        ulong worldSeed,
        string simulationModelVersion,
        ReadOnlySpan<byte> canonicalAddress,
        InMemoryEventHistory? history = null)
    {
        if (runtimeId == 0) throw new ArgumentOutOfRangeException(nameof(runtimeId));
        if (worldId == 0) throw new ArgumentOutOfRangeException(nameof(worldId));
        ArgumentException.ThrowIfNullOrWhiteSpace(simulationModelVersion);
        if (canonicalAddress.IsEmpty)
            throw new ArgumentException("A canonical world/entity address is required.", nameof(canonicalAddress));

        RuntimeId = runtimeId;
        WorldId = worldId;
        _worldSeed = worldSeed;
        _simulationModelVersion = simulationModelVersion;
        _canonicalAddress = canonicalAddress.ToArray();
        _history = history ?? new InMemoryEventHistory();
        var existing = _history.ReadOrdered(
            _worldSeed, _simulationModelVersion, EventDomain, _canonicalAddress);
        _revision = existing.Count == 0 ? 0 : checked((long)existing.Max(item => item.EventOrdinal));
    }

    public ulong RuntimeId { get; }
    public ulong WorldId { get; }
    public long Revision
    {
        get { lock (_gate) return _revision; }
    }

    public RaWWarOrderResult IssueOrder(RaWWarOrderCommand command)
    {
        lock (_gate)
        {
            if (_revision == long.MaxValue ||
                command.CommanderId == 0 ||
                command.MissionId == 0 ||
                command.TargetId == 0 ||
                !Enum.IsDefined(command.Kind) ||
                command.ExpectedRevision < 0 ||
                command.EventOrdinal == 0 ||
                command.EventOrdinal > long.MaxValue)
            {
                return new(RaWWarOrderStatus.InvalidCommand, _revision, null, null);
            }

            var logicalTimeKey = $"tick:{command.EventOrdinal:D20}";
            var candidate = SimulationEvent.Create(
                _worldSeed,
                _simulationModelVersion,
                _canonicalAddress,
                EventDomain,
                command.EventOrdinal,
                logicalTimeKey,
                EncodePayload(command));

            var stream = _history.ReadOrdered(
                _worldSeed, _simulationModelVersion, EventDomain, _canonicalAddress);
            var existing = stream.FirstOrDefault(item => item.Id == candidate.Id);
            if (existing is not null)
            {
                return existing.HasSameContent(candidate)
                    ? new(RaWWarOrderStatus.Duplicate, _revision, checked((long)existing.EventOrdinal), existing.Id.Value)
                    : new(RaWWarOrderStatus.IdentityConflict, _revision, checked((long)existing.EventOrdinal), existing.Id.Value);
            }

            if (command.ExpectedRevision != _revision ||
                command.EventOrdinal != checked((ulong)(_revision + 1)))
            {
                return new(RaWWarOrderStatus.RevisionConflict, _revision, null, candidate.Id.Value);
            }

            var commit = _history.Commit(candidate);
            if (commit == EventCommitResult.IdentityConflict)
                return new(RaWWarOrderStatus.IdentityConflict, _revision, checked((long)command.EventOrdinal), candidate.Id.Value);
            if (commit == EventCommitResult.AlreadyCommitted)
            {
                _revision = Math.Max(_revision, checked((long)command.EventOrdinal));
                return new(RaWWarOrderStatus.Duplicate, _revision, checked((long)command.EventOrdinal), candidate.Id.Value);
            }

            _revision = checked(_revision + 1);
            return new(RaWWarOrderStatus.Accepted, _revision, checked((long)command.EventOrdinal), candidate.Id.Value);
        }
    }

    private static byte[] EncodePayload(RaWWarOrderCommand command)
    {
        // Canonical RWMO V1 payload: magic/version, commander, mission, target,
        // order kind, and expected revision. All integers are big-endian.
        var payload = new byte[4 + 1 + sizeof(ulong) * 3 + sizeof(int) + sizeof(long)];
        PayloadMagic.CopyTo(payload, 0);
        payload[4] = 1;
        var offset = 5;
        BinaryPrimitives.WriteUInt64BigEndian(payload.AsSpan(offset, sizeof(ulong)), command.CommanderId);
        offset += sizeof(ulong);
        BinaryPrimitives.WriteUInt64BigEndian(payload.AsSpan(offset, sizeof(ulong)), command.MissionId);
        offset += sizeof(ulong);
        BinaryPrimitives.WriteUInt64BigEndian(payload.AsSpan(offset, sizeof(ulong)), command.TargetId);
        offset += sizeof(ulong);
        BinaryPrimitives.WriteInt32BigEndian(payload.AsSpan(offset, sizeof(int)), (int)command.Kind);
        offset += sizeof(int);
        BinaryPrimitives.WriteInt64BigEndian(payload.AsSpan(offset, sizeof(long)), command.ExpectedRevision);
        return payload;
    }
}

#endif
