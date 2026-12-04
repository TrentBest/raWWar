# raWWar: shuttle planetary arrival experience

**Status:** browser Pages Experience deployed; Physics/Renderer/Visualize integration remains staged  
**Branch:** `development`

## The moment

The visitor enters directly into the shuttle cockpit in orbit. The current Pages build is the first public raWWar Experience: a continuous, scripted arrival exercise with the autopilot initially engaged and manual control available at any time. The planet occupies a growing portion of the canopy as the craft descends. The player crosses the atmospheric boundary, flies above cloud and terrain, sees a city resolve beneath them, aligns with a massive spaceport, and lands. The browser sequence is continuous: one craft, one world, and one camera attached to the pilot station. Its current flight model is a scripted training exercise; an authoritative Physics-backed simulation remains a separate integration target.

This is the first presentation target for proving that the Workshop can create a world that feels inhabitable rather than a collection of disconnected demos.

## Vehicle identity

The browser Experience currently presents a generic shuttle with four independently controlled thrusters. That presentation does not finalize the vehicle's canonical identity or certify a flight-capable vehicle model. The separate `Starfighter` catalogue entry remains a Candidate; do not silently equate it with this shuttle. The exact craft configuration, propulsion model, cockpit dimensions, landing gear, and spaceport compatibility must be authored and validated as the vehicle work advances.

The shuttle must have its own silhouette, cockpit architecture, controls, systems, and identity; external craft references are mood references only.

## Experience ownership

- raWWar owns the craft identity, pilot career/qualification, mission, city, spaceport, and what the landing means.
- Physics owns authoritative vehicle motion, gravity, atmosphere, aerodynamic loads, contact and landing dynamics.
- Environment/content owns terrain, clouds, city and spaceport source data.
- Renderer selects observer-relative representations, visibility, refresh cadence and computational work.
- Visualize turns selected scene data into a real-time presentation through a verified backend.
- GUI/host owns cockpit interaction, HUD, window/surface lifecycle, accessibility and input routing.

No visual system may become the authority for vehicle movement or collision.

## Experience beats

1. **Seat and prepare:** pilot enters the cockpit; pilot-station preconditions govern whether controls become available.
2. **Orbital reveal:** planet limb, night/day boundary, star lighting and atmospheric glow establish scale.
3. **Entry:** atmosphere and vehicle state evolve through Physics; heat/load instruments and exterior effects consume those observations.
4. **Cloud break:** terrain and weather become visible through a continuous camera and coordinate frame.
5. **City reveal:** large-scale districts and landmarks resolve without popping or teleporting.
6. **Spaceport approach:** approach lights, runway/pad geometry, towers and traffic become legible and receive interaction-critical representation priority.
7. **Landing:** gear, vehicle contact, ground support and deceleration resolve through authoritative mechanics. A landing animation alone is not a landing simulation.
8. **Arrival:** the craft remains in the world; the pilot can disembark into the same spaceport environment.

## Cinematic quality requirements

- panoramic canopy with restrained structural framing;
- physically coherent perspective and parallax;
- visible planet curvature and atmospheric depth;
- cloud layers with volume/depth cues;
- terrain relief and city scale;
- a spaceport that reads as enormous before it reads as detailed;
- cockpit lighting and instruments legible without overwhelming the view;
- smooth, causal transitions driven by the craft's actual trajectory;
- audio/rumble/haptic channels may reinforce events when their sources are defined.

## Truth and evidence

The existing browser cockpit is an authored SVG training scene with scripted stage transitions. Its controls and effects are not yet an authoritative six-degree-of-freedom vehicle simulation. The existing Starfighter entry is a candidate design, not a finished craft. This experience document defines the target; it does not claim the target is already implemented.

The first vertical slice must separately demonstrate:
- vehicle state and trajectory from Physics;
- pilot eye transform derived from the vehicle and station;
- Renderer-selected scene representation;
- Visualize real-time 3D pixels on a verified host surface;
- landing contact and support from Physics;
- visual QA on the actual target hardware.

## The standard

Do not settle for a cockpit that merely looks like a cockpit. The player should believe the planet is a place they can reach, the city is a place they can fly over, and the spaceport is a place they can land. Every impressive image must remain connected to a world that actually exists in the simulation.
