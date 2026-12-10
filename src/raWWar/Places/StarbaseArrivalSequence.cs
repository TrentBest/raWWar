namespace TheSingularityWorkshop.raWWar.Places;

/// <summary>Domain phase of the Starbase 01 cinematic-to-first-person observer transition.</summary>
public enum StarbaseArrivalPhase
{
    Cinematic,
    BlinkClosing,
    BlinkOpening,
    FirstPerson,
    Failed
}

/// <summary>Why a requested Starbase observer handoff could not be committed.</summary>
public enum StarbaseObserverHandoffBlockReason
{
    None,
    WrongPhase,
    ScreenNotFullyOccluded,
    TargetSceneNotReady,
    WorldMismatch,
    WorldRevisionMismatch,
    CoordinateFrameMismatch,
    CinematicObserverMismatch,
    PlayerObserverMismatch,
    SpawnEntityMismatch,
    PlayerPoseInvalid,
    PendingInput
}

/// <summary>
/// Immutable evidence supplied by the host when it is ready to switch from the cinematic
/// observer to the player observer. Pose and projection payloads remain owned by the host and
/// rendering providers; this record validates their shared world/frame identity and readiness.
/// </summary>
public sealed record StarbaseObserverHandoffEvidence
{
    public StarbaseObserverHandoffEvidence(
        string worldId,
        long worldRevision,
        string coordinateFrameId,
        string cinematicObserverId,
        string playerObserverId,
        string playerSpawnEntityId,
        bool screenFullyOccluded,
        bool targetSceneReady,
        bool playerPoseValid,
        bool hasPendingInput)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(worldId);
        ArgumentOutOfRangeException.ThrowIfNegative(worldRevision);
        ArgumentException.ThrowIfNullOrWhiteSpace(coordinateFrameId);
        ArgumentException.ThrowIfNullOrWhiteSpace(cinematicObserverId);
        ArgumentException.ThrowIfNullOrWhiteSpace(playerObserverId);
        ArgumentException.ThrowIfNullOrWhiteSpace(playerSpawnEntityId);

        WorldId = worldId;
        WorldRevision = worldRevision;
        CoordinateFrameId = coordinateFrameId;
        CinematicObserverId = cinematicObserverId;
        PlayerObserverId = playerObserverId;
        PlayerSpawnEntityId = playerSpawnEntityId;
        ScreenFullyOccluded = screenFullyOccluded;
        TargetSceneReady = targetSceneReady;
        PlayerPoseValid = playerPoseValid;
        HasPendingInput = hasPendingInput;
    }

    public string WorldId { get; }
    public long WorldRevision { get; }
    public string CoordinateFrameId { get; }
    public string CinematicObserverId { get; }
    public string PlayerObserverId { get; }
    public string PlayerSpawnEntityId { get; }
    public bool ScreenFullyOccluded { get; }
    public bool TargetSceneReady { get; }
    public bool PlayerPoseValid { get; }
    public bool HasPendingInput { get; }
}

/// <summary>
/// Immutable raWWar-owned lifecycle gate for the Starbase arrival observer handoff.
/// It does not calculate camera matrices, move an actor, render an eyelid, or execute Physics.
/// </summary>
/// <remarks>
/// The host supplies pose/projection readiness and the rendering providers execute the view.
/// This domain object ensures the observer switch occurs only while fully occluded, against the
/// same world revision and coordinate-frame identity, with a resolved player spawn and no
/// stale input carried across the transition.
/// </remarks>
public sealed class StarbaseArrivalSequence
{
    private StarbaseArrivalSequence(
        string worldId,
        long worldRevision,
        string coordinateFrameId,
        string cinematicObserverId,
        string playerObserverId,
        string playerSpawnEntityId,
        StarbaseArrivalPhase phase,
        string activeObserverId,
        string? failureReason)
    {
        WorldId = worldId;
        WorldRevision = worldRevision;
        CoordinateFrameId = coordinateFrameId;
        CinematicObserverId = cinematicObserverId;
        PlayerObserverId = playerObserverId;
        PlayerSpawnEntityId = playerSpawnEntityId;
        Phase = phase;
        ActiveObserverId = activeObserverId;
        FailureReason = failureReason;
    }

    public string WorldId { get; }
    public long WorldRevision { get; }
    public string CoordinateFrameId { get; }
    public string CinematicObserverId { get; }
    public string PlayerObserverId { get; }
    public string PlayerSpawnEntityId { get; }
    public StarbaseArrivalPhase Phase { get; }
    public string ActiveObserverId { get; }
    public string? FailureReason { get; }

    /// <summary>The transition remains visually closed while switching observers or after failure.</summary>
    public bool IsOccluded => Phase is
        StarbaseArrivalPhase.BlinkClosing or
        StarbaseArrivalPhase.BlinkOpening or
        StarbaseArrivalPhase.Failed;

    /// <summary>Player input is enabled only after the first-person reveal completes.</summary>
    public bool PlayerInputEnabled => Phase == StarbaseArrivalPhase.FirstPerson;

