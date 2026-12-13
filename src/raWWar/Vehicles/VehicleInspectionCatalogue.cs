using System.Text.Json;

namespace TheSingularityWorkshop.raWWar.Vehicles;

/// <summary>
/// Read-only, validated inspection projection over raWWar's authored vehicle and chassis catalogues.
/// It describes catalogue subjects; it does not assert that a subject is owned, built, present,
/// operational, or assigned to a particular hangar.
/// </summary>
public sealed class VehicleInspectionCatalogue
{
    private readonly IReadOnlyDictionary<string, VehicleInspectionSubject> _byId;

    private VehicleInspectionCatalogue(IReadOnlyList<VehicleInspectionSubject> subjects, JsonElement unitPolicy)
    {
        Subjects = subjects;
        UnitPolicy = unitPolicy;
        _byId = subjects.ToDictionary(x => x.VehicleId, StringComparer.Ordinal);
    }

    public IReadOnlyList<VehicleInspectionSubject> Subjects { get; }

    /// <summary>Authored catalogue-wide measurement policy, preserved without unit reinterpretation.</summary>
    public JsonElement UnitPolicy { get; }

    public bool TryGetSubject(string vehicleId, out VehicleInspectionSubject? subject)
    {
        ArgumentNullException.ThrowIfNull(vehicleId);
        return _byId.TryGetValue(vehicleId, out subject);
    }

    public VehicleInspectionSession OpenSession() => new(this, 0, null);

    public static VehicleInspectionCatalogue Load(Stream vehiclesJson, Stream chassisJson)
    {
        ArgumentNullException.ThrowIfNull(vehiclesJson);
        ArgumentNullException.ThrowIfNull(chassisJson);

        using var vehiclesDocument = JsonDocument.Parse(vehiclesJson);
        using var chassisDocument = JsonDocument.Parse(chassisJson);
        var vehiclesRoot = vehiclesDocument.RootElement;
        var chassisRoot = chassisDocument.RootElement;

        RequireSchema(vehiclesRoot, "raWWar.vehicle.v1", "vehicles");
        RequireSchema(chassisRoot, "raWWar.chassis-catalogue.v1", "chassis");

        var chassisById = new Dictionary<string, ChassisInspectionDefinition>(StringComparer.Ordinal);
        foreach (var item in chassisRoot.GetProperty("chassis").EnumerateArray())
        {
            var id = RequiredString(item, "id");
            var dimensions = RequiredObject(item, "dimensionsM", id);
            var definition = new ChassisInspectionDefinition(
                id,
                RequiredString(item, "name"),
                RequiredString(item, "environment"),
                ReadPositiveFinite(item, "dryMassT", id),
                ReadPositiveFinite(item, "payloadKg", id),
                ReadNonNegativeInteger(item, "crewSeats", id),
                ReadNonNegativeInteger(item, "passengerSeats", id),
                ReadPositiveFinite(dimensions, "length", id),
                ReadPositiveFinite(dimensions, "width", id),
                ReadPositiveFinite(dimensions, "height", id),
                ReadUniqueStrings(item, "hardpoints", id),
                RequiredObject(item, "powerBus", id).Clone(),
                RequiredObject(item, "thermal", id).Clone(),
                RequiredObject(item, "mobility", id).Clone(),
                RequiredObject(item, "protection", id).Clone(),
                RequiredObject(item, "service", id).Clone(),
                ReadUniqueStrings(item, "dependencies", id),
                ReadUniqueStrings(item, "compatibleFamilies", id));
            if (!chassisById.TryAdd(id, definition))
                throw new InvalidDataException($"Duplicate chassis identity '{id}'.");
        }

        var subjects = new List<VehicleInspectionSubject>();
        var vehicleIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in vehiclesRoot.GetProperty("vehicles").EnumerateArray())
        {
            var id = RequiredString(item, "id");
            if (!vehicleIds.Add(id))
                throw new InvalidDataException($"Duplicate vehicle identity '{id}'.");

            var nestedChassisId = RequiredString(RequiredObject(item, "chassis", id), "id");
            var referencedChassisId = RequiredString(item, "chassisDefinition");
            if (!StringComparer.Ordinal.Equals(nestedChassisId, referencedChassisId))
                throw new InvalidDataException($"Vehicle '{id}' has conflicting nested and canonical chassis identities.");
            if (!chassisById.TryGetValue(referencedChassisId, out var chassis))
                throw new InvalidDataException($"Vehicle '{id}' references unknown chassis '{referencedChassisId}'.");

            var environment = RequiredString(item, "environment");
            if (!StringComparer.Ordinal.Equals(environment, chassis.Environment))
                throw new InvalidDataException($"Vehicle '{id}' and chassis '{referencedChassisId}' have different environments.");

            subjects.Add(new VehicleInspectionSubject(
                id,
                RequiredString(item, "name"),
                environment,
                RequiredString(item, "family"),
                RequiredString(item, "role"),
                RequiredObject(item, "configuration", id).Clone(),
                ReadUniqueStrings(item, "crew", id),
                RequiredObject(item, "capacity", id).Clone(),
                ReadUniqueStrings(item, "readinessDependencies", id),
                RequiredObject(item, "commanderConsequences", id).Clone(),
                ReadUniqueStrings(item, "electronicSystems", id),
                RequiredObject(item, "integrationModel", id).Clone(),
                OptionalString(item, "cutSheet"),
                chassis));
        }

