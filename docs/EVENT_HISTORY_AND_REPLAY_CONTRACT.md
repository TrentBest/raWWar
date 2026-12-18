# Event History, Checkpoints, and Deterministic Replay

> **A query observes the world. A committed event changes it. A checkpoint accelerates reconstruction; it does not replace the history that explains the state.**

**Status:** Partial reference implementation; stable event identity, an in-memory ledger, one narrow resource-balance replay reducer, an in-memory resource-balance checkpoint experiment, and an internal single-process candidate file journal/frame codec are implemented. The candidate journal has restart/recovery and append/idempotency tests, but remains provisional and is not an approved production store. Power-loss guarantees, multi-process/multi-host authority, durable/general checkpoints, and general authoritative world-state reconstruction are not implemented.  
**Owner:** raWWar world-model implementation.  
**Audience:** Simulation, persistence, networking, testing, and content-tooling contributors.  
**Evidence rule:** The repository implements stable V1 event identity, a thread-safe in-memory reference ledger, a narrow resource-balance checkpoint/replay-equivalence example, and an internal candidate append-only file journal. The candidate journal is experimental single-process code with tested clean-restart recovery; it is not an approved production storage provider, a power-loss guarantee, a general world-state reducer, a durable/general checkpoint system, or proof of cross-platform deterministic simulation.

## 1. Separate identity, ordering, and consequences

An event has three distinct concerns:

1. **Identity:** which logical occurrence this is, independent of when or how often it is processed.
2. **Ordering:** where it belongs relative to other applicable events in the relevant simulation domain.
3. **Consequences:** the authoritative state changes accepted when the event is committed.

Do not use a database row ID, arrival order, render frame, current wall clock, or process-local hash as the event's semantic identity. Do not assume a unique ID alone establishes causal order.

The world-model contract already identifies these event-key inputs:

- world seed;
- simulation-model version;
- entity or region address;
- event domain;
- event ordinal;
- domain-defined logical-time key.

The reference implementation specifies a canonical V1 binary encoding and fixed identity vectors; that encoding is a repository contract, not a universal Workshop-wide standard. Domain-specific time representation and the uniqueness assumptions for event ordinals remain domain-owned. Do not derive identity from ad hoc string formatting.

## 2. A committed event is applied at most once

A simulation may discover, evaluate, queue, retry, or replay a candidate event multiple times. Those operations must not multiply its authoritative consequences.

- **Candidate:** a proposed occurrence; not yet world history.
- **Accepted/committed:** validated and recorded as part of authoritative history.
- **Rejected:** not part of authoritative history; preserve a diagnostic reason when useful.
- **Replayed:** re-evaluation of already recorded history to reconstruct state; not a second commit.

Commit and deduplication must be atomic at the persistence boundary. A process-local “seen IDs” set is not sufficient after restart or across replicas. Reprocessing a committed event with the same identity must not apply its effects twice. Reusing one identity for different payloads is a contract violation and must be surfaced, not silently treated as a harmless duplicate.

## 3. Order is explicit and domain-owned

Every replayable domain must define how to order events that can affect the same state. A suitable domain contract may include logical time, a domain-owned sequence, causal dependencies, and a deterministic tie-break rule. The order must not depend on whichever thread, network packet, collection iteration, or rendering callback happens to run first.

Do not impose one universal time unit or universal total order on every world subsystem. Different domains may have different valid time ranges and resolution. Where events are causally dependent, replay must respect that dependency. Where events are concurrent, the domain must define whether they commute, need deterministic conflict resolution, or are invalid together.

An event whose required causal predecessor is absent must be deferred, rejected, or handled under an explicit domain policy. It must not be silently applied as if its prerequisites had occurred.

## 4. Replay is versioned reconstruction

Reconstruction starts from a known seed-derived initial state or a compatible checkpoint, then applies the relevant committed events under declared model versions.

A checkpoint should identify at least:

- the world/entity scope it covers;
- the simulation-model and state-schema versions;
- the logical time represented;
- the history position or event identities included;
- the compatibility/migration information needed to decide whether it can be loaded.

A checkpoint without a trustworthy history boundary risks applying an event twice or skipping it. A checkpoint from an incompatible model version must not be silently interpreted as current. The implementation must choose and test a migration, replay-from-earlier-state, or explicit incompatibility path.

Regenerable initial conditions and authoritative consequences remain distinct: seed and generator versions may recreate unchanged initial properties; discoveries, ownership, casualties, construction, destruction, resource depletion, and other consequences of play must remain recoverable from persisted history or a validated checkpoint plus the history after it.

## 5. Observation must not commit history

