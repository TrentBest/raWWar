# Soldier Rendering Roadmap

**Status:** Active engineering direction; fidelity targets below are not claims of completed implementation.  
**Owner:** raWWar Experience.  
**Purpose:** Turn the soldier from a recognizable blockout into a fully articulated, richly detailed character that can be inspected close-up and still scale to large populations.

> The soldiers themselves are the stars of this game.

A soldier must read as a person before they read as a collection of armor parts. At close range, the model should reward inspection. At distance, the same soldier must remain recognizable without forcing the renderer to calculate every detail.

## 1. Current verified starting point

The Soldier Field experiment currently provides:

- A deterministic procedural exoskeleton mesh with 38 stable semantic part IDs.
- A nominal 1.9 m local coordinate system (+Y up, +Z forward, +X soldier-right).
- Box and ellipsoid geometry with a simple vertex-colour material palette.
- Six static SVG projections generated from the same mesh: front, three-quarter, profile, rear, armor detail, and formation.
- A WebGPU page that draws the mesh and instances it across eight independent stress-test horizons.
- Selectable part records and derived JSON cut sheets.
- A small fictional research-lab loop for impact and thermal-response demonstrations.

This is a useful technical seed, not a finished soldier. The six SVGs are static projections, not GPU screenshots. The live WebGPU page renders actual 3D geometry and now supports uniform-driven horizontal orbit, vertical orbit, and distance controls. The geometry is still a silhouette blockout; the camera is an inspection aid, not a fidelity upgrade.

## 2. What “fully rendered” must mean

A complete soldier is more than a higher polygon count. The deliverable must join several layers:

1. **Human form:** believable body proportions and anatomy beneath the equipment, including hands, feet, neck, and the visible face or helmet interior where design permits.
2. **Exoskeleton and armor:** layered plates, articulated joints, load paths, seals, attachment points, fasteners, service access, and coherent transitions between hard and flexible surfaces.
3. **Equipment:** weapon, tools, life support, communications, sensors, carried supplies, and the interfaces that attach them to the body.
4. **Surface identity:** distinct material response, roughness, metal/ceramic/fabric/rubber separation, emissive indicators, markings, wear, dirt, and damage.
5. **Articulation:** a usable joint hierarchy and pose representation. The soldier must be able to stand, walk, run, crouch, turn, reach, carry, aim, work, climb, and recover without armor pieces sliding independently.
6. **Individuality:** stable identity, equipment choices, faction/unit markings, qualification insignia, personal modifications, and bounded physical variation.
7. **Observation scaling:** close-up detail for the person being observed; cheaper but coherent representations for middle and distant populations.

The visual target should feel engineered and lived in—not like a stack of primitive boxes, a generic modern uniform, or a disposable sci-fi action figure.

## 3. Fidelity ladder

### Level 0 — Silhouette blockout

**State: present**

The current 38-part procedural mesh establishes approximate proportions, semantic IDs, and a repeatable render target. It is the foundation for later work and should remain available as a low-cost fallback.

### Level 1 — Character form and armor construction

**Next geometry milestone**

- Replace the most visible primitive blocks with shaped, tapered, curved, and chamfered surfaces.
- Establish a coherent body-under-armor silhouette.
- Build hands, articulated fingers, boots, neck, helmet, shoulders, torso, hips, and limb assemblies as recognizable forms.
- Separate overlapping armor shells from flexible underlayers and mechanical actuators.
- Give each major component a stable semantic identity and explicit attachment relationship.
- Produce front, rear, profile, three-quarter, and close-up inspection views from the same source geometry.

**Acceptance:** the soldier is recognizable and convincing from all primary views; close-ups no longer expose the blockout primitives as the dominant visual language.

### Level 2 — Materials and surface detail

- Introduce an explicit material model rather than treating colour as the material.
- Add normals and, where required, tangents and UV coordinates.
- Support physically motivated base colour, roughness, metalness, emissive response, and normal detail.
- Distinguish ceramic armor, structural alloys, elastomer seals, fabric, glass, illuminated indicators, and exposed mechanisms.
- Add restrained decals, serials, unit markings, warning labels, edge wear, grime, and damage states.

