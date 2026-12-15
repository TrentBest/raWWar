# raWWar — Galaxy Generation, Cosmic Context, and Spatial Refinement

Status: Living world-generation architecture.

**Multi-scale GPU follow-on:** see [Multi-Scale GPU Cell World Architecture](MULTISCALE_GPU_CELL_WORLD_ARCHITECTURE.md) for the proposed composition of raWWar's canonical addresses with Physics icosphere cells, sparse voxel regions, entity-specific footprints, and a measured GPU execution boundary. It is an architecture proposal; it does not claim an implemented GPU world simulator.

> **The universe is the address space. The seed determines what occupies it. Physics constrains what can happen. The simulation reveals detail only where it is needed.**

## 1. The anchor: universe cell 42

Begin with a universe represented as a (10 \times 10 \times 10) grid: 1,000 first-level cells. The raWWar galaxy occupies **the 42nd cell** in a stable, documented ordering. This is a deliberate address, not a claim that the galaxy is physically at the center of the real universe.

The coordinate convention must be canonical and shared by generation, persistence, rendering, networking, and tools. Use integer cell coordinates and a documented linearization rule; never let an implementation's array order silently define cosmic geography. If we use one-based ordinal 42, its coordinate is derived from that rule and is not an independent magic constant.

The anchor gives every observer and system a stable frame of reference. It also makes the surrounding cells meaningful: the galaxy exists inside a larger cosmic neighborhood rather than floating in an empty skybox.

## 2. Build the cosmic context before the playable galaxy

The generation process has two distinct products:

1. **Baked cosmic context:** the broad universe surrounding the galaxy—sister galaxies, large-scale structures, intergalactic distances, and other far-field context. Generate this deterministically, apply the chosen large-scale physical approximations, and bake its presentation and compact descriptive data. This is stable background context shared by games when the cosmic-context version is unchanged.
2. **Unresolved galaxy region:** reserve the 42nd cell for a galaxy that is deliberately left undefined in the bake. Do not accidentally bake in a canonical star map that every new game inherits.

Conceptually:

```text
10 × 10 × 10 universe cells
        │
        ├── generate and approximate cells outside 42
        │      └── sister galaxies + large-scale cosmic context
        │              └── bake stable far-field representation
        │
        └── cell 42: RESERVED / GALAXY NOT BAKED
                       │
                       └── new game seed generates its galaxy
```

The baked context is not necessarily a fully simulated universe. It is a stable, physically motivated description at the resolution needed for its role. Distant structures may be represented by aggregate data, fields, or rendered projections. They need not carry individual high-detail stars unless a later capability specifically requires that.

## 3. Project the surrounding universe around the anchor

The cosmic context should be assembled into the six directions around the anchor cell, with consistent coordinates, scale, lighting assumptions, and boundaries. It should read as a continuous surrounding universe—not six unrelated sky images.

The generator works in canonical universe coordinates. Rendering is a projection of those coordinates relative to the observer and the 42nd-cell anchor; rendering must not become the source of truth. The same source data should support different viewpoints and display resolutions.

The words “render back to the center” describe the presentation goal: the player experiences the galaxy as the local focus, while the baked universe surrounds it. They do not require moving or distorting the actual cosmic coordinate system to make the camera happy.

## 4. New-game seed: the galaxy is discovered, not selected from a static map

When a new game begins, the player may supply a seed. That seed combines with canonical spatial coordinates and generation-version identifiers to determine the galaxy's initial state.

This retains the appeal of classic 4X exploration—unknown positions become meaningful discoveries—without relying on a fixed star map whose contents are merely randomized after placement. A coordinate is an address into a deterministic generation process, not a lookup into a pre-authored list of stars.

The same seed and generation version must reproduce the same initial galaxy regardless of:
- which region is visited first;
- whether generation runs on CPU or GPU;
- whether the player travels directly to a location or discovers it gradually;
- the order in which neighboring cells are requested;
- whether a client or server independently reconstructs the same initial region.

Generation version is part of the reproducibility contract. If the algorithm changes, old saves must retain their original interpretation or undergo an explicit migration.

## 5. Coordinate-addressed deterministic randomness

Use a faithful, locally implemented Squirrel3-style integer hash/random function as a deterministic building block. The implementation must be tested against known reference vectors and documented as a versioned part of the content-generation contract. Do not silently substitute `System.Random` or depend on call order.

