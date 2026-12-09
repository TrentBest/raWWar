# raWWar — First-Person Reality and Platform Contract

**Status:** Experience-owned target contract; desktop Pointer Lock implementation is present, while production 3D, tracked MyVR embodiment, and cross-platform host integration remain open.  
**Owner:** raWWar owns the player's role, body meaning, spawn, interaction semantics, and world continuity. Workshop repositories own reusable input, physical simulation, rendering policy, GPU presentation, and hosting.

## The target

raWWar is an FPS immersive RTS. The player is not a floating camera looking at a strategy board: the player inhabits a person in the war. The world remains the same world when the player looks through a visor, walks through a hangar, uses a vehicle, consults a command table, or views the strategic consequences of an order.

The intended embodiment baseline is **MyVR**. Tracked hands, head, body, and supported controllers should make physical manipulation the natural interaction model. Desktop FPS is a first-class manifestation of the same Experience: keyboard/mouse input drives the same semantic actions and a visible/simulated body rig. It is not a separate game with different rules.

A browser or console browser is a conditional additional manifestation, not a guaranteed platform promise. It may participate when its actual runtime exposes the graphics, input, memory, and performance capabilities required by the selected Experience profile.

## One world, multiple observers and input sources

The same authoritative world, stable entity identities, actor identity, action vocabulary, and consequence history must survive across manifestations.

```text
raWWar world + actor + rules + object identities
                    |
            authoritative host
                    |
      +-------------+----------------+
      |             |                |
   MyVR rig     Desktop FPS      Browser / console
 tracked body   keyboard/mouse   capability-tested
      |             |                |
      +-------------+----------------+
                    |
           semantic UserIO intents
                    |
       policy / reach / collision / action
                    |
          authoritative world change
                    |
          immutable scene snapshot
                    |
       Renderer representation policy
                    |
          Visualize GPU presentation
```

The diagram describes the intended boundary, not an already completed end-to-end runtime. An input adapter reports what the player attempted. It does not grant authority, teleport an actor, bypass a mechanism, or commit a world change.

## Manifestation capability profiles

| Manifestation | Intended input and embodiment | Graphics requirement | Status |
|---|---|---|---|
| MyVR | Head pose, tracked hands, supported controllers, and body tracking when available; physical reach and contact | MyVR-supported immersive presentation and the connected Workshop rendering path | Primary target; live raWWar bridge not implemented |
| Desktop host | WASD, mouse-look, contextual interaction; optional supported gamepad; visible/synthesized body and hand motion | Host-supported real-time 3D backend | First-class target; current Pages locomotion is a CSS prototype |
| Browser | Keyboard, pointer, touch, or standard Gamepad API only when detected and tested | WebGPU for the intended high-fidelity browser path; a lower-fidelity fallback must be labeled | Conditional capability profile |
| Console browser | Only the browser-exposed capabilities actually available on that device | WebGPU adapter/device and workload must be verified on the physical console | Not promised or validated for PlayStation or any other console |

**WebGPU is a rendering capability, not a complete platform certification.** It does not imply Gamepad API support, pointer lock, WebXR, sufficient memory, acceptable thermal behavior, or a usable browser security model. Conversely, controller input does not require WebGPU. Detect and test each capability independently.

Do not advertise PlayStation or other console support based only on a browser engine name or desktop emulation. A platform becomes supported only after a real device/browser matrix has verified session startup, graphics limits, input mapping, storage/network policy, performance, and recovery behavior.

## Embodied player model

The player observer must be derived from the actor's world-space body/rig state, not maintained as an unrelated camera that can drift away from the person.

The Experience-owned actor description must ultimately provide or reference:

- stable actor and rig identity;
- root/world transform and declared coordinate frame;
- head/eye transform and projection requirements;
- hand transforms and interaction capability;
- body dimensions and collision/interaction volumes;
- locomotion intent, achieved motion, and relevant physical state;
- equipment, carried objects, and attachment relationships;
- current action/Gesture and its preconditions, progress, and outcome.

MyVR supplies tracked observations. Desktop synthesizes a corresponding rig trajectory from semantic input and the same Gesture procedures. Neither source bypasses the host's reach, balance, collision, access, interlock, or action validation.

A first-person camera is the observer's eyes. It is not a substitute for the body. Hands, tools, weapons, equipment, shadows, contact, and body-relative sound should agree with the same actor state.

## Desktop FPS input

The browser UserIO adapter now requests Pointer Lock after the player clicks the first-person scene. While captured, relative mouse movement emits `player.look` observations without running the cursor into the viewport edge. Escape releases browser capture. If Pointer Lock is unavailable or denied, click-and-drag remains a fallback.

