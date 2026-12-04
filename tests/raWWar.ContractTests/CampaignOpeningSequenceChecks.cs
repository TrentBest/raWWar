using TheSingularityWorkshop.raWWar.Campaigns;

namespace TheSingularityWorkshop.raWWar.ContractTests;

internal static class CampaignOpeningSequenceChecks
{
    public static void Run(Action<bool, string> check)
    {
        using var stream = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "data", "campaigns", "imperial-summons.json"));
        var sequence = CampaignOpeningSequence.Load(stream);

        check(sequence.CampaignId == "campaign.imperial-summons" &&
              sequence.Status == "authored-opening-seed",
            "Runtime campaign opening loads the authored Imperial Summons seed without promoting it to a complete campaign");
        check(sequence.Entities.Count == 11 &&
              sequence.Entities["world.imperial-capital"].DisplayName is null &&
              sequence.Entities["location.public-square"].DisplayName is null,
            "Runtime campaign entities preserve unresolved names instead of manufacturing canon");
        check(sequence.Events.Count == 7 &&
              sequence.Events.Select(x => x.Sequence).SequenceEqual(Enumerable.Range(1, 7)),
            "Runtime campaign opening exposes the contiguous authored event sequence");
        check(sequence.Events[1].Actors.SequenceEqual(new[] { "person.player-commander" }) &&
              sequence.Events[1].Location == "location.observation-building" &&
              sequence.Events[1].Description == "The Commander observes the active square and Imperial Palace from a high-rise window." &&
              sequence.Events[1].LogicalTime is null,
            "Commander observation preserves authored narration and unresolved logical time without inventing a timestamp");
        check(sequence.Events.All(item => !string.IsNullOrWhiteSpace(item.Description)) &&
              sequence.Events.All(item => item.LogicalTime is null),
            "Runtime campaign events retain every authored description and the seed's explicitly unresolved logical-time values");
        var refusal = sequence.Events.Single(x => x.Id == "event.commander-refusal-execution");
        check(refusal.Type == "conditional-lethal-outcome" &&
              refusal.Condition == "commander-refuses-to-comply",
            "Lethal refusal outcome remains conditional rather than becoming an unconditional scripted event");
        check(sequence.UnresolvedCanon.Contains("summons-motive-and-political-crisis") &&
              sequence.UnresolvedCanon.Contains("imperial-capital-world-name-and-spatial-address"),
            "Runtime campaign view carries unresolved political motive and spatial identity forward");

        check(sequence.Relationships.Count == 3 &&
              sequence.Relationships.Any(x =>
                  x.Id == "rel.observation-overlooks-square" &&
                  x.From == "location.observation-building" &&
                  x.Kind == "overlooks" &&
                  x.To == "location.public-square") &&
              sequence.Relationships.Any(x =>
                  x.Id == "rel.palace-across-square" &&
                  x.From == "location.imperial-palace" &&
                  x.To == "location.public-square"),
            "Runtime campaign view preserves authored spatial and narrative relationships without inventing geometry");

        var relationshipsAreReadOnly = false;
        try
        {
            ((IList<CampaignOpeningRelationship>)sequence.Relationships)[0] =
                new CampaignOpeningRelationship("replacement", "a", "b", "c", "test");
        }
        catch (NotSupportedException)
        {
            relationshipsAreReadOnly = true;
        }
        check(relationshipsAreReadOnly,
            "Runtime campaign relationship collection cannot be mutated by consumers");

        check(sequence.PlayerKnowledge.InitiallyKnown.SequenceEqual(new[]
              {
                  "player-is-the-commander",
                  "player-recognizes-the-faction-headquarters",
                  "two-imperial-soldiers-deliver-the-empress-summons"
              }) &&
              sequence.PlayerKnowledge.Discoverable.Contains("faction-dogma") &&
              sequence.PlayerKnowledge.MustNotAssume.Contains("omniscient-political-truth"),
            "Runtime campaign view preserves the distinction between initially known, discoverable, and forbidden assumed knowledge");
        check(sequence.ObservationBoundary.ObserverEntityId == "person.player-commander" &&
              sequence.ObservationBoundary.ObservationLocationEntityId == "location.observation-building" &&
              sequence.ObservationBoundary.ObservationEventId == "event.commander-observes-square" &&
              sequence.ObservationBoundary.ObservedEntityIds.SequenceEqual(new[]
              {
                  "location.public-square",
                  "location.imperial-palace"
              }) &&
              sequence.ObservationBoundary.ObservedActivity.Contains("civilian-and-institutional-life") &&
              sequence.ObservationBoundary.Unresolved.Contains("sightline-distance-and-field-of-view"),
            "Runtime observation boundary exposes only the authored square, palace, and ambient activity while retaining unresolved perception limits");

        var observationIsReadOnly = false;
        try
        {
            ((IList<string>)sequence.ObservationBoundary.ObservedEntityIds)[0] = "location.unwritten-place";
        }
        catch (NotSupportedException)
        {
            observationIsReadOnly = true;
        }
        check(observationIsReadOnly,
            "Runtime observation boundary collections cannot be mutated by consumers");

        check(sequence.WorldActivity.ExteriorMustRemainAlive &&
              sequence.WorldActivity.KnownActivity.Contains("civilian-and-institutional-life") &&
              sequence.WorldActivity.PopulationCount is null &&
              sequence.WorldActivity.NamedCivilianActors.Count == 0 &&
              !string.IsNullOrWhiteSpace(sequence.WorldActivity.Rule),
            "Runtime campaign view preserves living-world requirements without fabricating population counts or named civilians");

        var knowledgeIsReadOnly = false;
        try
        {
            ((IList<string>)sequence.PlayerKnowledge.InitiallyKnown)[0] = "rewritten";
        }
        catch (NotSupportedException)
        {
            knowledgeIsReadOnly = true;
        }
        check(knowledgeIsReadOnly,
            "Runtime player-knowledge collections cannot be mutated by consumers");

        var activityIsReadOnly = false;
        try
        {
            ((IList<string>)sequence.WorldActivity.KnownActivity)[0] = "rewritten";
        }
        catch (NotSupportedException)
        {
            activityIsReadOnly = true;
        }
        check(activityIsReadOnly,
            "Runtime world-activity collections cannot be mutated by consumers");

        var authoredJson = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "data", "campaigns", "imperial-summons.json"));
        var invalidLogicalTimeJson = authoredJson.Replace(
            "\"logicalTime\": null",
            "\"logicalTime\": 42",
            StringComparison.Ordinal);
        var invalidLogicalTimeRejected = false;
        try
        {
            using var invalidStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(invalidLogicalTimeJson));
            CampaignOpeningSequence.Load(invalidStream);
        }
        catch (InvalidDataException)
        {
            invalidLogicalTimeRejected = true;
        }
        check(invalidLogicalTimeRejected,
            "Runtime campaign loader rejects untyped logical-time values rather than guessing their meaning");

        var duplicateRelationshipJson = authoredJson.Replace(
            "\"id\": \"rel.palace-across-square\"",
            "\"id\": \"rel.observation-overlooks-square\"",
            StringComparison.Ordinal);
        var duplicateRelationshipRejected = false;
        try
        {
            using var invalidStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(duplicateRelationshipJson));
            CampaignOpeningSequence.Load(invalidStream);
        }
        catch (InvalidDataException)
        {
            duplicateRelationshipRejected = true;
        }
        check(duplicateRelationshipRejected,
            "Runtime campaign loader rejects duplicate authored relationship identities");

        var unknownEndpointJson = authoredJson.Replace(
            "\"to\": \"location.public-square\"",
            "\"to\": \"location.unwritten-place\"",
            StringComparison.Ordinal);
        var unknownEndpointRejected = false;
        try
        {
            using var invalidStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(unknownEndpointJson));
            CampaignOpeningSequence.Load(invalidStream);
        }
        catch (InvalidDataException)
        {
            unknownEndpointRejected = true;
        }
        check(unknownEndpointRejected,
            "Runtime campaign loader rejects relationships that point to undeclared entities");

        var duplicateKnowledgeJson = authoredJson.Replace(
            "\"player-is-the-commander\"",
            "\"player-recognizes-the-faction-headquarters\"",
            StringComparison.Ordinal);
        var duplicateKnowledgeRejected = false;
        try
        {
            using var invalidStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(duplicateKnowledgeJson));
            CampaignOpeningSequence.Load(invalidStream);
        }
        catch (InvalidDataException)
        {
            duplicateKnowledgeRejected = true;
        }
        check(duplicateKnowledgeRejected,
            "Runtime campaign loader rejects duplicate player-knowledge entries");

        var unknownObservationTargetJson = authoredJson.Replace(
            "\"observedEntityIds\": [\n      \"location.public-square\",\n      \"location.imperial-palace\"",
            "\"observedEntityIds\": [\n      \"location.public-square\",\n      \"location.unwritten-palace\"",
            StringComparison.Ordinal);
        var unknownObservationTargetRejected = false;
        try
        {
            using var invalidStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(unknownObservationTargetJson));
            CampaignOpeningSequence.Load(invalidStream);
        }
        catch (InvalidDataException)
        {
            unknownObservationTargetRejected = true;
        }
        check(unknownObservationTargetRejected,
            "Runtime campaign loader rejects observation targets that are not authored entities");

        var unrelatedObservationRelationshipJson = authoredJson.Replace(
            "\"from\": \"location.imperial-palace\"",
            "\"from\": \"world.imperial-capital\"",
            StringComparison.Ordinal);
        var unrelatedObservationRelationshipRejected = false;
        try
        {
            using var invalidStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(unrelatedObservationRelationshipJson));
            CampaignOpeningSequence.Load(invalidStream);
        }
        catch (InvalidDataException)
        {
            unrelatedObservationRelationshipRejected = true;
        }
        check(unrelatedObservationRelationshipRejected,
            "Runtime campaign loader rejects observation support links that are not declared relationships");

        var unknownCivilianJson = authoredJson.Replace(
            "\"namedCivilianActors\": []",
            "\"namedCivilianActors\": [\"person.unwritten-civilian\"]",
            StringComparison.Ordinal);
        var unknownCivilianRejected = false;
        try
        {
            using var invalidStream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(unknownCivilianJson));
            CampaignOpeningSequence.Load(invalidStream);
        }
        catch (InvalidDataException)
        {
            unknownCivilianRejected = true;
        }
        check(unknownCivilianRejected,
            "Runtime campaign loader rejects named civilian actors that are not authored entities");

        var projection = CampaignObservationProjection.Create(sequence);
        check(projection.CampaignId == sequence.CampaignId &&
              projection.ObserverEntityId == "person.player-commander" &&
              projection.ObservationLocationEntityId == "location.observation-building" &&
              projection.ObservationEventId == "event.commander-observes-square",
            "Player observation projection is anchored to the authored Commander, viewpoint, and event");
        check(projection.ObservedEntities.Select(entity => entity.Id).SequenceEqual(new[]
              {
                  "location.public-square",
                  "location.imperial-palace"
              }) &&
              projection.ObservedEntities.All(entity => entity.Id != "world.imperial-capital" &&
                                                        entity.Id != "person.imperial-empress" &&
                                                        entity.Id != "person.imperial-guard-01"),
            "Player observation projection exposes only the two authored observed targets, not hidden authoritative entities");
        check(projection.SupportingRelationships.Select(item => item.Id).SequenceEqual(new[]
              {
                  "rel.observation-overlooks-square",
                  "rel.palace-across-square"
              }) &&
              projection.ObservedActivity.SequenceEqual(new[] { "civilian-and-institutional-life" }),
            "Player observation projection contains only the authored supporting relationships and activity category");
        check(!projection.ObservedEntities.Any(entity => entity.DisplayName is not null) &&
              projection.ObservedEntities.All(entity => entity.CanonStatus.Contains("unresolved", StringComparison.Ordinal)),
            "Player observation projection preserves unresolved entity canon rather than supplying display identities");

        var projectionEntitiesAreReadOnly = false;
        try
        {
            ((IList<CampaignOpeningEntity>)projection.ObservedEntities)[0] =
                new CampaignOpeningEntity("location.invented", "place", "Invented", "invented");
        }
        catch (NotSupportedException)
        {
            projectionEntitiesAreReadOnly = true;
        }
        check(projectionEntitiesAreReadOnly,
            "Player observation projection collections cannot be mutated by consumers");

        var nullProjectionInputRejected = false;
        try
        {
            CampaignObservationProjection.Create(null!);
        }
        catch (ArgumentNullException)
        {
            nullProjectionInputRejected = true;
        }
        check(nullProjectionInputRejected,
            "Player observation projection rejects a missing campaign source");

        var narrative = CampaignOpeningNarrative.Create(sequence);
        check(narrative.CampaignId == sequence.CampaignId &&
              narrative.Beats.Select(beat => beat.Sequence).SequenceEqual(Enumerable.Range(1, 7)) &&
              narrative.Beats.Select(beat => beat.EventId).SequenceEqual(sequence.Events.Select(item => item.Id)),
            "Authoring narrative projection preserves every authored beat in narrative order");
        check(narrative.Beats[1].Description == sequence.Events[1].Description &&
              narrative.Beats[1].LocationEntityId == "location.observation-building" &&
              narrative.Beats[1].ActorEntityIds.SequenceEqual(new[] { "person.player-commander" }) &&
              narrative.Beats[1].LogicalTime is null,
            "Authoring narrative beats preserve narration and entity references without deriving time from sequence");
        var narrativeRefusal = narrative.Beats.Single(beat => beat.EventId == "event.commander-refusal-execution");
        check(narrativeRefusal.Type == "conditional-lethal-outcome" &&
              narrativeRefusal.Condition == "commander-refuses-to-comply" &&
              narrativeRefusal.ActorEntityIds.SequenceEqual(new[]
              {
                  "person.imperial-guard-01",
                  "person.imperial-guard-02",
                  "person.player-commander"
              }),
            "Authoring narrative preserves the conditional outcome and its authored actor references");
        var narrativeBeatsAreReadOnly = false;
        try
        {
            ((IList<CampaignOpeningBeat>)narrative.Beats)[0] = narrative.Beats[1];
        }
        catch (NotSupportedException)
        {
            narrativeBeatsAreReadOnly = true;
        }
        check(narrativeBeatsAreReadOnly,
            "Authoring narrative beat collection cannot be mutated by consumers");
        var narrativeActorsAreReadOnly = false;
        try
        {
            ((IList<string>)narrative.Beats[1].ActorEntityIds)[0] = "person.invented";
        }
        catch (NotSupportedException)
        {
            narrativeActorsAreReadOnly = true;
        }
        check(narrativeActorsAreReadOnly,
            "Authoring narrative actor references cannot be mutated by consumers");
        var nullNarrativeInputRejected = false;
        try
        {
            CampaignOpeningNarrative.Create(null!);
        }
        catch (ArgumentNullException)
        {
            nullNarrativeInputRejected = true;
        }
        check(nullNarrativeInputRejected,
            "Authoring narrative projection rejects a missing campaign source");

        var decisionWindow = CampaignCommanderDecisionWindow.Create(sequence);
        check(decisionWindow.CampaignId == sequence.CampaignId &&
              decisionWindow.DecisionEventId == "event.commander-compliance-window" &&
              decisionWindow.ConditionalOutcomeEventId == "event.commander-refusal-execution" &&
              decisionWindow.Decision == CampaignCommanderDecision.Undecided &&
              decisionWindow.Phase == CampaignCommanderDecisionWindowPhase.AwaitingDecision &&
              !decisionWindow.ConditionalOutcomeEligible,
            "Commander decision window starts undecided and retains the separate conditional outcome reference");
        check(decisionWindow.DecisionDescription.Contains("approximately five seconds", StringComparison.Ordinal) &&
              decisionWindow.DecisionDescription.Contains("three-second countdown", StringComparison.Ordinal) &&
              decisionWindow.DecisionStatus == "timing-established-as-approximate",
            "Decision contract preserves authored approximate timing as description and does not derive a clock");

        var compliance = decisionWindow.SubmitDecision(CampaignCommanderDecision.Comply);
        check(compliance.Decision == CampaignCommanderDecision.Comply &&
              compliance.Phase == CampaignCommanderDecisionWindowPhase.ComplianceAccepted &&
              !compliance.ConditionalOutcomeEligible &&
              decisionWindow.Phase == CampaignCommanderDecisionWindowPhase.AwaitingDecision,
            "Compliance is recorded as an immutable player decision without activating the refusal outcome");

        var refusalDecision = decisionWindow.SubmitDecision(CampaignCommanderDecision.Refuse);
        check(refusalDecision.Decision == CampaignCommanderDecision.Refuse &&
              refusalDecision.Phase == CampaignCommanderDecisionWindowPhase.AwaitingGuardWarning &&
              !refusalDecision.ConditionalOutcomeEligible,
            "Refusal requires the separate guard-warning milestone before countdown or outcome eligibility");
        var warnedRefusal = refusalDecision.RecordGuardWarningIssued();
        check(warnedRefusal.Phase == CampaignCommanderDecisionWindowPhase.CountdownPending &&
              !warnedRefusal.ConditionalOutcomeEligible,
            "Guard warning advances the refusal path to a pending countdown without applying an event");
        var eligibleRefusal = warnedRefusal.RecordCountdownCompleted();
        check(eligibleRefusal.Phase == CampaignCommanderDecisionWindowPhase.ConditionalOutcomeEligible &&
              eligibleRefusal.ConditionalOutcomeEligible &&
              eligibleRefusal.ConditionalOutcomeCondition == "commander-refuses-to-comply",
            "Only a recorded refusal followed by host-reported warning and countdown makes the authored outcome eligible");

        var elapsedWithoutDecision = decisionWindow.NotifyDecisionWindowElapsed();
        check(elapsedWithoutDecision.Decision == CampaignCommanderDecision.Undecided &&
              elapsedWithoutDecision.Phase == CampaignCommanderDecisionWindowPhase.AwaitingGuardWarning,
            "An elapsed decision window without player input remains explicitly undecided");
        var warnedWithoutDecision = elapsedWithoutDecision.RecordGuardWarningIssued();
        var unresolvedNoDecision = warnedWithoutDecision.RecordCountdownCompleted();
        check(unresolvedNoDecision.Decision == CampaignCommanderDecision.Undecided &&
              unresolvedNoDecision.Phase == CampaignCommanderDecisionWindowPhase.Unresolved &&
              !unresolvedNoDecision.ConditionalOutcomeEligible,
            "No decision after the warning and countdown remains unresolved and cannot trigger the refusal outcome");

        var countdownBeforeWarningRejected = false;
        try
        {
            decisionWindow.RecordCountdownCompleted();
        }
        catch (InvalidOperationException)
        {
            countdownBeforeWarningRejected = true;
        }
        check(countdownBeforeWarningRejected,
            "Commander decision contract rejects countdown completion before a guard warning");
        var undecidedSubmissionRejected = false;
        try
        {
            decisionWindow.SubmitDecision(CampaignCommanderDecision.Undecided);
        }
        catch (ArgumentOutOfRangeException)
        {
            undecidedSubmissionRejected = true;
        }
        check(undecidedSubmissionRejected,
            "Commander decision contract rejects submitting Undecided as a player choice");
        var decisionAfterWindowRejected = false;
        try
        {
            elapsedWithoutDecision.SubmitDecision(CampaignCommanderDecision.Comply);
        }
        catch (InvalidOperationException)
        {
            decisionAfterWindowRejected = true;
        }
        check(decisionAfterWindowRejected,
            "Commander decision contract rejects player input after the host has closed the decision window");
        var repeatedDecisionRejected = false;
        try
        {
            refusalDecision.SubmitDecision(CampaignCommanderDecision.Comply);
        }
        catch (InvalidOperationException)
        {
            repeatedDecisionRejected = true;
        }
        check(repeatedDecisionRejected,
            "Commander decision contract accepts at most one decision");
        var nullDecisionInputRejected = false;
        try
        {
            CampaignCommanderDecisionWindow.Create(null!);
        }
        catch (ArgumentNullException)
        {
            nullDecisionInputRejected = true;
        }
        check(nullDecisionInputRejected,
            "Commander decision contract rejects a missing campaign source");

        var initialPresentation = CampaignCommanderEncounterPresentation.Create(decisionWindow);
        check(initialPresentation.CampaignId == decisionWindow.CampaignId &&
              initialPresentation.DecisionDescription == decisionWindow.DecisionDescription &&
              initialPresentation.CanAcceptPlayerDecision &&
              !initialPresentation.AwaitingHostGuardWarning &&
              !initialPresentation.AwaitingHostCountdownCompletion &&
              !initialPresentation.ConditionalOutcomeEligible,
            "Initial Commander encounter presentation exposes authored text and accepts a player decision only while the window is open");

        var refusalPresentation = CampaignCommanderEncounterPresentation.Create(refusalDecision);
        check(!refusalPresentation.CanAcceptPlayerDecision &&
              refusalPresentation.AwaitingHostGuardWarning &&
              !refusalPresentation.AwaitingHostCountdownCompletion &&
              !refusalPresentation.ConditionalOutcomeEligible &&
              refusalPresentation.ConditionalOutcomeCondition == "commander-refuses-to-comply",
            "Refusal presentation requests the host warning milestone without authorizing the conditional outcome");

        var countdownPresentation = CampaignCommanderEncounterPresentation.Create(warnedRefusal);
        check(!countdownPresentation.CanAcceptPlayerDecision &&
              !countdownPresentation.AwaitingHostGuardWarning &&
              countdownPresentation.AwaitingHostCountdownCompletion &&
              !countdownPresentation.ConditionalOutcomeEligible,
            "Warning presentation advances only the host-facing countdown requirement");

        var eligiblePresentation = CampaignCommanderEncounterPresentation.Create(eligibleRefusal);
        check(eligiblePresentation.ConditionalOutcomeEligible &&
              !eligiblePresentation.CanAcceptPlayerDecision &&
              !eligiblePresentation.AwaitingHostCountdownCompletion &&
              eligiblePresentation.ConditionalOutcomeEventId == decisionWindow.ConditionalOutcomeEventId,
            "Encounter presentation exposes conditional eligibility only after the host-reported milestones");

        check(initialPresentation.Phase == CampaignCommanderDecisionWindowPhase.AwaitingDecision &&
              initialPresentation.CanAcceptPlayerDecision &&
              !initialPresentation.ConditionalOutcomeEligible,
            "Previously created encounter presentation remains an immutable snapshot after later decisions");
        var nullPresentationRejected = false;
        try
        {
            CampaignCommanderEncounterPresentation.Create(null!);
        }
        catch (ArgumentNullException)
        {
            nullPresentationRejected = true;
        }
        check(nullPresentationRejected,
            "Commander encounter presentation rejects a missing decision-window source");

        var ineligibleHandoffRejected = false;
        try
        {
            CampaignConditionalOutcomeHandoff.Create(refusalDecision);
        }
        catch (InvalidOperationException)
        {
            ineligibleHandoffRejected = true;
        }
        check(ineligibleHandoffRejected,
            "Conditional outcome handoff cannot begin before authored eligibility is reached");

        var awaitingAuthorization = CampaignConditionalOutcomeHandoff.Create(eligibleRefusal);
        check(awaitingAuthorization.CampaignId == sequence.CampaignId &&
              awaitingAuthorization.EventId == "event.commander-refusal-execution" &&
              awaitingAuthorization.Phase == CampaignConditionalOutcomeHandoffPhase.AwaitingAuthorization &&
              !awaitingAuthorization.IsAuthorized &&
              !awaitingAuthorization.IsApplied &&
              awaitingAuthorization.AuthorizationId is null,
            "Eligible outcome creates a pending handoff without silently granting host authorization");

        var authorizationWithoutAuthorityRejected = false;
        try
        {
            awaitingAuthorization.RecordAuthorization("authorization-01", " ", "policy.commander-outcome");
        }
        catch (ArgumentException)
        {
            authorizationWithoutAuthorityRejected = true;
        }
        check(authorizationWithoutAuthorityRejected,
            "Host authorization record requires explicit non-empty audit references");

        var authorizedHandoff = awaitingAuthorization.RecordAuthorization(
            "authorization-01", "host-authority.session-42", "policy.commander-outcome");
        check(authorizedHandoff.Phase == CampaignConditionalOutcomeHandoffPhase.Authorized &&
              authorizedHandoff.IsAuthorized &&
              !authorizedHandoff.IsApplied &&
              authorizedHandoff.AuthorizationId == "authorization-01" &&
              authorizedHandoff.AuthorizingAuthorityReference == "host-authority.session-42" &&
              authorizedHandoff.AuthorizationPolicyReference == "policy.commander-outcome" &&
              awaitingAuthorization.Phase == CampaignConditionalOutcomeHandoffPhase.AwaitingAuthorization,
            "Explicit host authorization is recorded separately and immutably without claiming authentication");

        var wrongEventApplicationRejected = false;
        try
        {
            authorizedHandoff.RecordApplication("application-01", "event.other");
        }
        catch (InvalidOperationException)
        {
            wrongEventApplicationRejected = true;
        }
        check(wrongEventApplicationRejected,
            "Host application receipt must identify the exact authorized conditional event");

        var appliedHandoff = authorizedHandoff.RecordApplication(
            "application-01", "event.commander-refusal-execution");
        check(appliedHandoff.Phase == CampaignConditionalOutcomeHandoffPhase.Applied &&
              appliedHandoff.IsAuthorized &&
              appliedHandoff.IsApplied &&
              appliedHandoff.ApplicationId == "application-01" &&
              appliedHandoff.AuthorizationId == authorizedHandoff.AuthorizationId &&
              authorizedHandoff.Phase == CampaignConditionalOutcomeHandoffPhase.Authorized,
            "Host-reported application receipt is distinct from authorization and preserves its audit references");

        var applicationBeforeAuthorizationRejected = false;
        try
        {
            awaitingAuthorization.RecordApplication("application-02", "event.commander-refusal-execution");
        }
        catch (InvalidOperationException)
        {
            applicationBeforeAuthorizationRejected = true;
        }
        check(applicationBeforeAuthorizationRejected,
            "Conditional outcome handoff rejects an application report before explicit authorization");

        var repeatedAuthorizationRejected = false;
        try
        {
            authorizedHandoff.RecordAuthorization("authorization-02", "host-authority.session-42", "policy.commander-outcome");
        }
        catch (InvalidOperationException)
        {
            repeatedAuthorizationRejected = true;
        }
        check(repeatedAuthorizationRejected,
            "Conditional outcome handoff rejects a second authorization after the authorized transition");

        var repeatedApplicationRejected = false;
        try
        {
            appliedHandoff.RecordApplication("application-02", "event.commander-refusal-execution");
        }
        catch (InvalidOperationException)
        {
            repeatedApplicationRejected = true;
        }
        check(repeatedApplicationRejected,
            "Conditional outcome handoff rejects a second application receipt");

        var nullHandoffInputRejected = false;
        try
        {
            CampaignConditionalOutcomeHandoff.Create(null!);
        }
        catch (ArgumentNullException)
        {
            nullHandoffInputRejected = true;
        }
        check(nullHandoffInputRejected,
            "Conditional outcome handoff rejects a missing decision-window source");
    }
}
