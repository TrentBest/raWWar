#if WORKSHOP_USE_REPOSITORY_SOURCES
using TheSingularityWorkshop.raWWar.History;

namespace TheSingularityWorkshop.raWWar.ContractTests;

/// <summary>
/// Pins deterministic mission-order projection behavior at the domain boundary:
/// ordered commands reduce to a stable latest-order snapshot, while malformed streams fail closed.
/// </summary>
internal static class RaWWarMissionOrderReplayChecks
{
    [System.Runtime.CompilerServices.ModuleInitializer]
    internal static void Verify()
    {
        var address = Convert.FromHexString("5257534101002A00000002030405090001");
        const ulong seed = 991;
        const string model = "raWWar-model-v1";

        var firstCommand = new RaWWarOrderCommand(
            CommanderId: 10,
            MissionId: 20,
            TargetId: 30,
            Kind: RaWWarOrderKind.Advance,
            EventOrdinal: 1,
            ExpectedRevision: 0);
        var secondCommand = new RaWWarOrderCommand(
            CommanderId: 11,
            MissionId: 20,
            TargetId: 30,
            Kind: RaWWarOrderKind.SecureObjective,
            EventOrdinal: 2,
            ExpectedRevision: 1);

        var first = Create(firstCommand, address, seed, model);
        var second = Create(secondCommand, address, seed, model);
        var snapshot = RaWWarMissionOrderReplay.Replay(new[] { first, second });

        if (snapshot.Revision != 2 || snapshot.Orders.Count != 1)
            throw new InvalidOperationException("Mission-order replay did not reduce the contiguous stream to one latest target order.");

        var latest = snapshot.Orders[new RaWWarMissionTarget(20, 30)];
        if (latest.CommanderId != 11 ||
            latest.Kind != RaWWarOrderKind.SecureObjective ||
            latest.EventSequence != 2 ||
            latest.ExpectedRevision != 1 ||
            latest.EventIdentity != second.Id.Value)
        {
            throw new InvalidOperationException("Mission-order replay did not preserve the latest command's authoritative fields.");
        }

        var immutable = false;
        try
        {
            ((IDictionary<RaWWarMissionTarget, RaWWarMissionOrder>)snapshot.Orders)
                .Add(new RaWWarMissionTarget(20, 31), latest);
        }
        catch (NotSupportedException)
        {
            immutable = true;
        }

        if (!immutable)
            throw new InvalidOperationException("Mission-order replay exposed a mutable projection dictionary.");

        ExpectRejected(new[] { second }, "a stream beginning at ordinal two");
        ExpectRejected(new[] { first, first }, "a repeated event identity");

        var wrongDomain = SimulationEvent.Create(
            seed, model, address, "mission.other-event", 2,
            RaWWarMissionOrderReplay.LogicalTimeKey(2),
            RaWWarMissionOrderReplay.EncodePayload(secondCommand));
        ExpectRejected(new[] { first, wrongDomain }, "an event from another domain");

        var otherAddress = Convert.FromHexString("5257534101002B00000002030405090001");
        var otherStreamEvent = Create(secondCommand, otherAddress, seed, model);
        ExpectRejected(new[] { first, otherStreamEvent }, "events from different spatial streams");

        var wrongRevisionCommand = secondCommand with { ExpectedRevision = 0 };
        var wrongRevision = Create(wrongRevisionCommand, address, seed, model);
        ExpectRejected(new[] { first, wrongRevision }, "a command with a stale expected revision");
    }

    private static SimulationEvent Create(
        RaWWarOrderCommand command,
        byte[] address,
        ulong seed,
        string model) =>
        SimulationEvent.Create(
            seed,
            model,
            address,
            RaWWarMissionOrderReplay.EventDomain,
            command.EventOrdinal,
            RaWWarMissionOrderReplay.LogicalTimeKey(command.EventOrdinal),
            RaWWarMissionOrderReplay.EncodePayload(command));

    private static void ExpectRejected(IEnumerable<SimulationEvent> events, string description)
    {
        try
        {
            _ = RaWWarMissionOrderReplay.Replay(events);
        }
        catch (ArgumentException)
        {
            return;
        }

        throw new InvalidOperationException($"Mission-order replay accepted {description}.");
    }
}
#endif
