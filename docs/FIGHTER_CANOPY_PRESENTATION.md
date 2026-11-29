# Fighter canopy presentation direction

**Status:** first visual presentation pass committed on `development`; full 3D scene integration remains future work.

## Experience target

The pilot should feel seated inside an original raWWar spacecraft with a broad forward canopy, visible cockpit structure at the edges, a readable flight HUD, and the world occupying the dominant field of view. The X-wing reference is a design-language cue (fighter cockpit, forward sightline, purposeful instrument framing), not a request to reproduce another franchise's ship or cockpit.

The first pass:
- Promotes the forward window to a broad, curved canopy presentation.
- Adds restrained canopy edge structure, glass reflections/vignetting, a central flight sight, and corner framing.
- Gives the outside scene more of the available vertical composition while retaining the integrated control board below.
- Preserves responsive two-bank controls and the central attitude/plan cluster.
- Keeps the overlay pointer-transparent so controls and accessibility remain usable.

## Visual quality versus simulation truth

The current raWWar browser pilot is still a deterministic visitor-facing training experience. Its exterior scene is an authored SVG composition with scripted stage transitions. Its heat envelope and instrument heuristics are illustrative, not live Physics output. The new canopy overlay is presentation framing; it does not imply a completed 3D cockpit or a physically rendered planet.

## Intended Workshop pipeline

The intended long-term path is:

1. **Physics / Environment:** authoritative planetary, atmosphere, vehicle, lighting, and motion state.
2. **Experience:** owns the pilot/vehicle viewpoint and the state presented to that observer.
3. **Renderer:** observer-relative representation policy, event horizons, work budgets, and renderer-neutral frame commands.
4. **Visualize:** consumes selected geometry/material/frame work and executes the available presentation backend.
5. **Host / GUI:** owns the interactive cockpit controls, panel placement, input, accessibility, and surface lifecycle.

Renderer's current presentation handoff documentation explicitly says the end-to-end observer-to-frame pipeline is not yet a single completed runtime. Visualize's architecture likewise distinguishes implemented contracts from future GPU execution. The browser SVG cockpit must not be described as proof of that integrated 3D pipeline.

## Next presentation milestones

- Replace the authored SVG landscape with a real perspective scene sourced from planetary and vehicle state.
- Establish a cockpit camera with correct world-space position, orientation, field of view, near/far behavior, and observer-relative parallax.
- Render the planet limb, atmosphere scattering, cloud layers, terrain silhouette, city massing, and spaceport approach at appropriate horizons.
- Use physically meaningful lighting and atmospheric entry loads to drive visible heating and plasma effects; visual intensity must be derived from Physics observations.
- Add cockpit frame, canopy thickness/reflections, structural occlusion, glass scratches/condensation only where supported by material/state, and subtle instrument illumination.
- Validate frame time, input latency, and motion comfort on actual desktop and VR targets.

## Quality rule

The presentation should feel cinematic because the underlying scene has scale, depth, motion, lighting, and causal continuity—not because arbitrary overlays hide missing world state.
