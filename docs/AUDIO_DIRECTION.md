# raWWar — Audio Direction

**Status:** Initial direction; subject to refinement.  
**Owner:** raWWar audio direction, coordinated with Experience design.  
**Audience:** Audio designers, sound artists, narrative designers, and engineers implementing audio presentation.  
**Evidence rule:** The browser pilot now contains a bounded procedural interior-sound prototype. This is not yet a reusable audio runtime, production asset library, positional/occlusion system, or accessibility mixing pipeline.

## Audio philosophy
Audio should make the world feel occupied before the player understands why.

Mechanical sound, footsteps, doors, voices, alarms, weather, machinery, vehicles, and distant activity should form a coherent environmental system.

## Diegetic priority
Where practical, information should arrive through sounds that belong to the world.

Examples:
- approaching soldiers;
- air-tight doors;
- aircraft preparation;
- machinery;
- construction;
- laboratory equipment;
- military formations;
- announcements;
- distant activity.

## Ambient life
Audio should reinforce that people continue working and talking outside the player's immediate task.

Background conversations should contain both story-relevant and mundane material.

## Music
Music direction remains open.

Music should support the experience without replacing environmental storytelling.

## Audio systems to define
- positional audio;
- occlusion;
- reverb/space;
- radio/communications;
- voice prioritization;
- ambient dialogue selection;
- alarms;
- procedural machinery;
- music states;
- accessibility;
- mixing rules.

## Browser pilot prototype

The raWWar Pages pilot now synthesizes a first interior sound bed after the visitor boards the shuttle. It uses the browser Web Audio API and does not depend on external sample files.

Current layers:

- low engine fundamental and harmonic;
- filtered cabin airflow;
- low structural rumble;
- short synthesized control/servo cues for boarding and autopilot interaction;
- a low impact cue when the training scenario records a crash.

The continuous layers respond to the current training scenario speed and descent progress. They are deliberately restrained so the cockpit sounds occupied and mechanically active without drowning out ATC or flight-computer speech. Interior SFX has its own on/off control, separate from voice callouts.

This is a presentation prototype, not a physical acoustic simulation. The current layers are synthesized placeholders; they do not yet represent a specific engine design, measured vibration, pressure field, component placement, positional propagation, occlusion, or cabin impulse response.

### Next audio work

1. Add authored source recordings and layered vehicle-specific machinery.
2. Separate engine, propulsion, life support, airframe, avionics, control actuators, and environmental exposure into independent buses.
3. Add spatial placement, occlusion, cabin reverb, and exterior-to-interior filtering.
4. Drive sound from authoritative vehicle/Physics observations rather than presentation heuristics.
5. Define ATC/radio ducking, accessibility controls, device output behavior, and mix priorities.
