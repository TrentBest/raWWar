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
    }
}
