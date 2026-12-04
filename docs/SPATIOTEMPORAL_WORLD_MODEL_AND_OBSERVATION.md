# Spatiotemporal World Model and Observer-Relative Presentation

> **The universe is not a picture. A picture is one observation of the universe at a particular time, position, scale, and point of view.**

This document sharpens the world model behind galaxy generation. The objective is a reproducible, three-dimensional universe whose objects move according to time-dependent state and motion rules, while rendering and GUI presentation remain projections of that authoritative world.

## 1. The world query

Write the conceptual world query as:

\[
F(\mathbf{x}, t) = F(x,y,z,t)
\]

where \(\mathbf{x}\) is a position in the chosen spatial reference frame and \(t\) is a valid simulation time. The result is not necessarily a single object. It may be a spatial sample, a set of intersecting objects, fields, visibility data, or a query result over the authoritative world model.

For object-oriented queries, use a more explicit form:

\[
S_i(t) = \operatorname{Evolve}(S_i(t_0),\; t-t_0,\; M_i,\; E_i)
\]

- \(S_i(t_0)\) is the object's canonical initial or last authoritative state.
- \(M_i\) is its versioned motion/interaction model.
- \(E_i\) is the ordered set of applicable events and interactions.
- \(S_i(t)\) is the state reconstructed or simulated at the requested logical time.

The position is then a projection of state, \(\mathbf{x}_i(t)=\operatorname{Position}(S_i(t))\). This notation is a design contract, not a promise that every object can be evaluated in closed form.

## 2. Motion is a delta over time

A dynamic universe is not produced by selecting a random position independently at every time. It begins with stable identity and initial conditions, then applies a time-dependent motion model.

For a classical mechanical model, the familiar relation is:

\[
\mathbf{F}_{\mathrm{net}}(\mathbf{x},\mathbf{v},t)=m\mathbf{a}
\]

and therefore, where the selected model and assumptions permit,

\[
\frac{d\mathbf{x}}{dt}=\mathbf{v}, \qquad
\frac{d\mathbf{v}}{dt}=\frac{\mathbf{F}_{\mathrm{net}}}{m}
\]

The exact model is domain-specific. Keplerian/orbital approximations may be appropriate for distant bodies; perturbation models or numerical integration may be needed for close interactions; stations, ships, and artificial objects may use controlled trajectories; game-specific phenomena may use other explicitly versioned laws. Do not imply that one equation accurately models every scale.

A simulation step applies a delta:

\[
S(t+\Delta t)=\Phi_{\Delta t}(S(t),\,\text{inputs},\,\text{events})
\]

The transition operator \(\Phi\) is the chosen simulation rule. A request to inspect time \(t\) must not itself advance the world, reroll its seed, or commit a second copy of an event. It either evaluates a valid reconstruction from an authoritative checkpoint and ordered events, or asks the live simulation to advance through an explicitly ordered interval.

## 3. Stable identity, changing state

Keep these concepts separate:

1. **Identity** — the stable semantic address of a star, planet, station, ship, or other feature.
2. **Initial conditions** — reproducible seed-derived properties such as mass class, initial orbital elements, composition, or formation attributes.
3. **Motion model** — versioned rules and parameters that determine how state changes over time.
4. **Live state** — current state resulting from evolution and interactions.
5. **History** — authoritative player/faction/world events that cannot be erased by regenerating the original seed.
6. **Observation** — what a particular observer can currently see or query.
7. **Presentation** — the textures, meshes, labels, icons, overlays, and GUI that communicate the observation.

Random-seeded generation is useful for constructing stable initial conditions. It is not a substitute for motion. The same planet keeps the same identity while its position, orientation, illumination, visible hemisphere, and relationship to other bodies can change with time.

Regenerate immutable properties where the contract permits. Persist player-caused and otherwise authoritative consequences. If an event changes an orbit, destroys a station, moves ownership, or depletes a resource, reconstructing the seed alone must not erase that change.

### Canonical hierarchical addresses and stable hashes

