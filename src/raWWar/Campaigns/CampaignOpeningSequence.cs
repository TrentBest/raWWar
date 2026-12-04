using System.Text.Json;

namespace TheSingularityWorkshop.raWWar.Campaigns;

/// <summary>
/// A validated, immutable runtime view of an authored campaign opening.
/// It preserves unresolved canon as unresolved data; it does not invent world coordinates,
/// names, motives, or simulation events.
/// </summary>
public sealed class CampaignOpeningSequence
{
    private readonly IReadOnlyDictionary<string, CampaignOpeningEntity> _entities;
    private readonly IReadOnlyList<CampaignOpeningEvent> _events;
    private readonly IReadOnlyList<CampaignOpeningRelationship> _relationships;
    private readonly IReadOnlyList<string> _unresolvedCanon;
    private readonly CampaignPlayerKnowledge _playerKnowledge;
    private readonly CampaignWorldActivity _worldActivity;
    private readonly CampaignObservationBoundary _observationBoundary;

    public string CampaignId { get; }
    public string Status { get; }
    public IReadOnlyDictionary<string, CampaignOpeningEntity> Entities => _entities;
    public IReadOnlyList<CampaignOpeningEvent> Events => _events;
    public IReadOnlyList<CampaignOpeningRelationship> Relationships => _relationships;
    public IReadOnlyList<string> UnresolvedCanon => _unresolvedCanon;
    public CampaignPlayerKnowledge PlayerKnowledge => _playerKnowledge;
    public CampaignWorldActivity WorldActivity => _worldActivity;
    public CampaignObservationBoundary ObservationBoundary => _observationBoundary;

    private CampaignOpeningSequence(
        string campaignId,
        string status,
        Dictionary<string, CampaignOpeningEntity> entities,
        CampaignOpeningEvent[] events,
        CampaignOpeningRelationship[] relationships,
        string[] unresolvedCanon,
        CampaignPlayerKnowledge playerKnowledge,
        CampaignWorldActivity worldActivity,
        CampaignObservationBoundary observationBoundary)
    {
        CampaignId = campaignId;
        Status = status;
        _entities = new System.Collections.ObjectModel.ReadOnlyDictionary<string, CampaignOpeningEntity>(entities);
        _events = Array.AsReadOnly(events);
        _relationships = Array.AsReadOnly(relationships);
        _unresolvedCanon = Array.AsReadOnly(unresolvedCanon);
        _playerKnowledge = playerKnowledge;
        _worldActivity = worldActivity;
        _observationBoundary = observationBoundary;
    }

