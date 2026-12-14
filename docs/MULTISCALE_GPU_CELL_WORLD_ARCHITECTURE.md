# raWWar — Multi-Scale GPU Cell World Architecture

**Status:** Architecture proposal grounded in existing raWWar and Physics contracts.  
**Owning repository:** raWWar owns world identity, generation intent, gameplay meaning, and entity footprints. Physics owns physical models and physical state evolution. Renderer owns observer-relative representation and work selection. Visualize owns presentation backends. The host owns device/resource composition and authoritative lifecycle.

> **One world. One canonical address system. Many spatial scales. Different representations of the same reality.**

This document explores the next step for raWWar's galaxy and planetary world model: use spatial cells as stable addresses and query domains, then use GPU-friendly field representations to make large regions affordable. Soldiers, ground vehicles, aircraft, and spacecraft share the same world; they do not each create an incompatible coordinate system.

This is a design proposal, not a claim that raWWar currently has a GPU world simulator, adaptive icosphere, adaptive voxel hierarchy, or GPU-resident entity simulation.

## 1. What already exists

### raWWar foundations

- `GalaxyCellAddress` defines the 10 × 10 × 10 top-level galaxy grid and its one-based ordinal.
- `HierarchicalSpatialAddress` identifies a root cell and a sequence of 10 × 10 × 10 child coordinates.
- `HierarchicalSpatialAddressCodec` defines the versioned `RWSA` V1 byte encoding. Its bytes are stable identity serialization, not physical coordinates.
- `HierarchicalSpatialAddressHasher` provides a separate stable address hash.
- `GALAXY_GENERATION_AND_SPATIAL_REFINEMENT.md` defines seed-addressed, order-independent world generation and deferred regional refinement.
- `SIMULATION_SCALE_AND_MEMORY.md` distinguishes hot state planes from semantic identity, history, and relationships.

These are complementary contracts. A spatial address names a cell; it does not define its geometry, material, physical state, or GPU memory layout.

### Physics foundations

The current Physics `development` branch provides useful building blocks:

| Existing capability | What it gives raWWar | What it does not yet provide |
|---|---|---|
| `UniverseGrid` | Bounded integer 3D grid addressing | An unbounded galaxy or physical world solver |
| `DeterministicCellGenerator` | Stateless seed derivation from a seed and integer cell coordinate | A complete galaxy-content generator or evolving simulation |
| `IcosphereSurfaceMesh3d` | Geodesic triangular surface cells, areas, normals, and three neighbors per cell | Adaptive refinement, terrain fields, UV layout, or GPU buffers |
| `SparseVoxelVolume3d` | Sparse chunked solid occupancy | A complete collision, terrain, or material solver |
| `SparseMaterialVoxelVolume3d` | Sparse chunked material IDs and surface-cache support | A material catalogue or inferred physical properties |
| Geological revision/query contracts | Versioned material and provenance observations | A GPU terrain backend |

The icosphere's first subdivision levels contain 20, 80, 320, 1,280, 5,120, and 20,480 triangular cells. Its current maximum subdivision level is bounded. Treat it as a valuable CPU geometry/topology reference, not as proof of a production planetary data hierarchy.