The executable contract suite consumes the machine-readable vector list directly. Its nine fixed outputs include negative and signed-boundary positions plus the maximum unsigned seed, so the V3 primitive's two's-complement position conversion and modulo-2^32 arithmetic are checked at the edges as well as ordinary inputs. These vectors validate the SquirrelNoise3 primitive itself. Separate fixed SHA-256 and sample vectors exercise the implemented semantic feature identity and feature-keyed sampling contracts below; temporal event-keyed sampling is a separate contract over `SimulationEventId`.

A generated feature should derive its random stream from its **semantic address**, for example:

```text
world seed
+ generator version
+ universe cell (x, y, z)
+ nested subdivision path
+ feature domain
+ feature ordinal
→ deterministic random value(s)
```

The feature domain separates unrelated decisions. Changing the algorithm that chooses asteroid composition should not reshuffle the names of stars or the orbit of a planet merely because an extra random number was consumed elsewhere.

Prefer stateless coordinate hashing or independently keyed substreams over one global mutable random stream. This makes generation order-independent, reproducible, parallelizable, and suitable for on-demand expansion.

Squirrel3 is a deterministic hash-style pseudo-random generator, not a source of physical laws or cryptographic security. It chooses reproducible variation; the physical and authored rules determine whether the resulting arrangement is coherent.

## 6. Recursive 10 × 10 × 10 spatial refinement

Every cell can be subdivided into another (10 \times 10 \times 10) set of child cells, each one-tenth the parent's linear dimensions. Each child has an integer local coordinate and a path back to its ancestors.

```text
Universe
└── 1,000 first-level cells
    └── selected cell
        └── 1,000 child cells
            └── selected child
                └── 1,000 further cells
                    └── ... continue as needed
```

The hierarchy can continue as far as the domain and numerical representation allow: galactic regions, star systems, stellar neighborhoods, stars, planets, moons, asteroids, surface regions, structures, and smaller physical components. This is a spatial addressing and refinement model, not a promise that every level uses the same physics or that infinite numerical precision exists.

Each level must define:
- parent-relative and canonical coordinates;
- scale and units;
- boundaries and child addressing;
- generation domain and version;
- physical model appropriate to that scale;
- what is stored, what is derived, and what may be regenerated;
- how child state aggregates into parent summaries.

Avoid using floating-point world position as the only identity. Stable integer paths or equivalent exact address keys prevent precision loss and make distant objects reproducible. Convert to observer-relative floating-point coordinates for simulation and rendering when appropriate.

### Implemented address navigation semantics

The current raWWar address type now exposes hierarchy navigation directly:

- `Parent` returns the immediate parent address, or `null` for a depth-zero galaxy cell.
- `AtDepth(n)` returns the exact root-to-depth prefix, including the root at depth zero and the current address at its own depth.
- `IsAncestorOf(other)` is strict: an address is not its own ancestor.
- `Contains(other)` is inclusive: it accepts the same address and every descendant, but not an ancestor or sibling.

These operations use the ordered integer child path and do not convert it into floating-point coordinates, flatten it into an ambiguous ordinal, or alter the immutable V1 wire encoding. They establish the raWWar-owned parent/child traversal contract needed by future address-to-domain mapping. They do **not** define a mapping to Physics icosphere triangles, voxel chunks, physical footprints, or GPU pages; those remain separate versioned integration contracts.

Executable positive and negative checks cover root behavior, parent lookup, depth-prefix selection, strict ancestry, inclusive containment, sibling/root separation, and invalid depth rejection.

Run the [hierarchical spatial-address example](../examples/HierarchicalSpatialAddress/Program.cs) to see these operations in a complete executable path alongside canonical V1 encoding/decoding and stable digest verification. Its project targets .NET 8 and references the repository's actual raWWar project. The example proves address traversal and identity contracts; it does not create physical positions or map addresses to external topology.

### Implemented semantic generated-feature identity

The raWWar domain now composes the five required generation inputs into a stable feature identity through `GeneratedFeatureId.CreateV1`:

1. unsigned 64-bit world seed;
2. exact generator-version string;
3. canonical hierarchical spatial address encoded with the immutable `RWSA` V1 codec;
4. exact, case-sensitive feature-domain string;
5. unsigned 64-bit feature ordinal within that domain and address.

The V1 identity preimage is an explicit binary record: ASCII `RWFI`, version byte `1`, the world seed as unsigned 64-bit big-endian, then length-prefixed UTF-8 generator version, length-prefixed canonical address bytes, length-prefixed UTF-8 feature domain, and unsigned 64-bit big-endian feature ordinal. SHA-256 of those bytes is the uppercase hexadecimal identity. UTF-8 encoding is strict; malformed UTF-16 is rejected rather than silently replaced.

