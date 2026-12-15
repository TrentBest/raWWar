# raWWar — Technical Design

**Status:** Living technical companion; implementation evidence is explicitly separated from intended architecture.  
**Owner:** raWWar Experience engineering.  
**Audience:** Contributors deciding what belongs in raWWar, what should be consumed from the Workshop, and what is actually verified.  
**Evidence rule:** Architecture diagrams and future-tense requirements describe intent, not completed integration.

## 00. Identity and purpose

This document defines the technical boundaries needed to build raWWar as an Experience without duplicating reusable Workshop machinery. It is subordinate to explicit creator design authority for game meaning and does not claim every described subsystem exists.

## 01. Responsibility boundary

- **raWWar owns:** world meaning, soldiers, factions, rules, procedures, game-specific data, content, and consequences.
- **MicroBundleDomain owns:** MicroBundle contracts.
- **FSM_API owns:** state-machine primitives and execution semantics.
- **FSM_COS owns:** capability composition; it is not the game loop, host, or renderer.
- **AnyApp owns:** host/manifestation lifecycle and artifact-loading responsibilities.
- **Workshop Renderer owns:** observer-relative presentation, not authoritative world truth.

## 02. Architecture at a glance

```text
raWWar Experience definition
        │ declares requested capability roots
        ▼
MicroBundle contracts and capability definitions
        │ validated composition request
        ▼
FSM_COS — composition boundary
        │ composed RuntimeAssembly
        ▼
AnyApp or another supported host — execution / manifestation
        │ authoritative state supplied for observation
        ▼
Workshop Renderer — observer-relative presentation
```

This is an **intended responsibility flow**, not a claim that every edge is implemented end to end. In particular, the current authoring/runtime manifests are not interchangeable with AnyApp's publication manifest, and repository-backed artifact closure is not yet proven for raWWar. See the [AnyApp manifest bridge investigation](integration/ANYAPP_MANIFEST_BRIDGE.md) for the exact blockers.

The diagram is conceptual: it does not imply that the renderer is the source of truth, that FSM_COS runs the game loop, or that every capability must be a separate package.

## Architectural position

raWWar is an Experience.

The intended dependency direction is:

Experience Manifest  
→ MicroBundles  
→ FSM_COS  
→ Host / manifestation  
→ Renderer

The Experience owns its meaning. Hosts and renderers provide execution and presentation capabilities.

## Simulation

FSM_API is the behavioral foundation for state-driven entities and interdependent procedures.

The goal is to express behavior through data, relationships, requirements, providers, and FSMs rather than hard-coding a bespoke implementation for every occupation.

Gestures extend this model into physical motion. A Gesture is a sequence of poses plus a mathematical transition rule. Gesture FSMs can be supplied by the capability that owns a physical interaction, such as a vehicle or building MicroBundle. The general Gesture pipeline remains an architectural direction; do not infer that a complete runtime pipeline exists from this description.

### Starbase arrival observer handoff — implemented domain gate

The raWWar-owned [`StarbaseArrivalSequence`](../src/raWWar/Places/StarbaseArrivalSequence.cs) now models the one-shot cinematic → blink-close → player-observer → reveal → first-person lifecycle. The host must prove full occlusion, target-scene readiness, matching world identity/revision and coordinate-frame identity, matching cinematic/player observer and spawn identities, a valid player pose, and cleared pending input before the observer can switch. Input remains disabled until reveal completion; failure retains the last valid observer behind closed eyelids. The contract tests exercise every rejection reason and both pre-/post-handoff failure paths.

This does not implement a camera, renderer, physical locomotion, or a universal coordinate convention. It is the raWWar domain gate that a future host adapter must call. The live Renderer → Visualize frame path and authoritative Physics movement remain separate integration requirements.

### Fighter-pilot station contract — implemented domain slice

The current development tree contains [`FighterPilotStation`](../src/raWWar/Interaction/FighterPilotStation.cs), an immutable-style Experience-owned contract for station occupancy, pilot qualification, restraint securing, interface connection, rig readiness, bounded input, and emergency release. Its transition methods return explicit before/after snapshots; rejected transitions preserve the prior state. Accepted pilot input produces a `PilotControlRequest` and does **not** move the aircraft or mutate station state.

