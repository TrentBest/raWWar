namespace TheSingularityWorkshop.raWWar.Campaigns;

/// <summary>
/// An immutable record of the host's explicit authorization and application reports for one
/// eligible conditional campaign outcome. This contract records claims; it does not authenticate
/// the host, grant permissions, or execute the event.
/// </summary>
public sealed class CampaignConditionalOutcomeHandoff
{
    private CampaignConditionalOutcomeHandoff(
        string campaignId,
        string eventId,
        CampaignConditionalOutcomeHandoffPhase phase,
        string? authorizationId,
        string? authorizingAuthorityReference,
        string? authorizationPolicyReference,
        string? applicationId)
    {
        CampaignId = campaignId;
        EventId = eventId;
        Phase = phase;
        AuthorizationId = authorizationId;
        AuthorizingAuthorityReference = authorizingAuthorityReference;
        AuthorizationPolicyReference = authorizationPolicyReference;
        ApplicationId = applicationId;
    }

    public string CampaignId { get; }
    public string EventId { get; }
    public CampaignConditionalOutcomeHandoffPhase Phase { get; }

    /// <summary>Opaque host-supplied identifier for the authorization record, if reported.</summary>
    public string? AuthorizationId { get; }

    /// <summary>Opaque host-supplied reference identifying the claimed authorizing authority.</summary>
    public string? AuthorizingAuthorityReference { get; }

    /// <summary>Opaque host-supplied reference to the policy or decision basis used by the host.</summary>
    public string? AuthorizationPolicyReference { get; }

    /// <summary>Opaque host-supplied identifier for the host's application receipt, if reported.</summary>
    public string? ApplicationId { get; }

    public bool IsAuthorized => Phase is CampaignConditionalOutcomeHandoffPhase.Authorized
        or CampaignConditionalOutcomeHandoffPhase.Applied;

    public bool IsApplied => Phase == CampaignConditionalOutcomeHandoffPhase.Applied;

    /// <summary>
    /// Starts a handoff only for an outcome already eligible under the Commander decision contract.
    /// Eligibility is not promoted to authorization.
    /// </summary>
    public static CampaignConditionalOutcomeHandoff Create(CampaignCommanderDecisionWindow window)
    {
        ArgumentNullException.ThrowIfNull(window);
        if (!window.ConditionalOutcomeEligible)
            throw new InvalidOperationException("A conditional outcome must be eligible before a host handoff can be created.");

        return new CampaignConditionalOutcomeHandoff(
            window.CampaignId, window.ConditionalOutcomeEventId,
            CampaignConditionalOutcomeHandoffPhase.AwaitingAuthorization,
            null, null, null, null);
    }

    /// <summary>
    /// Records explicit host-supplied authorization references. These strings are assertions from
    /// the caller, not credentials; the host must authenticate and validate authority externally.
    /// </summary>
    public CampaignConditionalOutcomeHandoff RecordAuthorization(
        string authorizationId,
        string authorizingAuthorityReference,
        string authorizationPolicyReference)
    {
        RequirePhase(CampaignConditionalOutcomeHandoffPhase.AwaitingAuthorization);
        ValidateReference(authorizationId, nameof(authorizationId));
        ValidateReference(authorizingAuthorityReference, nameof(authorizingAuthorityReference));
        ValidateReference(authorizationPolicyReference, nameof(authorizationPolicyReference));

        return new CampaignConditionalOutcomeHandoff(
            CampaignId, EventId, CampaignConditionalOutcomeHandoffPhase.Authorized,
            authorizationId, authorizingAuthorityReference, authorizationPolicyReference, null);
    }

    /// <summary>
    /// Records a host-reported application receipt for this exact event. It does not apply the
    /// event, inspect world state, or prove that the host actually performed the operation.
    /// </summary>
    public CampaignConditionalOutcomeHandoff RecordApplication(string applicationId, string appliedEventId)
    {
        RequirePhase(CampaignConditionalOutcomeHandoffPhase.Authorized);
        ValidateReference(applicationId, nameof(applicationId));
        ValidateReference(appliedEventId, nameof(appliedEventId));
        if (!string.Equals(appliedEventId, EventId, StringComparison.Ordinal))
            throw new InvalidOperationException("The host application receipt must identify the authorized conditional event.");

        return new CampaignConditionalOutcomeHandoff(
            CampaignId, EventId, CampaignConditionalOutcomeHandoffPhase.Applied,
            AuthorizationId, AuthorizingAuthorityReference, AuthorizationPolicyReference, applicationId);
    }

    private void RequirePhase(CampaignConditionalOutcomeHandoffPhase required)
    {
        if (Phase != required)
            throw new InvalidOperationException(
                $"Conditional outcome handoff requires phase '{required}', but current phase is '{Phase}'.");
    }

    private static void ValidateReference(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Host audit references must be non-empty.", parameterName);
    }
}

/// <summary>Host-reported stages; neither authorization nor application is performed by this model.</summary>
public enum CampaignConditionalOutcomeHandoffPhase
{
    AwaitingAuthorization,
    Authorized,
    Applied
}
