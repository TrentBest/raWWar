# Station-to-surface experience slice

## Starbase context

The orbital hangar in this slice is intended to become part of the reusable [Starbase World Archetype](STARBASE_WORLD_ARCHETYPE.md): a persistent installation with exterior approach, traffic and docking, internal spaces, inhabitants, services, and operating state. Shuttle 07 is a vessel assigned to that installation; boarding it does not leave the starbase world identity behind. The archetype is a candidate design contract, not evidence that a production 3D starbase is implemented.

## Opening: orbit-to-hangar handoff

The intended arrival now begins with the [Starbase 01 cinematic opening](STARBASE_CINEMATIC_OPENING.md): a planet-dominant establishing shot, approach toward the rotating station, hangar reveal, alignment to the authored player spawn, and a blink that conceals the switch from cinematic observer to first-person observer. The handoff must preserve the same station, hangar, shuttle, player identity, world revision, and coordinate frame. The blink is an occlusion window for a validated observer change—not permission to reset or duplicate the world.

This sequence is a candidate production specification, not current runtime behavior. The existing playable slice below still begins in the CSS-based hangar prototype. The 3D cinematic and walkable 3D hangar become one continuous experience only after the raWWar world target and player spawn are connected through Renderer and Visualize.

## Intended player journey

1. **Hangar arrival** — begin on foot inside a pressurized orbital hangar. The assigned shuttle is one of several craft; station structure, service gantries, runway markings, and the planetary containment aperture establish scale and place.
2. **Explore the bay** — first-person WASD movement and mouse look are translated by the browser FSM_UserIO adapter into semantic movement/look intents. The scene applies bounded presentation locomotion. The shuttle's boarding action is unavailable until the player is near the airlock.
3. **Board the shuttle** — the semantic action world.interact(station.shuttle-07.airlock, board) changes the Experience phase from hangar to cabin. Boarding is not departure.
4. **Explore the cabin** — the player can move and look around the separate shuttle interior, see the forward planetary window, cabin structure, equipment banks, hatch, and pilot chair.
5. **Take the pilot's seat** — the semantic action world.interact(ship.shuttle-07.pilot-seat, sit) closes the hatch, plays the transition cue, and voices: “Autopilot engaged. Safe flight to the surface, sire.”
6. **Planetary arrival** — the existing pilot sequence and WebGL2 planetary renderer begin the descent. The existing bounded training simulation remains a prototype, not validated flight dynamics.

## Implementation boundaries

- site/userio.js is the browser source adapter. It emits semantic intent envelopes and does not authorize world actions.
- site/hangar.js and site/ship-interior.js are scene adapters. They consume movement/look intents and apply bounded first-person presentation movement; they are not authoritative physics, collision, navigation, or persistent actor state.
- site/app.js owns the Experience phase transitions and stable object identity checks.
- The .NET deterministic navigation contracts remain separate until a real .NET/AnyApp host connects world coordinates, navigation cells, actor state, and movement advancement.
- MyVR is not claimed to be connected. Its tracked input must eventually publish the same semantic object/action identities.
- The hangar containment field and atmospheric effects are presentation effects. A later physics/rendering integration must derive pressure, field behavior, particles, lighting, and atmospheric scattering from explicit simulation inputs rather than treating the current CSS scene as physical evidence.
- The cross-repository ownership and scene snapshot contract is defined in [Renderer / Visualize / Physics integration](RENDERER_VISUALIZE_PHYSICS_INTEGRATION.md). That document is the handoff boundary for replacing the CSS prototype with a real host-backed 3D scene without duplicating responsibilities.

## Visual quality roadmap

1. Replace the CSS perspective prototype geometry with Renderer-owned 3D scene assets and camera transforms.
2. Use a single scene coordinate system and real scale for station, vessels, walkable floor, collision, and actor movement.
3. Add GPU particle systems for dust, service sparks, engine exhaust, force-field motes, and atmospheric particulates with deterministic seeds where reproducibility matters.
4. Connect the force-field visuals to a physical boundary/pressure model and show meaningful failure or maintenance states.
5. Reuse the planetary renderer for atmospheric scattering, cloud layers, terrain, city approach, and landing illumination.
6. Add first-person body/hands, interaction reach, object state, and authoritative action history.
7. Keep the cockpit, hangar, cabin, and planet in one continuous Experience state model; transitions should not imply a new unrelated demo.

## Current status

The hangar and cabin are now separate navigable first-person scenes. The assigned shuttle requires proximity before boarding; the pilot seat requires walking forward through the cabin. The hatch closes and the departure line is spoken before the existing descent sequence begins.

This is a first playable interaction slice, not yet the intended high-fidelity 3D station, physically validated atmosphere, or production flight model.
