# Request from raWWar — Visualize navigable Starbase interior

**Requesting project:** TrentBest/raWWar  
**Receiving repository:** [TrentBest/TheSingularityWorkshop.Visualize](https://github.com/TrentBest/TheSingularityWorkshop.Visualize)  
**Status:** Proposed; ready for the Visualize owner/agent to evaluate  
**Scope:** A Visualize-owned real-time 3D presentation path for the first raWWar-authored hangar and Shuttle 07 interior slice. This request does not authorize changes in Visualize.

## Problem and verified baseline

raWWar's next Experience milestone is to carry the Starbase 01 arrival into a place the visitor can actually inhabit: the hangar, the airlock, and Shuttle 07's cabin. The current Pages implementation has semantic desktop input and bounded first-person controls, but `site/hangar.js` and `site/ship-interior.js` move CSS scene transforms. They are explicitly presentation prototypes, not 3D geometry, authoritative locomotion, collision, or a live game host.

The existing Visualize Starbase 01 sample is a genuine standalone WebGPU exterior survey. At the pinned revision currently consumed by raWWar Pages (`4f0ad4a7762b860459455416dbc45d52c9e88611`), it procedurally builds a triangle-list mesh and renders it with its own WebGPU camera, depth buffer, shader, and orbit controls. Its own README explicitly says it has no walkable interior, player spawn, docking/shuttle operations, Physics authority, Renderer observer/bucket selection, or live Renderer-to-WebGPU frame path.

Visualize's broader public scene work includes `VisualizerSceneSnapshot`, frame resolution, workload encoding, resource catalogs, and deterministic CPU/static-SVG and Vulkan proofs. Those are valuable existing contracts, but the inspected evidence does not establish a reusable browser WebGPU interior backend that consumes raWWar-authored scene state. The exterior sample's custom renderer is not assumed to be that general-purpose backend.

raWWar's candidate identity graph is `data/starbase-01.json`. Relevant identities include:

- `station.hangar-bay-01`
- `ship.shuttle-07`
- `ship.shuttle-07.cabin`
- `station.shuttle-07.airlock`
- `ship.shuttle-07.pilot-seat`

These remain candidate instance identities, not canon promotion. The current sample coordinate frame is explicitly not adopted as the authoritative raWWar/Physics world frame.

## Desired outcome

Please evaluate the smallest reusable Visualize-owned path that lets raWWar present one real, navigable, observer-driven 3D interior without creating a second renderer or a raWWar-only copy of Visualize's public DTOs.

The first reviewable scene should contain a coherent hangar volume, floor and structural depth, a readable containment aperture/door, authored service structures and lighting, Shuttle 07 as a distinct presentation object, and an identifiable airlock/cabin transition. It need not simulate the entire station.

The path should preserve the following boundaries:

- **raWWar** supplies world meaning, candidate entity IDs, scene relationships, player/arrival semantics, and interaction meaning.
- **Renderer** owns observer-relative representation policy and backend-neutral rendering/frame contracts.
- **Visualize** owns scene presentation execution, geometry/material resources, and the selected GPU backend.
- **Physics** owns authoritative movement/contact only when the relevant physical model and integration actually exist.
- **Host/composition** owns provider lifecycle and authoritative commits.
- **FSM_UserIO** carries semantic input; the Experience decides what those intents mean.

## Acceptance evidence

A proposed solution should demonstrate, through a runnable sample and automated checks:

1. A real 3D hangar/cabin scene with visible depth, perspective, occlusion/depth testing, and a camera/observer that can move independently of authored world geometry.
2. Stable presentation mapping for the raWWar candidate entity identities above; presentation component IDs remain distinct from world entity IDs.
3. A documented, explicit coordinate/unit/frame contract. Do not silently inherit `starbase-01.world` as raWWar's authoritative frame; agree on the mapping with the relevant owners first.
4. A repeatable scene/frame path using Visualize-owned public contracts where appropriate, rather than copying the exterior sample's custom WebGPU renderer into raWWar.
5. A semantic selection/hit-test result that can identify the airlock or pilot-seat target without executing raWWar gameplay rules inside Visualize.
6. A continuity test showing that changing the observer changes the view while stable world/entity identities remain intact.
7. Honest build/render evidence with the exact source revision and the limits of the proof stated. Do not label browser timing as GPU timing without GPU timestamp evidence.

## Constraints and non-goals

- This request does not prescribe a particular internal architecture or require the receiving repository to accept every item unchanged.
- Do not introduce a dependency from Visualize upward into raWWar, Physics, or the host.
- Do not invent or duplicate public DTOs, coordinate conventions, input protocols, or physics behavior.
- Do not imply that authored geometry is physically simulated, persistent, populated, or collision-authoritative.
- The initial deliverable may be a standalone Visualize-owned sample/contract proof. raWWar will consume only the verified public surface after its owner reviews the exact API and source revision.
- No package publication, release, merge, deployment, or branch deletion is authorized by this request.

## Related raWWar work

- [Starbase 3D implementation plan](../STARBASE_3D_IMPLEMENTATION_PLAN.md)
- [Renderer / Visualize / Physics integration contract](../RENDERER_VISUALIZE_PHYSICS_INTEGRATION.md)
- [Starbase candidate identity graph](../../data/starbase-01.json)
- [StoryBuilder Pages coordination](../STORYBUILDER_PAGES_COORDINATION.md)
- [Cross-repository request index](README.md)

This is a raWWar-owned consumer requirement, not an assignment or an assertion that Visualize has accepted or implemented the capability.

## Addendum — far-future visual identity and mobile resilience (2026-12-11)

The exterior proof is technically meaningful, but its current silhouette reads closer to contemporary industrial infrastructure than a civilization-scale science-fiction starbase. The desired direction is not merely more glow or decorative neon. Please evaluate a distinct far-future architectural language: monumental layered volumes, non-terrestrial structural logic, nested orbital rings and docking systems, deep spatial hierarchy, integrated emissive navigation/energy systems, and strong scale cues that communicate a mature interstellar civilization. The station should feel operational, inhabited, and strategically important.

Mobile is also a first-class delivery target. The current WebGPU sample explicitly reports an unavailable-browser condition when `navigator.gpu` is absent. raWWar Pages now supplies a responsive authored SVG survey on narrow viewports rather than exposing that unsupported iframe. This is a deliberate fallback, not a mobile 3D claim. A future provider-owned mobile-capable renderer path should be evaluated separately and should retain graceful failure behavior.

The request remains a proposal to Visualize; no Visualize implementation was changed by this raWWar update.
