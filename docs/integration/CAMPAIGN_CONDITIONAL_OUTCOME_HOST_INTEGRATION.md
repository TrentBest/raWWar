# Campaign conditional outcome — host integration gate

**Status:** Boundary analysis; no host adapter or durable campaign event store is claimed.
**Working branch:** `development`

## Purpose

This document records what must be true before the Imperial Summons conditional outcome can cross from raWWar's authored campaign contract into an authoritative host simulation.

The current sequence is deliberately split:

1. `CampaignCommanderDecisionWindow` evaluates player input and host-reported warning/countdown milestones.
2. `CampaignConditionalOutcomeHandoff` records that the eligible outcome was explicitly authorized and that the host later reported an application receipt.
3. The host owns authentication, policy evaluation, authoritative world mutation, and durable evidence of the applied event.

The handoff is an immutable report of caller-supplied claims. It is not a command bus, permission token, transaction, event store, or proof that a world mutation occurred.

## Do not conflate the two event identities

The campaign seed assigns the conditional beat the authored semantic identifier:

`event.commander-refusal-execution`

That identifier answers: **which authored campaign beat is this?**

The existing `SimulationEventId` answers a different question: **which deterministic occurrence in a simulation stream is this?** Its identity is derived from a numeric world seed, simulation-model version, canonical spatial-address bytes, event domain, event ordinal, and a domain-defined logical-time key.

The current authored campaign seed does not provide enough information to construct that simulation occurrence honestly:

- its world seed is a descriptive string, not the numeric seed consumed by `SimulationEvent`;
- the conditional event's `logicalTime` is explicitly null;
- the campaign location is a semantic reference whose exact spatial address remains unresolved;
- the campaign event sequence number is narrative order, not a simulation event ordinal or timestamp.

Therefore, do not hash the campaign event ID into a `SimulationEventId`, convert sequence 7 into an event ordinal, invent a logical-time key, or manufacture a spatial address. Keep the authored campaign event ID intact until the campaign authors the missing simulation bindings.

## Existing history facilities are not the campaign store

The current `InMemoryEventHistory` is a process-local reference ledger. It supports event identity, idempotent duplicate detection, and deterministic address/domain-scoped ordering; it is not durable and does not apply payloads to world state.

`CandidateFileEventJournal` and `CandidateEventFrameCodec` are explicitly internal and experimental. The candidate journal is single-process, has a provisional frame format, and is not a frozen public storage API, multi-process store, or atomic world-state transaction. Its existence is not evidence that campaign outcomes are durably committed.

The resource-balance replay/checkpoint types are a narrow example reducer, not a general campaign event reducer or checkpoint format.

Do not wire the Commander outcome directly into these facilities until the campaign occurrence identity, payload semantics, authoritative commit boundary, and persistence contract are defined.

## Host integration responsibilities

A future host adapter must keep these responsibilities explicit and independently testable:

| Concern | Required owner / evidence |
|---|---|
| Player choice and authored refusal condition | raWWar decision-window contract |
| Guard warning and countdown milestones | Host reports each milestone; raWWar records the reported transition |
| Authority authentication | Host security boundary; not opaque strings in raWWar |
| Authorization policy evaluation | Host policy boundary; preserve the policy decision/reference as host evidence |
| Campaign event identity mapping | Explicit mapping between authored campaign event ID and a simulation occurrence ID, once the missing bindings are authored |
| World-state mutation | Authoritative host simulation/event application boundary |
| Durable application evidence | Host event store/transaction boundary, with a receipt bound to the exact applied event |
| Recovery, retries, and idempotency | Host persistence contract; must define uncertain commit outcomes and duplicate requests |
| Presentation | Consume immutable snapshots; never infer that eligibility or a reported receipt itself performs the event |

The host must not report `Applied` before its own application boundary has reached the point defined by its durable-commit contract. What that point means—flush, transaction commit, replicated quorum, or another guarantee—must be selected by the host and documented there.

## Minimum proof sequence before implementation

1. **Author simulation bindings.** Define the numeric world-seed mapping, canonical spatial address, event domain, event ordinal semantics, and logical-time policy for this campaign occurrence. Preserve unresolved values as unresolved until the creator establishes them.
2. **Define event payload semantics.** Specify the exact domain payload and its validation/replay behavior. A narrative description is not a machine-readable mutation.
3. **Define host authorization.** Identify the authenticated principal, authority source, policy evaluation, and denial behavior in the host. Opaque references in the raWWar handoff remain audit metadata only.
4. **Define commit semantics.** Specify atomicity, durability, idempotency key, uncertain outcomes, retries, and recovery. Do not assume the experimental candidate journal satisfies these requirements.
5. **Bind the receipt.** The host application receipt must identify the exact campaign event and exact simulation occurrence/application it committed. Define whether the receipt is durable and how it is verified.
6. **Test the complete boundary.** Include refusal eligibility, unauthorized attempts, policy denial, mismatched event IDs, duplicate requests, failure before commit, uncertain commit, recovery, and replay from durable history.

Until these prerequisites exist, the current raWWar handoff is the correct stopping point: it exposes the state transition without pretending the Experience owns host security or persistence.
