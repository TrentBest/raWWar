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

Each thruster has independent commanded throttle (0–100%) and a steering gimbal angle. The gimbal pivots the nozzle left/right around its fixed mount axis relative to the chassis; it holds the commanded angle rather than continuously spinning. In the plan view, this is a wheel-steering-like yaw pivot, not rotation about the nozzle's own thrust axis. The browser prototype exposes four independent throttle controls and four held steering-angle controls. Each nozzle group pivots about its own fixed mount point in the plan view, so the visible change is left/right thrust-vector steering relative to the hull. A future vehicle-domain model must define thrust axis, maximum thrust, gimbal limits/rate, fuel/energy use, thermal limits, failure modes, and force/torque contribution. The current visitor flight exercise does not claim those forces are integrated into a rigid-body solution.

## Pilot station and viewport

The pilot occupies a single integrated cockpit station rather than facing a bank of disconnected screens.

- The forward pressure window is deliberately smaller than a panoramic wall display and is framed by the surrounding hull.
- The exterior planet, atmospheric limb, clouds, terrain, and approach platform are seen through that window.
- The HUD is optically overlaid on the window. It communicates the permitted flight corridor, alignment, altitude, vertical speed, and thermal warnings without becoming a second physical screen.
- The main control board sits below the window as one continuous console.
- Its persistent plan view identifies the hull and all four thrusters. Each motor exposes independent thrust and gimbal/rotation controls.
- Flight status includes speed, altitude, lateral offset, range, hull temperature, electrical bus voltage/current, and landing-system state.
- Mission actions appear on the same board. Landing-pad deployment is an explicit control.
- Engage/disengage autopilot remains visible immediately above the plan view. Manual flight remains available.

The browser cockpit is an interaction/presentation prototype. Its autopilot is a deterministic training heuristic, not a certified guidance controller. Readouts that are not backed by Physics are illustrative state derived by the browser exercise.

The planet, atmospheric limb, clouds, terrain, approach platform, and re-entry envelope are exterior scene objects—not decorative wallpaper behind the cockpit. The camera is observer-relative; camera/view state is distinct from world transforms.

## Renderer boundary

The intended data path is:

`raWWar scene identity + object transforms`
→ `Renderer observer context / Event Horizon selection`
→ `RenderFrame (RenderView + RenderDrawCommand[])`
→ `Visualize / host adapter`
→ `display surface`

Renderer owns observer-relative representation and computational detail. Visualize owns GPU-facing execution/presentation. The browser SVG is currently an authored presentation proof; it is not a browser implementation of Renderer or Visualize.

## Physics boundary

Physics remains renderer-independent. It should receive vehicle state and physical parameters, calculate physical consequences, and publish state for observation.

The current SVG heat envelope and hull-temperature readout are **not Physics results**. They are prototype visual/readout values driven by the browser exercise. They must not be presented as real aerodynamic heating, shock-layer plasma, or material thermal response.

