# Request from raWWar — MyVR Embodied Interaction and Shared World Controls

**Requesting project:** TrentBest/raWWar  
**Receiving repository:** TrentBest/MyVR (and the owning FSM_UserIO / interaction domains where applicable)  
**Status:** Consumer requirement recorded; not an accepted cross-repository contract  
**Scope:** Preserve one raWWar world and one semantic physical-interaction model across desktop and immersive VR manifestations.

## Experience requirement

raWWar is an FPS immersive RTS, and **MyVR is the intended primary embodied manifestation**: tracked head, hands, and supported body/controller capabilities should make physical presence and manipulation the natural baseline. AnyApp is the desktop host and local compute companion. Desktop FPS is a first-class reversal of the same embodied semantics, not a separate ruleset. Browser and console-browser manifestations are optional capability profiles, not promised platforms; WebGPU, Gamepad, pointer-lock, XR, memory, and performance support must be detected and validated independently. The world, rules, soldier identity, physical objects, and authoritative consequences remain the same.

An arcade cabinet provides a concrete example. The player does not click an abstract UI button to move a joystick. The player's avatar hand reaches the control, establishes contact and grip, then moves the stick relative to its initial grip frame. The stick animates and reports bounded analog movement. The other hand contacts and depresses a physical button. Release, obstruction, loss of tracking, invalid reach, and mechanical limits must have explicit behavior.

The same principle applies to cockpit controls, station interfaces, engineering tools, and other diegetic objects.

## Requested boundary

- MyVR presents the immersive view and acquires device-local tracking/input.
- Device-specific tracking is translated into semantic player intent through the accepted input boundary.
- The host/world resolves contact, permissions, grip, mechanical constraints, and authoritative state transitions.
- MyVR does not independently simulate a second copy of the authoritative raWWar world.
- Desktop and VR actions should be semantically equivalent where the underlying task is supported, even when the physical input differs. Desktop should synthesize the corresponding visible body/hand Gesture rather than teleporting the actor or bypassing physical procedures, except for explicitly declared accessibility assistance.
- A desktop FPS view should use an observer derived from the actor's head/eye pose. Mouse capture, keyboard movement, controller input, and accessibility bindings are source adapters, not alternate world rules.
- Browser/console support is conditional on real-device capability and performance validation. WebGPU alone does not establish gamepad, XR, input-capture, or acceptable runtime support.
- If tracking or device capability is unavailable, the interaction must have an explicit fallback rather than silently fabricating hand contact.

## Questions for the receiving owner

1. What is the current supported MyVR-to-host input and world-state contract?
2. Which component owns tracked hand identity, pose validity, confidence, and loss-of-tracking behavior?
3. How are hand contact and grip represented without binding the domain to a specific headset vendor?
4. How does the client receive authoritative control pose/state for visual feedback while the host validates the action?
5. What desktop fallback maps to the same semantic grip, analog movement, button press, and release actions?
6. What latency, prediction, correction, and accessibility contracts apply?

## Acceptance evidence

A small shared control test should show the same world-owned joystick and button operated from desktop and MyVR input, with host-authoritative validation, visible physical feedback, explicit loss-of-tracking behavior, and source-backed tests. Evidence must identify exact revisions and must not be generalized into a claim that the complete raWWar Experience is playable.

This request records raWWar's consumer need only. It does not authorize edits, branches, issues, or releases in MyVR or any other repository.


## Related raWWar implementation contract

See [First-Person Reality and Platform Contract](../FIRST_PERSON_REALITY_AND_PLATFORM_CONTRACT.md) for the manifestation capability profiles, embodied actor/observer requirements, desktop Pointer Lock behavior, rendering pipeline, and acceptance gates. See [FSM_UserIO input boundary](../USERIO_INPUT_ADAPTER.md) for the current semantic event shape and browser adapter implementation. The current Pages FPS scenes remain CSS locomotion prototypes; no production 3D player rig or live MyVR bridge is claimed.
