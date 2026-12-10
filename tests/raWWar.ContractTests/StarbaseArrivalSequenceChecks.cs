using TheSingularityWorkshop.raWWar.Places;

namespace TheSingularityWorkshop.raWWar.ContractTests;

internal static class StarbaseArrivalSequenceChecks
{
    public static void Run(Action<bool, string> check)
    {
        static StarbaseArrivalSequence Create() =>
            StarbaseArrivalSequence.Create(
                "world.starbase-01", 42, "frame.starbase-01",
                "observer.cinematic", "observer.player", "spawn.hangar-arrival");

        static StarbaseObserverHandoffEvidence Evidence(
            bool occluded = true,
            bool sceneReady = true,
            bool poseValid = true,
            bool pendingInput = false,
            string worldId = "world.starbase-01",
            long worldRevision = 42,
            string frameId = "frame.starbase-01",
            string cinematicObserverId = "observer.cinematic",
            string playerObserverId = "observer.player",
            string spawnEntityId = "spawn.hangar-arrival") =>
            new(worldId, worldRevision, frameId, cinematicObserverId, playerObserverId,
                spawnEntityId, occluded, sceneReady, poseValid, pendingInput);

        var initial = Create();
        check(initial.Phase == StarbaseArrivalPhase.Cinematic &&
              initial.ActiveObserverId == "observer.cinematic" &&
              !initial.IsOccluded && !initial.PlayerInputEnabled,
            "Starbase arrival starts on the cinematic observer with player input disabled");

        check(!initial.TryHandoff(Evidence(), out var rejectedEarly, out var earlyReason) &&
              ReferenceEquals(rejectedEarly, initial) &&
              earlyReason == StarbaseObserverHandoffBlockReason.WrongPhase,
            "Starbase observer handoff is rejected before the blink has closed");

        check(!initial.TryCompleteReveal(out var rejectedReveal) &&
              ReferenceEquals(rejectedReveal, initial),
            "Starbase reveal cannot complete before an observer handoff");

        check(initial.TryBeginBlinkClose(out var closing) &&
              closing.Phase == StarbaseArrivalPhase.BlinkClosing &&
              closing.ActiveObserverId == "observer.cinematic" &&
              closing.IsOccluded && !closing.PlayerInputEnabled,
            "Starbase blink closes while retaining the last valid cinematic observer");

        var rejectedCases = new[]
        {
            (Evidence(occluded: false), StarbaseObserverHandoffBlockReason.ScreenNotFullyOccluded, "full occlusion"),
            (Evidence(sceneReady: false), StarbaseObserverHandoffBlockReason.TargetSceneNotReady, "target scene readiness"),
            (Evidence(worldId: "world.other"), StarbaseObserverHandoffBlockReason.WorldMismatch, "world identity"),
            (Evidence(worldRevision: 43), StarbaseObserverHandoffBlockReason.WorldRevisionMismatch, "world revision"),
            (Evidence(frameId: "frame.other"), StarbaseObserverHandoffBlockReason.CoordinateFrameMismatch, "coordinate-frame identity"),
            (Evidence(cinematicObserverId: "observer.other"), StarbaseObserverHandoffBlockReason.CinematicObserverMismatch, "cinematic observer identity"),
            (Evidence(playerObserverId: "observer.other"), StarbaseObserverHandoffBlockReason.PlayerObserverMismatch, "player observer identity"),
            (Evidence(spawnEntityId: "spawn.other"), StarbaseObserverHandoffBlockReason.SpawnEntityMismatch, "spawn entity identity"),
            (Evidence(poseValid: false), StarbaseObserverHandoffBlockReason.PlayerPoseInvalid, "player observer pose validity"),
            (Evidence(pendingInput: true), StarbaseObserverHandoffBlockReason.PendingInput, "stale input accumulation")
        };

        foreach (var (evidence, expectedReason, label) in rejectedCases)
        {
            check(!closing.TryHandoff(evidence, out var rejected, out var reason) &&
                  ReferenceEquals(rejected, closing) && reason == expectedReason &&
                  rejected.ActiveObserverId == "observer.cinematic" && rejected.IsOccluded &&
                  !rejected.PlayerInputEnabled,
                $"Starbase observer handoff rejects mismatched or incomplete {label} without changing the active observer");
        }

        check(closing.TryHandoff(Evidence(), out var opening, out var successReason) &&
              successReason == StarbaseObserverHandoffBlockReason.None &&
              opening.Phase == StarbaseArrivalPhase.BlinkOpening &&
              opening.ActiveObserverId == "observer.player" &&
              opening.IsOccluded && !opening.PlayerInputEnabled,
            "Starbase handoff switches observers under occlusion and keeps player input disabled during reveal");

        check(!opening.TryHandoff(Evidence(), out var repeatedHandoff, out var repeatedReason) &&
              ReferenceEquals(repeatedHandoff, opening) &&
              repeatedReason == StarbaseObserverHandoffBlockReason.WrongPhase,
            "Starbase observer handoff cannot be applied twice");

        check(opening.TryCompleteReveal(out var firstPerson) &&
              firstPerson.Phase == StarbaseArrivalPhase.FirstPerson &&
              firstPerson.ActiveObserverId == "observer.player" &&
              !firstPerson.IsOccluded && firstPerson.PlayerInputEnabled,
            "Starbase first-person input becomes available only after the reveal completes");

        check(!firstPerson.TryBeginBlinkClose(out var repeatedClose) &&
              ReferenceEquals(repeatedClose, firstPerson),
            "Completed Starbase arrival cannot silently restart its one-shot transition");

        var failedBeforeHandoff = closing.Fail("target frame was invalid");
        check(failedBeforeHandoff.Phase == StarbaseArrivalPhase.Failed &&
              failedBeforeHandoff.ActiveObserverId == "observer.cinematic" &&
              failedBeforeHandoff.IsOccluded && !failedBeforeHandoff.PlayerInputEnabled &&
              failedBeforeHandoff.FailureReason == "target frame was invalid",
            "Starbase handoff failure retains the cinematic observer behind closed eyelids");

        var failedAfterHandoff = opening.Fail("first-person surface failed to initialize");
        check(failedAfterHandoff.Phase == StarbaseArrivalPhase.Failed &&
              failedAfterHandoff.ActiveObserverId == "observer.player" &&
              failedAfterHandoff.IsOccluded && !failedAfterHandoff.PlayerInputEnabled,
            "Starbase reveal failure retains the last valid player observer behind closed eyelids");

        var terminalFailureRejected = false;
        try { _ = failedAfterHandoff.Fail("retry"); }
        catch (InvalidOperationException) { terminalFailureRejected = true; }
        check(terminalFailureRejected,
            "Starbase arrival failure is terminal and cannot overwrite its original diagnostic");

        var sameObserverRejected = false;
        try
        {
            _ = StarbaseArrivalSequence.Create(
                "world.starbase-01", 42, "frame.starbase-01",
                "observer.same", "observer.same", "spawn.hangar-arrival");
        }
        catch (ArgumentException) { sameObserverRejected = true; }
        check(sameObserverRejected,
            "Starbase cinematic and player observers require distinct stable identities");

        var invalidRevisionRejected = false;
        try
        {
            _ = StarbaseArrivalSequence.Create(
                "world.starbase-01", -1, "frame.starbase-01",
                "observer.cinematic", "observer.player", "spawn.hangar-arrival");
        }
        catch (ArgumentOutOfRangeException) { invalidRevisionRejected = true; }
        check(invalidRevisionRejected,
            "Starbase arrival rejects negative world revisions");
    }
}
