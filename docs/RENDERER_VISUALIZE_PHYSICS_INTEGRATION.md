# raWWar scene integration: Renderer, Visualize, and Physics

**Status:** cross-repository integration contract and implementation plan  
**Branch:** `development`  
**Authority:** raWWar Experience owns world meaning and lifecycle; Physics owns physical state evolution; Renderer owns observer-relative representation policy; Visualize owns presentation backends. The host composes them.

## Why this boundary exists

raWWar is intended to become a persistent, large-scale living world—not a sequence of unrelated CSS scenes or a conventional flight demo. The orbital station, hangar, spacecraft, atmosphere, terrain, cities, and spaceport must share one world and one authoritative coordinate system. The current browser hangar and cabin are interaction prototypes only.

The repositories already document compatible responsibilities:

- **Physics** defines units, physical state evolution, contact, loads, and observations. It must not depend on raWWar, Renderer, Visualize, or a graphics API.
- **Renderer** consumes authoritative state and an observer context, selects representation and computational work, and emits backend-neutral frame data. It must not mutate Physics state or depend upward on FSM_COS.
- **Visualize** owns presentation execution. Its direct `SvgVisualizerBackend` is a deterministic CPU/static-SVG artifact path, while its separate Soldier Field browser lab is a real WebGPU 3D sample. These are distinct execution paths with different contracts.
- **raWWar Experience** owns the station, vessels, actors, mission state, authored identity, interactions, and the decision to request an inspection, landing approach, or other observer intent.
- **Host / MicroBundle composition** owns provider discovery, runtime lifecycle, authoritative commits, and the actual bridge between these libraries.

## Current verified integration surface

| Repository | Existing contract or proof | What it does not yet prove |
|---|---|---|
| Renderer | `RenderView`, `RenderDrawCommand`, `RenderFrame`; Event Horizon/observer policy foundations; cinematic flight observer contract; generated policy manifest and FSM-backed representation decisions consumed by Visualize | One complete live per-entity observer → selection/buckets → frame → presentation pipeline; live bucket scheduling and invalidation are not yet connected end to end |
| Visualize | `VisualizerSceneSnapshot`, `VisualizerFrame`, resource catalog, direct CPU/static-SVG backend; deterministic environment and MyCity fixtures; Soldier Field procedural 3D exoskeleton rendered through browser WebGPU; same-origin host observer API; Renderer/FSM policy manifest selects horizon workload and fixed detail budget | A general-purpose real-time backend consuming live Renderer `RenderFrame` data for raWWar; per-entity live promotion/demotion and stable identity across representation changes; GPU timestamp-based performance evidence |
| Physics | Deterministic physical models, celestial mechanics, swept-sphere encounter work, and CPU reference batch groundwork | A complete station/spacecraft/planet world solver or an implemented GPU physics backend |
| raWWar | Stable Experience object IDs, semantic UserIO intents, deterministic navigation slice, and browser scene prototypes | A live .NET/AnyApp host joining Physics, Renderer, and Visualize |

### The existing WebGPU proof is real—and deliberately narrow

Renderer's `docs/LIVING_RENDERER.md` describes the first actual Renderer-policy-to-WebGPU workload connection:

1. Renderer .NET `ObserverRepresentationPolicy` and `EventHorizon` contracts generate Visualize's checked-in `renderer-policy.json`.
2. A Renderer sample advances selected representations through `RendererComputationMachine` / FSM_API and records the verified state decisions.
3. Visualize's Soldier Field browser runner consumes that manifest and uses the 9 × 5 distance/minimum-representation decision matrix to select a horizon workload.
4. Visualize renders a procedural exoskeleton through WebGPU, with selectable population from 1 to 100,000 and a fixed dust budget selected from the FSM-backed representation state.
5. The runner exposes a same-origin host observer API with explicit scene/observer identity, pose, perspective projection, and viewport. Its declared `soldier-field.world` frame is right-handed, measured in metres, with +X right, +Y up, and +Z forward.

This is a genuine WebGPU 3D presentation and policy-consumption proof. Its limits matter: the runner uses a generated policy matrix rather than running Renderer live in the browser; it does not yet consume a live raWWar world snapshot or a general Renderer `RenderFrame`; its default selection is horizon-level rather than live per-entity culling/promotion; the fixed dust budget is not Physics-driven; and browser frame/JavaScript timing is not GPU timestamp measurement. Its coordinate contract belongs to the Soldier Field sample and must not be silently assumed to match raWWar, Physics, or Renderer.

The existing runner and observer API are a valuable implementation reference. They should be extended through Visualize's owned public contracts, not copied into a second raWWar-specific rendering engine.

