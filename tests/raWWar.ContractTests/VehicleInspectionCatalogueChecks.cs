using System.Text.Json;
using TheSingularityWorkshop.raWWar.Vehicles;

namespace TheSingularityWorkshop.raWWar.ContractTests;

internal static class VehicleInspectionCatalogueChecks
{
    public static void Run(Action<bool, string> check)
    {
        var dataDirectory = Path.Combine(AppContext.BaseDirectory, "data");
        using var vehicles = File.OpenRead(Path.Combine(dataDirectory, "vehicles.json"));
        using var chassis = File.OpenRead(Path.Combine(dataDirectory, "vehicle-chassis.json"));
        var catalogue = VehicleInspectionCatalogue.Load(vehicles, chassis);

        check(catalogue.Subjects.Count == 10,
            "Vehicle inspection catalogue loads all ten authored vehicle subjects");
        check(catalogue.UnitPolicy.ValueKind == JsonValueKind.Object &&
              catalogue.UnitPolicy.GetProperty("mass").GetString() == "metric tonnes (t)" &&
              catalogue.UnitPolicy.GetProperty("status").GetString()!.Contains("not real-world", StringComparison.Ordinal),
            "Inspection catalogue preserves the authored chassis measurement policy and caveat");

        check(catalogue.TryGetSubject("vehicle.starfighter_mk1", out var fighter) &&
              fighter is not null &&
              fighter.Name == "Vanguard Starfighter" &&
              fighter.Family == "space_fighter" &&
              fighter.Chassis.ChassisId == "chassis.starfighter_01" &&
              fighter.Environment == "orbital_space" &&
              fighter.Chassis.LengthMetres == 14 &&
              fighter.Chassis.WidthMetres == 9.5 &&
              fighter.Chassis.HeightMetres == 4.2 &&
              fighter.Chassis.DryMassTonnes == 18 &&
              fighter.Chassis.PayloadKilograms == 4500 &&
              fighter.Chassis.CrewSeats == 1,
            "Starfighter inspection resolves authored identity, family, dimensional and chassis envelope facts");

        check(fighter is not null &&
              fighter.Configuration.TryGetProperty("missiles", out var missiles) &&
              missiles.ValueKind == JsonValueKind.Number &&
              missiles.TryGetInt32(out _) &&
              fighter.Crew.Count > 0 &&
              fighter.ReadinessDependencies.Count > 0 &&
              fighter.ElectronicSystems.Count > 0 &&
              fighter.Capacity.ValueKind == JsonValueKind.Object &&
              fighter.CommanderConsequences.ValueKind == JsonValueKind.Object &&
              fighter.IntegrationModel.GetProperty("commissioning").ValueKind == JsonValueKind.Array,
            "Vehicle inspection preserves numeric configuration values and exposes crew, capacity, dependencies, systems and integration model");

        check(fighter is not null &&
              fighter.Chassis.PowerBus.GetProperty("continuousKW").ValueKind == JsonValueKind.Number &&
              fighter.Chassis.Thermal.ValueKind == JsonValueKind.Object &&
              fighter.Chassis.Mobility.ValueKind == JsonValueKind.Object &&
              fighter.Chassis.Protection.ValueKind == JsonValueKind.Object &&
              fighter.Chassis.Service.ValueKind == JsonValueKind.Object &&
              fighter.Chassis.Dependencies.Count > 0 &&
              fighter.Chassis.CompatibleFamilies.Count > 0,
            "Chassis inspection exposes typed power, thermal, mobility, protection, service and compatibility profile");

        check(catalogue.TryGetSubject("vehicle.scout_mk1", out var scout) &&
              scout is not null &&
              scout.Configuration.GetProperty("power").GetString() == "compact_hydrogen_turbine" &&
              scout.Capacity.GetProperty("cargo").ValueKind == JsonValueKind.String &&
              scout.Capacity.GetProperty("crew").ValueKind == JsonValueKind.Number,
            "Inspection preserves mixed authored string and numeric values without coercion");

        var session = catalogue.OpenSession();
        var selected = session.TrySelect("vehicle.starfighter_mk1", session.Revision);
        check(selected.Accepted && selected.After.Revision == 1 &&
              selected.After.SelectedVehicleId == "vehicle.starfighter_mk1" &&
              selected.After.SelectedSubject?.Name == "Vanguard Starfighter",
            "Inspection selection resolves the canonical subject and advances its revision");

        var stale = selected.After.TrySelect("vehicle.scout_mk1", session.Revision);
        check(!stale.Accepted && stale.BlockReason == VehicleInspectionBlockReason.StaleRevision &&
              stale.After == stale.Before && stale.After.SelectedVehicleId == "vehicle.starfighter_mk1",
            "Stale inspection input cannot replace a newer selected subject");

        var unknown = selected.After.TrySelect("vehicle.not-in-catalogue", selected.After.Revision);
        check(!unknown.Accepted && unknown.BlockReason == VehicleInspectionBlockReason.UnknownVehicle &&
              unknown.After == unknown.Before,
            "Unknown inspection subject fails closed without mutating selection");

        var same = selected.After.TrySelect("vehicle.starfighter_mk1", selected.After.Revision);
        check(same.Accepted && same.After.Revision == selected.After.Revision,
            "Selecting the current subject is idempotent and does not create a false revision");

        var cleared = selected.After.TryClear(selected.After.Revision);
        check(cleared.Accepted && cleared.After.Revision == selected.After.Revision + 1 &&
              cleared.After.SelectedVehicleId is null,
            "Clearing the inspection selection advances revision without changing catalogue data");

        var rejectedMissingConfiguration = false;
        try
        {
            using var badVehicles = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(
                """{"schema":"raWWar.vehicle.v1","vehicles":[{"id":"vehicle.bad","name":"Bad","environment":"ground","family":"test","role":"test","chassis":{"id":"chassis.light_utility_01"},"chassisDefinition":"chassis.light_utility_01"}]}"""));
            using var goodChassis = File.OpenRead(Path.Combine(dataDirectory, "vehicle-chassis.json"));
            _ = VehicleInspectionCatalogue.Load(badVehicles, goodChassis);
        }
        catch (InvalidDataException) { rejectedMissingConfiguration = true; }
        check(rejectedMissingConfiguration,
            "Inspection catalogue rejects a vehicle missing its required authored configuration object");

        var rejectedMismatchedCatalogue = false;
        try
        {
            using var badVehicles = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(
                """{"schema":"raWWar.vehicle.v1","vehicles":[{"id":"vehicle.bad","name":"Bad","environment":"ground","family":"test","role":"test","chassis":{"id":"chassis.light_utility_01"},"chassisDefinition":"chassis.medium_armored_02"}]}"""));
            using var goodChassis = File.OpenRead(Path.Combine(dataDirectory, "vehicle-chassis.json"));
            _ = VehicleInspectionCatalogue.Load(badVehicles, goodChassis);
        }
        catch (InvalidDataException) { rejectedMismatchedCatalogue = true; }
        check(rejectedMismatchedCatalogue,
            "Inspection catalogue rejects conflicting nested and canonical chassis identities");
    }
}
