using System.Text.Json;
using System.Text.Json.Serialization;
using TheSingularityWorkshop.raWWar.Places;

const string worldId = "world.starbase-01.candidate";
const long worldRevision = 1;
const string coordinateFrameId = "frame.starbase-01.candidate";
const string cinematicObserverId = "observer.starbase-01.cinematic";
const string playerObserverId = "observer.starbase-01.player";
const string spawnEntityId = "spawn.starbase-01.hangar";

var sequence = StarbaseArrivalSequence.Create(
    worldId, worldRevision, coordinateFrameId,
    cinematicObserverId, playerObserverId, spawnEntityId);

var steps = new List<ArrivalTraceStep>();
void Record(string title, string detail, string outcome, StarbaseArrivalSequence state) =>
    steps.Add(new ArrivalTraceStep(
        steps.Count + 1, title, detail, outcome, state.Phase.ToString(),
        state.ActiveObserverId, state.IsOccluded, state.PlayerInputEnabled));

Record(
    "Cinematic observer resolved",
    "The orbital survey owns the active view. The player observer and hangar spawn are identified but inactive.",
    "phase",
    sequence);

if (!sequence.TryBeginBlinkClose(out var closing))
    throw new InvalidOperationException("The candidate arrival could not begin its blink-close phase.");
sequence = closing;

Record(
    "Eyelids fully close",
    "The cinematic observer remains active while the host completes full occlusion.",
    "phase",
    sequence);

var blockedEvidence = new StarbaseObserverHandoffEvidence(
    worldId, worldRevision, coordinateFrameId,
    cinematicObserverId, playerObserverId, spawnEntityId,
    screenFullyOccluded: true,
    targetSceneReady: true,
    playerPoseValid: true,
    hasPendingInput: true);

if (sequence.TryHandoff(blockedEvidence, out _, out var blockedReason))
    throw new InvalidOperationException("The handoff unexpectedly accepted stale pending input.");

Record(
    "Stale input rejected",
    $"The observer switch is held at the blink boundary: {blockedReason}. The cinematic observer remains active.",
    "blocked",
    sequence);

var readyEvidence = new StarbaseObserverHandoffEvidence(
    worldId, worldRevision, coordinateFrameId,
    cinematicObserverId, playerObserverId, spawnEntityId,
    screenFullyOccluded: true,
    targetSceneReady: true,
    playerPoseValid: true,
    hasPendingInput: false);

if (!sequence.TryHandoff(readyEvidence, out var opening, out var handoffReason))
    throw new InvalidOperationException($"The valid observer handoff was rejected: {handoffReason}.");
sequence = opening;

Record(
    "Player observer selected",
    "The host proves matching world, revision, frame, observer and spawn identities. Input remains disabled while the blink is closed.",
    "accepted",
    sequence);

if (!sequence.TryCompleteReveal(out var firstPerson))
    throw new InvalidOperationException("The first-person reveal could not complete.");
sequence = firstPerson;

Record(
    "First-person view revealed",
    "The player observer is active and player input is enabled only after the reveal completes.",
    "complete",
    sequence);

var trace = new ArrivalTraceDocument(
    "raWWar.starbase-arrival-trace.v1",
    "deterministic-domain-example",
    Environment.GetEnvironmentVariable("GITHUB_SHA") ?? "local-working-tree",
    "This is a deterministic execution of the raWWar domain handoff contract, not a live host session, camera, renderer, Physics simulation, or playable 3D scene.",
    new ArrivalTraceFixture(
        worldId, worldRevision, coordinateFrameId,
        cinematicObserverId, playerObserverId, spawnEntityId),
    steps);

var outputPath = args.Length > 0
    ? Path.GetFullPath(args[0])
    : Path.Combine(Environment.CurrentDirectory, "artifacts", "starbase-arrival-trace.json");
Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
await File.WriteAllTextAsync(outputPath, JsonSerializer.Serialize(trace, new JsonSerializerOptions
{
    WriteIndented = true,
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
}));

Console.WriteLine($"Starbase arrival domain trace written: {outputPath}");
Console.WriteLine($"Trace steps: {steps.Count}; blocked stale-input attempt: {steps.Count(x => x.Outcome == "blocked")}; final phase: {sequence.Phase}.");

internal sealed record ArrivalTraceDocument(
    string SchemaVersion,
    string TraceKind,
    string SourceRevision,
    string EvidenceBoundary,
    ArrivalTraceFixture Fixture,
    IReadOnlyList<ArrivalTraceStep> Steps);

internal sealed record ArrivalTraceFixture(
    string WorldId,
    long WorldRevision,
    string CoordinateFrameId,
    string CinematicObserverId,
    string PlayerObserverId,
    string PlayerSpawnEntityId);

internal sealed record ArrivalTraceStep(
    int Index,
    string Title,
    string Detail,
    string Outcome,
    string Phase,
    string ActiveObserverId,
    bool IsOccluded,
    bool PlayerInputEnabled);