**Acceptance:** materials remain distinguishable under changing light; surface detail is not baked into one fixed camera view; material parameters are data, not shader-specific lore.

### Level 3 — Rig and physical motion

- Define a stable skeleton/joint hierarchy and named attachment frames.
- Bind armor and equipment to the correct joints or rigid anchors.
- Establish a pose representation and animation evaluation boundary.
- Connect movement and work to the Gesture model: the same ideal procedure can produce individual variation without per-frame random jitter.
- Support interruption, load, fatigue, injury, and equipment constraints as state inputs when those systems are defined.

**Acceptance:** basic locomotion and common work gestures preserve believable joints, contact, equipment alignment, and repeatability.

### Level 4 — Soldier identity and modular loadout

- Make armor, tools, weapons, packs, and attachments swappable through explicit interfaces.
- Separate shared base geometry from equipment and identity data.
- Support faction/unit markings, qualification insignia, rank, personal history, and wear.
- Represent damage and repair at meaningful component boundaries.

**Acceptance:** two soldiers can share the same base body and still be visually and operationally distinct through data-driven identity and loadout.

### Level 5 — Observer-relative presentation

- Near: full character form, material response, detailed pose, attention, hands, equipment, and interaction.
- Middle: reduced surface and pose cost while preserving identity, loadout silhouette, and meaningful motion.
- Far: formation and population motion with stable faction/equipment readability.
- Transition between levels without visible popping or changing the soldier's underlying identity.

**Acceptance:** one soldier can be followed from close inspection into a formation and back without changing who that soldier is.

### Level 6 — Workshop renderer integration

The Soldier Field WebGPU lab is currently a standalone experiment. Its local horizon cadence is illustrative; it does not yet consume the Workshop Visualize contracts or authoritative Renderer Event Horizon scheduling.

The eventual boundary remains:

**raWWar identity, equipment, and state** → **presentation projection** → **Gesture/pose evaluation** → **Renderer fidelity decision** → **Visualize backend** → **host presentation**.

The Renderer decides what detail the observer needs. Visualize owns GPU-facing presentation. Neither should become the authority for soldier identity, equipment, or physical procedure.

## 4. Engineering rules

- Keep semantic part IDs stable. A visual refinement should not casually break research records, cut sheets, damage references, or future animation bindings.
- Keep authored facts separate from candidate design. Face visibility, exact anatomy, faction visual language, and final armor silhouette require creator direction where not already established.
- Do not invent physical material properties, manufacturing tolerances, or fabrication claims to make a render look authoritative.
- Keep procedural source data deterministic and reviewable.
- Preserve a low-cost representation for mass populations; high detail is an observer-relative privilege, not a requirement to render every soldier at maximum quality.
- Keep the WebGPU lab explicitly experimental until it consumes the Workshop contracts and has repeatable GPU measurements.
- Use static previews as visual documentation, not as proof of runtime GPU output.

## 5. Immediate work queue

1. Promote Soldier Field from a repository-only experiment to a directly accessible Pages exhibit.
2. Give visitors a six-view gallery and a one-click route into the interactive WebGPU lab.
3. Improve the geometry in controlled increments while preserving the 38-part identity contract until a versioned inventory migration is justified.
4. Add selectable part highlighting and camera-target framing so inspection can move from the whole soldier to an individual component.
5. Establish the Level 1 body/armor design and capture creator decisions before committing to a final visual language.
6. Add geometry, rig, material, and rendering acceptance tests as each layer becomes real.

## 6. Open creator decisions

These are intentionally not guessed:

- How much of the human face and body is visible beneath the exoskeleton?
- Is the helmet sealed and opaque by default, or can the face be exposed?
- What is the soldier's defining silhouette at a distance?
- Which armor shapes and markings are universal, and which belong to faction, unit, role, or individual?
- What should distinguish a veteran from a recruit visually without reducing either to a rank badge?
- Which weapons and tools are canonical for the first showcase soldier?
- Which components are physically articulated, and which are rigid assemblies carried by the frame?

The first showcase should establish one canonical soldier well before attempting a large catalogue of variants.