The implemented address model starts with a one-based galaxy-cell ordinal and extends it through an ordered sequence of child-cell coordinates. This is a semantic path, not a floating-point position: changing a camera, coordinate frame, or render level of detail cannot change the address.

`HierarchicalSpatialAddressCodec` defines canonical binary encoding V1: the four-byte ASCII prefix `RWSA`, version byte 1, a big-endian 16-bit root ordinal, a big-endian 32-bit child depth, and three coordinate bytes per child in root-to-leaf order. Each child axis is in the range 0–9. Unknown versions, invalid roots or coordinates, and truncated or trailing bytes are rejected. The fixed vectors live in `data/galaxy-generation-contract.json` and are checked by the executable contract suite.

`HierarchicalSpatialAddressHasher.ComputeV1` returns the 32-byte SHA-256 digest of those exact V1 bytes. The encoding and hash are deliberately distinct APIs: serialized bytes can be decoded; a digest cannot. Both definitions are versioned contracts, not cryptographic authorization, and their existing meanings must not change in place. The same contract file contains fixed digest vectors so another implementation can independently verify byte-for-byte compatibility.

## 4. Time is logical, domain-defined, and versioned

The game does not promise arbitrary reconstruction back to the beginning of the universe. Each model must declare its supported time domain: a finite validity horizon when its assumptions impose one, or an explicit statement that an analytical model supports all finite query times.

Each simulation domain must define:
- its time unit and epoch;
- its supported query domain and behavior outside it;
- integration or analytical-evaluation method;
- step size, adaptive-step rules, and numerical tolerances where applicable;
- model/version identity;
- event ordering and stable event IDs;
- checkpoint and persistence policy;
- deterministic replay expectations and accepted numerical tolerances.

Rendering frames are not the authoritative clock. A 144 Hz display and a 30 Hz display must not cause different planetary orbits. GUI refresh, camera motion, loading, culling, or requesting a map tile must not mutate the world.

For long-running or multi-scale simulation, do not blindly integrate every object at every smallest time step. Use appropriate models, checkpoints, bounded prediction horizons, and fidelity tiers. When exact reproducibility is required, define the arithmetic and integration rules; floating-point computations across platforms may need tolerance-based equivalence rather than bit-identical promises.

## 5. Space, scale, and observer-relative queries

The world is three-dimensional even when a view is two-dimensional. A star map is one projection, not the data model.

A view/query should declare enough context to interpret the result:
- observer or camera pose and reference frame;
- target and region of interest;
- simulation time;
- scale and detail budget;
- visibility/occlusion rules;
- requested information layers;
- interaction mode and input mapping.

This allows one authoritative planetary body to support multiple simultaneous or sequential views: a galaxy map, a system map, a station's orbital view, a descent approach, a surface view, and a local GUI overlay. These views must agree about identity and time even when they use different coordinate frames and levels of detail.

### Example: looking down from an orbiting station

1. The station and planet each have stable identities and time-dependent states.
2. At the selected simulation time, evaluate the station pose and planet pose in a shared frame.
3. Derive the observer camera pose from the station's position, orientation, viewport, and user controls.
4. Transform the planet's geometry or surface representation into that view; compute the visible hemisphere, lighting, and occlusion from the selected time and scene state.
5. Render suitable terrain/surface textures and detail for the viewing distance, while the GUI presents target identity, orbital data, orientation, navigation, and available actions.
6. If time advances, reevaluate motion and view-dependent results. If the user only pans, zooms, or opens a panel, do not advance the simulation.

The planet does not need a separate world identity for every camera angle. Nor should the renderer move the planet to make the picture look right. The authoritative state drives the projection.

### Campaign observation boundary: Imperial Summons

The Commander opening now has an authored observation boundary in
`data/campaigns/imperial-summons.json`. It binds:

- the observer (`person.player-commander`);
- the observation position (`location.observation-building`);
- the authored observation event (`event.commander-observes-square`);
- the square and palace as observed entity references;
- the civilian/institutional activity category supported by the world-activity seed;
- the authored spatial relationships that support this view.

