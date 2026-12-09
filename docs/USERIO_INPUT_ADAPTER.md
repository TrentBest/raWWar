# raWWar — FSM_UserIO input boundary

**Status:** Browser source adapter, first-person station-hangar and shuttle-interior locomotion, and separate semantic boarding / pilot-seat actions implemented. Authoritative navigation execution and MyVR tracking host remain integration work.  
**Authority:** `FSM_UserIO` owns the semantic carrier (`SemanticIntent(Name, ProtocolId?)`). raWWar owns its vocabulary, actor/world state, policy, and execution.

## One intent model, multiple manifestations

The same world action must be expressible through:

- FPS keyboard/mouse: WASD movement, mouse look, contextual use;
- point-and-click: click a walkable world position to request movement, or click an interactable to request its semantic action;
- MyVR: tracked hands, gaze, body pose, controller, or other supported capability;
- accessibility and future input devices.

A source adapter translates observations into a semantic intent. The host resolves target identity, reach, navigation, access, interlocks, actor performance, and world consequences. An input event is never authority and never directly mutates world truth.

## Browser adapter

`site/userio.js` exposes `window.raWWarUserIO` and dispatches `rawwar:userio-intent`.

The event detail has this shape:

```js
{
  semanticIntent: { name: "player.move-to", protocolId: null },
  source: "mouse",
  payload: { x: 0.5, y: 0.5, surfaceId: "..." },
  observedAt: 1234.5
}
```

The semantic object intentionally mirrors the current FSM_UserIO Alpha contract. The static Pages runtime does not load the .NET NuGet assembly; a .NET/AnyApp host adapter must construct the real `TheSingularityWorkshop.FSM_UserIO.SemanticIntent` at its boundary. This is an explicit bridge, not a claim that browser JavaScript is executing the .NET package.

The hangar scene consumes `player.move` start/stop and `player.look` observations to drive a bounded first-person camera. On desktop, clicking the scene requests Pointer Lock for continuous relative mouse look; Escape releases capture through the browser. If Pointer Lock is unavailable or denied, click-and-drag look remains available. Capture is released on focus loss, page hiding, and input-mode changes. The bay contains multiple craft, station structures, a planetary aperture, and a visible atmospheric containment field. The assigned shuttle's `station.shuttle-07.airlock` control publishes `world.interact` with verb `board`, opening a separate walkable cabin. The `ship.shuttle-07.pilot-seat` publishes `world.interact` with verb `sit`; only that second action closes the hatch and starts the flight sequence. The browser scene's locomotion is a presentation prototype, not authoritative actor physics, collision, or persistent world state.

### Current semantic vocabulary

| Intent | Source | Meaning |
|---|---|---|
| `player.move` | keyboard | Start/stop a directional movement request |
| `player.look` | mouse in FPS mode | Relative look observation |
| `player.move-to` | mouse | Request navigation to normalized surface coordinates |
| `world.interact` | mouse | Request an interactable's declared verb |
| host-defined intent | MyVR / external | Same semantic channel, source retained separately |

WASD is emitted as movement start/stop, not as a teleport. Held directions are explicitly stopped when the browser loses focus, the page becomes hidden, or the input mode changes; this prevents a lost key-up from leaving movement latched. Mouse look is accepted only in FPS mode. Pointer Lock supplies unbounded relative deltas without moving the cursor to the screen edge; the drag fallback uses pointer coordinates and is explicitly less seamless. The adapter reports capture state for presentation feedback but does not change movement authority. Click-to-move emits a destination request only in `point-click` mode; in `fps` mode, clicking the scene is reserved for look capture and does not also issue a move-to request. The world/navigation host must plan a valid path and move the actor through it. A clicked interactable emits `world.interact` instead of a movement destination. The adapter does not decide whether a door is unlocked, powered, reachable, or traversable.

## MyVR adapter contract

MyVR is the Workshop-owned VR-device manifestation. Its documented responsibility includes headset/controller/hand input, device pose/input state, immersive-session lifecycle, and VR-specific spatial presentation. The current MyVR development branch establishes these architecture boundaries but does not yet provide a runtime device adapter or a published raWWar-facing event API. The following is raWWar's proposed host seam, not an existing MyVR SDK call.

A MyVR bridge can call:

```js
window.raWWarUserIO.submitVR("world.interact", {
  targetId: "station.airlock.inner-door",
  verb: "pull",
  hand: "right",
  pose: trackedPose
});
```

The pose is source data, not permission. The receiving host must validate tracking freshness, actor capability, target reach, object state, and application policy. MyVR and desktop must converge on the same semantic action and object identity.

## Navigation implementation slice

The first deterministic navigation primitive now exists in the raWWar domain library: [Deterministic Navigation Slice](NAVIGATION_SLICE.md). It plans a shortest four-neighbour route over an immutable, caller-supplied walkability grid. It is not yet wired to a live actor or browser scene; the host must map world coordinates to cells, advance the actor, and revalidate steps.

## Host integration

Subscribe once at the experience boundary:

```js
window.addEventListener("rawwar:userio-intent", event => {
  const { semanticIntent, source, payload } = event.detail;
  // Translate semanticIntent.name to the host's application vocabulary.
  // Resolve navigation/interaction against authoritative world state.
});
```

A future .NET host maps `semanticIntent.name` and its optional protocol identity to `new SemanticIntent(name, protocolId)`; it does not add device types to FSM_UserIO. The host owns execution, event history, and failure outcomes.

## Invariants

1. Mouse, keyboard, controller, MyVR, and accessibility bindings preserve semantic meaning.
2. Held movement is stopped on focus loss, page hiding, and mode transitions.
3. Click-to-move requests navigation; it does not teleport the actor.
4. Interactable selection takes precedence over move-to.
5. A door transition is a world action with reach, access, mechanism, and state checks.
6. Input capability does not imply authority.
7. Visual guidance never performs an action for the player.
8. The same world object ID is used by desktop and VR.
9. Failed, blocked, interrupted, and completed actions remain distinguishable and recordable.

## Current implementation boundary

The browser adapter exposes point-click, FPS movement-intent, captured-or-drag mouse-look, and MyVR submission seams. The shuttle hatch now enters the cockpit through the adapter's `world.interact` event and the Experience's stable `station.shuttle-07.airlock` identity. The current Pages hangar is a bounded first-person scene with keyboard locomotion and mouse look; it is not yet connected to the .NET navigation planner or authoritative actor state. A first-person body/hand rig, persistent world-object state, authoritative action history, and a live MyVR runtime connection are not yet present. These are the next host/runtime layers; they must not be represented as complete merely because the input bridge exists.