        if (subjects.Count == 0)
            throw new InvalidDataException("The vehicle catalogue contains no inspection subjects.");

        return new VehicleInspectionCatalogue(subjects.AsReadOnly(),
            RequiredObject(chassisRoot, "unitPolicy", "chassis catalogue").Clone());
    }

    private static void RequireSchema(JsonElement root, string expected, string collection)
    {
        if (root.ValueKind != JsonValueKind.Object ||
            !root.TryGetProperty("schema", out var schema) ||
            schema.ValueKind != JsonValueKind.String ||
            schema.GetString() != expected ||
            !root.TryGetProperty(collection, out var entries) ||
            entries.ValueKind != JsonValueKind.Array)
            throw new InvalidDataException($"Expected schema '{expected}' with an array '{collection}' collection.");
    }

    private static JsonElement RequiredObject(JsonElement parent, string property, string ownerId)
    {
        if (!parent.TryGetProperty(property, out var value) || value.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException($"'{ownerId}' requires an object '{property}'.");
        return value;
    }

    private static string RequiredString(JsonElement parent, string property)
    {
        if (!parent.TryGetProperty(property, out var value) ||
            value.ValueKind != JsonValueKind.String ||
            string.IsNullOrWhiteSpace(value.GetString()))
            throw new InvalidDataException($"Required non-empty string '{property}' is missing.");
        return value.GetString()!;
    }

    private static string? OptionalString(JsonElement parent, string property)
    {
        if (!parent.TryGetProperty(property, out var value))
            return null;
        if (value.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(value.GetString()))
            throw new InvalidDataException($"Optional string '{property}' must be non-empty when supplied.");
        return value.GetString();
    }

    private static IReadOnlyList<string> ReadUniqueStrings(JsonElement parent, string property, string ownerId)
    {
        if (!parent.TryGetProperty(property, out var values) || values.ValueKind != JsonValueKind.Array)
            throw new InvalidDataException($"'{ownerId}' requires an array '{property}'.");
        var result = new List<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var value in values.EnumerateArray())
        {
            if (value.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(value.GetString()))
                throw new InvalidDataException($"'{ownerId}' contains an invalid '{property}' entry.");
            var entry = value.GetString()!;
            if (!seen.Add(entry))
                throw new InvalidDataException($"'{ownerId}' contains duplicate '{property}' entry '{entry}'.");
            result.Add(entry);
        }
        return result.AsReadOnly();
    }

    private static double ReadPositiveFinite(JsonElement parent, string property, string ownerId)
    {
        if (!parent.TryGetProperty(property, out var value) ||
            !value.TryGetDouble(out var number) ||
            !double.IsFinite(number) ||
            number <= 0)
            throw new InvalidDataException($"'{ownerId}' requires a positive finite '{property}'.");
        return number;
    }

    private static int ReadNonNegativeInteger(JsonElement parent, string property, string ownerId)
    {
        if (!parent.TryGetProperty(property, out var value) ||
            !value.TryGetInt32(out var number) ||
            number < 0)
            throw new InvalidDataException($"'{ownerId}' requires a non-negative integer '{property}'.");
        return number;
    }
}