This makes the semantic key independent of generation request order, global random-call order, discovery order, camera state, and presentation. Different feature domains are independently keyed: adding or changing a star-system feature does not renumber an unrelated planetary-orbit feature. A caller may use the resulting identity to key derived generation streams, but this type itself is an identity—not a random sample, physical coordinate, topology locator, or authentication mechanism.

The identity deliberately composes existing contracts rather than replacing them:
- `HierarchicalSpatialAddressCodec` owns canonical spatial-address bytes.
- `SquirrelNoise3` owns the versioned stateless 32-bit pseudo-random primitive.
- `GeneratedFeatureId` owns semantic identity for one generated feature.
- `SimulationEventId` owns identity for a logical event occurrence over time.

The executable contract suite fixes a SHA-256 reference vector and verifies that each of the five inputs independently changes the identity, that decoded-equivalent addresses preserve it, that feature domains remain distinct, and that malformed UTF-16 is rejected independently in both the generator-version and feature-domain inputs. This is the first implemented semantic feature-key composition; it does not claim that galaxy content generation, physical feature placement, or GPU generation is complete.


### Implemented deterministic generated-feature sampling

The semantic identity now feeds a separate stateless sampling API: `GeneratedFeatureSampler`. This keeps identity and variation distinct:

- `GeneratedFeatureId.CreateV1` determines which generated feature is being described.
- `GeneratedFeatureSampler.SampleUInt32V1` derives one reproducible 32-bit sample from that feature identity and a caller-supplied 64-bit sample ordinal.
- `GeneratedFeatureSampler.SampleUnitIntervalV1` maps that exact UInt32 value to the half-open interval `[0, 1)` by dividing by `2^32`.

The V1 sample mapping decodes the 32-byte feature digest, XOR-folds its eight big-endian UInt32 words into the SquirrelNoise3 seed, reinterprets the low 32 bits of the sample ordinal as the signed position, and XORs the high 32 bits into the folded seed. It is stateless: requesting sample 100 before sample 2 does not alter either result, and no mutable global random stream exists.

The output is a 32-bit deterministic sample, not a unique identity, cryptographic value, physical law, or statistical-quality guarantee. Different feature identities can collide in a 32-bit sample space; use the full `GeneratedFeatureId` whenever identity is required. The algorithm, digest folding, ordinal mapping, and unit conversion are recorded in [the machine-readable generation contract](../data/galaxy-generation-contract.json). Changing any V1 rule requires a separately versioned sampler rather than silently changing existing worlds.

The executable contract suite fixes sample vectors for ordinal 0, ordinal 1, and ordinal 2^32, verifies request-order independence and the unit-interval boundary, and rejects malformed or missing feature identities. The [hierarchical spatial-address example](../examples/HierarchicalSpatialAddress/Program.cs) prints the feature identity and first samples. This is a reusable deterministic generation primitive; it does not yet generate star systems, choose physical placements, or claim GPU/CPU cross-platform execution parity.


### Implemented event-keyed deterministic sampling

Temporal event identity and deterministic sampling now compose without conflating their responsibilities:

- `SimulationEventId.Create` owns the logical occurrence key: world seed, simulation-model version, canonical entity/region address bytes, exact event domain, event ordinal, and domain-defined logical-time key.
- `SimulationEventSampler.SampleUInt32V1` folds the full 256-bit event identity digest into the SquirrelNoise3 seed and combines a caller-supplied UInt64 sample ordinal using the same explicit low-word position / high-word seed mapping as generated-feature sampling.
- `SimulationEventSampler.SampleUnitIntervalV1` maps the UInt32 result to the half-open interval `[0, 1)` by dividing by `2^32`.

This gives one logical event a stable, stateless sequence of independently addressable samples. Re-evaluating the same event and sample ordinal returns the same value; changing the event's world, model, address, domain, ordinal, or logical-time key changes its identity and therefore its sample stream. The event identity is not a random value, and the sampler does not decide whether an event is eligible, define a probability distribution, commit consequences, or make the event history durable.

The machine-readable contract fixes reference outputs for sample ordinals 0, 1, 2^32, and UInt64.MaxValue. Executable checks reconstruct the event identity from the declared fields and recompute each sample. Event identity is occurrence-based and excludes payload bytes; conflicting content does not silently create a second random stream. V1 is immutable: changing digest folding, ordinal mapping, primitive, or unit conversion requires a separately versioned sampler. The output remains a 32-bit deterministic sample—not a unique identifier, cryptographic value, physical law, or statistical-quality guarantee.


