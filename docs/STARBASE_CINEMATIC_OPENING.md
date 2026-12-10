# Starbase 01 cinematic-to-first-person opening

**Status:** Candidate experience specification with an executable raWWar-owned observer-handoff gate; host/render integration remains unimplemented  
**Owner:** raWWar owns the authored opening, Starbase 01 identity, player spawn, and Experience transitions  
**Rendering boundary:** Visualize owns 3D GPU execution; Renderer owns observer-relative representation and frame policy; Physics owns authoritative physical state  
**Narrative coordination:** StoryBuilder owns the authored story/build record and continuity model; no runtime integration is claimed

## Executable domain handoff gate

`StarbaseArrivalSequence` in [the raWWar domain source](../src/raWWar/Places/StarbaseArrivalSequence.cs) now implements the transition lifecycle independently of any rendering backend. Its immutable phases are `Cinematic`, `BlinkClosing`, `BlinkOpening`, `FirstPerson`, and `Failed`. The host must provide explicit handoff evidence before the active observer can change.

The handoff gate requires all of the following:

- the view is fully occluded and the target scene is ready;
- world identity, exact world revision, coordinate-frame identity, both observer identities, and player spawn identity match the sequence;
- the player observer pose is valid; and
- no pending input remains to leak across the observer switch.

A rejected handoff leaves the cinematic observer active and the transition closed. A successful handoff selects the player observer but keeps input disabled until the reveal completes. A transition failure retains the last valid observer, keeps the view closed, and preserves a diagnostic reason.

`StarbaseArrivalSequenceChecks` exercises success, phase ordering, every handoff rejection reason, one-shot behavior, input gating, and safe failure. This is **domain transition logic only**: it does not calculate camera matrices, supply a coordinate convention, render an eyelid, create the spawn pose, move an actor, execute Physics, or connect a live Renderer/Visualize frame. The candidate Starbase 01 coordinate frame remains explicitly unresolved at the raWWar world level.

## The promise

Open on a planet that fills the display. Starbase 01 hangs in orbit as a small but legible engineered presence. The camera approaches, the station turns to reveal its hangar, and the view closes on the player standing beside the assigned shuttle. At the last safe instant, the player blinks. The camera handoff occurs while the screen is closed. The eyes open from the player's first-person position in the hangar.

The intended result is one continuous arrival—not a cinematic video followed by an unrelated game scene.

This is a candidate production direction, not a claim that the complete sequence currently runs. The existing Starbase 01 WebGPU exterior is a standalone procedural survey; the raWWar hangar/cabin remain CSS-based interaction prototypes. The sequence becomes implementable as a true 3D handoff only after the scene, observer, player spawn, and interaction state are connected through the owning platform contracts.

## Shot and handoff sequence

| Beat | Camera / scene action | Required continuity |
|---|---|---|
| 01 — Planet | Establish the planet as the dominant visual mass. Starbase 01 is visible against orbital light, with enough scale cues to communicate distance. | Planet, station, light source, and orbital frame belong to one authored scene state. |
| 02 — Approach | Move the cinematic observer toward the station. Rotate the station to bring the hangar-facing side into view; avoid an arbitrary spin that breaks orbital or structural logic. | Station identity and transform remain stable. Camera movement is a presentation observer, not station motion. |
| 03 — Hangar reveal | Frame the hangar entrance and follow a defined approach corridor. Use lights, traffic markings, and scale references to guide the eye. | The selected hangar is the same stable world entity that the player will inhabit. |
| 04 — Player resolve | Move toward a designated arrival marker and resolve the exact player eye pose: world position, orientation, and camera projection. | Spawn pose is authored once and consumed by both the cinematic target and first-person observer. |
| 05 — Blink | Close the image like an eyelid before the camera intersects opaque geometry or exposes near-plane clipping. | No visible teleport, geometry clipping, or unexplained change in exposure. |
| 06 — Observer handoff | While fully occluded, switch from cinematic observer to player observer. Align position, orientation, projection, and relevant camera settings. | Both observers reference the same world revision and coordinate frame; no second station or duplicate player is created. |
| 07 — Eyes open | Reopen from first person. The shuttle is immediately recognizable and in the expected position. Fade in spatial audio and ambient station life. | First-person controls become active only after the handoff is complete. |

## The blink is a camera cut hidden by an eyelid

Do not fly a perspective camera through the hangar wall and rely on clipping planes to conceal the transition. That creates fragile results as station geometry, camera FOV, and display aspect ratio change.

Instead:

1. Animate an authored eyelid mask from open to fully closed. A radial iris/eyelid shape is preferred over a generic black fade, but the effect must remain readable and comfortable.
2. At full occlusion, capture/commit the final cinematic observer state and apply the first-person observer state.
3. Verify that the player observer uses the exact authored spawn transform and the same scene/world revision.
4. Reset first-person mouse/controller input accumulation so the first frame cannot jump.
5. Reopen the eyelids with a short ease. Only then enable movement and interaction.

The blink can conceal a camera cut, but it must not conceal a world reset. The station, shuttle, hangar, player identity, and persistent world state remain the same.

## Required contracts

