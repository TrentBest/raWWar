using TheSingularityWorkshop.raWWar.Agency;
using TheSingularityWorkshop.raWWar.History;
using TheSingularityWorkshop.raWWar.Places;

namespace TheSingularityWorkshop.raWWar.ContractTests;

internal static class WorldEntityContractsChecks
{
    public static void Run(Action<bool, string> check)
    {
        var address = new byte[] { 0x52, 0x57, 0x53, 0x41, 0x01 };
        var first = WorldEntityId.Create(42, "universe-model", "inhabited-place", address, 7);
        var repeat = WorldEntityId.Create(42, "universe-model", "inhabited-place", address, 7);
        var differentOrdinal = WorldEntityId.Create(42, "universe-model", "inhabited-place", address, 8);
        check(first == repeat && first != differentOrdinal && first.Value.Length == 64,
            "World entity identity is deterministic and changes with immutable creation coordinates");

        var rejectedEmptyAddress = false;
        try { _ = WorldEntityId.Create(42, "universe-model", "inhabited-place", ReadOnlySpan<byte>.Empty, 7); }
        catch (ArgumentException) { rejectedEmptyAddress = true; }
        check(rejectedEmptyAddress, "World entity identity rejects a missing canonical origin address");

        var rejectedMalformedModelVersion = false;
        try { _ = WorldEntityId.Create(42, "\uD800", "inhabited-place", address, 7); }
        catch (ArgumentException) { rejectedMalformedModelVersion = true; }
        check(rejectedMalformedModelVersion,
            "World entity identity rejects malformed UTF-16 in the simulation-model version");

        var rejectedMalformedEventModelVersion = false;
        try
        {
            _ = SimulationEventId.Create(42, "\\uD800", address, "probe", 1, "tick:1");
        }
        catch (ArgumentException) { rejectedMalformedEventModelVersion = true; }
        check(rejectedMalformedEventModelVersion,
            "Event identity rejects malformed UTF-16 instead of hashing replacement-character bytes");

        var rejectedMalformedEventDomain = false;
        try
        {
            _ = SimulationEvent.Create(42, "universe-model", address, "probe-\\uD800", 1, "tick:1", ReadOnlySpan<byte>.Empty);
        }
        catch (ArgumentException) { rejectedMalformedEventDomain = true; }
        check(rejectedMalformedEventDomain, "Simulation events reject malformed UTF-16 in event domains");

        var rejectedMalformedLogicalTime = false;
        try
        {
            _ = SimulationEvent.Create(42, "universe-model", address, "probe", 1, "tick-\\uD800", ReadOnlySpan<byte>.Empty);
        }
        catch (ArgumentException) { rejectedMalformedLogicalTime = true; }
        check(rejectedMalformedLogicalTime, "Simulation events reject malformed UTF-16 in logical-time keys");

        var rejectedMalformedEntityKind = false;
        try { _ = WorldEntityId.Create(42, "universe-model", "\uD800", address, 7); }
        catch (ArgumentException) { rejectedMalformedEntityKind = true; }
        check(rejectedMalformedEntityKind,
            "World entity identity rejects malformed UTF-16 in the entity kind");

        var organization = new WorldEntityPrincipalId("organization:imperial-garrison");
        var directOperator = new WorldEntityPrincipalId("person:commander");
        var delegatedOperator = new WorldEntityPrincipalId("person:quartermaster");
        var direct = new[] { new WorldEntityDirectOperator(first, directOperator) };
        var mandates = new[]
        {
            new WorldEntityOrganizationMandate(first, organization,
                WorldEntityCapability.Operate | WorldEntityCapability.DelegateOperation)
        };
        var delegation = new[]
        {
            new WorldEntityDelegation(first, organization, delegatedOperator, WorldEntityCapability.Operate)
        };
        check(WorldEntityAgencyPolicy.CanPerform(first, directOperator, WorldEntityCapability.Operate,
                direct, mandates, delegation),
            "Direct entity operator receives only the explicitly assigned operating capability");
        check(WorldEntityAgencyPolicy.CanPerform(first, organization, WorldEntityCapability.DelegateOperation,
                direct, mandates, delegation),
            "An organization may delegate only when its mandate explicitly grants delegation");
        check(WorldEntityAgencyPolicy.CanPerform(first, delegatedOperator, WorldEntityCapability.Operate,
                direct, mandates, delegation),
            "A valid organization delegation grants the scoped operating capability");
        check(!WorldEntityAgencyPolicy.CanPerform(first, delegatedOperator, WorldEntityCapability.ManageOperations,
                direct, mandates, delegation),
            "Delegated operation does not imply management authority");
        check(!WorldEntityAgencyPolicy.CanPerform(first, delegatedOperator, WorldEntityCapability.Operate,
                direct, mandates, new[] { delegation[0] with { IsRevoked = true } }),
            "Revoked delegation fails closed");
        check(!WorldEntityAgencyPolicy.CanPerform(first, organization,
                WorldEntityCapability.Operate | WorldEntityCapability.ManageOperations,
                direct, mandates, delegation),
            "Composite capability requests fail closed");

        var resident = new WorldEntityPrincipalId("person:resident-1");
        var residents = new List<WorldEntityPrincipalId> { resident };
        var services = new List<string> { "service:water" };
        var backgroundEvents = new List<string> { "event:market-open" };
        var place = new InhabitedPlaceSnapshot(first, "Outer Market", residents, services, backgroundEvents);
        residents.Add(new WorldEntityPrincipalId("person:late-addition"));
        services.Add("service:late-addition");
        backgroundEvents.Add("event:late-addition");
        check(place.Residents.Count == 1 && place.ServiceIds.Count == 1 && place.BackgroundEventIds.Count == 1,
            "Authoritative inhabited-place snapshots defensively copy all input collections");

        var observedResidents = new List<WorldEntityPrincipalId> { resident };
        var projection = place.Project(new WorldEntityPrincipalId("observer:commander"),
            observedResidents, new[] { "service:water" }, new[] { "event:market-open" });
        observedResidents.Clear();
        check(projection.ObservedResidents.Count == 1 && projection.ObservedServiceIds.Count == 1 &&
              projection.ObservedBackgroundEventIds.Count == 1,
            "Observer projections defensively copy their reference collections");

        var rejectedUnknownReference = false;
        try
        {
            _ = place.Project(new WorldEntityPrincipalId("observer:commander"),
                Array.Empty<WorldEntityPrincipalId>(), Array.Empty<string>(), new[] { "event:not-in-snapshot" });
        }
        catch (ArgumentException) { rejectedUnknownReference = true; }
        check(rejectedUnknownReference, "Observer projections cannot introduce facts absent from the authoritative snapshot");

        var rejectedDuplicateProjectionReference = false;
        try
        {
            _ = place.Project(new WorldEntityPrincipalId("observer:commander"),
                new[] { resident, resident }, Array.Empty<string>(), Array.Empty<string>());
        }
        catch (ArgumentException) { rejectedDuplicateProjectionReference = true; }
        check(rejectedDuplicateProjectionReference, "Observer projections reject duplicate references");
        var eventAddress = new byte[] { 0x52, 0x57, 0x53, 0x41, 0x02 };
        var background = SimulationEvent.Create(42, "universe-model", eventAddress,
            "place.background", 1, "tick:000010", new byte[] { 0x01 });
        var residentActivity = SimulationEvent.Create(42, "universe-model", eventAddress,
            "resident.activity", 1, "tick:000011", new byte[] { 0x02 });
        var eventHistory = new InMemoryEventHistory();
        eventHistory.Commit(background);
        eventHistory.Commit(residentActivity);
        var eventPlace = new InhabitedPlaceSnapshot(first, "Garrison Market",
            new[] { resident }, Array.Empty<string>(), new[] { background.Id.Value });
        var activity = InhabitedPlaceActivity.Create(eventPlace, resident,
            background, residentActivity, eventHistory, eventAddress);
        check(activity.BackgroundOccurrenceId == background.Id &&
              activity.ResidentActivityId == residentActivity.Id,
            "Resident activity binds to the exact committed background occurrence declared by its place");

        var mismatchedSeedActivity = SimulationEvent.Create(43, "universe-model", eventAddress,
            "resident.activity", 2, "tick:000012", new byte[] { 0x05 });
        eventHistory.Commit(mismatchedSeedActivity);
        var rejectedCrossWorldActivity = false;
        try
        {
            _ = InhabitedPlaceActivity.Create(eventPlace, resident,
                background, mismatchedSeedActivity, eventHistory, eventAddress);
        }
        catch (ArgumentException) { rejectedCrossWorldActivity = true; }
        check(rejectedCrossWorldActivity,
            "Resident activity cannot combine committed events from different world seeds");

        var mismatchedModelActivity = SimulationEvent.Create(42, "other-model", eventAddress,
            "resident.activity", 3, "tick:000013", new byte[] { 0x06 });
        eventHistory.Commit(mismatchedModelActivity);
        var rejectedCrossModelActivity = false;
        try
        {
            _ = InhabitedPlaceActivity.Create(eventPlace, resident,
                background, mismatchedModelActivity, eventHistory, eventAddress);
        }
        catch (ArgumentException) { rejectedCrossModelActivity = true; }
        check(rejectedCrossModelActivity,
            "Resident activity cannot combine committed events from different simulation-model versions");

        check(eventHistory.ReadOrdered(42, "universe-model", "resident.activity", eventAddress)
                .Select(x => x.Id).SequenceEqual(new[] { residentActivity.Id })
            && eventHistory.ReadOrdered(43, "universe-model", "resident.activity", eventAddress)
                .Select(x => x.Id).SequenceEqual(new[] { mismatchedSeedActivity.Id })
            && eventHistory.ReadOrdered(42, "other-model", "resident.activity", eventAddress)
                .Select(x => x.Id).SequenceEqual(new[] { mismatchedModelActivity.Id }),
            "World-scoped event-history reads isolate seed and model-version streams at the same domain and address");
        check(eventHistory.ReadOrdered("resident.activity", eventAddress).Count == 3,
            "The diagnostic unscoped event-history read can still inspect all matching world/model streams");

        var rejectedUndeclaredOccurrence = false;
        var otherBackground = SimulationEvent.Create(42, "universe-model", eventAddress,
            "place.background", 2, "tick:000012", new byte[] { 0x03 });
        eventHistory.Commit(otherBackground);
        try
        {
            _ = InhabitedPlaceActivity.Create(eventPlace, resident,
                otherBackground, residentActivity, eventHistory, eventAddress);
        }
        catch (ArgumentException) { rejectedUndeclaredOccurrence = true; }
        check(rejectedUndeclaredOccurrence,
            "Resident activity cannot bind to a background occurrence absent from the authoritative place snapshot");

        var uncommittedActivity = SimulationEvent.Create(42, "universe-model", eventAddress,
            "resident.activity", 2, "tick:000013", new byte[] { 0x04 });
        var rejectedUncommittedEvent = false;
        try
        {
            _ = InhabitedPlaceActivity.Create(eventPlace, resident,
                background, uncommittedActivity, eventHistory, eventAddress);
        }
        catch (InvalidOperationException) { rejectedUncommittedEvent = true; }
        check(rejectedUncommittedEvent,
            "Resident activity cannot bind to an event that has not been committed to history");

    }
}
