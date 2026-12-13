# Visualize consumer request — Live Model Preview Builder (LMPB)

**Status:** Active consumer request; first Starbase-specific provider behavior proof is deployed, reusable multi-subject LMPB remains in progress  
**Consumer:** raWWar  
**Provider:** TheSingularityWorkshop.Visualize  
**Provider branch/head reviewed:** `development` / `c1921dd26758ffd95aeae04ed9e98f5db997afc3`  
**Provider evidence:** [build/test](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/49072553940), [observer proof](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/49072553962), [Pages deployment](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/49072554093)  
**Related provider request:** [Visualize issue #59](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/59)  
**Existing Starbase interior request:** [Visualize issue #58](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/58)

## Intent

Recover and generalize a useful pattern from raWWar's earlier Unity implementation: the **Live Model Preview Builder (LMPB)**.

LMPB should build a reusable live inspection experience around a selected subject. A fighter-selection view is the motivating example: compact selectable fighter entries occupy one region; the selected fighter is presented in a large, high-quality viewport where the visitor can orbit, zoom, pan, reset, and inspect every angle. The same preview machinery should accept a starbase, vehicle, weapon, structure, character, equipment item, or construction bot without learning that subject's game rules.

The viewer is a reusable presentation surface. It is not the model catalogue, an asset-authoring database, or a gameplay system.

## Responsibility placement

| Concern | Owner | Boundary |
|---|---|---|
| Subject identity, catalog, metadata, selection rules, game meaning | raWWar / consuming Experience | Supplies the selected subject and domain facts |
| Catalogue controls, filters, buttons, accessibility, focus, host input routing | GUI / host | Presents and navigates the selection surface |
| Observer-relative detail policy and Event Horizon selection | Renderer | Applies only when an actual Renderer path is integrated |
| Live 3D inspection viewport, subject transform, camera controls, lighting/material presentation, GPU execution | Visualize | Owns reusable visual preview behavior |
| Physical motion/contact | Physics | Not involved in a presentation-only turntable; authoritative when the subject is simulated |
| Narrative continuity and destination sequence | StoryBuilder | Coordinates visitor story; does not implement the viewer |

The LMPB *pattern* may be composed by an Experience, but the reusable 3D inspection kernel belongs with Visualize. Catalogue presentation belongs with GUI or the consuming Experience. Do not create a new package or public version family before the existing contracts prove insufficient.

## Required separation: subject, camera, and environment

The current Starbase 01 sample advances camera yaw during idle rotation. This causes the starfield to rotate with the subject.

The intended model has three independent transforms/roles:

1. **Environment orientation:** the celestial field remains fixed in world orientation.
2. **Subject transform:** optional automatic turntable rotation affects only the selected subject/assembly around a declared pivot.
3. **Inspection observer:** camera orientation changes only through explicit visitor/host input or an authored camera sequence.

Dragging to orbit changes the observer's line of sight; stars then move across the viewport as a natural consequence. Auto-rotation must not rotate the camera or celestial environment. Reset restores the subject transform and observer pose independently.

This should be tested as transform behavior, not merely asserted visually.

## Candidate preview contract

Start with the smallest reusable contract that describes:

- stable subject identity and source/revision;
- root assembly and stable component/part identities;
- coordinate frame, handedness, units, bounds, pivot, and default framing;
- an independent observer pose and projection;
- subject transform / optional turntable rate, independent from observer state;
- orbit, zoom/dolly, pan, fit-to-subject, reset, and cancellation behavior;
- presentation profile: background, lighting, material treatment, exposure, and optional ground/reference cues;
- resize, input ownership, and host lifecycle behavior.

A preview should be reconstructable from durable subject/scene inputs. GPU handles and transient device resources remain backend-owned caches.

The first proof should reuse existing scene and observer contracts where possible. Do not introduce a universal model schema merely because the word “model” appears in the feature name.

## Suggested proof sequence

1. Fix Starbase 01 idle rotation so only the subject rotates; the camera and starfield remain fixed.
2. Extract reusable subject/camera independence into preview-session behavior.
3. Add a second differently purposed subject (a fighter or vehicle) with its own bounds and pivot.
4. Show a compact subject selector beside one large selected-subject inspection viewport. Keep the selector outside Visualize core if GUI owns that layer.
5. Test framing, pivot, camera bounds, resize, input cancellation, and subject/camera independence.
6. Capture front, side, rear, top, and three-quarter inspection views.
7. State explicitly whether each sample is a static authored preview, a Renderer-selected frame, or a Physics-driven subject.

## raWWar use

raWWar can supply a fighter catalogue and selection metadata when the subject assets and semantic identities are ready. Starbase 01 is the first useful existing fixture; a fighter/vehicle is the second proof that the abstraction is not secretly a starbase viewer.

The current raWWar data already contains ten vehicle definitions joined to ten chassis definitions. The candidate second subject is `vehicle.starfighter_mk1` (Vanguard Starfighter), whose `chassis.starfighter_01` record declares a 14 × 9.5 × 4.2 m envelope in `data/vehicle-chassis.json`. The new executable contract check requires every vehicle's nested chassis identity, canonical chassis reference, environment, and positive finite dimensions to agree. These are authored simulation envelopes, not renderable geometry or a real-world engineering claim.

**Important presentation gap:** the catalogue does not yet declare a renderer coordinate frame, axis orientation, assembly pivot, or source mesh for each vehicle. The dimensions are useful candidate framing inputs only; they must not be used to invent a pivot or silently establish a shared world frame. The starfighter becomes a valid second preview fixture only after its geometry and those presentation semantics are authored and verified.

The visitor-facing Pages journey can later introduce the viewer as an in-world hangar or fleet-selection inspection station. The selector's narrative and diegetic framing belong to raWWar/StoryBuilder; the live 3D preview behavior remains Visualize-owned.

## Evidence boundary

The current Starbase sample is an authored procedural presentation exhibit with a host observer API and bounded camera walkabout. It is not yet a live raWWar world snapshot, a Renderer-selected frame, authoritative Physics state, or a persistent simulation. The LMPB proposal does not change those claims.

## Acceptance

At least two distinct subjects use the same reusable preview surface; each receives correct bounds/pivot framing; orbit/zoom/pan and reset work; optional turntable rotation affects only the subject; the celestial environment stays fixed unless the observer changes orientation; and tests/documentation identify the exact rendering and integration paths exercised.