    /// <summary>Loads and validates the authored opening seed from its UTF-8 JSON stream.</summary>
    public static CampaignOpeningSequence Load(Stream json)
    {
        ArgumentNullException.ThrowIfNull(json);
        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        var campaignId = RequiredString(root, "id");
        var status = RequiredString(root, "status");

        var entities = new Dictionary<string, CampaignOpeningEntity>(StringComparer.Ordinal);
        foreach (var item in root.GetProperty("authoredEntities").EnumerateArray())
        {
            var id = RequiredString(item, "id");
            var kind = RequiredString(item, "kind");
            var canonStatus = RequiredString(item, "canonStatus");
            var displayNameElement = item.GetProperty("displayName");
            var displayName = displayNameElement.ValueKind == JsonValueKind.Null
                ? null
                : displayNameElement.GetString();
            if (!entities.TryAdd(id, new CampaignOpeningEntity(id, kind, displayName, canonStatus)))
                throw new InvalidDataException($"Duplicate campaign entity identity '{id}'.");
        }

        var events = root.GetProperty("eventSequence").EnumerateArray()
            .Select(item => new CampaignOpeningEvent(
                RequiredString(item, "id"),
                item.GetProperty("sequence").GetInt32(),
                RequiredString(item, "type"),
                RequiredString(item, "location"),
                item.GetProperty("actors").EnumerateArray().Select(x => x.GetString()
                    ?? throw new InvalidDataException("Campaign actor identity cannot be null.")).ToArray(),
                item.TryGetProperty("condition", out var condition) ? condition.GetString() : null,
                RequiredString(item, "status"),
                RequiredString(item, "description"),
                ReadNullableString(item, "logicalTime")))
            .OrderBy(item => item.Sequence)
            .ToArray();

        if (events.Length == 0 || events.Select((item, index) => item.Sequence == index + 1).Any(valid => !valid))
            throw new InvalidDataException("Campaign opening event sequence must be non-empty and contiguous from one.");
        if (events.Select(item => item.Id).Distinct(StringComparer.Ordinal).Count() != events.Length)
            throw new InvalidDataException("Campaign opening event identities must be unique.");
        foreach (var item in events)
        {
            if (!entities.ContainsKey(item.Location) || item.Actors.Any(actor => !entities.ContainsKey(actor)))
                throw new InvalidDataException($"Campaign event '{item.Id}' contains an undeclared entity reference.");
            if (item.Type == "conditional-lethal-outcome" && string.IsNullOrWhiteSpace(item.Condition))
                throw new InvalidDataException($"Conditional event '{item.Id}' requires an explicit condition.");
        }

        var relationships = root.GetProperty("locationRelationships").EnumerateArray()
            .Select(item => new CampaignOpeningRelationship(
                RequiredString(item, "id"),
                RequiredString(item, "from"),
                RequiredString(item, "kind"),
                RequiredString(item, "to"),
                RequiredString(item, "status")))
            .ToArray();
        if (relationships.Select(item => item.Id).Distinct(StringComparer.Ordinal).Count() != relationships.Length)
            throw new InvalidDataException("Campaign relationship identities must be unique.");
        foreach (var relationship in relationships)
        {
            if (!entities.ContainsKey(relationship.From) || !entities.ContainsKey(relationship.To))
                throw new InvalidDataException($"Campaign relationship '{relationship.Id}' contains an undeclared entity reference.");
        }

        var unresolved = root.GetProperty("unresolvedCanon").EnumerateArray()
            .Select(item => item.GetString() ?? throw new InvalidDataException("Unresolved canon entries cannot be null."))
            .ToArray();
        if (unresolved.Any(string.IsNullOrWhiteSpace) ||
            unresolved.Distinct(StringComparer.Ordinal).Count() != unresolved.Length)
            throw new InvalidDataException("Unresolved canon entries must be non-empty and unique.");

        var knowledgeElement = root.GetProperty("playerKnowledge");
        var playerKnowledge = new CampaignPlayerKnowledge(
            ReadStringArray(knowledgeElement, "initiallyKnown"),
            ReadStringArray(knowledgeElement, "discoverable"),
            ReadStringArray(knowledgeElement, "mustNotAssume"));

        var activityElement = root.GetProperty("worldActivity");
        var populationElement = activityElement.GetProperty("populationCount");
        int? populationCount = populationElement.ValueKind == JsonValueKind.Null
            ? null
            : populationElement.GetInt32();
        if (populationCount < 0)
            throw new InvalidDataException("Campaign world population count cannot be negative.");
        var namedCivilianActors = ReadStringArray(activityElement, "namedCivilianActors");
        if (namedCivilianActors.Any(actor => !entities.ContainsKey(actor)))
            throw new InvalidDataException("Campaign world activity contains an undeclared named civilian actor.");
        var worldActivity = new CampaignWorldActivity(
            activityElement.GetProperty("exteriorMustRemainAlive").GetBoolean(),
            ReadStringArray(activityElement, "knownActivity"),
            populationCount,
            namedCivilianActors,
            RequiredString(activityElement, "rule"));

        var observationElement = root.GetProperty("observationBoundary");
        var observationBoundary = new CampaignObservationBoundary(
            RequiredString(observationElement, "observerEntityId"),
            RequiredString(observationElement, "observationLocationEntityId"),
            RequiredString(observationElement, "observationEventId"),
            ReadStringArray(observationElement, "observedEntityIds"),
            ReadStringArray(observationElement, "observedActivity"),
            ReadStringArray(observationElement, "supportingRelationshipIds"),
            ReadStringArray(observationElement, "unresolved"),
            RequiredString(observationElement, "rule"));
        if (!entities.ContainsKey(observationBoundary.ObserverEntityId) ||
            !entities.ContainsKey(observationBoundary.ObservationLocationEntityId) ||
            observationBoundary.ObservedEntityIds.Any(id => !entities.ContainsKey(id)))
            throw new InvalidDataException("Campaign observation boundary contains an undeclared entity reference.");
        var observationEvent = events.SingleOrDefault(item => item.Id == observationBoundary.ObservationEventId);
        if (observationEvent is null ||
            observationEvent.Type != "player-observation" ||
            observationEvent.Location != observationBoundary.ObservationLocationEntityId ||
            !observationEvent.Actors.Contains(observationBoundary.ObserverEntityId))
            throw new InvalidDataException("Campaign observation boundary must bind to its declared observer event and location.");
        var observationEntityIds = observationBoundary.ObservedEntityIds
            .Append(observationBoundary.ObservationLocationEntityId)
            .ToHashSet(StringComparer.Ordinal);
        var supportingRelationships = relationships
            .Where(relationship => observationBoundary.SupportingRelationshipIds.Contains(relationship.Id))
            .ToArray();
        if (supportingRelationships.Length != observationBoundary.SupportingRelationshipIds.Count ||
            supportingRelationships.Any(relationship =>
                !observationEntityIds.Contains(relationship.From) ||
                !observationEntityIds.Contains(relationship.To)))
            throw new InvalidDataException("Campaign observation boundary contains an undeclared or unrelated supporting relationship.");
        if (observationBoundary.ObservedActivity.Any(activity =>
                !worldActivity.KnownActivity.Contains(activity, StringComparer.Ordinal)))
            throw new InvalidDataException("Campaign observation boundary contains activity not declared by the world-activity seed.");

        return new CampaignOpeningSequence(campaignId, status, entities, events, relationships, unresolved,
            playerKnowledge, worldActivity, observationBoundary);
    }

