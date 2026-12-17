#if WORKSHOP_USE_REPOSITORY_SOURCES
using System.Buffers.Binary;
using System.Collections.ObjectModel;
using TheSingularityWorkshop.raWWar.History;

namespace TheSingularityWorkshop.raWWar;

/// <summary>Key for the current order assigned to one target within one mission.</summary>
public readonly record struct RaWWarMissionTarget(ulong MissionId, ulong TargetId);

/// <summary>Latest authoritative order for one mission target after deterministic replay.</summary>
public sealed record RaWWarMissionOrder(
    ulong CommanderId,
    RaWWarOrderKind Kind,
    long EventSequence,
    long ExpectedRevision,
    string EventIdentity);

/// <summary>Immutable projection of the mission-order event stream.</summary>
public sealed record RaWWarMissionOrderSnapshot(
    long Revision,
    IReadOnlyDictionary<RaWWarMissionTarget, RaWWarMissionOrder> Orders);

/// <summary>
/// Bounded reducer for raWWar mission-order events. It consumes an already selected
/// address-scoped History V1 stream; it does not commit events, query storage, infer
/// physical time, or implement checkpoint policy.
/// </summary>
public static class RaWWarMissionOrderReplay
{
    public const string EventDomain = "mission.order-issued";
    public const byte PayloadVersion = 1;
    public const int PayloadLength = 4 + 1 + sizeof(ulong) * 3 + sizeof(int) + sizeof(long);
    private static ReadOnlySpan<byte> PayloadMagic => "RWMO"u8;

    public static RaWWarMissionOrderSnapshot Replay(IEnumerable<SimulationEvent> orderedEvents)
    {
        ArgumentNullException.ThrowIfNull(orderedEvents);
        var orders = new Dictionary<RaWWarMissionTarget, RaWWarMissionOrder>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        SimulationEvent? first = null;
        long revision = 0;

        foreach (var simulationEvent in orderedEvents)
        {
            ArgumentNullException.ThrowIfNull(simulationEvent);
            if (!seen.Add(simulationEvent.Id.Value))
                throw new ArgumentException("Mission-order replay repeats an event identity.", nameof(orderedEvents));
            if (!StringComparer.Ordinal.Equals(simulationEvent.EventDomain, EventDomain))
                throw new ArgumentException("Mission-order replay contains an event from another domain.", nameof(orderedEvents));

            first ??= simulationEvent;
            if (!StringComparer.Ordinal.Equals(simulationEvent.StreamKey, first.StreamKey) ||
                simulationEvent.WorldSeed != first.WorldSeed ||
                !StringComparer.Ordinal.Equals(simulationEvent.SimulationModelVersion, first.SimulationModelVersion))
            {
                throw new ArgumentException("Mission-order replay mixes world/model/address streams.", nameof(orderedEvents));
            }

            if (revision == long.MaxValue ||
                simulationEvent.EventOrdinal != checked((ulong)(revision + 1)) ||
                !StringComparer.Ordinal.Equals(simulationEvent.LogicalTimeKey, LogicalTimeKey(simulationEvent.EventOrdinal)))
            {
                throw new ArgumentException("Mission-order replay is not in its declared contiguous event-ordinal/tick order.", nameof(orderedEvents));
            }

            var command = DecodePayload(simulationEvent);
            if (command.ExpectedRevision != revision)
                throw new ArgumentException("Mission-order event expected revision does not match replay state.", nameof(orderedEvents));

            var key = new RaWWarMissionTarget(command.MissionId, command.TargetId);
            orders[key] = new RaWWarMissionOrder(
                command.CommanderId,
                command.Kind,
                checked((long)simulationEvent.EventOrdinal),
                command.ExpectedRevision,
                simulationEvent.Id.Value);
            revision++;
        }

        return new RaWWarMissionOrderSnapshot(
            revision,
            new ReadOnlyDictionary<RaWWarMissionTarget, RaWWarMissionOrder>(orders));
    }

    internal static byte[] EncodePayload(RaWWarOrderCommand command)
    {
        var payload = new byte[PayloadLength];
        PayloadMagic.CopyTo(payload);
        payload[4] = PayloadVersion;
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

    private static RaWWarOrderCommand DecodePayload(SimulationEvent simulationEvent)
    {
        var payload = simulationEvent.Payload.Span;
        if (payload.Length != PayloadLength ||
            !payload[..4].SequenceEqual(PayloadMagic) ||
            payload[4] != PayloadVersion)
        {
            throw new FormatException($"Mission-order payload V{PayloadVersion} must be exactly {PayloadLength} bytes with RWMO magic.");
        }

        var offset = 5;
        var commander = BinaryPrimitives.ReadUInt64BigEndian(payload.Slice(offset, sizeof(ulong)));
        offset += sizeof(ulong);
        var mission = BinaryPrimitives.ReadUInt64BigEndian(payload.Slice(offset, sizeof(ulong)));
        offset += sizeof(ulong);
        var target = BinaryPrimitives.ReadUInt64BigEndian(payload.Slice(offset, sizeof(ulong)));
        offset += sizeof(ulong);
        var kind = (RaWWarOrderKind)BinaryPrimitives.ReadInt32BigEndian(payload.Slice(offset, sizeof(int)));
        offset += sizeof(int);
        var expectedRevision = BinaryPrimitives.ReadInt64BigEndian(payload.Slice(offset, sizeof(long)));

        if (commander == 0 || mission == 0 || target == 0 ||
            !Enum.IsDefined(kind) || expectedRevision < 0 ||
            simulationEvent.EventOrdinal == 0 || simulationEvent.EventOrdinal > long.MaxValue)
        {
            throw new FormatException("Mission-order payload contains invalid domain fields.");
        }

        return new RaWWarOrderCommand(
            commander,
            mission,
            target,
            kind,
            simulationEvent.EventOrdinal,
            expectedRevision);
    }

    internal static string LogicalTimeKey(ulong eventOrdinal) => $"tick:{eventOrdinal:D20}";
}
#endif
