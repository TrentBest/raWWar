# Starbase 3D implementation plan

**Status:** Slice A has an initial standalone WebGPU exterior proof in Visualize; raWWar integration and production-quality refinement remain open  
**Working home:** raWWar Experience, on `development`  
**Future repository candidate:** a dedicated Workshop station/world library, name undecided  
**Related design:** [Starbase world archetype](STARBASE_WORLD_ARCHETYPE.md) · [Starbase 01 cinematic opening](STARBASE_CINEMATIC_OPENING.md) · [Station-to-surface experience](STATION_TO_SURFACE_EXPERIENCE.md) · [Renderer / Visualize / Physics integration](RENDERER_VISUALIZE_PHYSICS_INTEGRATION.md)

## Progress update — 2026-12-06

The first real 3D exterior slice now exists as a Visualize-owned WebGPU sample: [Starbase 01 — WebGPU Exterior Survey](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/tree/development/samples/Starbase01/WebGpuRunner). Its deterministic procedural mesh includes a habitat ring, spokes, service spine, four docking berths, hangar/industrial modules, solar wings, communications dish, and navigation lights. The browser scene uses a perspective camera, depth-tested triangle geometry, lit material response, orbit/zoom controls, and a stable scene/coordinate identity.

- Geometry and component IDs: [starbase-geometry.mjs](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/blob/development/samples/Starbase01/WebGpuRunner/starbase-geometry.mjs)
- Deterministic contract tests: [starbase-geometry.test.mjs](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/blob/development/samples/Starbase01/WebGpuRunner/starbase-geometry.test.mjs)
- Runnable WebGPU scene: [index.html](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/blob/development/samples/Starbase01/WebGpuRunner/index.html)
- Visualize development head after initial landing integration: `b0e6f79cf24d46c648ba624cd730dabb3b9d2ae8`

This closes the first *standalone WebGPU exterior proof* portion of Slice A, not the entire Slice A exit gate. The scene is still procedural blockout geometry; no raWWar-authored station snapshot, live Renderer frame, Physics state, station interior, docking behaviour, hardware-specific performance capture, or cinematic asset pass is connected yet. Visualize CI is now wired to syntax-check the browser module and run the geometry contract tests. The Pages workflow now builds and deploys from authorized pushes to `development`; `workflow_dispatch` remains an additional manual trigger. The successful Pages deployment for source `dc8fcc1b846786651ae76fdabb3f5e22cb385dcd` is recorded in the current TODO evidence. This closes the prior manual-dispatch-only statement; it does not close the real 3D interior or full Renderer integration gates.

## Progress update — 2026-12-10

The raWWar-owned candidate identity graph now has a reusable validation contract and nine negative/positive contract tests. The gate verifies the hangar → Shuttle 07 → cabin parent chain, candidate-not-canon status, pinned Visualize component references, semantic airlock/seat mappings, Pages world-surface declarations, and the explicit non-authoritative status of the exterior sample coordinate frame. It does **not** create an interior renderer or convert the current CSS scenes into 3D.