References:
- Renderer: [cinematic flight observer](https://github.com/TrentBest/TheSingularityWorkshop.Renderer/blob/development/docs/CINEMATIC_FLIGHT_OBSERVER.md), [living Renderer](https://github.com/TrentBest/TheSingularityWorkshop.Renderer/blob/development/docs/LIVING_RENDERER.md), [presentation handoff](https://github.com/TrentBest/TheSingularityWorkshop.Renderer/blob/development/docs/PRESENTATION_HANDOFF.md)
- Visualize: [Soldier Field WebGPU runner](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/tree/development/samples/SoldierField/WebGpuRunner), [Soldier Field runner contract](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/blob/development/samples/SoldierField/WebGpuRunner/README.md), [environment-scene proof](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/tree/development/samples/EnvironmentSceneProof), [static SVG backend boundary](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/blob/development/docs/STATIC_SVG_BACKEND.md)
- Physics: [consumer-driven roadmap](https://github.com/TrentBest/TheSingularityWorkshop.Physics/blob/development/docs/CONSUMER_DRIVEN_PHYSICS_ROADMAP.md), [GPU computation readiness](https://github.com/TrentBest/TheSingularityWorkshop.Physics/blob/development/docs/GPU_COMPUTATION_READINESS.md)
- raWWar: [station-to-surface slice](STATION_TO_SURFACE_EXPERIENCE.md), [UserIO boundary](USERIO_INPUT_ADAPTER.md)

## Shared world contract required before scene integration

The Experience host must publish immutable, revisioned snapshots. The exact public DTOs should be agreed with the consuming repositories before code is added; do not invent parallel types in each repository.

A snapshot needs, at minimum:

1. **World identity and revision** — stable world ID, monotonic snapshot revision, and simulation tick/time.
2. **Coordinate declaration** — length/time units, handedness, up-axis, world origin/reference frame, and transform convention.
3. **Stable entities** — persistent IDs for station modules, hangar bays, ships, actors, terrain regions, city districts, and interaction targets.
4. **Physical state** — position, orientation, linear/angular velocity, and supported physical properties, sourced from Physics or explicitly marked as authored/static.
5. **Observer state** — pilot/actor eye transform, mounting offset, view/projection matrices, viewport and lens configuration, observer revision, and intent.
6. **Representation inputs** — source revision, bounds, importance/interaction context, and the authored representation/resource identity.
7. **Evidence metadata** — source model, solver/profile, numerical limitations, and whether a visual is physical, authored, or illustrative.

Do not silently infer units, axis conventions, or matrix layout. Renderer’s current flight-observer contract explicitly notes that its `RenderView` does not yet carry viewport dimensions, simulation revision, or coordinate-unit metadata. The host must retain these facts explicitly; if a concrete consumer requires them on a public contract, add tested fields in the owning repository rather than hiding them in global state. The Soldier Field observer API is a useful example of an explicit camera contract, but its coordinate frame and same-origin browser boundary are not universal defaults.

## First integration vertical slice

Build one small but real 3D scene before attempting the entire city:

1. A hangar bay, floor, containment aperture, two parked craft, and Shuttle 07.
2. Stable scene/entity IDs matching raWWar's semantic interaction identities.
3. A fixed, explicitly declared world coordinate system and physical units, reconciled with the selected Physics and Visualize contracts.
4. An Experience observer mounted at the player's actual position; looking around changes only observer orientation.
5. Physics supplies any claimed actor/vehicle motion and contact. Static authored geometry may remain authored/static.
6. Renderer selects the representation for the observer and produces a backend-neutral frame snapshot. Begin with a deterministic generated policy if required, but label that as a sample bridge rather than live Renderer execution.
7. Visualize consumes the scene through its owned presentation contracts. Use the Soldier Field WebGPU runner as a reference for WebGPU resource execution and host-controlled observer behavior; do not mistake its current sample API for a general raWWar backend.
8. A test changes one entity transform while preserving world identity, entity IDs, and unrelated state; the rendered result changes only where expected.
9. Camera continuity is then carried from the hangar through Shuttle 07 departure and the planetary approach without swapping to a disconnected backdrop.

The CSS hangar can remain as a temporary fallback while this host-backed slice is developed. It must not be described as the 3D implementation.

## GPU and scale strategy

The goal is a city and world larger and more alive than conventional single-scene demonstrations. That requires measured workload partitioning, not simply drawing more objects.

- Renderer should use observer relevance, Event Horizons, stable identity, refresh cadence, and dependency invalidation to avoid recomputing the whole world for every frame.
- Visualize should own graphics resources, shaders, GPU submission, and presentation. Detail allocation belongs to the presentation consumer after Renderer selects a representation.
- Physics remains graphics-API independent. A future compute backend must match its CPU reference under declared tolerances and invariants; rendering buffers are never the authority for physical state.
- Deterministic seeds and stable entity/cell indices should support reproducible procedural environment work.
- Planetary, regional, city, district, building, and interior representations should be promotable without replacing authoritative identity or resetting state.
- GPU particles (service sparks, dust, exhaust, containment-field motes, clouds and atmospheric particulates) should be added only after their ownership is clear: model-backed effects consume Physics observations; purely decorative effects are explicitly presentation-only.
- Benchmark total population, observer-relevant population, CPU work, allocations, transfer/dispatch cost, GPU time, and frame latency. Do not infer GPU performance from SVG command counts or browser animation timing.

## Acceptance gates

- [ ] One coordinate/unit contract is documented and tested across all three libraries.
- [ ] A single immutable scene revision preserves stable world/entity identity.
- [ ] Physics state can be advanced and replayed independently of rendering cadence.
- [ ] Observer transforms derive from the authoritative actor/vehicle pose and mounting transform.
- [ ] Renderer output is backend-neutral and never mutates Physics.
- [ ] Visualize has a verified real-time 3D presentation path for the raWWar host, not only a standalone sample.
- [ ] Per-entity representation changes preserve stable identity and produce observable geometry/workload changes.
- [ ] Camera continuity is demonstrated from hangar through departure and planetary approach.
- [ ] CPU/GPU work and visual output have separate reproducible evidence.
- [ ] No CSS-only or static-SVG proof is represented as a production 3D/GPU result.

## Non-goals

This document does not add a new renderer, physics engine, graphics API dependency, GPU claim, or host runtime. It records the verified seams and the next integration proof so raWWar does not duplicate responsibilities already owned by Renderer, Visualize, or Physics.
