# raWWar — UX and Interaction Design

**Status:** Initial direction; desktop/VR semantic parity and physical-control resolution are not yet implemented as a complete pipeline.  
**Owner:** raWWar Experience design.  
**Audience:** Interaction designers, content authors, and engineers defining player-facing procedures.  
**Evidence rule:** Interaction sequences are conceptual unless a runnable example and its tests are linked.

## Interaction philosophy
The player should interact with systems as a person inside the world.

The preferred interaction model is physical, contextual, and diegetic.

## Guidance
The world can provide subtle guidance without turning every action into an explicit tutorial.

A control that needs attention may visually or behaviorally invite interaction. A procedure can expose its next expected action through contextual state rather than a detached checklist.

## Information hierarchy
Information should be available at the level appropriate to the player's role.

A commander may need staffing numbers and readiness targets.

A soldier may need to know where they are assigned, what qualification is required, and what task they should perform next.

The underlying information can be related without presenting identical interfaces to every role.

## Menus
Abstract menus should be minimized where a physical interaction makes more sense.

Some management and configuration interfaces may still be necessary, but they should be justified by the role and context.

## Accessibility
Accessibility requirements remain to be defined and should not be treated as incompatible with diegetic immersion.

## Open interaction questions
- exact input model;
- desktop interaction conventions;
- future VR interaction conventions;
- diegetic versus abstract exceptions;
- accessibility modes;
- communication interfaces;
- spectator/observer presentation.


## VR is native; desktop is the reversal

The primary experience assumes a VR player whose hands and body spatially manipulate the environment. Desktop support is derived from that same embodied interaction contract. Do not design a desktop point-and-click action first and later bolt tracked hands onto it.

The central teaching/challenge device is a **ghost performer**: a translucent avatar that demonstrates an ideal sequence of rig poses and the motion between them. The player tries to make their own avatar match the ghost in space and time. A ghost is guidance and a target for comparison; it never executes the action for the player.

A ghost performance can require one hand, both hands, feet, head, torso, or a full-body movement. The player may choose among multiple ghost techniques when a situation supports alternatives. Their choice determines the reference sequence, while actual reach, balance, collision, contact, target condition, and domain rules still determine what is possible.

Examples include reproducing a right-leg kick, a left evasive roll, or a forward head strike during combat; and selecting a climbing route across a precarious facade by matching successive handholds, foot placements, weight shifts, and timing. Equipment operation uses the same model: the ghost demonstrates how to physically reach and manipulate the real control.

Desktop reversal must preserve the same semantics. Keyboard/mouse/gamepad can select a technique and synthesize an avatar's movement through the Gesture pipeline, with assistive simplification where needed. It must not teleport the avatar, silently snap a hand to a control, or turn a physical performance into an instant menu command unless that is explicitly an accessibility mode with its assistance made clear.

The repository currently contains design contracts for breathing guidance, tracked VR hands, semantic action parity, and Gesture-based procedures. It does **not** yet contain a runtime ghost performer, player-vs-ghost pose comparison, selectable combat/climbing performances, tracked-hand/body input pipeline, or desktop-to-embodied-motion adapter. See GESTURES_DESIGN.md and data/embodied-interaction-and-control.json for related foundations.

## Pilot entry: station to cockpit

The visitor begins outside the shuttle, at the orbital station open boarding hatch. The cockpit and the planet below are visible through the open entrance. Boarding is an explicit physical invitation: selecting the open door enters the craft and transitions to the pilot seated forward view.

The first cockpit view establishes the departure context: the shuttle is descending from an orbiting station, with the planet below. Autopilot begins engaged, but it is a convenience and safety aid—not a lock on player agency. The pilot may disengage it and fly manually.

### Incident-aware ATC

The browser training experience retains a local hasCrashed incident flag after a catastrophic flight-envelope failure or unsafe touchdown. On a later autopilot disengagement, ATC presents an on-screen transmission:

> Space craft 07, is it wise to disengage autopilot? Especially after that last incident?

This is currently browser-local demonstration state (localStorage), not an authenticated pilot profile, durable game history, or cross-device record. The present training model recognizes a catastrophic lane departure or unsafe touchdown as a crash outcome; it does not yet run a full collision/vehicle-damage simulation. A normal manual flight and a safe autopilot disengagement remain unrestricted.


## Semantic input adapters

The browser experience now includes a source adapter for the FSM_UserIO semantic boundary. It distinguishes point-and-click, FPS keyboard movement/mouse look, and external tracked-form submissions while preserving one application-owned intent vocabulary. See [FSM_UserIO input boundary](USERIO_INPUT_ADAPTER.md) for the event contract, host responsibilities, and implementation limits.

This does not claim that a complete FPS locomotion host or MyVR tracking runtime exists yet. The current `TheSingularityWorkshop.MyVR` repository is an initial scaffold without a published tracking/input contract. raWWar therefore exposes a stable submission seam rather than inventing MyVR device APIs. Desktop and MyVR must resolve to the same world object and semantic action once the host integration is implemented.