The required cross-repository Physics work is tracked in [Physics issue #65: atmospheric-entry heating and vehicle thermal-envelope capability](https://github.com/TrentBest/TheSingularityWorkshop.Physics/issues/65). That work explicitly separates atmospheric-entry flow/heating, vehicle thermal response, and propulsion exhaust/plumes. It must reuse and extend verified Physics foundations, and coordinate with the deterministic world-stepper (#31) and articulated-mechanics (#1) dependencies. Do not invent those capabilities in raWWar.

## Dark surfaces and GUI composition

The cockpit panels begin as unlit, dark physical surfaces. GUI and raw GUI content should be attached to stable panel surface identities by the host/composition layer. A panel surface is not itself a GUI implementation, and raWWar must not hard-code a particular GUI toolkit into the spatial object definition.

## Next integration gates

1. Confirm Renderer scene/object construction and frame submission APIs from its current source.
2. Define stable mesh/material/resource mappings for the hull, viewport, and thrusters.
3. Establish the Visualize browser-capable adapter or AnyApp host path before claiming GPU presentation.
4. Extend Physics with verified rigid-body, articulated-thruster, and thermal/aerodynamic contracts before calling the flames or heat field physically simulated.
5. Mount GUI and raw GUI through the host's semantic surface attachment contract; keep the underlying surfaces dark when no content is attached.


## Current browser cockpit implementation status

- Implemented in the browser prototype: framed forward window, corridor HUD, one integrated pilot board, plan-view shuttle with four independently adjustable thrusters, master throttle/lateral vector, always-visible autopilot control, landing-pad deployment control, and status readouts.
- The current browser autopilot is a simple deterministic heuristic for the training exercise. It does not consume a Physics rigid-body trajectory.
- The current heat envelope is a visual placeholder. Physics issue #65 tracks the real model and evidence required before calling it Physics-driven.
- Renderer and Visualize remain integration targets. This browser SVG is not a Renderer frame, Visualize GPU execution, or a host-mounted world-space cockpit.


## Cockpit screen-fit and visual direction

The cockpit is composed as a single fixed-height pilot display: a compact framed forward window above one integrated console, with the viewport, autopilot, plan view, gimbal/thrust controls, mission control, and telemetry fitted within the available screen. The layout uses responsive compression rather than page-level scrolling. On narrow/mobile screens, secondary tower telemetry and nonessential action rows are suppressed before the primary controls are removed.

Visual direction references reviewed: compact, framed forward cockpit glazing and tactile console proportions; dark industrial hull framing; restrained cyan/green HUD markings; and a legible central flight corridor. These are mood/composition references only—the implementation remains original SVG/CSS artwork rather than copied reference imagery.


### Full-screen pilot mode correction

When the pilot view is active, the page masthead, navigation rail, breadcrumb mast, and introductory copy are removed from the viewport layout. The cockpit receives the complete `100dvh` display height rather than competing with those page elements for the same height budget. Leaving pilot mode restores the normal field interface.

The narrow-screen board uses a compact side-by-side plan/control arrangement so the shuttle plan, four thruster controls, autopilot, tower message, telemetry, and mission actions remain in the composition. Short-height layouts compress spacing and the viewport before hiding primary controls. This is a CSS layout target verified by source inspection; actual browser viewport and device testing is still required before claiming universal no-clipping behavior.


## Panoramic cockpit composition and attitude instruments

The pilot display is divided vertically into two primary regions:

- Upper approximately one-third: a single forward pressure viewport. The exterior scene is rendered edge-to-edge through the glazed opening; the HUD is an overlay on that view, not a smaller inset monitor.
- Lower approximately two-thirds: the integrated flight deck. The plan view is centered in its instrument group, with propulsion and flight controls occupying the adjacent control field.

The vessel attitude presentation uses orthographic views with explicit aircraft-style axes:

- Pitch is rotation about the vessel's lateral (port-to-starboard) axis; the side elevation makes nose-up/nose-down attitude visible.
- Yaw is rotation about the vertical axis; it is most directly read in the plan/top view as the bow turns left or right.
- Roll is rotation about the longitudinal (bow-to-stern) axis; the rear elevation makes bank/roll visible.

The browser prototype adds independent pitch and roll preview controls to demonstrate how those rotations appear in the side and rear projections. They are visualization controls only: they do not yet apply torques to a physical vehicle state or feed a Physics rigid-body solution. The existing lateral-vector and gimbal controls are likewise training-exercise inputs, not proof of integrated six-degree-of-freedom flight dynamics.

The panoramic SVG uses a viewport-filling crop so the exterior fills the complete glazed area. At narrow or short display sizes, the composition compresses the attitude projections and secondary telemetry before shrinking the exterior window into a central inset. Actual browser/device testing remains required to confirm all viewport breakpoints.

The plan-view instrument also exposes a yaw preview: rotating the vessel about its vertical axis changes the bow direction in the top projection. The pitch, yaw, and roll previews are independent visual demonstrations and are not yet coupled into physical dynamics.


## Flanking propulsion controls, panoramic viewport, and instrument literacy

The forward pressure window is enlarged to approximately 48% of the available viewport height (bounded by responsive minimum and maximum sizes) and widened to the cockpit's full presentation width. The outside approach scene is the dominant visual surface; the HUD remains an overlay rather than a separate inset.

The lower flight deck uses a three-column composition: port propulsion controls on the left, the central plan/attitude instrument group, and starboard propulsion controls on the right. The two attitude projections—side/pitch and rear/roll—remain grouped directly beneath the plan view. Master throttle and lateral-vector controls remain below the central group. Narrow displays reflow the central instrument group above the two propulsion banks.

Thruster numbering follows the plan-view geometry with bow at the top:
- 01: port forward (upper-left)
- 02: starboard forward (upper-right)
- 03: port aft (lower-left)
- 04: starboard aft (lower-right)

Port and starboard are defined from the pilot's forward-facing orientation. This keeps the control labels, nozzle SVG transforms, and visible hull positions in agreement.

A flight-school guide now explains the forward window, speed/altitude/offset/range readouts, yaw/pitch/roll projections, thruster placement, and the actual behavior of the training model. It explicitly distinguishes calculated training values from presentation-only cues.

Current behavior boundaries remain important:
- Master throttle changes a scripted forward-speed target; lateral vector changes corridor offset.
- The bank command temporarily reduces speed; the autopilot uses simple scripted throttle and lateral-vector targets.
- Individual thruster thrust and gimbal controls currently animate the nozzle/flame visualization only. They do not yet generate physical force or torque.
- Yaw, pitch, and roll controls rotate their respective projections only; they do not alter the simulated trajectory.
- Thermal glow, hull temperature, bus voltage/current, and vibration are illustrative heuristics, not validated Physics outputs.

This is a browser SVG/CSS training prototype, not a six-degree-of-freedom vehicle simulation. The next engineering step is to define each displayed quantity's source, units, and causal relationship, then connect propulsion and attitude controls to an authoritative rigid-body model only after the required Physics contracts exist. Actual browser/device testing remains required before claiming universal no-clipping behavior.


## Active flight-director cues and voice callouts

The browser training cockpit now has a state-derived pilot guidance layer. It evaluates the same deterministic training state used by the approach exercise and highlights the control associated with the current instruction:

- Overspeed highlights master throttle and the existing bank/speed-bleed action.
- Lateral corridor deviation highlights the lateral-vector control and identifies the direction needed to return toward the centreline.
- The final-approach landing-pad gate highlights the deployment action.
- A near-limit advisory highlights master throttle before the next lower speed gate.
- Nominal, touchdown, and aborted states each have distinct non-action guidance.

The highlighted control breathes visually; reduced-motion preferences replace the animation with a static outline. A persistent flight-director sentence explains the reason for the cue. Guidance is selected from current state, not from a timer or decorative animation.

Voice callouts are opt-in through the cockpit's Voice Callouts control. When enabled, a change in guidance state is spoken using the browser's built-in speech synthesis; repeated animation frames do not repeatedly speak the same instruction. Voice is a local browser capability and does not yet represent Hermit's voice service or a conversational shuttle agent. The user can silence it at any time.

Important boundary: the current training model only changes trajectory through master throttle, lateral vector, and the scripted bank/speed-bleed action. Individual thruster throttle/gimbal controls and yaw/pitch/roll previews still do not affect the trajectory. They are therefore not falsely highlighted as corrective flight controls. When articulated propulsion and attitude are integrated with authoritative Physics state, the guidance layer can graduate to coordinated multi-control cues (for example, differential thrust plus a rotation) generated from actual force/torque and trajectory requirements.

Landing-pad deployment is now an explicit pilot action in the training sequence, enabled from the approach gate and visually called out. It remains a training-state action, not a verified mechanical actuator model.


## Demonstration autopilot and compact control deck

The training autopilot now demonstrates a continuous landing profile rather than stepping between three fixed throttle presets. It eases the target speed from 180 m/s toward 65 m/s over the approach and continuously adjusts the lateral-vector slider to remove centreline error. The pilot can see both commanded controls move in real time. At the final-approach gate, the training autopilot deploys the landing pads and reports the action before continuing toward touchdown.

The sequence is intentionally limited to controls that currently affect the training trajectory: master throttle and lateral vector. The four independent thruster sliders and yaw/pitch/roll previews remain manually operable visual demonstrations; the autopilot does not animate them as if they produced physical forces. The training autopilot is still a deterministic browser heuristic, not a Physics-backed guidance computer.

The cockpit layout was tightened below the forward window. The main throttle and lateral-vector sliders now span the control deck and have larger tracks; propulsion sliders receive more height. The tower message, flight-director cue, telemetry, action row, and bottom objective strip use compact spacing so the freed display area is returned to the instruments rather than left empty.


## Orbital-to-spaceport arrival viewport

The forward window now presents a staged planetary arrival rather than a static corridor with a zooming ground plane. The authored SVG scene layers are:

1. **Orbit:** a large planetary globe and atmospheric limb against visible space and stars.
2. **Atmospheric entry:** the atmospheric shell, entry glow, and upper cloud forms enter the view.
3. **Cloud break:** cloud banks move across the viewport as the surface becomes visible.
4. **Terrain acquisition:** the ground plane, ridgelines, and surface relief resolve.
5. **City flyover:** a distinct urban skyline and illuminated buildings appear ahead.
6. **Spaceport approach:** a large landing complex, towers, illuminated landing deck, and approach centerline fill the forward view.

Scene layer opacity, scale, and vertical framing are driven by the same normalized approach progress as the training flight. The flight-phase readout names the currently visible arrival stage. The altitude display now spans a notional 400 km orbital start to ground level; this is a scene/training progression value, not an orbital mechanics or atmospheric trajectory calculation. The existing speed, heating, and propulsion values remain training heuristics and must not be interpreted as validated Physics output.

Touchdown success now also requires landing-pad deployment, in addition to the existing speed and lateral-offset checks. The next fidelity step is to replace normalized scene progression with world-space camera motion and a real terrain/city/spaceport scene, then connect the vehicle trajectory to authoritative Physics state. The current layered SVG is a visual proof of the intended sequence, not a 3D planetary renderer.