## 7. Deterministic generation is not a substitute for physics

The seed supplies reproducible initial variation. It does not make every random arrangement physically plausible.

Generation should proceed through constraints and dependencies. For example, star properties constrain plausible system environments; stellar radiation and gravity affect orbital conditions; planetary composition and formation history constrain later properties; local geology and environment constrain resources. The exact models may be approximations, but their assumptions should be explicit and internally consistent.

A useful conceptual pipeline is:

```text
seed + spatial address
        ↓
deterministic candidate properties
        ↓
domain constraints and physical approximation
        ↓
coherent generated structure
        ↓
compact authoritative description
        ↓
on-demand detail and presentation
```

Use the appropriate model for the question. A galaxy-scale generator does not need to integrate every orbit at fine time steps. A focused orbital simulation may need much greater fidelity. Approximation is a deliberate resolution choice, not permission for contradictory outcomes.

## 8. Generation, baking, discovery, and persistence are different operations

| Operation | Responsibility |
|---|---|
| Generate | Derive initial content from seed, address, version, and constraints |
| Validate | Reject or repair invalid combinations and record the rule applied |
| Bake | Store stable far-field representations and expensive reusable results |
| Discover | Decide what the player or faction has observed and learned |
| Simulate | Advance authoritative state and produce consequences |
| Persist | Save changes that must survive unloading or reconstruction |
| Render | Project current state for an observer; never define authoritative existence |

A generated star may exist before any faction discovers it. Discovery is player/faction knowledge, not the creation of the star. Likewise, a rendered star is a view of a world record or deterministic generated result, not the world record itself.

## 9. What happens when the player enters a region?

An unresolved region can be reconstructed from its address and generation version, then expanded to the fidelity required by the current event horizon.

```text
unvisited address
    → deterministic generation
    → constraints / validation
    → coarse regional summary
    → focused expansion when needed
    → simulation and persistent consequences
    → compact summary when attention moves away
```

Once a generated region has been affected by play, it is no longer safe to regenerate it as though nothing happened. Persist authoritative changes: ownership, discoveries, battles, destroyed or built assets, depleted resources, faction decisions, and other consequences. Immutable seed-derived properties can be recomputed; mutable history must be retained or represented by a lossless-enough authoritative record.

> **Regenerate what is immutable. Persist what the galaxy has lived through.**

## 10. Physics and deterministic randomness across scales

A consistent seed/address contract lets us create content on demand without precomputing every object. It also enables tests such as:

- request the same cell in different orders and compare results;
- generate the same region on different machines and compare canonical data;
- refine a parent and verify child bounds and coordinates;
- verify that sibling feature domains do not perturb one another;
- check that physical constraints hold across generated systems;
- compare baked context against source-generation metadata;
- load, unload, and reconstruct a modified region without losing its history.

For cross-platform reproducibility, specify integer widths, overflow behavior, byte order where serialized, coordinate encoding, and numeric tolerances for physical calculations. Integer hash results can be bit-identical; floating-point physics may require a separately defined determinism contract.

## 11. Relationship to simulation scale and event horizons

The spatial hierarchy and the simulation hierarchy complement each other, but they are not the same thing.

- **Spatial hierarchy:** where something is and how its region subdivides.
- **Simulation horizon:** how much detail and how many updates are justified now.
- **Knowledge state:** what each actor has discovered.
- **Persistence state:** what has changed and must not be forgotten.

A remote star system may have a precise deterministic address but only a coarse strategic summary while distant. A nearby asteroid may be expanded into detailed geometry and physical interactions. A remote battle can remain causally active without every soldier running at the same frequency as a soldier on screen.

See [Simulation Scale and Memory Model](SIMULATION_SCALE_AND_MEMORY.md).

## 12. Decisions to preserve as explicit configuration

The architecture establishes the direction, not arbitrary final constants. Keep these as versioned configuration or implementation decisions:

- the canonical ordering and coordinate mapping for the 1,000 universe cells;
- physical dimensions and unit conventions for each hierarchy level;
- the exact galaxy-generation domain and its relationship to cell 42;
- the Squirrel3-compatible implementation and test vectors;
- generator versions and migration rules;
- physical approximations used at each scale;
- baked-context formats and visual projection strategy;
- which generated properties are immutable versus persistent;
- deterministic guarantees for CPU, GPU, and distributed execution.

The anchor cell is fixed by design. The contents of the galaxy are not fixed until the seed and generation rules produce them.