    private static string[] ReadStringArray(JsonElement element, string property)
    {
        var values = element.GetProperty(property).EnumerateArray()
            .Select(item => item.GetString()
                ?? throw new InvalidDataException($"Campaign array '{property}' cannot contain null entries."))
            .ToArray();
        if (values.Any(string.IsNullOrWhiteSpace) ||
            values.Distinct(StringComparer.Ordinal).Count() != values.Length)
            throw new InvalidDataException($"Campaign array '{property}' must contain non-empty unique values.");
        return values;
    }

    private static string? ReadNullableString(JsonElement element, string property)
    {
        var value = element.GetProperty(property);
        if (value.ValueKind == JsonValueKind.Null)
            return null;
        if (value.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(value.GetString()))
            throw new InvalidDataException($"Campaign property '{property}' must be null or a non-empty string.");
        return value.GetString();
    }

    private static string RequiredString(JsonElement element, string property)
    {
        var value = element.GetProperty(property).GetString();
        return !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new InvalidDataException($"Campaign property '{property}' must be a non-empty string.");
    }
}

public sealed record CampaignOpeningEntity(string Id, string Kind, string? DisplayName, string CanonStatus);

public sealed class CampaignOpeningEvent
{
    private readonly IReadOnlyList<string> _actors;

    public string Id { get; }
    public int Sequence { get; }
    public string Type { get; }
    public string Location { get; }
    public string Description { get; }
    public string? LogicalTime { get; }
    public IReadOnlyList<string> Actors => _actors;
    public string? Condition { get; }
    public string Status { get; }

    public CampaignOpeningEvent(
        string id,
        int sequence,
        string type,
        string location,
        IEnumerable<string> actors,
        string? condition,
        string status,
        string description = "Authored campaign event.",
        string? logicalTime = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        ArgumentException.ThrowIfNullOrWhiteSpace(location);
        ArgumentNullException.ThrowIfNull(actors);
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        if (logicalTime is not null && string.IsNullOrWhiteSpace(logicalTime))
            throw new ArgumentException("Campaign logical time must be null or non-empty.", nameof(logicalTime));
        var copy = actors.ToArray();
        if (copy.Any(string.IsNullOrWhiteSpace) ||
            copy.Distinct(StringComparer.Ordinal).Count() != copy.Length)
            throw new ArgumentException("Campaign event actors must be non-empty and unique.", nameof(actors));

        Id = id;
        Sequence = sequence;
        Type = type;
        Location = location;
        Description = description;
        LogicalTime = logicalTime;
        _actors = Array.AsReadOnly(copy);
        Condition = condition;
        Status = status;
    }
}

public sealed record CampaignOpeningRelationship(string Id, string From, string Kind, string To, string Status);

/// <summary>
/// Defines the authored observer, observation event, visible entity references, and unresolved
/// perception limits for the campaign opening. It is not a geometric visibility solver.
/// </summary>
public sealed class CampaignObservationBoundary
{
    public string ObserverEntityId { get; }
    public string ObservationLocationEntityId { get; }
    public string ObservationEventId { get; }
    public IReadOnlyList<string> ObservedEntityIds { get; }
    public IReadOnlyList<string> ObservedActivity { get; }
    public IReadOnlyList<string> SupportingRelationshipIds { get; }
    public IReadOnlyList<string> Unresolved { get; }
    public string Rule { get; }

