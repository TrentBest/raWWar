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

    public string CampaignId { get; }
    public string Status { get; }
    public IReadOnlyDictionary<string, CampaignOpeningEntity> Entities => _entities;
    public IReadOnlyList<CampaignOpeningEvent> Events => _events;
    public IReadOnlyList<CampaignOpeningRelationship> Relationships => _relationships;
    public IReadOnlyList<string> UnresolvedCanon => _unresolvedCanon;

    private CampaignOpeningSequence(
        string campaignId,
        string status,
        Dictionary<string, CampaignOpeningEntity> entities,
        CampaignOpeningEvent[] events,
        CampaignOpeningRelationship[] relationships,
        string[] unresolvedCanon)
    {
        CampaignId = campaignId;
        Status = status;
        _entities = new System.Collections.ObjectModel.ReadOnlyDictionary<string, CampaignOpeningEntity>(entities);
        _events = Array.AsReadOnly(events);
        _relationships = Array.AsReadOnly(relationships);
        _unresolvedCanon = Array.AsReadOnly(unresolvedCanon);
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
                RequiredString(item, "status")))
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

        return new CampaignOpeningSequence(campaignId, status, entities, events, relationships, unresolved);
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
        string status)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(type);
        ArgumentException.ThrowIfNullOrWhiteSpace(location);
        ArgumentNullException.ThrowIfNull(actors);
        ArgumentException.ThrowIfNullOrWhiteSpace(status);
        var copy = actors.ToArray();
        if (copy.Any(string.IsNullOrWhiteSpace) ||
            copy.Distinct(StringComparer.Ordinal).Count() != copy.Length)
            throw new ArgumentException("Campaign event actors must be non-empty and unique.", nameof(actors));

        Id = id;
        Sequence = sequence;
        Type = type;
        Location = location;
        _actors = Array.AsReadOnly(copy);
        Condition = condition;
        Status = status;
    }
}

public sealed record CampaignOpeningRelationship(string Id, string From, string Kind, string To, string Status);
