namespace TheSingularityWorkshop.raWWar.Campaigns;

/// <summary>
/// A narrow player-facing projection of one authored observation. It intentionally omits
/// authoritative entities, unrelated events, player-knowledge rules, and unresolved canon.
/// It does not calculate visibility or assign a simulation time.
/// </summary>
public sealed class CampaignObservationProjection
{
    private CampaignObservationProjection(
        string campaignId,
        string observerEntityId,
        string observationLocationEntityId,
        string observationEventId,
        CampaignOpeningEntity[] observedEntities,
        CampaignOpeningRelationship[] supportingRelationships,
        string[] observedActivity)
    {
        CampaignId = campaignId;
        ObserverEntityId = observerEntityId;
        ObservationLocationEntityId = observationLocationEntityId;
        ObservationEventId = observationEventId;
        ObservedEntities = Array.AsReadOnly(observedEntities);
        SupportingRelationships = Array.AsReadOnly(supportingRelationships);
        ObservedActivity = Array.AsReadOnly(observedActivity);
    }

    public string CampaignId { get; }
    public string ObserverEntityId { get; }
    public string ObservationLocationEntityId { get; }
    public string ObservationEventId { get; }
    public IReadOnlyList<CampaignOpeningEntity> ObservedEntities { get; }
    public IReadOnlyList<CampaignOpeningRelationship> SupportingRelationships { get; }
    public IReadOnlyList<string> ObservedActivity { get; }

    /// <summary>
    /// Creates the authored opening projection. No additional world facts are inferred,
    /// and no clock, simulation, or presentation state is read or changed.
    /// </summary>
    public static CampaignObservationProjection Create(CampaignOpeningSequence sequence)
    {
        ArgumentNullException.ThrowIfNull(sequence);
        var boundary = sequence.ObservationBoundary;
        var entities = boundary.ObservedEntityIds
            .Select(id => sequence.Entities[id])
            .ToArray();
        var relationships = boundary.SupportingRelationshipIds
            .Select(id => sequence.Relationships.Single(item => item.Id == id))
            .ToArray();

        return new CampaignObservationProjection(
            sequence.CampaignId,
            boundary.ObserverEntityId,
            boundary.ObservationLocationEntityId,
            boundary.ObservationEventId,
            entities,
            relationships,
            boundary.ObservedActivity.ToArray());
    }
}