A world query at a requested valid time may reconstruct or evaluate a state. Rendering, camera movement, GUI updates, cache misses, texture generation, and repeated reads must not commit events or mutate authoritative history.

If evaluating a model discovers that an event should occur, the implementation must cross an explicit simulation/commit boundary. The read path cannot quietly turn an observation into a write.

## 6. Determinism has a declared scope

“Deterministic replay” is meaningful only relative to a stated contract. For each domain, document:

- model and schema versions;
- valid logical-time range and units;
- event identity and ordering rules;
- initial-state inputs and random sampling keys;
- numerical solver, precision, and tolerance where applicable;
- whether determinism is guaranteed within one build/platform, across supported platforms, or only within a tolerance;
- checkpoint compatibility and migration behavior.

Do not promise bit-for-bit replay across platforms merely because event ordering is stable. Floating-point math, solver changes, and model-version changes may affect results. If exact replay is required, specify the implementation strategy and test it against fixed reference scenarios.

## 7. Implemented reference slice

The core now contains `SimulationEventId`, `SimulationEvent`, and `InMemoryEventHistory` under `src/raWWar/History/`.

- Event identity V1 hashes a canonical binary encoding with the `RWEI` magic/version prefix, big-endian unsigned integers, length-prefixed UTF-8 strings and length-prefixed canonical address bytes. SHA-256 output is represented as uppercase hexadecimal.
- Identity inputs are world seed, model version, canonical address bytes, event domain, event ordinal, and the domain-defined logical-time key. Fixed vectors guard against accidental encoding drift.
- Event construction copies payload and canonical address bytes and derives the ID from the same immutable metadata. The event retains a canonical address stream key so history can be read per entity/region rather than mixing every entity in a domain. Constructing an event does not commit anything.
- The in-memory ledger serializes commits under a lock. Identical retries return `AlreadyCommitted`; a reused ID with different event content returns `IdentityConflict`.
- Reads can filter by both domain and canonical address, then sort by ordinal string comparison of the logical-time key, event ordinal, and stable ID. A domain-wide read remains available for diagnostics. Lexical ordering is only appropriate when the domain explicitly chooses that key policy; the type does not infer numeric time.
- Executable contract checks cover a fixed event-ID vector, repeatability, changed identity inputs, payload isolation, idempotent retry, payload conflict, deterministic domain ordering, domain isolation, and concurrent duplicate commits.
- `SimulationEventSampler` consumes the full `SimulationEventId` digest as a stateless random-access key. Its V1 mapping XOR-folds the eight big-endian UInt32 digest words into the SquirrelNoise3 seed and combines a UInt64 within-event sample ordinal across the signed position and seed. The unit-interval API divides the exact UInt32 result by 2^32. Machine-readable fixed vectors reconstruct the event identity from its six semantic fields and verify sample ordinals 0, 1, and 2^32 in the executable contract suite.
- The event sampler selects reproducible values for a logical occurrence; the event ID is independent of payload bytes, so a conflicting payload under the same occurrence identity yields the same sample and remains an identity conflict at commit. The sampler does not decide event eligibility, define a probability distribution, commit outcomes, or persist history. The domain still owns the model, logical-time semantics, and transition policy. Its fixed vectors include ordinal 0, ordinal 1, ordinal 2^32, and UInt64.MaxValue. The sampler is not cryptographic and does not guarantee statistical quality.

**Known boundary:** `InMemoryEventHistory` remains process-local and volatile. The separate internal `CandidateFileEventJournal` persists framed events to one local file, rebuilds its identity index on open, serializes one process's writer, and flushes each append before returning `Committed`. Its prototype tests cover clean process restart, retries, identity conflicts, corruption/truncation rejection, and same-process concurrency. They do not simulate OS crash or power loss, prove filesystem/device durability across platforms, coordinate multiple writer processes, or provide atomic world-state transactions. Neither component applies event payloads to authoritative world state. Causal prerequisite policy, general state reduction, durable/general checkpoints, and broad replay equivalence remain future work. Do not treat the candidate journal as multiplayer or production persistence.


### Mission-order authority and replay slice

The source-only portable integration now exercises a bounded mission-order domain slice through `RaWWarWorldAuthority` and `RaWWarMissionOrderReplay`:

