namespace TheSingularityWorkshop.raWWar.Campaigns;

/// <summary>
/// A host-facing, immutable encounter presentation state derived from the Commander decision
/// contract. It exposes authored text and interaction affordances without granting authority
/// to advance the encounter or apply a world event.
/// </summary>
public sealed class CampaignCommanderEncounterPresentation
{
    private CampaignCommanderEncounterPresentation(CampaignCommanderDecisionWindow window)
    {
        CampaignId = window.CampaignId;
        DecisionEventId = window.DecisionEventId;
        DecisionDescription = window.DecisionDescription;
        DecisionStatus = window.DecisionStatus;
        ConditionalOutcomeEventId = window.ConditionalOutcomeEventId;
        ConditionalOutcomeDescription = window.ConditionalOutcomeDescription;
        ConditionalOutcomeCondition = window.ConditionalOutcomeCondition;
        Decision = window.Decision;
        Phase = window.Phase;
        CanAcceptPlayerDecision = window.Phase == CampaignCommanderDecisionWindowPhase.AwaitingDecision;
        AwaitingHostGuardWarning = window.Phase == CampaignCommanderDecisionWindowPhase.AwaitingGuardWarning;
        AwaitingHostCountdownCompletion = window.Phase == CampaignCommanderDecisionWindowPhase.CountdownPending;
        ConditionalOutcomeEligible = window.ConditionalOutcomeEligible;
    }

    public string CampaignId { get; }
    public string DecisionEventId { get; }
    public string DecisionDescription { get; }
    public string DecisionStatus { get; }
    public string ConditionalOutcomeEventId { get; }
    public string ConditionalOutcomeDescription { get; }
    public string ConditionalOutcomeCondition { get; }
    public CampaignCommanderDecision Decision { get; }
    public CampaignCommanderDecisionWindowPhase Phase { get; }

    /// <summary>True only while the host-controlled decision window accepts one player response.</summary>
    public bool CanAcceptPlayerDecision { get; }

    /// <summary>Signals that the host still needs to report presentation of the authored guard warning.</summary>
    public bool AwaitingHostGuardWarning { get; }

    /// <summary>Signals that the host still needs to report completion of the authored countdown.</summary>
    public bool AwaitingHostCountdownCompletion { get; }

    /// <summary>
    /// Mirrors conditional eligibility only. It is not an authorization, command, or event application.
    /// </summary>
    public bool ConditionalOutcomeEligible { get; }

    /// <summary>
    /// Creates a presentation snapshot. The caller must explicitly create a new snapshot after
    /// each immutable decision-window transition; this method does not advance the encounter.
    /// </summary>
    public static CampaignCommanderEncounterPresentation Create(CampaignCommanderDecisionWindow window)
    {
        ArgumentNullException.ThrowIfNull(window);
        return new CampaignCommanderEncounterPresentation(window);
    }
}