- Validator: [starbase-manifest-contract.mjs](../tools/starbase-manifest-contract.mjs)
- Tests: [starbase-manifest-contract.test.mjs](../tools/starbase-manifest-contract.test.mjs)
- Exact-source build and contract checks passed at `9cdb21cf6554419b8ef38d28cdf86b75f3212560`: [run #48456709194](https://github.com/TrentBest/raWWar/actions/runs/48456709194).
- Pages artifact assembly and deployment succeeded for that exact source: [run #48456709033](https://github.com/TrentBest/raWWar/actions/runs/48456709033).
- The Visualize-owned interior capability is tracked as a proposed consumer request: [REQUEST-FROM-raWWar-Visualize-NavigableStarbaseInterior](requests/REQUEST-FROM-raWWar-Visualize-NavigableStarbaseInterior.md). No changes were made in Visualize.

The next implementation gate is the provider-owned 3D interior/observer path. Do not claim the current CSS hangar or cabin as true 3D, and do not create a duplicate raWWar renderer while that capability is under review.

## Decision: prove the world here, extract the reusable machinery later

The Workshop already has distinct world concerns emerging around underground/dungeon experiences and surface/city experiences. Orbital installations are another persistent world class: they have exterior volumes, docking and traffic systems, pressure-separated interiors, local gravity choices, inhabitants, logistics, and transitions between spacecraft and station.

There is not currently a confirmed dedicated station repository in the installed repository search. That is not proof that no repository exists anywhere, so this is a provisional architecture decision rather than a naming or ownership decree.

For now:

- raWWar owns the first starbase instance, its identity, authored layout, faction/operator context, narrative, and game-specific interactions.
- Renderer owns observer-relative representation policy and frame contracts.
- Visualize owns 3D presentation execution and GPU backend implementation.
- Physics owns authoritative physical evolution, contact, and supported environmental simulation.
- Host / MicroBundle composition owns runtime assembly, provider lifecycle, persistence, and commits.
- UserIO owns semantic player intent across desktop, controller, and VR input.

Do not create a second renderer, physics engine, coordinate convention, or raWWar-only copy of a public Workshop DTO. If the station's reusable construction/runtime systems become substantial and independently useful, extract those into a dedicated repository through an agreed contract and dependency direction. The first instance should remain a consumer, not become the owner of shared engine code.

## Quality bar: what "high-quality 3D" means here

The target is a real navigable 3D environment, not a cinematic still, CSS perspective scene, SVG diagram, or collection of flat panels.

A reviewable starbase slice must demonstrate:

1. **True spatial structure:** visible depth, connected modules, trusses, hull volumes, radiators, antennae, docking hardware, windows, service structures, and readable scale.
2. **Coherent construction:** repeated parts are instanced or otherwise efficiently represented; modules have stable identities and attachment relationships; faction engineering is expressed in structure and function, not only colour.
3. **Believable lighting and materials:** directional key light, hard/soft shadow strategy, emissive navigation and safety lights, material response, atmospheric/celestial context, and restrained post-processing. Avoid relying on bloom to hide weak geometry.
4. **A real camera and spatial interaction:** observer pose, projection, resize, selection/raycast or equivalent hit testing, and a clear navigation contract. No fake parallax standing in for movement.
5. **Continuity:** approach, exterior, docking interface, hangar, and shuttle transfer share stable world/entity identity. Moving between views must not reset the place.
6. **Performance evidence:** declared population, geometry/instance counts, draw/dispatch counts where available, frame-time measurements with their measurement method, and repeatable stress cases. Browser JavaScript timing must not be described as GPU timing.
7. **Honest simulation labels:** distinguish authored geometry, procedural geometry, authoritative Physics state, simplified gameplay state, and presentation-only effects.

The first target should be a polished, legible orbital silhouette and docking approach. Do not attempt a whole inhabited city-sized station before one exterior structure, one dock, and one interior transfer work convincingly.

## Current technology baseline and constraints

The raWWar browser hangar and shuttle cabin are useful interaction prototypes, but their locomotion and spatial presentation are CSS scene transforms. They are not real 3D and must not be presented as the starbase implementation.

Visualize already contains a genuine WebGPU Soldier Field runner. It demonstrates procedural triangle geometry, a GPU camera, explicit observer snapshots, and a narrow Renderer-generated policy handoff. It is a useful implementation reference, not a ready-made general-purpose station renderer:

- It consumes a generated Renderer policy manifest rather than running the complete live Renderer pipeline in the browser.
- It does not yet consume raWWar world snapshots or a general live Renderer `RenderFrame`.
- It does not yet demonstrate live per-entity culling or identity-preserving promotion/demotion.
- Its `soldier-field.world` coordinate frame is sample-specific and must not be assumed to match raWWar or Physics.
- Its procedural soldier geometry is currently a silhouette blockout, not a finished high-detail asset pipeline.

Renderer's `RenderView`, `RenderDrawCommand`, and `RenderFrame` are real platform-neutral contracts, but the complete observer → selection/buckets → frame → GPU backend path is not yet connected end to end. Physics has useful deterministic models and orbital/encounter groundwork, but not a complete station/spacecraft/planet solver or production GPU physics backend.

Therefore the first 3D implementation task is a cross-repository contract and backend proof, not a speculative raWWar-only renderer. Extend the actual owning repositories and prove each seam before the starbase depends on it.

## First implementation sequence

### Slice A — establish a measurable 3D target

- Select one provisional starbase instance without making its name, faction, or lore canon.
- Define the station's stable identity hierarchy and authored module inventory in raWWar.
- Define a small exterior composition: central spine, two distinct functional modules, one docking arm/berth, radiators, navigation lights, and nearby orbital reference.
- Set explicit nominal dimensions and label them as design values until validated.
- [Initial standalone WebGPU exterior proof is now present in Visualize](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/tree/development/samples/Starbase01/WebGpuRunner), with deterministic geometry and stable component IDs.
- Refine the blockout into a coherent structure across wide, medium, and close views; add explicit module-level work counters and repeatable visual captures.
- Capture repeatable screenshots and geometry/work counters; label this as a standalone presentation proof until it consumes live Renderer frames.

**Exit gate:** the structure reads as a coherent 3D station from wide, medium, and close views; geometry has depth and functional logic; the source is deterministic; and the rendering path is genuinely WebGPU.

### Slice B — connect the world and observer contracts

- Agree the coordinate frame, units, transform convention, stable IDs, revisions, and observer snapshot with Renderer, Visualize, Physics, and the raWWar host.
- Build the smallest executable path from an raWWar-authored station snapshot through Renderer selection and frame assembly into Visualize.
- Preserve station/module/entity identity as observer distance and representation change.
- Keep physical state authoritative in Physics; static authored structure must be explicitly identified as authored.
- Add contract tests for transforms, identity, snapshot revision, invalid inputs, and representation transitions.

**Exit gate:** an actual raWWar station entity reaches the real 3D backend through agreed contracts; observer movement changes the selected representation without identity discontinuity.

### Slice C — approach, traffic, and docking

- Add a bounded orbital neighbourhood, approach corridor, holding volume, one berth, and one vessel.
- Model approach and docking as explicit state transitions with observable preconditions and outcomes.
- Use Physics for supported motion/contact; if a behaviour is temporarily simplified, label and test it as a gameplay approximation.
- Expose traffic state through lights, signage, comms, and visible vessel motion rather than a floating debug menu.

**Exit gate:** a vessel can approach, wait, align, dock, and undock with repeatable state and physical feedback.

### Slice D — cross the airlock into the existing experience

- Connect the dock to the existing raWWar hangar identity.
- Preserve the current Shuttle 07 boarding, cabin, pilot-seat, and departure sequence as an interim content path.
- Replace CSS-only hangar/cabin spatial presentation only when the real 3D scene can host the same interactions and pass the same UserIO tests.
- Establish pressure boundaries, access state, collision, walkable scale, and a transfer transition that does not duplicate the station.
- Add one small inhabited/work area with a few purposeful activities only after the physical route works.

**Exit gate:** the player can arrive in orbit, dock, enter the station, walk to the shuttle, board, depart, and return to the same persistent installation.

### Slice E — production quality and reusable station kit

- Refine materials, lighting, surface detail, decals/signage, sound zones, and environmental effects.
- Add LOD and instance budgets tied to observer relevance, with identity-preserving transitions.
- Add automated visual regression captures and deterministic performance scenarios.
- Extract reusable station construction/runtime components only after the APIs and ownership are proven by more than one station use case.

**Exit gate:** a second differently purposed station can reuse the same machinery without copying the first station's world-specific content.

## Explicit non-goals for the first slice

- No whole galaxy simulation or fully inhabited station population.
- No claim of physically validated artificial gravity, pressure, thermal, radiation, or life-support simulation.
- No new package or public schema version family before a stable first release.
- No new coordinate convention chosen only for the starbase sample.
- No new renderer or physics implementation hidden inside raWWar.
- No automatic repository creation, extraction, package release, or branch cleanup. raWWar Pages deployment is explicitly authorized by the creator as of 2026-12-09 and publishes improvements from `development`.

## Evidence checklist

For every milestone, record:

- exact source commit and branch;
- owning repository and contract version/status;
- generated asset provenance and deterministic regeneration command;
- whether geometry is authored, generated, or runtime-modified;
- backend and GPU capability requirements;
- screenshots from named observer poses;
- tests and CI run links;
- measured performance method and workload;
- known gaps and unsupported behaviours.

A beautiful screenshot is useful evidence of appearance. It is not by itself evidence of navigation, persistence, Physics, live Renderer integration, or performance.


## Executable arrival handoff gate — 2026-12-10

raWWar now has a domain-owned [`StarbaseArrivalSequence`](../src/raWWar/Places/StarbaseArrivalSequence.cs) that enforces the cinematic-to-first-person transition preconditions before a host changes observers. The handoff is gated by full occlusion, target-scene readiness, exact world/revision/frame identity, stable observer and spawn identities, valid player pose, and cleared input accumulation. The player observer remains behind the closed blink until reveal completion; player input is enabled only in the final first-person phase. Failures retain the last valid observer and a diagnostic reason.

The executable checks are wired into the normal raWWar contract-test program. The Pages build also runs the checked-in [Starbase arrival example](../examples/StarbaseArrival/Program.cs), validates its JSON trace with [`verify_starbase_arrival_trace.mjs`](../tools/verify_starbase_arrival_trace.mjs), and publishes that trace beside the Starbase survey. The in-world continuity console replays the blocked stale-input attempt and successful handoff from this exact C# execution. The executable checks are wired into the normal raWWar contract-test program. This closes a **domain lifecycle contract** gap only. It does not implement the 3D hangar, camera matrices, spawn-pose authoring, Renderer frame generation, Visualize rendering, Physics movement, or a live host integration.

## Pages showcase integration — 2026-12-09

The first public entry now opens the Visualize-owned Starbase 01 WebGPU exterior survey inside raWWar Pages. The Pages workflow checks out the exact Visualize source revision `4f0ad4a7762b860459455416dbc45d52c9e88611` and copies only `samples/Starbase01/WebGpuRunner` into the published `starbase-survey/` route. raWWar does not fork the sample renderer or claim ownership of its GPU code.

This improves the visitor's first contact with the starbase: a real depth-tested 3D structure, interactive perspective camera, procedural component geometry, and a replayable orbital-to-hangar camera previsualization are visible before entering the existing hangar journey. The page labels this as a standalone Visualize presentation exhibit and states the missing live raWWar snapshot, Renderer frame, Physics state, and interior integration explicitly.

The next engineering step is not to duplicate this sample in raWWar. Visualize should extend the owned 3D scene/backend contracts toward an inhabitable hangar module and host-controlled observer; raWWar should then supply its authored hangar/Shuttle 07 identities through an agreed, tested snapshot contract. Physics and Renderer integration remain separate acceptance gates.


## raWWar-owned instance identity and executable sample mapping — 2026-12-09

`data/starbase-01.json` is the candidate raWWar instance record. It owns the semantic station/hangar/docking/shuttle identities and preserves the already-used Pages/UserIO identities for the hangar, Shuttle 07 cabin, airlock, and pilot seat. The name remains candidate rather than established canon. Visualize component IDs are presentation references only; they are not world entity IDs, physical state, or authority to move an entity.

The Pages build now runs the pinned Visualize geometry and arrival-camera tests, then executes `tools/verify_starbase_visualize_mapping.mjs`. That check imports the exact pinned `buildStarbaseGeometry()` module and verifies:

- source revision, scene identity, coordinate-space identity, and declared sample axes;
- every mapped component exists in the real generated geometry and no component is mapped to multiple raWWar entities;
- parent references resolve within the raWWar candidate instance;
- the existing hangar/cabin world surfaces and airlock/pilot-seat semantic targets remain present in Pages markup.

This is a consumer-side, source-linked identity/presentation contract test. It does **not** convert the Visualize sample frame into raWWar/Physics world authority, create a live Renderer frame, or claim authoritative Physics, persistence, docking, or interior locomotion. The Visualize issue [#58](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/58) tracks the provider-owned next slice: 3D hangar geometry and a host-controlled observer.

## Mobile presentation correction — 2026-12-11

The first Pages iframe embeds a WebGPU-only Visualize exterior. Browsers without `navigator.gpu` cannot render that sample; its in-frame status reports WebGPU unavailability. The mobile presentation now deliberately switches to a raWWar-authored, responsive SVG orbital survey instead of showing an unsupported embedded surface. This fallback is an authored visual overview, **not** a claim of mobile 3D or a replacement for the Visualize-owned WebGPU implementation. Desktop continues to use the interactive WebGPU sample.

The current mobile art direction also raises the quality bar for the provider-owned exterior: the station should read as far-future orbital infrastructure, not present-day industrial hardware transplanted into orbit. The next Visualize review should consider monumental scale, layered megastructure silhouettes, non-terrestrial construction logic, integrated luminous systems, and a distinctive civilization-level design language. raWWar supplies the world brief; Visualize retains implementation ownership.

Validation note: responsive CSS and fallback markup are committed on `development`; real-device Safari/Chrome validation remains an explicit release check.
