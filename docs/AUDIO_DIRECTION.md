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

- low engine fundamental and harmonic, routed through an engine bus;
- filtered cabin airflow, routed through a cabin-environment bus;
- low structural rumble, routed through an airframe bus;
- short synthesized control/servo cues for boarding and autopilot interaction, routed through an avionics-effects bus;
- a low impact cue when the training scenario records a crash;
- a two-tone radio keying cue routed through a separate radio bus before ATC/tower announcements.

The continuous layers respond to the current training scenario speed and descent progress. Engine fundamental and harmonic pitch, engine level, airflow filter center frequency/level, and structural rumble pitch/filter/level all move with those scenario values. They are deliberately restrained so the cockpit sounds occupied and mechanically active without drowning out ATC or flight-computer speech. Interior SFX has its own on/off control, separate from voice callouts. Disabling interior SFX fades the engine, cabin, airframe, and avionics-effects buses; the radio keying cue remains independent. Browser speech synthesis still uses the browser/operating-system voice output path and is not routed through Web Audio, so the radio bus currently carries only the synthesized keying cue—not the spoken transmission.

The buses are a mixing boundary, not evidence of a physical vehicle model. The current layers are synthesized placeholders; they do not yet represent a specific engine design, measured vibration, pressure field, component placement, positional propagation, occlusion, or cabin impulse response. Their input values remain presentation-level training variables.

### Next audio work

1. Add authored source recordings and layered vehicle-specific machinery.
2. Split propulsion, life support, cabin environment, airframe, avionics, and control actuators where their independent sound behavior is defined.
3. Route spoken ATC/radio audio through a controllable communications path when the voice pipeline supports audio routing; preserve priority/ducking and captions.
4. Add spatial placement, occlusion, cabin reverb, and exterior-to-interior filtering.
5. Drive sound from authoritative vehicle/Physics observations rather than presentation heuristics.
6. Define accessibility controls, device output behavior, and mix priorities.