- **Stable world identity:** station, hangar, berth, shuttle, player, and arrival marker each have stable IDs. Names and presentation labels are not identity.
- **Coordinate contract:** use the agreed scene coordinate frame and explicit units. Do not assume the current Starbase sample frame is automatically the raWWar/Physics frame; reconcile it before integration.
- **Observer state:** position, orientation, projection/FOV, viewport, near/far policy, and observer identity are explicit and validated.
- **World revision:** cinematic and first-person observers resolve against the same scene revision. If streaming or scene assembly is introduced, the handoff waits for the target revision to be ready.
- **Camera ownership:** Renderer selects observer-relative representations; Visualize executes the frame. The raWWar experience does not implement a second renderer.
- **Player ownership:** raWWar owns player spawn and Experience phase; Physics owns authoritative movement/contact when connected. The current CSS prototype is presentation locomotion, not authoritative physics.
- **Audio continuity:** station ambience is spatially located in the same world; the transition must not restart the world audio bed or duplicate sound sources.
- **Input lifecycle:** cinematic input, first-person look, movement, and interaction are distinct phases. No held key or accumulated pointer delta leaks across the handoff.

## Experience state machine

Candidate phases:

- `cinematic.planetary-establishing`
- `cinematic.station-approach`
- `cinematic.hangar-alignment`
- `transition.blink-closing`
- `transition.observer-handoff`
- `transition.blink-opening`
- `player.hangar-first-person`

The handoff is permitted only when the target scene revision is ready, the player spawn is resolved, both observer transforms validate, and the screen is fully occluded. A failed precondition must fail safely: keep the eyelids closed, restore the last valid observer, and surface a diagnosable transition failure rather than exposing an invalid camera.

## Visual and sound direction

- Planet: strong terminator, readable cloud/terrain structure, restrained atmospheric limb, and scale cues. The planet should dominate without becoming an overexposed flat disc.
- Station: recognizable silhouette first; functional hangar geometry and navigation lighting become clearer during approach.
- Approach: slow, deliberate acceleration and deceleration. The hangar should grow in frame for a reason; avoid an arbitrary camera zoom that does not correspond to observer movement.
- Hangar: practical lighting, readable floor plane, service gantries, doors, markings, beacon rhythm, and the shuttle as a strong visual anchor.
- Sound: begin with distant orbital/ship ambience, gain station structure and traffic cues during approach, then resolve to localized hangar ambience after the blink. Avoid a sudden audio restart.
- First frame: place the shuttle where the player's eye naturally lands, but preserve freedom to look elsewhere. The opening should invite exploration, not lock the player into a forced tutorial.

## Acceptance tests

1. The station and hangar IDs are identical before and after handoff.
2. The cinematic target transform and first-person spawn transform agree within an explicit numeric tolerance.
3. The handoff occurs only at full occlusion.
4. No frame renders with the cinematic camera inside opaque station geometry.
5. The first-person camera has no orientation jump from stale pointer/controller input.
6. The shuttle remains at the same world transform and is visible from the expected first-person pose.
7. The world revision, player identity, and audio scene are not recreated during the handoff.
8. Reduced-motion and skip-opening paths reach the same valid first-person state.
9. Invalid/missing scene or spawn data fails closed and emits a diagnosable result.
10. The sequence is repeatable at multiple viewport sizes and aspect ratios.

## Delivery sequence

1. **Previsualize the shot:** use the standalone WebGPU Starbase 01 sample to refine station silhouette, hangar orientation, and a camera path. This remains a visual study until connected to raWWar world data.
2. **Author the world target:** define stable Starbase 01 / hangar / shuttle / player arrival identities and a single spawn transform in raWWar.
3. **Connect the real observer path:** reconcile coordinate frames and route the authored world and observer state through Renderer into Visualize.
4. **Implement the handoff:** build the blink state machine and tests against the real 3D scene; do not substitute a video or CSS fake for the live first-person world.
5. **Replace the prototype interior:** only when the real 3D hangar supports the same movement, interaction, and accessibility requirements as the current playable prototype.
6. **Compose the story:** coordinate the opening's authored facts, voice, station identity, and continuity with StoryBuilder. StoryBuilder's current development README documents canonical place records, scenes assigned to place IDs, ordered Stage action/reaction/dialogue/pose beats, manuscript passages with beat/event provenance, campaign participant choices, and visual-asset/page-composition workflows. These are useful authoring and continuity capabilities for this opening; a raWWar-to-StoryBuilder runtime cinematic/observer integration is not yet implemented.

## Current evidence and boundaries

- [Visualize Starbase 01 WebGPU exterior](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/tree/development/samples/Starbase01/WebGpuRunner) — real standalone WebGPU procedural exterior; no raWWar world snapshot or live Renderer frame.
- [Starbase 3D implementation plan](STARBASE_3D_IMPLEMENTATION_PLAN.md) — staged platform integration and quality gates.
- [Station-to-surface experience](STATION_TO_SURFACE_EXPERIENCE.md) — existing hangar, Shuttle 07, cabin, pilot-seat, and descent interaction slice.
- [StoryBuilder](https://github.com/TrentBest/StoryBuilder) — authored experience/story continuity workbench; current README documents Core persistence but not runtime integration.

No claim is made here that the planet-to-hangar cinematic, blink handoff, walkable 3D station, or live Physics/Renderer integration is already implemented.