    public CampaignObservationBoundary(string observerEntityId, string observationLocationEntityId,
        string observationEventId, IEnumerable<string> observedEntityIds, IEnumerable<string> observedActivity,
        IEnumerable<string> supportingRelationshipIds, IEnumerable<string> unresolved, string rule)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(observerEntityId);
        ArgumentException.ThrowIfNullOrWhiteSpace(observationLocationEntityId);
        ArgumentException.ThrowIfNullOrWhiteSpace(observationEventId);
        ArgumentException.ThrowIfNullOrWhiteSpace(rule);
        ObserverEntityId = observerEntityId;
        ObservationLocationEntityId = observationLocationEntityId;
        ObservationEventId = observationEventId;
        ObservedEntityIds = Copy(observedEntityIds, nameof(observedEntityIds));
        ObservedActivity = Copy(observedActivity, nameof(observedActivity));
        SupportingRelationshipIds = Copy(supportingRelationshipIds, nameof(supportingRelationshipIds));
        Unresolved = Copy(unresolved, nameof(unresolved));
        Rule = rule;
    }

    private static IReadOnlyList<string> Copy(IEnumerable<string> values, string parameterName)
    {
        ArgumentNullException.ThrowIfNull(values, parameterName);
        var copy = values.ToArray();
        if (copy.Any(string.IsNullOrWhiteSpace) ||
            copy.Distinct(StringComparer.Ordinal).Count() != copy.Length)
            throw new ArgumentException("Observation boundary entries must be non-empty and unique.", parameterName);
        return Array.AsReadOnly(copy);
    }
}

/// <summary>Separates facts initially known to the player from discoverable and forbidden assumptions.</summary>
public sealed class CampaignPlayerKnowledge
{
    public IReadOnlyList<string> InitiallyKnown { get; }
    public IReadOnlyList<string> Discoverable { get; }
    public IReadOnlyList<string> MustNotAssume { get; }

    public CampaignPlayerKnowledge(IEnumerable<string> initiallyKnown, IEnumerable<string> discoverable,
        IEnumerable<string> mustNotAssume)
    {
        InitiallyKnown = Copy(initiallyKnown, nameof(initiallyKnown));
        Discoverable = Copy(discoverable, nameof(discoverable));
        MustNotAssume = Copy(mustNotAssume, nameof(mustNotAssume));
    }

    private static IReadOnlyList<string> Copy(IEnumerable<string> values, string parameterName)
    {
        ArgumentNullException.ThrowIfNull(values, parameterName);
        var copy = values.ToArray();
        if (copy.Any(string.IsNullOrWhiteSpace) ||
            copy.Distinct(StringComparer.Ordinal).Count() != copy.Length)
            throw new ArgumentException("Knowledge entries must be non-empty and unique.", parameterName);
        return Array.AsReadOnly(copy);
    }
}

/// <summary>Preserves authored ambient-life constraints without inventing population or named civilians.</summary>
public sealed class CampaignWorldActivity
{
    public bool ExteriorMustRemainAlive { get; }
    public IReadOnlyList<string> KnownActivity { get; }
    public int? PopulationCount { get; }
    public IReadOnlyList<string> NamedCivilianActors { get; }
    public string Rule { get; }

    public CampaignWorldActivity(bool exteriorMustRemainAlive, IEnumerable<string> knownActivity,
        int? populationCount, IEnumerable<string> namedCivilianActors, string rule)
    {
        ArgumentNullException.ThrowIfNull(knownActivity);
        ArgumentNullException.ThrowIfNull(namedCivilianActors);
        ArgumentException.ThrowIfNullOrWhiteSpace(rule);
        if (populationCount < 0)
            throw new ArgumentOutOfRangeException(nameof(populationCount));
        ExteriorMustRemainAlive = exteriorMustRemainAlive;
        KnownActivity = Copy(knownActivity, nameof(knownActivity));
        PopulationCount = populationCount;
        NamedCivilianActors = Copy(namedCivilianActors, nameof(namedCivilianActors));
        Rule = rule;
    }

    private static IReadOnlyList<string> Copy(IEnumerable<string> values, string parameterName)
    {
        var copy = values.ToArray();
        if (copy.Any(string.IsNullOrWhiteSpace) ||
            copy.Distinct(StringComparer.Ordinal).Count() != copy.Length)
            throw new ArgumentException("World activity entries must be non-empty and unique.", parameterName);
        return Array.AsReadOnly(copy);
    }
}