- Domain: `mission.order-issued`.
- Command fields: commander, mission, target, order kind, event ordinal, and expected revision.
- Payload V1: fixed-width 41-byte `RWMO` record containing the version, three UInt64 identities, the order enum, and the expected revision, encoded big-endian.
- Event identity reuses `SimulationEventId` V1 with the authority's configured world seed, simulation-model version, canonical address, event domain, event ordinal, and fixed-width logical-time key `tick:{ordinal:D20}`.
- Acceptance requires nonzero domain identities, a defined order kind, the expected current revision, and the next contiguous event ordinal. Identical retries return `Duplicate`; the same event identity with a different payload returns `IdentityConflict`; stale revisions return `RevisionConflict`; invalid fields return `InvalidCommand`.
- Replay validates a single world/model/address/domain stream, unique event identities, contiguous event ordinals, the declared logical-time key, payload format, and each command's expected revision. It reconstructs the latest order per mission/target into an immutable snapshot.
- The exact-source integration test covers accepted orders, duplicate retry, identity conflict, stale-revision rejection, invalid-command rejection, a subsequent accepted order, deterministic replay, malformed payload rejection, and duplicate-event rejection.

**Scope boundary:** this is an executable command-authority and event-replay slice, not a mission executor or a world tick. It does not validate commander permissions/qualifications, mission prerequisites, target reachability, unit readiness, logistics, or physical outcomes. It does not move a soldier or vehicle and does not infer Physics observations. The current authority uses `InMemoryEventHistory`, so its accepted order history is volatile and runtime-local; it is not durable world persistence. The host resolver in the composition test is a deterministic test implementation, not a configured AnyApp host.


### Narrow executable replay example: resource balance

The copyable walkthrough is [`examples/EventHistoryReplay/Program.cs`](../examples/EventHistoryReplay/Program.cs), runnable with `dotnet run --project examples/EventHistoryReplay/raWWar.EventHistoryReplayExample.csproj` from the repository root. It demonstrates idempotent commits, identity conflicts, full replay, and narrow checkpoint-plus-tail equivalence; it does not expand the implementation guarantees described above.

`ResourceBalanceReplay` demonstrates one domain-specific reducer without claiming a universal simulation law:

- Domain: `resource.balance.delta`.
- Payload V1: exactly eight bytes representing a signed 64-bit delta in big-endian two's-complement form.
- Replay input: the caller supplies the already ordered events from one domain-and-address stream returned by `InMemoryEventHistory.ReadOrdered(domain, canonicalAddress)`.
- State transition: add each decoded delta to the initial balance using checked Int64 arithmetic; malformed payloads, cross-domain input, mixed address streams, mixed world seeds/model versions, out-of-order input, and overflow are rejected.
- The reducer does not fetch or commit events, infer logical-time units, persist state, or process causal prerequisites. A separate `ResourceBalanceCheckpoint` now demonstrates a deliberately narrow in-memory checkpoint: it captures the balance plus schema version, seed/model identity, stream scope, and the exact last-event ordering boundary. `ReplayTail` rejects incompatible schema/scope, events at or before the checkpoint boundary, and unordered tails. This is a replay-equivalence experiment, not a durable checkpoint file format, migration system, or general world checkpoint.
- Contract checks cover big-endian payload round-trip, logical ordering, address isolation, malformed payload rejection, cross-domain rejection, mixed stream rejection, duplicate event-identity rejection, out-of-order rejection, and overflow rejection.

## 8. Durable commit boundary

The current in-memory ledger is not a persistence guarantee. The minimum crash, retry, identity-conflict, recovery, and durability requirements for a future adapter are specified in [Durable Event Commit Contract](DURABLE_EVENT_COMMIT_CONTRACT.md). That document is a design contract only: it does not select a storage technology or claim that a durable adapter exists. A narrow [durable event store implementation proposal](DURABLE_EVENT_STORE_IMPLEMENTATION_PROPOSAL.md) describes the existing internal single-process append-only journal prototype, its candidate frame format, recovery posture, and acceptance suite. The prototype is implemented and executable-tested, but its format/provider remain Candidate and must not be mistaken for an approved deployment choice or production durability guarantee.

## 9. Minimum acceptance tests

A future event/history implementation should demonstrate:

- replaying the same seed, versions, checkpoint, and ordered history reconstructs the same defined state;
- retrying a committed event does not duplicate its consequences;
- the same event identity with a different payload is detected as a conflict;
- different thread scheduling, packet arrival order, render frame rate, and camera movement do not change the committed result when the domain contract says they are irrelevant;
- missing causal prerequisites follow a declared policy;
- checkpoint-plus-tail replay matches full replay from the same compatible origin (currently verified only for the narrow resource-balance checkpoint);
- incompatible checkpoint/model versions are rejected or migrated explicitly;
- an observation-only query does not append events or mutate authoritative state;
- unsupported times and out-of-order events are handled by the domain's declared policy.

## 9. Implementation boundary

This document is a design contract, not an event-store API. Do not invent public types, package dependencies, event encodings, or storage providers solely to make the document appear implemented. The next implementation slice should begin with one small domain, fixed event vectors, explicit ordering, and executable replay/idempotency tests before generalizing the contract.