## Central principle

> **One stable cosmic address space. One reproducible generation contract. Many levels of physical detail. A galaxy that is generated for each new game—and a universe that remembers what happens after play begins.**


## 13. A cell is a stable address, not a rerolled scene

The player-facing invariant is simple: **look away, travel away, return later—the same address still describes the same place.** Camera movement, scrolling, zoom, loading, unloading, or visiting neighboring cells must never reroll a star system or move it merely because it was requested in a different order.

The generator is a deterministic function of an address and a generation contract:

```text
InitialCell = Generate(worldSeed, generatorVersion, canonicalCellAddress)
```

Within that cell, each generated feature receives its own semantic address. A star, orbit, planet, moon, asteroid belt, or sister galaxy is not identified by the order in which code happened to discover it. It is identified by its stable address and feature domain.

Static does not mean frozen for all time. It means **initial identity and placement are stable**. A planet's orbit, a ship's trajectory, a battle, a factory, and a faction can change when simulation time advances and their authoritative rules say they should. Those changes are state transitions—not side effects of rendering or revisiting a cell.

Separate four things:

- **Existence:** deterministic generated identity and initial properties.
- **Observation:** what the player can currently see.
- **Simulation:** what changes as time advances.
- **History:** what must remain true after unloading and reconstruction.

The renderer may cull, simplify, or reproject an object. It must not create a new object identity or change the authoritative state.

## 14. Time-ordered probability: choose outcomes without losing reproducibility

“Time-ordered probability equation” is a useful working hypothesis for the simulation. It should not mean that every frame rerolls the universe. The model needs two layers:

1. **Deterministic initial conditions:** the seed and stable address determine the same initial candidate state.
2. **Ordered state transitions:** at simulation time (t), an FSM evaluates the current state, available actions, physical constraints, and event conditions. If several outcomes are possible, a deterministic random value keyed to that event may select among them.

A compact conceptual form is:

```text
S(t + Δt) = Transition(
    S(t),
    Δt,
    physical constraints,
    active FSMs,
    EventRandom(seed, address, event type, event ordinal, time key))
```

For a probabilistic event with conditional probability (p), map a stable event-keyed integer to a documented uniform interval and compare it with (p). The event key must identify *which decision at what logical time* is being evaluated. Do not use frame number or call order unless the simulation contract deliberately makes those authoritative: variable frame rates, parallel execution, and different observation orders would otherwise change outcomes.

For an event whose probability varies over time, define the time step and the conditional hazard or transition probability explicitly. In a simple discrete model, the chance of an event during step (k), conditional on its not having occurred earlier, is (p_k). The cumulative chance by step (n) is:

```text
P(event by n) = 1 - product(k = 1..n, 1 - p_k)
```

This is a modeling option, not a claim that every physical process is memoryless or follows this formula. Select the right model for the phenomenon. Deterministic hashing makes the sampled choices repeatable; it does not prove that the probability model describes nature correctly.

**FSMs provide the ordered state transitions.** They define when a decision becomes eligible, what state it reads, what outcome it commits, and what consequences follow. Randomness supplies a reproducible choice only where the model calls for one. A transition should be committed once for its logical event, not rerun because the camera moved or a region reloaded.

## 15. Sister galaxies are real destinations, not skybox decoration

The baked cosmic context includes sister galaxies outside cell 42. In a single-player game, the player may choose to pilot a starship toward one. We should not implement a magical invisible wall at the edge of the playable galaxy.

Instead, travel feasibility emerges from distance, route conditions, propulsion capability, and remaining resources. The outermost consequential object or region can provide a natural point at which the crew warns that the next leg is not currently feasible. The warning is advisory: the player remains in control and may continue, turn back, wait, refit, or accept the consequences.

A sample in-world warning:

> “Sire, the next navigational landmark is beyond our present jump budget. The route requires an estimated 1,240 jumps under this drive model; our current reactor reserve supports 86 at this load. We can proceed, but we cannot promise a return voyage.”

Those numbers are illustrative only. Runtime estimates must be computed from the actual ship configuration, route, drive model, load, fuel/reactant availability, and reactor condition—not copied from narrative text.

A useful feasibility calculation is:

```text
RequiredJumps = RouteCost(distance, obstacles, driveModel, shipConfiguration)
AvailableJumps = JumpBudget(reactorState, storedEnergy, fuel, load, safetyReserve)
Margin = AvailableJumps - RequiredJumps
```

