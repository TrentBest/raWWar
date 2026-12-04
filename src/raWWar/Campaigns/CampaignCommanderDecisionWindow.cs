namespace TheSingularityWorkshop.raWWar.Campaigns;

/// <summary>
/// The Commander's authored opening decision, represented independently from simulation time
/// and from the host's authority to apply world events.
/// </summary>
public sealed class CampaignCommanderDecisionWindow
{
    private CampaignCommanderDecisionWindow(
        string campaignId,
        string decisionEventId,
        string decisionDescription,
        string decisionStatus,
        string outcomeEventId,
        string outcomeDescription,
        string outcomeCondition,
        CampaignCommanderDecision decision,
        CampaignCommanderDecisionWindowPhase phase)
    {
        CampaignId = campaignId;
        DecisionEventId = decisionEventId;
        DecisionDescription = decisionDescription;
        DecisionStatus = decisionStatus;
        ConditionalOutcomeEventId = outcomeEventId;
        ConditionalOutcomeDescription = outcomeDescription;
        ConditionalOutcomeCondition = outcomeCondition;
        Decision = decision;
        Phase = phase;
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

    /// <summary>
    /// True only when the authored refusal condition and both host-reported warning milestones
    /// have been satisfied. This is eligibility, not permission or execution.
    /// </summary>
    public bool ConditionalOutcomeEligible =>
        Phase == CampaignCommanderDecisionWindowPhase.ConditionalOutcomeEligible &&
        Decision == CampaignCommanderDecision.Refuse;

    /// <summary>
    /// Creates the decision contract from the validated authored campaign sequence.
    /// Authored approximate timing remains descriptive content; no clock or duration is derived.
    /// </summary>
    public static CampaignCommanderDecisionWindow Create(CampaignOpeningSequence sequence)
    {
        ArgumentNullException.ThrowIfNull(sequence);

        var decisionEvent = sequence.Events.SingleOrDefault(item => item.Type == "decision-window")
            ?? throw new InvalidDataException("Campaign opening requires one authored decision-window event.");
        var outcomeEvent = sequence.Events.SingleOrDefault(item => item.Type == "conditional-lethal-outcome")
            ?? throw new InvalidDataException("Campaign opening requires one authored conditional outcome event.");

        if (!string.Equals(outcomeEvent.Condition, "commander-refuses-to-comply", StringComparison.Ordinal))
            throw new InvalidDataException("Campaign conditional outcome must retain the authored refusal condition.");

        return new CampaignCommanderDecisionWindow(
            sequence.CampaignId,
            decisionEvent.Id,
            decisionEvent.Description,
            decisionEvent.Status,
            outcomeEvent.Id,
            outcomeEvent.Description,
            outcomeEvent.Condition!,
            CampaignCommanderDecision.Undecided,
            CampaignCommanderDecisionWindowPhase.AwaitingDecision);
    }

    /// <summary>
    /// Records a player decision. This is accepted only while the authored decision window
    /// remains open; it does not advance time or apply any campaign event.
    /// </summary>
    public CampaignCommanderDecisionWindow SubmitDecision(CampaignCommanderDecision decision)
    {
        if (decision is not CampaignCommanderDecision.Comply and not CampaignCommanderDecision.Refuse)
            throw new ArgumentOutOfRangeException(nameof(decision), "A submitted decision must be Comply or Refuse.");
        RequirePhase(CampaignCommanderDecisionWindowPhase.AwaitingDecision);

        return decision == CampaignCommanderDecision.Comply
            ? Copy(decision, CampaignCommanderDecisionWindowPhase.ComplianceAccepted)
            : Copy(decision, CampaignCommanderDecisionWindowPhase.AwaitingGuardWarning);
    }

    /// <summary>
    /// Records the host's report that the approximate authored compliance window has elapsed.
    /// The model does not measure or infer elapsed seconds.
    /// </summary>
    public CampaignCommanderDecisionWindow NotifyDecisionWindowElapsed()
    {
        RequirePhase(CampaignCommanderDecisionWindowPhase.AwaitingDecision);
        return Copy(Decision, CampaignCommanderDecisionWindowPhase.AwaitingGuardWarning);
    }

    /// <summary>Records that the host has presented the authored guard warning.</summary>
    public CampaignCommanderDecisionWindow RecordGuardWarningIssued()
    {
        RequirePhase(CampaignCommanderDecisionWindowPhase.AwaitingGuardWarning);
        return Copy(Decision, CampaignCommanderDecisionWindowPhase.CountdownPending);
    }

    /// <summary>
    /// Records the host's report that the authored countdown has completed.
    /// A refusal makes the conditional event eligible; no decision remains unresolved.
    /// </summary>
    public CampaignCommanderDecisionWindow RecordCountdownCompleted()
    {
        RequirePhase(CampaignCommanderDecisionWindowPhase.CountdownPending);
        var nextPhase = Decision == CampaignCommanderDecision.Refuse
            ? CampaignCommanderDecisionWindowPhase.ConditionalOutcomeEligible
            : CampaignCommanderDecisionWindowPhase.Unresolved;
        return Copy(Decision, nextPhase);
    }

    private CampaignCommanderDecisionWindow Copy(
        CampaignCommanderDecision decision,
        CampaignCommanderDecisionWindowPhase phase) =>
        new(CampaignId, DecisionEventId, DecisionDescription, DecisionStatus,
            ConditionalOutcomeEventId, ConditionalOutcomeDescription, ConditionalOutcomeCondition,
            decision, phase);

    private void RequirePhase(CampaignCommanderDecisionWindowPhase required)
    {
        if (Phase != required)
            throw new InvalidOperationException(
                $"Campaign decision transition requires phase '{required}', but current phase is '{Phase}'.");
    }
}

/// <summary>A player response to the authored Commander decision window.</summary>
public enum CampaignCommanderDecision
{
    Undecided,
    Comply,
    Refuse
}

/// <summary>
/// Host-driven milestones in the Commander decision sequence. These phases are not clock ticks
/// and do not themselves mutate authoritative campaign state.
/// </summary>
public enum CampaignCommanderDecisionWindowPhase
{
    AwaitingDecision,
    AwaitingGuardWarning,
    CountdownPending,
    ComplianceAccepted,
    ConditionalOutcomeEligible,
    Unresolved
}