See Physics: [icosphere planetary surface](https://github.com/TrentBest/TheSingularityWorkshop.Physics/blob/development/docs/ICOSPHERE_PLANETARY_SURFACE.md), [GPU computation readiness](https://github.com/TrentBest/TheSingularityWorkshop.Physics/blob/development/docs/GPU_COMPUTATION_READINESS.md), and [physics across scales](https://github.com/TrentBest/TheSingularityWorkshop.Physics/blob/development/docs/PHYSICS_ACROSS_SCALES.md).

## 2. The central design decision: cells are shared; footprints differ

Do not give every entity its own unrelated grid. Keep one canonical world-address hierarchy and let each entity declare a physical footprint and required interaction resolution.

An entity profile should describe at least:

- stable entity identity and archetype;
- physical dimensions and coordinate frame;
- occupied or influenced cell coverage at a requested resolution;
- movement domain: surface, subsurface, water, atmosphere, orbital, or free space;
- collision/query envelope and interaction points;
- simulation fidelity and update cadence requirements;
- visual representation target, independently selected by Renderer;
- persistence and event/history requirements.

A unit's footprint is calculated against the world grid. It is not a private grid that must be reconciled with every other unit.

### Different archetypes, same address space

| Archetype | Spatial treatment | What makes it different |
|---|---|---|
| Soldier | Fine local interaction cells around a small body and its reachable/occupied space | High detail for locomotion, posture, contact, cover, equipment, and nearby interactions |
| Squad | Coarser group envelope plus selected soldier-level detail | Formation, cohesion, command, and logistics can be evaluated without resolving every soldier continuously |
| Tank | Larger ground footprint spanning fewer, larger tactical regions at the same map extent | Chassis envelope, track/contact regions, turning clearance, suspension, and terrain loading |
| VTOL / aircraft | 3D swept volume across horizontal cells and altitude bands | Flight corridor, altitude, rotor/wing envelope, atmosphere, and landing/hover zones |
| Capital ship | Large 3D orbital/space envelope and coarse strategic coverage | Orbital motion, fleet-scale interactions, stations, approach corridors, and local high-detail zones |

The user's intuition about soldiers needing more cells than a tank can be expressed as a *resolution budget*: infantry interactions can request finer local cells; a tank's broad footprint can be represented by fewer coarser regions for many world queries. That does not mean the tank becomes physically smaller or that a soldier's grid replaces the planet's grid.

A flying vehicle is not merely a larger ground tile. It needs a three-dimensional volume and an altitude-aware neighborhood. Its projected footprint may cover many surface cells while its collision and flight queries live in 3D space.

## 3. Separate four resolutions that are easy to confuse

1. **Address resolution** — how deeply a location is identified in the canonical hierarchy.
2. **Physical resolution** — the spatial detail required by the active Physics model and its validity limits.
3. **Simulation cadence** — how frequently a model must advance to remain valid.
4. **Presentation resolution** — how much geometry, texture, and detail an observer needs.

These resolutions are related but not interchangeable.

A distant aircraft may render as a point or icon while its orbital/flight state continues at its required physical cadence. A soldier may be visible in full detail while their distant squad's strategic logistics remain aggregate. Leaving the camera must not erase state or stop consequential history.

Renderer may select a representation and work budget. It must not lower Physics fidelity by silently changing physical state or skip a required physical update merely because an entity is not visible.

## 4. The icosphere and the texture question

The icosphere is attractive for planets because it avoids latitude/longitude pole singularities and provides stable triangular regional cells with neighbor relationships.

However, an icosphere cell is a spherical triangle, not a square texture tile. We should not assume that one square image maps cleanly to every triangle or force the world into a latitude/longitude texture just because GPUs make 2D textures convenient.

Candidate storage strategies to benchmark:

- **Structured cell buffers:** one record per icosphere cell, indexed by stable cell ID. Natural for numeric fields and neighbor traversal.
- **Texture arrays:** one image layer per cell or regional patch, with an explicit local parameterization and seam policy. Useful when sampling image-like fields.
- **Chunked 2D/3D texture pages:** suitable for local tangent-plane or voxel regions, with explicit parent/child addresses and streaming.
- **Hybrid:** topology and identity in compact buffers; field values in textures or structured buffers; high-resolution local terrain in sparse chunks.

The choice is a measured backend decision. The logical cell identity and field schema must not depend on a particular GPU API, texture packing, array-layer number, or allocation order.

### What should a cell image represent?

A texture can efficiently encode fields such as elevation, surface classification, albedo, temperature, moisture, occupancy masks, visibility, or other explicitly defined sampled data. Separate fields should remain separate when their precision, update cadence, provenance, or meaning differs.

A texture is not the complete world. It should not become the sole home of:

- entity identity or ownership history;
- soldier skills, qualifications, relationships, orders, or FSM definitions;
- vehicle component identity, damage provenance, or salvage records;
- authoritative event history;
- arbitrary physical quantities without a declared encoding, unit, range, and precision.

A compact GPU state plane can cache frequently accessed state indexes or flags. The semantic model and durable authoritative state remain independently addressable.

## 5. Candidate world hierarchy

Use the existing raWWar address path as the durable identity spine, and compose it with domain geometry:

```text
Universe
└── Galaxy root cell (10 × 10 × 10 address)
    └── Galaxy / sector / star system
        └── Planet identity and orbital state
            └── Icosphere surface cell (geodesic triangle)
                └── Regional terrain / atmosphere / water domain
                    └── Sparse local 3D voxel chunks
                        └── Entity footprints and interaction neighborhoods
                            └── Fine tactical contacts and procedures
```

This is a conceptual composition, not a claim that every level is already implemented or that the icosphere triangle is currently encoded inside `HierarchicalSpatialAddress`. The mapping between a planetary surface cell and the raWWar address hierarchy needs its own versioned contract before it is persisted or sent over the network.

A practical first version can keep the two identities distinct and connect them through an explicit mapping record:
- raWWar hierarchical address for universe/generation identity;
- Physics icosphere revision + subdivision level + triangle index for planetary surface identity;
- Physics voxel volume identity + integer voxel/chunk coordinate for local 3D material/occupancy identity.

Never rely on a transient array index without its topology revision and level.

## 6. Deterministic generation and streaming

Generation should be lazy and address-driven:

1. Resolve the requested canonical world address.
2. Derive generation keys from world seed, generator version, address, and feature domain.
3. Produce immutable initial-condition data for the requested region.
4. Ask Physics models to validate or evolve the physical quantities they own.
5. Allocate or load only the required field pages and local sparse chunks.
6. Record player-caused changes as durable events/revisions; do not regenerate over them.
7. Evict presentation and derived caches when safe, without deleting authoritative state.

Generation order must not change results. Visiting a region directly or reaching it through a neighbor must produce the same initial data for the same seed and generator version.

GPU kernels, if introduced, must use stable address-derived keys—not thread IDs, invocation order, or a mutable global random stream. A GPU port of any deterministic random algorithm needs CPU/GPU known-answer vectors and explicit numerical guarantees.

## 7. GPU execution boundary

The target architecture is not “put all of Physics on the GPU.” It is to move large, regular, batchable work to a GPU when measurement justifies it.

Good candidates to investigate:
- deterministic field sampling and procedural height/material field evaluation;
- large homogeneous particle or cell batches;
- broadphase candidate generation and visibility/occupancy masks;
- field updates with local stencils and explicit boundary conditions;
- renderer-facing instance preparation and indirect draw lists.

Keep CPU reference paths and explicit validation for every accelerated operation. GPU and CPU outputs must be bitwise deterministic, numerically equivalent within declared tolerances, or statistically equivalent—whichever contract is actually appropriate for that operation.

Do not put graphics API dependencies into Physics. The host/integration layer owns device selection, buffer lifetime, synchronization, uploads, and backend dispatch. Physics owns the model semantics and CPU reference behavior. Rendering resources must never become the authoritative physical state.

GPU acceleration is not assumed to be faster for small batches. Benchmark transfer, dispatch, synchronization, memory use, kernel time, and end-to-end frame impact on named hardware.

## 8. First proof: one patch of one world

The first useful experiment should be deliberately small and end-to-end:

1. Generate one deterministic planet identity from a fixed world seed.
2. Build a low-level Physics icosphere and retain its exact topology revision, cell IDs, areas, and neighbors.
3. Select one surface cell and associate a small sparse 3D voxel region with it.
4. Place a soldier, tank, and VTOL test archetype into the same canonical region.
5. Compute each archetype's footprint against the same world-address contract at declared fine/coarse resolutions.
6. Verify that all three can query shared terrain/material/occupancy fields without changing their world identity.
7. Change a terrain/material cell and verify the affected queries and derived presentation data update without rewriting unrelated cells.
8. Run the CPU reference first. Only then benchmark a GPU field or footprint kernel against the same fixtures.

### Acceptance evidence

- Stable, versioned mapping from world address to planetary and local-volume addresses.
- No duplicate or contradictory world coordinates at refinement boundaries.
- Parent/child coverage and icosphere neighbor relationships are preserved.
- Entity footprints are deterministic and scale from authored physical dimensions.
- Ground and airborne movement domains are not conflated.
- CPU reference results are reproducible and validated.
- GPU output, if present, passes the same declared tolerances and invariants.
- Leaving the observer does not delete authoritative state or stop required simulation.
- Memory, transfer, dispatch, and update-cadence costs are measured rather than guessed.

This proof should not start with a million soldiers. It should start with three archetypes on one patch and prove that the model is coherent.

## 9. The raWWar / StoryBuilder presentation opportunity

This architecture gives StoryBuilder a meaningful visual story rather than another abstract technology page:

1. Begin with the galaxy as a field of stable addressable regions.
2. Dive into one star system and orbit a planet.
3. Transition from a planet-wide icosphere to a selected triangular surface cell.
4. Reveal local terrain chunks and their material/occupancy fields.
5. Place an infantry soldier, tank, and VTOL over the same region.
6. Toggle the spatial coverage overlay: fine infantry interactions, larger vehicle footprint, and a 3D flight envelope.
7. Select a cell and inspect its address, source revision, physical fields, and evidence status.
8. Show the distinction between authoritative state and observer-selected presentation.

The visual should make scale legible: one world, multiple valid resolutions. Any GPU execution label must be tied to an actual tested backend; a CPU-rendered explanatory diagram must be labelled as such.

**Handoff boundaries:** raWWar owns the world and archetype semantics. Physics owns the geodesic/voxel physical primitives and future numerical models. Renderer owns observer-relative work selection. Visualize owns the rendered visualization. StoryBuilder owns the sequence and narrative continuity. No external repository implementation is authorized by this document.

## 10. Explicit open decisions

- What canonical mapping binds an raWWar hierarchical address to a Physics icosphere cell and local voxel volume?
- Is the first planetary data page a structured buffer, texture array, or hybrid? Benchmark representative fields before deciding.
- Which fields are authoritative, derived, or presentation-only?
- Which physical models require local refinement, and what conservation/continuity rules apply at refinement boundaries?
- Which archetype dimensions and collision envelopes are already source-backed, and which remain authored unknowns?
- Which GPU backend and target hardware are in scope for the first measured proof?
- What is the minimum persisted state needed to resume a region without regenerating player-caused outcomes?

Until those questions have evidence-backed answers, this architecture remains a proposal. It is deliberately designed to reuse the current contracts without claiming capabilities that have not been implemented.

---

**Related raWWar contracts:** [Galaxy generation and spatial refinement](GALAXY_GENERATION_AND_SPATIAL_REFINEMENT.md) · [Simulation scale and memory](SIMULATION_SCALE_AND_MEMORY.md) · [Spatiotemporal world model](SPATIOTEMPORAL_WORLD_MODEL_AND_OBSERVATION.md) · [Renderer / Visualize / Physics integration](RENDERER_VISUALIZE_PHYSICS_INTEGRATION.md) · [GPU budgets](RENDERING_PERFORMANCE_AND_GPU_BUDGETS.md).
