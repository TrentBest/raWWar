# Request from raWWar — MyVR Embodied Interaction and Shared World Controls

**Requesting project:** TrentBest/raWWar  
**Receiving repository:** TrentBest/MyVR (and the owning FSM_UserIO / interaction domains where applicable)  
**Status:** Consumer requirement recorded; not an accepted cross-repository contract  
**Scope:** Preserve one raWWar world and one semantic physical-interaction model across desktop and immersive VR manifestations.

## Experience requirement

raWWar is always first-person and immersive, but it is not VR-only. AnyApp is the primary desktop host and heavy-processing companion. MyVR is the intended immersive client path. The world, rules, soldier identity, physical objects, and authoritative consequences remain the same.

An arcade cabinet provides a concrete example. The player does not click an abstract UI button to move a joystick. The player's avatar hand reaches the control, establishes contact and grip, then moves the stick relative to its initial grip frame. The stick animates and reports bounded analog movement. The other hand contacts and depresses a physical button. Release, obstruction, loss of tracking, invalid reach, and mechanical limits must have explicit behavior.

The same principle applies to cockpit controls, station interfaces, engineering tools, and other diegetic objects.

## Requested boundary

- MyVR presents the immersive view and acquires device-local tracking/input.
- Device-specific tracking is translated into semantic player intent through the accepted input boundary.
- The host/world resolves contact, permissions, grip, mechanical constraints, and authoritative state transitions.
- MyVR does not independently simulate a second copy of the authoritative raWWar world.
- Desktop and VR actions should be semantically equivalent where the underlying task is supported, even when the physical input differs.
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