This is a **content boundary**, not a line-of-sight or sensor simulation. The exact pose,
window geometry, range, field of view, occlusion, weather visibility, and individually
identifiable civilians remain unresolved. The runtime validates that the observer,
location, event, targets, and supporting relationships exist and that the observation
event actually names the observer at that location. Its collections are immutable.

Keep three layers distinct:

1. **Authoritative world:** what exists, including facts not yet discovered by the player.
2. **Observation:** the authored entities and activity available from this opening viewpoint.
3. **Player knowledge:** what the Commander recognizes, can investigate, or must not assume.

Do not copy every authoritative fact into the observation or player-knowledge layer. In
particular, seeing the palace does not reveal the Empress's motive, the current war's
origin, the complete faction roster, or omniscient political truth. A future geometric
visibility solver may refine the observation, but it must not silently expand this authored
knowledge boundary or manufacture missing spatial parameters.

The runtime now provides `CampaignObservationProjection.Create(sequence)` as the
player-facing read model for this authored boundary. It returns only the campaign ID,
observer reference, observation location and event references, the two authored observed
entity records, the explicitly supporting relationships, and the declared activity
categories. It deliberately excludes the full entity registry, unrelated events, hidden
political actors, the player's discovery/forbidden-assumption lists, and unresolved-canon
inventory. The projection is immutable and read-only; creating it does not query or mutate
simulation state.

The runtime event model also preserves each authored event's narrative `description` and
nullable `logicalTime` instead of silently dropping those fields while loading the seed.
All seven current event times remain null. This makes the authored opening text available to
a later experience/presentation layer while retaining the distinction between narrative
sequence order and simulation time. The loader accepts a logical-time value only as null or
a non-empty string; it does not parse, order, or interpret a time format that the seed has
not yet defined.

The seed currently leaves the observation event's `logicalTime` null. Consequently this
projection does not accept a fabricated timestamp or claim to be a time-addressable
visibility query. A later time-aware query must first have an authored logical-time contract
and a separately defined observer/visibility model. Until then, this is a deterministic
content projection—not a sensor, geometry, or line-of-sight calculation.

## 6. Textures are representations, not the universe

Textures and other render assets are derived representations of world data. They may be generated, cached, streamed, mipmapped, tiled, or refined on demand, but their cache lifecycle must not control the identity or physics of the object they depict.

Different texture/data layers may represent:
- albedo, material, and surface composition;
- elevation, terrain class, or bathymetry;
- temperature, illumination, atmosphere, or weather;
- ownership, sensors, communications, and tactical overlays;
- uncertainty, observed versus unobserved regions, or stale intelligence.

These layers are not interchangeable. A tactical ownership overlay should not overwrite physical terrain data; a low-resolution distant texture should not become the canonical source for a planet's radius or orbit.

A rendered view can be expressed conceptually as:

\[
I = R(\text{WorldState}(t),\;\text{Observer},\;\text{Scale},\;\text{Layers},\;\text{RenderBudget})
\]

Here \(R\) is the presentation pipeline. It answers, “What should this observer see, and how should we display it?” It does not answer, “What exists, and how does it move?”

## 7. GUI belongs to the observation contract

The GUI is not a static HUD glued over a screenshot. It is an interactive, time-aware view into the same world.

GUI elements may be anchored to:
- screen space (menus, tool panels, accessible controls);
- observer/camera space (reticles, orientation aids);
- world space (labels, markers, selected objects);
- target-relative space (orbital vectors, range, approach corridor);
- data space (tables, time-series, telemetry, history).

Each element must state which space it uses and how it behaves when the observer, target, scale, or time changes. Selection and focus should retain stable entity identity as the camera moves. If the target is no longer visible, the GUI may show an off-screen cue or stale-data state; it must not silently substitute a different object.

## 8. Practical simulation tiers

Use one semantic universe with multiple computation and presentation fidelities:

