#if WORKSHOP_USE_REPOSITORY_SOURCES
using TheSingularityWorkshop.raWWar.History;

namespace TheSingularityWorkshop.raWWar.ContractTests;

/// <summary>
/// Proves the world authority depends on the history contract rather than the volatile
/// in-memory implementation. The candidate journal remains experimental and single-process.
/// </summary>
internal static class RaWWarWorldAuthorityPersistenceChecks
{
    [System.Runtime.CompilerServices.ModuleInitializer]
    internal static void Verify()
    {
        var directory = Path.Combine(Path.GetTempPath(), "raWWar-authority-history-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "world.rwej");
        var address = Convert.FromHexString("5257534101002A00000002030405090001");

        try
        {
            var first = new RaWWarOrderCommand(
                CommanderId: 10,
                MissionId: 20,
                TargetId: 30,
                Kind: RaWWarOrderKind.Advance,
                EventOrdinal: 1,
                ExpectedRevision: 0);

            using (var history = new CandidateFileEventJournal(path))
            {
                ISimulationEventHistory historyContract = history;
                var authority = new RaWWarWorldAuthority(
                    runtimeId: 77,
                    worldId: 88,
                    worldSeed: 99,
                    simulationModelVersion: "raWWar-model-v1",
                    canonicalAddress: address,
                    history: historyContract);

                var accepted = authority.IssueOrder(first);
                if (accepted.Status != RaWWarOrderStatus.Accepted || accepted.CurrentRevision != 1)
                    throw new InvalidOperationException("The world authority did not commit its first order through the injected event-history contract.");
            }

            using (var recoveredHistory = new CandidateFileEventJournal(path))
            {
                ISimulationEventHistory historyContract = recoveredHistory;
                var recoveredAuthority = new RaWWarWorldAuthority(
                    runtimeId: 77,
                    worldId: 88,
                    worldSeed: 99,
                    simulationModelVersion: "raWWar-model-v1",
                    canonicalAddress: address,
                    history: historyContract);

                if (recoveredAuthority.Revision != 1)
                    throw new InvalidOperationException("The world authority did not reconstruct its revision from recovered history.");

                var retry = recoveredAuthority.IssueOrder(first);
                if (retry.Status != RaWWarOrderStatus.Duplicate || retry.CurrentRevision != 1)
                    throw new InvalidOperationException("A retry after journal recovery was not recognized as the original committed order.");

                var second = recoveredAuthority.IssueOrder(new RaWWarOrderCommand(
                    CommanderId: 10,
                    MissionId: 20,
                    TargetId: 30,
                    Kind: RaWWarOrderKind.SecureObjective,
                    EventOrdinal: 2,
                    ExpectedRevision: 1));
                if (second.Status != RaWWarOrderStatus.Accepted || second.CurrentRevision != 2)
                    throw new InvalidOperationException("The recovered world authority did not accept the next contiguous order.");
            }

            using (var finalHistory = new CandidateFileEventJournal(path))
            {
                ISimulationEventHistory historyContract = finalHistory;
                var finalAuthority = new RaWWarWorldAuthority(
                    runtimeId: 77,
                    worldId: 88,
                    worldSeed: 99,
                    simulationModelVersion: "raWWar-model-v1",
                    canonicalAddress: address,
                    history: historyContract);

                var replay = finalAuthority.ReplayOrders();
                if (replay.Revision != 2 ||
                    replay.Orders.Count != 1 ||
                    replay.Orders[new RaWWarMissionTarget(20, 30)].Kind != RaWWarOrderKind.SecureObjective)
                    throw new InvalidOperationException("Recovered world authority replay did not produce the latest authoritative mission-target order.");
            }
        }
        finally
        {
            try { Directory.Delete(directory, recursive: true); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
#endif
