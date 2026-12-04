namespace TheSingularityWorkshop.raWWar.Campaigns;

/// <summary>
/// An authoring-side presentation of the campaign opening's ordered narrative beats.
/// This is not a player-facing projection: it retains all authored actor and location
/// references so presentation tooling can build a scene without treating those references
/// as player knowledge.
/// </summary>
public sealed class CampaignOpeningNarrative
{
    private CampaignOpeningNarrative(string campaignId, CampaignOpeningBeat[] beats)
    {
        CampaignId = campaignId;
        Beats = Array.AsReadOnly(beats);
    }

    public string CampaignId { get; }
    public IReadOnlyList<CampaignOpeningBeat> Beats { get; }

    /// <summary>
    /// Builds an immutable authoring projection from the validated sequence.
    /// Sequence numbers preserve narrative order only; logical time remains independently
    /// nullable and is never synthesized from the beat index.
    /// </summary>
    public static CampaignOpeningNarrative Create(CampaignOpeningSequence sequence)
    {
        ArgumentNullException.ThrowIfNull(sequence);

        var beats = sequence.Events.Select(item => new CampaignOpeningBeat(
            item.Id,
            item.Sequence,
            item.Type,
            item.Description,
            item.Location,
            item.Actors.ToArray(),
            item.Condition,
            item.Status,
            item.LogicalTime)).ToArray();

        return new CampaignOpeningNarrative(sequence.CampaignId, beats);
    }
}

/// <summary>
/// One authored narrative beat for presentation tooling. Actor and location values are
/// stable entity references, not display identities or proof of what the player knows.
/// </summary>
public sealed class CampaignOpeningBeat
{
    private readonly IReadOnlyList<string> _actorEntityIds;

    internal CampaignOpeningBeat(
        string eventId,
        int sequence,
        string type,
        string description,
        string locationEntityId,
        string[] actorEntityIds,
        string? condition,
        string status,
        string? logicalTime)
    {
        EventId = eventId;
        Sequence = sequence;
        Type = type;
        Description = description;
        LocationEntityId = locationEntityId;
        _actorEntityIds = Array.AsReadOnly(actorEntityIds);
        Condition = condition;
        Status = status;
        LogicalTime = logicalTime;
    }

    public string EventId { get; }
    public int Sequence { get; }
    public string Type { get; }
    public string Description { get; }
    public string LocationEntityId { get; }
    public IReadOnlyList<string> ActorEntityIds => _actorEntityIds;
    public string? Condition { get; }
    public string Status { get; }
    public string? LogicalTime { get; }
}
