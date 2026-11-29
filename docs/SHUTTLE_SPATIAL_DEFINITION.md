# Shuttle spatial definition — raWWar opening sequence

Status: authored scene specification and browser visualization. It is **not yet a Renderer RenderFrame submission or a Physics-backed vehicle simulation**.

## Coordinate convention

- Right-handed local craft frame.
- +X: starboard.
- +Y: dorsal/up.
- +Z: bow/forward.
- Origin: vehicle center of mass (provisional until the domain vehicle model defines mass properties).
- Units: metres, seconds, kilograms, radians.
- Stable scene identity: `rawwar.shuttle.training-01`.

## Spatial assembly

| Stable object ID | Role | Provisional dimensions / placement |
|---|---|---|
| `shuttle.hull` | pressure hull and structural shell | 18 m long × 7 m wide × 4.5 m high |
| `shuttle.viewport.forward` | forward panoramic pressure viewport | bow-facing, 7 m × 2.2 m |
| `shuttle.cockpit.interior` | pilot volume | forward 5 m of hull |
| `shuttle.panel.left` | dark GUI/raw-GUI mounting surface | port console |
| `shuttle.panel.center` | dark GUI/raw-GUI mounting surface | center console |
| `shuttle.panel.right` | dark GUI/raw-GUI mounting surface | starboard console |
| `shuttle.thruster.port-aft` | independently gimballed thruster | port/aft quarter |
| `shuttle.thruster.starboard-aft` | independently gimballed thruster | starboard/aft quarter |
| `shuttle.thruster.port-forward` | independently gimballed thruster | port/forward quarter |
| `shuttle.thruster.starboard-forward` | independently gimballed thruster | starboard/forward quarter |

Dimensions and positions are first-pass authoring values, not certified vehicle engineering.

## Thruster control model

Each thruster has independent commanded throttle (0–100%) and gimbal angle. The browser prototype exposes four independent throttle controls and visibly rotates each nozzle. A future vehicle-domain model must define thrust axis, maximum thrust, gimbal limits/rate, fuel/energy use, thermal limits, failure modes, and force/torque contribution. The current visitor flight exercise does not claim those forces are integrated into a rigid-body solution.

## Viewport and exterior

The forward viewport is a camera aperture into the exterior scene. The planet, atmospheric limb, clouds, terrain, approach platform, and re-entry envelope are exterior scene objects—not decorative wallpaper behind the cockpit. The camera is observer-relative; camera/view state is distinct from world transforms.

## Renderer boundary

The intended data path is:

`raWWar scene identity + object transforms`
→ `Renderer observer context / Event Horizon selection`
→ `RenderFrame (RenderView + RenderDrawCommand[])`
→ `Visualize / host adapter`
→ `display surface`

Renderer owns observer-relative representation and computational detail. Visualize owns GPU-facing execution/presentation. The browser SVG is currently an authored presentation proof; it is not a browser implementation of Renderer or Visualize.

## Physics boundary

Physics remains renderer-independent. It should receive vehicle state and physical parameters, calculate physical consequences, and publish state for observation. Re-entry heat, exhaust, and the thermal field must be driven by physical state once Physics exposes the required contracts. The current SVG heat envelope is a visual placeholder driven by the training exercise's speed/approach state, not a Physics result.

The existing Physics foundations do not yet establish an articulated four-thruster rigid-body vehicle or coupled atmospheric aerothermodynamics. Do not invent those capabilities in raWWar.

## Dark surfaces and GUI composition

The cockpit panels begin as unlit, dark physical surfaces. GUI and raw GUI content should be attached to stable panel surface identities by the host/composition layer. A panel surface is not itself a GUI implementation, and raWWar must not hard-code a particular GUI toolkit into the spatial object definition.

## Next integration gates

1. Confirm Renderer scene/object construction and frame submission APIs from its current source.
2. Define stable mesh/material/resource mappings for the hull, viewport, and thrusters.
3. Establish the Visualize browser-capable adapter or AnyApp host path before claiming GPU presentation.
4. Extend Physics with verified rigid-body, articulated-thruster, and thermal/aerodynamic contracts before calling the flames or heat field physically simulated.
5. Mount GUI and raw GUI through the host's semantic surface attachment contract; keep the underlying surfaces dark when no content is attached.