| Tier | Typical use | Expected behavior |
|---|---|---|
| Analytical prediction | Stable orbits, distant bodies, route previews | Evaluate a model at requested time without simulating every intermediate frame |
| Coarse evolution | Distant systems, background factions, long intervals | Advance summarized state and consequential events using declared coarse rules |
| Local numerical simulation | Close orbital interactions, ships, stations, surface operations | Integrate relevant state with the selected solver and bounded step |
| Detailed interaction | Player-operated machinery, landing, combat, repairs | Resolve the finer causal state required by the active experience |
| Presentation-only refinement | Textures, terrain tiles, labels, overlays | Improve what is shown without changing authoritative world state |

These are fidelity tiers, not different universes. Moving the camera closer may request more data and finer rendering; it must not reroll a planet or change its trajectory merely because it became visible.

## 9. Invariants and test scenarios

- The same seed, generator/model versions, initial state, and event history produce the same defined state within the model's determinism contract.
- A planet queried at two different valid times has positions consistent with its motion model.
- Querying time or changing the camera does not commit world transitions.
- Display refresh rate and render-call order do not alter orbital state.
- A station-to-planet view uses a consistent simulation time and coordinate transforms.
- Camera panning and zooming do not change entity identity or motion.
- Texture cache eviction and regeneration do not change physical state.
- A saved event that changes the world survives reconstruction from seed-derived initial conditions.
- Unsupported historical times are rejected or handled according to the domain's declared policy, not silently extrapolated to the origin of the universe.
- Analytical prediction and live simulation agree within declared tolerances over their shared validity horizon.

## 10. Relationship to FSMs

**The data describes the universe. Motion models describe how physical state evolves. FSMs govern discrete state, eligibility, procedures, and consequential transitions. The renderer presents an observer-relative view.**

An FSM can schedule or gate a maneuver, record a stationkeeping procedure, transition a satellite from nominal to degraded control, or commit the consequences of a collision. The continuous or numerical motion model computes the trajectory under its defined inputs. Neither should be forced to impersonate the other.

This division allows the simulation to be mathematical without making every physical trajectory a hand-authored FSM, and allows FSMs to be authoritative without making the entire galaxy tick in lockstep at display-frame rate.


## Executable slice: time-addressable orbital motion

The first runtime proof lives in `src/raWWar/Spatiotemporal/KeplerOrbit.cs`. It is intentionally narrow: a pure, immutable Keplerian two-body evaluator for elliptic orbits. Given orbital elements and an explicit logical time, it returns an inertial-frame 3D position. It does not own a clock, advance the world, consult the camera, generate random values, or mutate state.

This is a useful first contract because it proves the central distinction:

- the orbit's identity and elements are stable inputs;
- position is a time-dependent result;
- requesting a position is an observation, not a simulation side effect;
- changing the observer or render frame rate cannot alter the orbit;
- a single orbit can be queried for a station view, map view, or other presentation at the same time.

The model uses consistent caller-supplied units: the gravitational parameter has units of distance cubed per time squared, the semi-major axis uses the chosen distance unit, and time uses the matching time unit. Angles are radians. The evaluator currently supports only (0 \le e < 1); parabolic and hyperbolic trajectories are deliberately rejected instead of silently approximated.

A dependency-free executable contract suite is in `tests/raWWar.ContractTests`, included in `raWWar.sln`. Run it with:

```sh
dotnet run --project tests/raWWar.ContractTests/raWWar.ContractTests.csproj
```

This is an initial mathematical slice, not a claim that the full spatiotemporal world model is complete. Next contracts should establish canonical entity identity, shared-frame observer transforms, time-aware station/planet observation, explicit maneuver/event application, persistence checkpoints, and render/GUI non-mutation. Close interactions and perturbations will require a separately versioned numerical model rather than stretching this two-body approximation beyond its assumptions.


## 11. Micro-bundle boundaries and compact GPU state

All runtime functionality introduced for this world model must be backed by micro bundles. A capability is not considered integrated merely because a helper class or renderer can perform it in isolation. Micro bundles are the composition and capability boundary through which the runtime discovers, configures, and uses functionality.

Keep the responsibilities small and composable. Examples of candidate capability boundaries include stable spatial identity, orbital evaluation, coordinate transforms, observer-relative queries, texture-layer production, texture residency/cache policy, and presentation. These are candidate boundaries, not a mandate to create a separate bundle for every class: group cohesive behavior, expose clear contracts, and compose capabilities rather than building a monolith. Lower-level bundles must not depend upward on an application or on FSM_COS.