The result informs the warning and the player's decision; it is not automatically a movement lock. If the player presses on, the simulation should continue to produce physical consequences: depletion, reduced power, inability to make another jump, drift, distress, or other outcomes supported by the ship's actual design. Do not guarantee any particular consequence unless the model establishes it.

The travel model must distinguish **a galaxy boundary** from **a cell boundary**. Crossing a recursive spatial cell boundary is an addressing operation, not a wall. Leaving cell 42 means leaving the galaxy's reserved generation region and entering the already-defined cosmic context or an explicitly expandable region. The player can travel into that context. If the destination needs finer detail, expand it deterministically from its own stable address and the relevant generator version.

For single-player, generation can happen locally on demand. The same seed/address/version contract still applies, and any player-caused changes to visited sister-galaxy regions must be persisted just like changes inside the home galaxy.

## 16. Invariants to test

- Requesting a cell in any order produces the same initial canonical data.
- Camera movement, zoom, culling, and reload do not reroll or relocate objects.
- Advancing simulation time changes only state authorized by simulation rules.
- Each probabilistic decision has a stable event identity and explicit logical time.
- Replaying the same saved state and ordered event stream reproduces the same outcomes within the documented determinism contract.
- Repeated evaluation of one already-committed event does not apply its consequence twice.
- Crossing a cell boundary does not itself create a travel barrier.
- Sister-galaxy travel warnings are calculated from current route and vessel state, and do not silently disable player movement.
- Unvisited cosmic context can be regenerated; visited and modified regions preserve authoritative history.


## 17. The galaxy is a time-dependent world, not a static star map

The stable-address rules above define what an entity is and how its initial conditions can be reconstructed. They do not mean the entity is frozen in place. Stars, planets, stations, and vessels have time-dependent states governed by their applicable motion models and consequential event history.

The conceptual query is F(x, y, z, t): evaluate what occupies or influences a position at a valid simulation time. For a specific entity, reconstruct/evolve its state from canonical initial conditions, a versioned motion model, and ordered applicable events. The query must not advance time merely because a player looks, pans, zooms, or asks for another region.

This is also the bridge between simulation and presentation:
- A 2D galaxy map is a projection of 3D state, not the universe's storage format.
- A planet's orbital position changes with simulation time while its identity and seed-derived initial conditions remain stable.
- An orbital station view evaluates station and planet at a consistent time and coordinate frame, then derives the visible hemisphere, illumination, occlusion, textures, and GUI overlays.
- Texture and mesh generation may be cached or refined on demand; those representations never become the authority for identity or physical motion.
- The simulation's time range is explicitly bounded by each domain's epoch, model, history, and supported reconstruction horizon. It does not promise arbitrary travel back to the beginning of the universe.

The detailed contract is in [Spatiotemporal World Model and Observation](SPATIOTEMPORAL_WORLD_MODEL_AND_OBSERVATION.md). It distinguishes stable identity, initial conditions, motion, live state, history, observation, and presentation—and defines the tests needed to keep them from becoming entangled.


## 13. Authored campaigns and civilization lineage

The galaxy-generation contract supports two content-creation policies over the same world model. **Single-player campaigns are authored and curated**: a campaign manifest can pin important systems, colonies, faction origins, historical events, starting conditions, and knowledge while allowing explicitly declared variation elsewhere. **Multiplayer galaxies are automatically generated** from a seed, versioned rules, and scenario constraints.

This distinction belongs to campaign content, not a separate simulation engine. Both modes retain stable spatial identity, deterministic generation, physical constraints, ordered events, and persistent history.

Civilization and faction ancestry is modeled as a lineage graph. Colonies may remain dependent, become culturally distinct, secede, reunify, or become successor states when causal history supports the transition. All raWWar factions share human biology; divergence comes from migration, industry, environment, institutions, conflict, trade, and choices. Inheritance can include industrial standards, shipbuilding practices, doctrine, institutions, and unresolved claims, but does not guarantee political alignment.

The machine-readable contracts are [Campaign Galaxy Manifests](../data/campaign-galaxy-manifests.json) and [Civilization Lineages](../data/civilization-lineages.json). The full authoring and validation design is in [Authored Galaxies, Campaigns, and Lineage](AUTHORED_GALAXIES_CAMPAIGNS_AND_LINEAGE.md).

A campaign author can pin facts, constrain generated properties, permit seeded variation, override a generated candidate with a recorded reason, validate chronology and feasibility, and distribute a versioned manifest. Once play begins, the history of the world must be persisted rather than silently regenerated from the original seed.