The executable checks live in [the contract-test program](../tests/raWWar.ContractTests/Program.cs). They cover empty/occupied stations, qualification, readiness ordering, power and damaged-control gates, wrong occupants, invalid input, desktop/VR intent parity, emergency egress, post-release revocation, repeated-release behavior, accessibility input, normalized boundary values, immutable request handling, and non-zero identities. The additional post-release and boundary checks were added in commit [`bba3d0c`](https://github.com/TrentBest/raWWar/commit/bba3d0cc680b78ab69b70aa8187a870c1567b94b). A successful CI run for that exact commit has not yet been established in this document.

This remains a **domain-contract prototype**, not the reusable Workshop physical-interaction capability. It does not animate restraints or hands, model forces, persist an event stream, validate aircraft access against an authoritative campaign roster, run an aircraft control law, move a vehicle, or prove AnyApp execution. The normalized pitch/roll/yaw/throttle axes remain candidate semantics, not creator-confirmed final rig design.

### Powered flight provider — candidate, not yet consumed

Physics development now contains [`FlightDynamicsStepper`](https://github.com/TrentBest/TheSingularityWorkshop.Physics/blob/development/Physics/Dynamics/FlightDynamicsStepper.cs), which accepts a vehicle definition, rigid-body state, throttle, explicit gravity, wind, air density, and a timestep. It returns achieved translational state plus thrust, drag, gravity, net-force, and acceleration observations.

Its declared scope is deliberately limited: no lift, control-surface moments, angular response, stall, compressibility, propellant depletion, or landing/contact response. It must not be described as a complete six-degree-of-freedom aircraft model.

The provider boundary is not yet ready for a raWWar runtime reference:
- raWWar and the Physics project now both target .NET 10.
- raWWar does not declare Physics as a verified dependency in `.ciai/repository.json`, and no verified package/artifact consumption path is established.
- The flight-stepper source exists on Physics `development`, but its exact candidate commit/workflow evidence and a verified consumption artifact still need to be established under [raWWar issue #11](https://github.com/TrentBest/raWWar/issues/11).

Until that gate is satisfied, raWWar must not copy the solver, add an unverified package reference, or claim that pilot axes move a vehicle. The next valid integration is a thin adapter from an accepted semantic pilot request to a compatible, verified Physics capability, with the host owning fixed-step scheduling and the observer consuming achieved state.

### Current spatiotemporal implementation slice

The code currently includes immutable `KeplerOrbit` and `Vector3d` types for querying an elliptic two-body orbit at an explicit logical time. The contract checks exercise repeatability, periodicity, periapsis/apoapsis bounds, inclination, non-finite input rejection, and a high-eccentricity elliptic case.

This is deliberately narrower than a complete world simulation. It does not establish an integrated galaxy state, general coordinate-frame transformations, multi-body dynamics, persistence, or host-level time advancement.

Related design contracts:

- [Mapping the Milky Way](MAPPING_THE_MILKY_WAY.md) — scientific reference, procedural population, and presentation boundaries.
- [Navigation Frames and Chart Evolution](NAVIGATION_FRAMES_AND_CHART_EVOLUTION.md) — frame identity, epoch, transformation provenance, and uncertainty.
- [Authored Galaxies, Campaigns, and Lineage](AUTHORED_GALAXIES_CAMPAIGNS_AND_LINEAGE.md) — world-generation and reproducibility goals.

## Renderer

The Workshop Renderer is its own technology and should remain platform/API independent.

The proposed [TheSingularityWorkshop.Visualize](https://github.com/TrentBest/TheSingularityWorkshop.Visualize) repository is the GPU-facing presentation technology. Renderer owns observer-relative representation and Event Horizon policy; Visualize owns resource/backend contracts and GPU presentation. AnyApp/WPF is the first target surface, but common contracts must not depend on WPF. A browser/WebGPU adapter is an architectural target, not a claim of current support. See the [Visualize architecture](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/blob/development/docs/ARCHITECTURE.md) and [implementation roadmap](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/blob/development/docs/IMPLEMENTATION_ROADMAP.md).

It turns authoritative world state into an appropriate presentation; it does not define world state.

Observation-relative detail and event-horizon/level-of-detail concepts belong in the rendering architecture without allowing visual detail to become simulation truth.

The Renderer should be capable of presenting enormous populations without requiring a traditional CPU animation instance for every entity. Candidate GPU state representations may encode compact per-entity state and allow compute shaders to transform only the relevant channels.

Gesture evaluation is a potential Renderer workload: authoritative FSM/state determines what should happen, while GPU-oriented computation determines how that state becomes large-scale visible motion. The GPU representation is derived presentation state, not a substitute for authoritative records or durable history.

## Manifest and MicroBundles

raWWar should remain manifest-driven.

Capabilities should be independently composable where practical. MicroBundles should represent meaningful capability boundaries rather than arbitrary code packaging.

For physical interaction, a vehicle MicroBundle could own the vehicle's interaction points and Gesture Providers rather than requiring raWWar to contain vehicle-specific animation logic. This is an ownership goal, not proof that the provider pipeline has been implemented.

The current manifest files, local package checks, and test-only FSM_COS composition establish only the contracts explicitly covered by those checks. They do not establish successful AnyApp artifact retrieval or a functioning game loop. See [Experience Architecture](EXPERIENCE_ARCHITECTURE.md) and the [AnyApp manifest bridge investigation](integration/ANYAPP_MANIFEST_BRIDGE.md).

## Data

The Experience will require explicit schemas for:

- entities and stable identities;
- qualifications and roles;
- equipment, vehicles, and factions;
- facilities and procedures;
- resources, rules, and relationships;
- events and causal history;
- persistence and content versions.

These are domain concerns. Reusable serialization, execution, composition, hosting, and rendering machinery should remain in the Workshop where it can serve other Experiences.

## Event-history stream boundaries

The current in-memory reference ledger and the internal candidate file journal both support deterministic reads scoped by **world seed, simulation-model version, event domain, and canonical address**. That four-part selection is the replay boundary: events from another seed or model version are not members of the selected stream even when they share an address and event-domain label.

The in-memory ledger also exposes an unscoped domain/address read for diagnostics that intentionally inspect multiple world/model streams. Replay-oriented domain code should use the scoped overload. The resident/place activity contract now uses each event's own world/model coordinates when checking committed membership, in addition to requiring the events to agree with each other.

Event identity text fields (model version, event domain, and logical-time key) are validated as well-formed Unicode before UTF-8 encoding. This avoids replacement-character normalization of malformed UTF-16 during identity hashing; malformed text is rejected at construction rather than being assigned an ambiguous encoded identity.

`SimulationEventSampler` now derives stateless random-access samples from the full `SimulationEventId` digest and an explicit UInt64 within-event sample ordinal. This completes the deterministic event-key-to-sample primitive described by the galaxy-generation contract. It does not supply a probability model, event scheduler, commit policy, reducer, or durable store; those remain domain/history responsibilities. The V1 mapping and fixed reference vectors are specified in `data/galaxy-generation-contract.json` and exercised by the executable contract harness.

This is still an in-process reference ledger plus an internal, single-process file-journal experiment. Scoped reads do not make the journal a multi-process event store, establish an atomic world-state transaction, define causal ordering across domains, or reconstruct the complete Experience state. Logical-time keys remain domain-defined lexical keys; each reducer must validate that its ordering semantics match its own contract.

## Determinism and reconstruction

Persistent systems should be designed so state can be reconstructed or resumed without relying on a rendered scene as the source of truth.

Where a model promises deterministic queries at an explicit logical time, the answer should not depend on frame rate, camera state, or the order in which unrelated queries were made. Event/history contracts must preserve causal outcomes rather than allowing presentation distance or deferred execution to erase consequences.

## Performance

Performance requirements should be derived from intended world scale and observation requirements.

Distinguish simulation cost, persistence cost, network cost, and rendering cost.

For soldier populations, the target is to keep authoritative state compact and move large amounts of repetitive visual computation into GPU-parallel work. Event horizons may reduce pose/Gesture fidelity as distance increases. The same world can therefore contain very large populations without treating every visible soldier as an equally expensive simulation object. These are design goals, not benchmark claims until measured against an implemented workload.

## Build and deployment

The repository should remain lightweight and Experience-oriented.

AnyApp is the primary host target. Future manifestations should consume the same Experience definition rather than requiring a separate game implementation for each host.

Package creation and local package inspection are not publication. NuGet publishing remains gated by explicit creator approval.

## Technical unknowns

The exact schemas, serialization strategy, networking model, renderer contract, asset pipeline, simulation-fidelity model, and persistence implementation remain under design. The AnyApp manifest/artifact-closure bridge and actual Experience composition are also not yet proven end to end.

## Experience boundary

raWWar is an Experience, not a monolithic application. The technical design must distinguish **Experience-owned meaning** from **Workshop-provided machinery**.

- **raWWar:** world, soldiers, factions, combat, research, construction, missions, narrative, terrain, rules, and content.
- **MicroBundles:** reusable capability boundaries.
- **FSM_API:** behavioral primitives and state-machine execution.
- **FSM_COS:** composition boundary.
- **AnyApp:** host/manifestation.
- **Renderer:** observer-relative representation and Event Horizon policy.
- **Visualize:** GPU execution and host-facing presentation.
- **Gestures (proposed package):** reusable physical procedures and reference pose evaluation.

When a new requirement appears, classify it first as Experience meaning, reusable Workshop capability, host/manifestation concern, or presentation concern. Only the first category automatically belongs in raWWar.