/// <summary>Catalogue-derived facts suitable for a read-only model-inspection surface.</summary>
public sealed record VehicleInspectionSubject(
    string VehicleId,
    string Name,
    string Environment,
    string Family,
    string Role,
    JsonElement Configuration,
    IReadOnlyList<string> Crew,
    JsonElement Capacity,
    IReadOnlyList<string> ReadinessDependencies,
    JsonElement CommanderConsequences,
    IReadOnlyList<string> ElectronicSystems,
    JsonElement IntegrationModel,
    string? CutSheet,
    ChassisInspectionDefinition Chassis);

/// <summary>Authored chassis envelope and engineering profile; nested profiles retain their JSON types.</summary>
public sealed record ChassisInspectionDefinition(
    string ChassisId,
    string Name,
    string Environment,
    double DryMassTonnes,
    double PayloadKilograms,
    int CrewSeats,
    int PassengerSeats,
    double LengthMetres,
    double WidthMetres,
    double HeightMetres,
    IReadOnlyList<string> Hardpoints,
    JsonElement PowerBus,
    JsonElement Thermal,
    JsonElement Mobility,
    JsonElement Protection,
    JsonElement Service,
    IReadOnlyList<string> Dependencies,
    IReadOnlyList<string> CompatibleFamilies);

/// <summary>
/// Immutable selection state for an inspection surface. Selection is not fleet assignment,
/// vehicle availability, physical movement, or a claim that a 3D model exists.
/// </summary>
public sealed record VehicleInspectionSession
{
    internal VehicleInspectionSession(
        VehicleInspectionCatalogue catalogue,
        long revision,
        string? selectedVehicleId)
    {
        Catalogue = catalogue;
        Revision = revision;
        SelectedVehicleId = selectedVehicleId;
    }

    internal VehicleInspectionCatalogue Catalogue { get; }
    public long Revision { get; }
    public string? SelectedVehicleId { get; }
    public VehicleInspectionSubject? SelectedSubject =>
        SelectedVehicleId is not null && Catalogue.TryGetSubject(SelectedVehicleId, out var subject)
            ? subject
            : null;

    public VehicleInspectionTransition TrySelect(string vehicleId, long expectedRevision)
    {
        ArgumentNullException.ThrowIfNull(vehicleId);
        if (expectedRevision != Revision)
            return Block(VehicleInspectionBlockReason.StaleRevision);
        if (!Catalogue.TryGetSubject(vehicleId, out _))
            return Block(VehicleInspectionBlockReason.UnknownVehicle);
        if (StringComparer.Ordinal.Equals(SelectedVehicleId, vehicleId))
            return new VehicleInspectionTransition(true, VehicleInspectionBlockReason.None, this, this);

        return Accept(vehicleId);
    }

    public VehicleInspectionTransition TryClear(long expectedRevision)
    {
        if (expectedRevision != Revision)
            return Block(VehicleInspectionBlockReason.StaleRevision);
        if (SelectedVehicleId is null)
            return new VehicleInspectionTransition(true, VehicleInspectionBlockReason.None, this, this);
        return new VehicleInspectionTransition(true, VehicleInspectionBlockReason.None,
            this, new VehicleInspectionSession(Catalogue, checked(Revision + 1), null));
    }

    private VehicleInspectionTransition Accept(string vehicleId) =>
        new(true, VehicleInspectionBlockReason.None, this,
            new VehicleInspectionSession(Catalogue, checked(Revision + 1), vehicleId));

    private VehicleInspectionTransition Block(VehicleInspectionBlockReason reason) =>
        new(false, reason, this, this);
}

public enum VehicleInspectionBlockReason
{
    None,
    StaleRevision,
    UnknownVehicle
}

public sealed record VehicleInspectionTransition(
    bool Accepted,
    VehicleInspectionBlockReason BlockReason,
    VehicleInspectionSession Before,
    VehicleInspectionSession After);