### Pack discrete state tightly; keep behavior understandable

For an FSM whose state identifier is constrained to an unsigned 8-bit value, one byte is enough to encode its current state (256 possible values, including 0 and 255). A conventional 32-bit RGBA texel can therefore pack four such state identifiers—one per channel. This is an ordinary GPU data-layout technique, not a special property of raWWar or FSM_API.

The representation is valid only when the contract guarantees that the state identifier fits in one byte. Define the mapping from FSM identity to texture location/channel explicitly, and define how wider identifiers, invalid/uninitialized states, transitions, and synchronization are handled. Do not assume that packing four state IDs also stores each FSM's complete data, event history, transition inputs, or persistence.

A large number of small FSM instances is preferable to one oversized FSM when the behaviors can be expressed as cohesive, hierarchical parts. A machine with around 30 states is already capable of expressing substantial behavior; hundreds of states should trigger a design review, not an arbitrary hard limit. FSM_API's hierarchical composition should be used to keep each part understandable and independently testable. State-count guidance is a heuristic, not a runtime restriction.

### Texture data can reduce work to the relevant system

Use the stable spatial address to identify the relevant system and its data layers. Generate or load only the systems, entities, texture tiles, and simulation fidelity needed for the current query and its declared neighborhood. A system-level view can use compact texture-backed data for bulk GPU evaluation while detailed nearby entities use richer CPU-side state and focused simulation.

The texture is a packed representation or cache of explicitly defined fields—not an implicit substitute for canonical entity identity or authoritative history. Texture generation, upload, eviction, mip selection, or a camera query must not reroll a system, advance its logical time, or commit world events. When a texture is rebuilt, the same world identity, time, model version, and authoritative history must yield equivalent defined content.

Design tests should cover:
- four 8-bit state identifiers round-trip through one RGBA texel without channel ambiguity;
- state values outside the declared 8-bit range are rejected or encoded through an explicitly different format;
- texture generation and cache eviction do not mutate canonical world state;
- the same system query is independent of camera movement, request order, and display refresh rate;
- small FSMs compose hierarchically and preserve their own transition contracts;
- micro-bundle capability contracts can be tested without requiring the full application or presentation stack.

## Campaign opening narrative and presentation boundary

`CampaignOpeningNarrative` is an authoring-side presentation projection of the validated Imperial Summons sequence. It preserves each authored beat's narrative sequence number, event identity and type, description, location reference, actor references, conditional outcome, authored status, and nullable logical-time value. The projection is immutable and does not calculate timing, geometry, visibility, or simulation state.

The sequence number is narrative order only. It must not be converted into elapsed seconds, simulation ticks, or a clock value. A null logical time remains unresolved until the campaign authors a time contract.

This authoring projection is deliberately distinct from `CampaignObservationProjection`. The narrative projection retains the full set of authored event actors and locations for scene-building tools; it is not safe to hand directly to a player-facing UI as a statement of player knowledge. The observation projection remains narrowly scoped to the Commander, the authored observation location/event, the square and palace targets, their supporting relationships, and the authored ambient-activity category. Player-knowledge rules remain a separate contract. A presentation client must choose the appropriate projection for its trust/view boundary rather than treating all authored canon as player-visible.

Conditional beats remain conditional data. The refusal/execution beat is not a command to execute the outcome; a future interaction/runtime contract must evaluate the decision and apply any resulting event explicitly.


## Commander decision window: player input and host milestones

`CampaignCommanderDecisionWindow` turns the authored Commander decision beat into an immutable,
host-driven interaction contract. It preserves the decision and conditional-outcome event
identities, authored descriptions, status, and refusal condition. It does not turn the
approximate five-second compliance window or three-second warning countdown into numeric
durations, ticks, or logical timestamps. Those values remain authored descriptive text until
the campaign defines a timing contract and the host supplies a clock policy.

The player decision is separate from both authored narrative and world-event application:

1. The window begins `AwaitingDecision`.
2. The player may submit exactly one explicit `Comply` or `Refuse` decision while the window is open.
3. The host may report that the approximate decision window elapsed. If no decision was submitted,
   the decision remains `Undecided`.
4. The host separately reports that the guards issued their warning.
5. The host separately reports completion of the authored countdown.
6. A recorded refusal then makes the authored conditional outcome **eligible**. No decision
   remains unresolved and does not satisfy the refusal condition.

These methods are immutable state transitions. They do not measure time, animate or raise weapons,
issue dialog, mutate the campaign, or apply the lethal outcome. The host remains responsible for
presenting the warning/countdown and for explicitly authorizing and applying any eligible
world event through its own event-application boundary. Loading the narrative projection or
creating this decision contract never executes the outcome.

The model intentionally does not decide what happens if a player attempts to comply after the
decision window has closed, nor does it invent a grace period or a precise deadline. The
transition is rejected once the host reports the window elapsed. If later canon defines a
different interaction rule, it must be authored explicitly rather than inferred here.

### Commander encounter presentation snapshot

`CampaignCommanderEncounterPresentation.Create(window)` exposes a host-facing immutable
snapshot of the current Commander decision contract. It carries the authored decision and
conditional-outcome descriptions, event references, decision, phase, and four explicit
presentation signals: whether player input is still accepted, whether the host owes the guard
warning milestone, whether the host owes countdown completion, and whether the conditional
outcome is eligible.

The snapshot is deliberately descriptive. It does not provide methods to submit a decision,
report host milestones, schedule a countdown, authorize an outcome, or apply a world event.
The host advances the separate `CampaignCommanderDecisionWindow` through its explicit methods
and creates a fresh presentation snapshot when it needs to render the resulting state. A stale
snapshot remains a truthful representation of the earlier immutable state; it does not update
itself or silently observe host mutations.

The authored decision and outcome text is passed through unchanged. The presentation layer
must not split the descriptions into invented dialog, precise durations, animation cues, or
guard actions. Eligibility remains a signal to the host's separately governed event boundary,
not permission to execute the conditional event.

### Conditional outcome authorization and application handoff

`CampaignConditionalOutcomeHandoff.Create(window)` accepts only a Commander decision
window whose authored conditional outcome is already eligible. The new handoff begins in
`AwaitingAuthorization`; eligibility does not grant permission.

The host may then explicitly report authorization through
`RecordAuthorization(authorizationId, authorizingAuthorityReference, authorizationPolicyReference)`.
All three references are required and retained as immutable audit metadata. They are opaque
caller-supplied references, not credentials or proof. This library does not authenticate the
host, resolve an authority, evaluate a policy, or decide who may authorize an outcome. Those
checks belong to the host's separately governed security and policy boundary.

Only an authorized handoff accepts `RecordApplication(applicationId, appliedEventId)`.
The reported event identity must exactly match the conditional event carried by the handoff.
The resulting `Applied` phase means only that the host supplied an application receipt; it
does not prove that the world mutation occurred or perform that mutation. The host remains
responsible for executing the event against authoritative campaign state and retaining its
own durable evidence.

The lifecycle is therefore explicit and ordered:

1. **Eligible** — the Commander decision contract satisfied the authored refusal condition
   and host-reported warning/countdown milestones.
2. **Authorized** — the host supplied explicit authorization and policy references.
3. **Applied** — the host supplied an application receipt for the exact eligible event.

Each transition returns a new immutable value. Earlier values remain unchanged. Missing
references, authorization out of order, application before authorization, a mismatched event,
and repeated transitions are rejected. No timestamps, identities, signatures, permission
semantics, retries, rollback behavior, or persistence format are inferred here; those require
a host-level contract. In particular, the handoff is an audit-shape boundary, not a substitute
for an authenticated authorization service or an authoritative event store.


For the concrete host integration prerequisites—including why the authored campaign event ID cannot yet be converted into a simulation occurrence ID—see [Campaign Conditional Outcome — Host Integration Gate](integration/CAMPAIGN_CONDITIONAL_OUTCOME_HOST_INTEGRATION.md).