    public static StarbaseArrivalSequence Create(
        string worldId,
        long worldRevision,
        string coordinateFrameId,
        string cinematicObserverId,
        string playerObserverId,
        string playerSpawnEntityId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(worldId);
        ArgumentOutOfRangeException.ThrowIfNegative(worldRevision);
        ArgumentException.ThrowIfNullOrWhiteSpace(coordinateFrameId);
        ArgumentException.ThrowIfNullOrWhiteSpace(cinematicObserverId);
        ArgumentException.ThrowIfNullOrWhiteSpace(playerObserverId);
        ArgumentException.ThrowIfNullOrWhiteSpace(playerSpawnEntityId);
        if (string.Equals(cinematicObserverId, playerObserverId, StringComparison.Ordinal))
            throw new ArgumentException("Cinematic and player observers must have distinct identities.", nameof(playerObserverId));

        return new StarbaseArrivalSequence(
            worldId, worldRevision, coordinateFrameId, cinematicObserverId, playerObserverId,
            playerSpawnEntityId, StarbaseArrivalPhase.Cinematic, cinematicObserverId, null);
    }

    /// <summary>Begins the blink only from the cinematic phase; player input remains disabled.</summary>
    public bool TryBeginBlinkClose(out StarbaseArrivalSequence next)
    {
        if (Phase != StarbaseArrivalPhase.Cinematic)
        {
            next = this;
            return false;
        }

        next = Copy(StarbaseArrivalPhase.BlinkClosing, CinematicObserverId, null);
        return true;
    }

    /// <summary>
    /// Switches to the player observer only when the host proves occlusion, scene readiness,
    /// matching world/frame identity, a valid spawn pose, and cleared input accumulation.
    /// </summary>
    public bool TryHandoff(
        StarbaseObserverHandoffEvidence evidence,
        out StarbaseArrivalSequence next,
        out StarbaseObserverHandoffBlockReason blockReason)
    {
        ArgumentNullException.ThrowIfNull(evidence);
        blockReason = GetHandoffBlockReason(evidence);
        if (blockReason != StarbaseObserverHandoffBlockReason.None)
        {
            next = this;
            return false;
        }

        next = Copy(StarbaseArrivalPhase.BlinkOpening, PlayerObserverId, null);
        return true;
    }

    /// <summary>Completes the reveal and enables player input after a successful observer handoff.</summary>
    public bool TryCompleteReveal(out StarbaseArrivalSequence next)
    {
        if (Phase != StarbaseArrivalPhase.BlinkOpening || ActiveObserverId != PlayerObserverId)
        {
            next = this;
            return false;
        }

        next = Copy(StarbaseArrivalPhase.FirstPerson, PlayerObserverId, null);
        return true;
    }

    /// <summary>
    /// Records a diagnosable transition failure while retaining the last valid observer and
    /// keeping the view occluded. Failure is terminal; callers must create a new sequence to retry.
    /// </summary>
    public StarbaseArrivalSequence Fail(string reason)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        if (Phase is not (StarbaseArrivalPhase.BlinkClosing or StarbaseArrivalPhase.BlinkOpening))
            throw new InvalidOperationException("Only an active, occluded observer transition can fail.");

        return Copy(StarbaseArrivalPhase.Failed, ActiveObserverId, reason);
    }

    private StarbaseObserverHandoffBlockReason GetHandoffBlockReason(StarbaseObserverHandoffEvidence evidence)
    {
        if (Phase != StarbaseArrivalPhase.BlinkClosing)
            return StarbaseObserverHandoffBlockReason.WrongPhase;
        if (!evidence.ScreenFullyOccluded)
            return StarbaseObserverHandoffBlockReason.ScreenNotFullyOccluded;
        if (!evidence.TargetSceneReady)
            return StarbaseObserverHandoffBlockReason.TargetSceneNotReady;
        if (!string.Equals(WorldId, evidence.WorldId, StringComparison.Ordinal))
            return StarbaseObserverHandoffBlockReason.WorldMismatch;
        if (WorldRevision != evidence.WorldRevision)
            return StarbaseObserverHandoffBlockReason.WorldRevisionMismatch;
        if (!string.Equals(CoordinateFrameId, evidence.CoordinateFrameId, StringComparison.Ordinal))
            return StarbaseObserverHandoffBlockReason.CoordinateFrameMismatch;
        if (!string.Equals(CinematicObserverId, evidence.CinematicObserverId, StringComparison.Ordinal))
            return StarbaseObserverHandoffBlockReason.CinematicObserverMismatch;
        if (!string.Equals(PlayerObserverId, evidence.PlayerObserverId, StringComparison.Ordinal))
            return StarbaseObserverHandoffBlockReason.PlayerObserverMismatch;
        if (!string.Equals(PlayerSpawnEntityId, evidence.PlayerSpawnEntityId, StringComparison.Ordinal))
            return StarbaseObserverHandoffBlockReason.SpawnEntityMismatch;
        if (!evidence.PlayerPoseValid)
            return StarbaseObserverHandoffBlockReason.PlayerPoseInvalid;
        if (evidence.HasPendingInput)
            return StarbaseObserverHandoffBlockReason.PendingInput;

        return StarbaseObserverHandoffBlockReason.None;
    }

    private StarbaseArrivalSequence Copy(
        StarbaseArrivalPhase phase,
        string activeObserverId,
        string? failureReason) =>
        new(WorldId, WorldRevision, CoordinateFrameId, CinematicObserverId, PlayerObserverId,
            PlayerSpawnEntityId, phase, activeObserverId, failureReason);
}