WASD continues to emit movement start/stop intents. Focus loss, page hiding, and mode changes stop held movement and release look capture. The scene may respond to those intents for a bounded presentation prototype, but production movement must be advanced by the authoritative host and physical/navigation contracts.

The next desktop input stages are:

1. expose clear capture/release guidance and sensitivity/accessibility settings;
2. add a capability-detected gamepad mapping to the same semantic intents;
3. synthesize visible hands/body through the shared Gesture/pose path;
4. connect movement to authoritative actor state, navigation, collision, and contact;
5. use the same object IDs and action outcomes as MyVR.

No desktop-only shortcut may silently become the authoritative rule.

## High-definition reality pipeline

The intended presentation path is:

1. **Experience world:** raWWar supplies stable station, terrain, vehicle, actor, equipment, and interaction identities plus authored/static state.
2. **Physical state:** Physics supplies supported motion, contact, and environmental observations. Unsupported physical behavior remains explicitly simplified or illustrative.
3. **Observer context:** the host supplies the actor's eye pose, projection, viewport, coordinate frame, simulation time/revision, and observer identity.
4. **Renderer:** selects observer-relative representations and computational detail. Near-field soldiers and manipulable objects retain detail; distant populations may use cheaper representations without losing identity.
5. **Visualize:** consumes the owning backend-neutral presentation contracts and executes the GPU work. WebGPU is a browser backend option, not a raWWar-owned renderer.
6. **Audio and feedback:** spatial audio, haptics, physical indicators, and diegetic displays resolve against the same world and actor state.

The existing Visualize Starbase 01 WebGPU exterior and Soldier Field WebGPU lab are real standalone 3D proofs. They are not yet a live raWWar scene snapshot flowing through the complete Renderer-to-Visualize path. The CSS hangar and cabin remain useful interaction prototypes, not high-definition 3D evidence.

## Acceptance gates for an immersive slice

A vertical slice is not considered high-definition reality until it demonstrates all of the following:

- [ ] A real 3D hangar with connected geometry, depth, materials, lighting, and a coherent world scale.
- [ ] An actual observer camera whose transform is derived from the player actor's head/eye pose.
- [ ] A visible or otherwise embodied player rig with hands, equipment, and contact relationships.
- [ ] Movement constrained by walkable geometry, collision, and supported physical/navigation rules; no fake parallax or teleport presented as locomotion.
- [ ] Stable station, hangar, shuttle, player, and interactable IDs across observer and scene transitions.
- [ ] The same semantic interaction produces the same authoritative result from desktop and MyVR.
- [ ] Physical controls respect reach, object condition, power, access, interlocks, and recorded outcomes.
- [ ] The scene is connected through the owning Renderer and Visualize contracts; raWWar does not duplicate their engines or DTOs.
- [ ] Browser WebGPU and controller/XR capabilities are independently detected, with a clear unsupported-device path.
- [ ] Performance and visual evidence identify device, browser/runtime, adapter/backend, scene workload, measurement method, and limitations.

## Current implementation evidence

- `site/userio.js` emits semantic movement, look, navigation, and interaction intents. Desktop FPS mouse-look now supports Pointer Lock with drag fallback.
- `site/hangar.js` and `site/ship-interior.js` apply bounded CSS scene transforms in response to movement/look intents. These are presentation-only locomotion prototypes.
- `docs/STATION_TO_SURFACE_EXPERIENCE.md` records the current hangar → Shuttle 07 cabin → pilot-seat sequence and its limitations.
- `docs/RENDERER_VISUALIZE_PHYSICS_INTEGRATION.md` records the shared scene/observer integration requirements and the existing standalone WebGPU evidence.
- MyVR has no verified live raWWar input bridge yet. A proposed `submitVR` seam is not an existing MyVR SDK contract.

## Ownership and next work

- **raWWar:** player/actor meaning, rig requirements, world identities, spawn, interactions, and Experience transitions.
- **FSM_UserIO:** semantic input carrier; device adapters remain outside its domain vocabulary.
- **MyVR:** VR device/session manifestation and tracked input lifecycle.
- **Gestures:** reusable embodied movement and interaction procedures.
- **Physics:** authoritative supported motion, contact, and physical observations.
- **Renderer:** observer-relative representation and workload policy.
- **Visualize:** GPU resources, shaders, backend execution, and presentation.
- **AnyApp / host:** composition, lifecycle, authoritative execution, and platform capability discovery.
- **StoryBuilder:** authored narrative continuity and cinematic/page story structure; it does not own runtime camera, physics, or input implementation.

Next implementation priority is a real observer-driven 3D hangar vertical slice through the existing owners' contracts, beginning with one authored world snapshot, one player observer, one docked shuttle, and one interactable airlock. Keep the current CSS prototype as a fallback until the 3D path can replace it without losing the working interaction journey.
