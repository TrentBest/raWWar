# Starbase world archetype

**Status:** candidate reusable world archetype; not established canon or a claim of an implemented 3D simulation  
**Owner:** raWWar Experience defines each starbase's identity, purpose, history, and authored content. Shared Workshop libraries own reusable simulation, rendering, input, and presentation machinery.  
**Relationship:** extends the [station-to-surface experience](STATION_TO_SURFACE_EXPERIENCE.md), follows the [high-quality 3D implementation plan](STARBASE_3D_IMPLEMENTATION_PLAN.md), and depends on the [Renderer / Visualize / Physics integration contract](RENDERER_VISUALIZE_PHYSICS_INTEGRATION.md).

## Purpose

Starbases are common infrastructure across the raWWar galaxy. They are persistent places where ships, crews, civilians, organizations, trade, repair, research, military command, and local politics intersect.

A starbase is not merely a menu, a mission lobby, or a static object in orbit. It is a world location with an exterior, approach and traffic space, docking infrastructure, internal districts, people, services, physical systems, and a history. The player should be able to arrive, observe, dock, disembark, move through the installation, use its services, encounter its inhabitants, and depart while the same world identity persists.

The first raWWar orbital hangar should become one concrete starbase instance. Later starbases should reuse the same world rules and interaction contracts while differing in scale, purpose, engineering, ownership, condition, and history.

## Design principles

1. **One galaxy, persistent places.** Starbases occupy stable galactic and local spatial identities. Travel, docking, damage, construction, ownership, and service history must not reset merely because the player changes scenes or observers.
2. **A place before a feature list.** Players encounter the base as an explorable place. Interfaces should be diegetic where practical: signs, traffic beacons, terminals, windows, comms, service counters, maintenance panels, and people.
3. **Shared construction rules, distinct identities.** Reuse structural and operational systems; do not stamp identical stations across the galaxy. Faction doctrine and local conditions should influence layout, security, materials, repairability, traffic control, and service availability—not only colour and decals.
4. **Simulation owns truth.** Physics owns physical evolution and contact; Renderer selects observer-relative representation and workload; Visualize owns presentation execution; raWWar owns world meaning and authored identity. A visual effect must not become authoritative physical state.
5. **Scale follows relevance.** The same base can be represented as a galactic map marker, orbital silhouette, detailed docking approach, exterior walkaround, hangar, corridor, workshop, or individual control. Stable identity survives each representation transition.
6. **Evidence stays visible.** Distinguish authored geometry, procedural content, simulated state, decorative effects, and unimplemented ambition. Never describe a CSS perspective scene or a static diagram as a live 3D starbase.

## Candidate starbase composition

A starbase is assembled from configurable modules. Not every installation needs every module, and modules may be distributed across multiple structures, ships, rings, platforms, or tethered facilities.

| Domain | Candidate contents | Operational questions |
|---|---|---|
| Traffic and approach | Navigation beacons, approach corridors, traffic control, holding patterns, tug routes, emergency exclusion zones | Who may approach, where may they wait, and what happens during congestion or an incident? |
| Docking and transfer | Berths, clamps, airlocks, cargo transfer, passenger transfer, fuel and propellant connections | What vessel classes fit, what interfaces are compatible, and what is damaged or unavailable? |
| Hangars and craft services | Shuttle bays, fighter decks, maintenance gantries, inspection pits, launch/recovery systems | Which craft are assigned, serviced, stored, or ready to launch? |
| Habitation | Crew quarters, civilian districts, mess halls, recreation, markets, public spaces | Who lives here, what routines do they follow, and how does population change? |
| Command and security | Command spaces, operations rooms, patrol posts, checkpoints, brig, emergency response | Who controls the installation, what jurisdiction applies, and how is authority contested? |
| Life support and environment | Pressure zones, atmosphere processing, water, waste, thermal control, radiation protection, fire isolation | Which compartments are safe, degraded, isolated, or under repair? |
| Power and industrial plant | Reactors or other power sources, distribution, heat rejection, fabrication, machine shops, salvage processing | What loads can be supported and what failures cascade? |
| Logistics and commerce | Warehouses, manifests, markets, freight staging, supply depots, customs | What is in stock, what is scarce, and what is delayed or contested? |
| Medical and rescue | Clinics, trauma care, quarantine, rescue craft, evacuation routes | What capacity exists and what happens when it is exceeded? |
| Research and specialist work | Laboratories, observatories, test chambers, training facilities, archives | What is being studied, who has access, and what risks are contained? |

These are reusable domains, not a mandatory checklist. A small frontier outpost may combine many functions in a few pressure modules. A major naval starbase may separate them across an extensive orbital complex. A damaged or blockaded installation may have inaccessible or repurposed areas.

## Spatial hierarchy and identity

The world model should support nested, stable identities without requiring one giant monolithic mesh:

- **Galaxy / region / star system** — strategic location and navigation context.
- **Orbital neighbourhood** — planet, moon, rings, debris, traffic lanes, nearby stations, and navigational hazards.
- **Starbase** — persistent installation identity, ownership, operating state, and history.
- **Structure / module** — ring, spine, dock, hangar, habitation block, industrial plant, antenna, or attached vessel.
- **Compartment / space** — pressure zone, corridor, room, bay, control deck, or public area.
- **Entity / component** — people, ships, machinery, cargo, doors, fixtures, and interactive equipment.

The authoritative world snapshot must retain stable IDs, revisions, time, explicit coordinate-frame metadata, and provenance for physical or authored state. Do not create competing raWWar-only versions of Renderer, Physics, or Visualize contracts. Agree public DTOs with the owning repositories before adding cross-library types.

A station may use rotating habitation structures, artificial gravity, non-rotating industrial sections, or other fictional engineering choices. These are per-design decisions with explicit mechanical implications, not universal assumptions. Docking interfaces between rotating and non-rotating sections need a coherent transfer solution.

## Persistent operating state

The starbase should have state beyond its visible geometry. Candidate state domains include:

- ownership, command authority, treaties, access rules, and contested control;
- population, crew assignments, visitors, occupations, qualifications, and routines;
- vessel arrivals, departures, berth reservations, cargo, and passenger manifests;
- inventories, production, maintenance queues, repair parts, and resource constraints;
- power, thermal load, pressure zones, life support, structural integrity, and damage;
- security posture, alerts, incidents, emergency services, and restricted areas;
- construction, refit, expansion, salvage, and long-running projects;
- local economy, reputation, faction relationships, and historical events.

Not every domain must be simulated at full fidelity at all times. The implementation must declare which state is authoritative, which is approximated, which is authored, and which is presentation-only. Important changes should be recorded through the world/event history and survive save/load and observer changes.

## People and activity

A starbase should feel inhabited because work and routines produce observable consequences, not because every corridor is filled with decorative crowds.

Examples include:
- traffic controllers coordinating inbound ships;
- tug crews guiding vessels into berths;
- mechanics inspecting, repairing, and testing craft;
- cargo teams moving supplies between transfer points and stores;
- medics responding to injuries and scheduled care;
- security personnel checking access and investigating incidents;
- researchers conducting experiments with controlled access;
- residents eating, resting, trading, training, socializing, and moving between shifts.

Population detail should be observer-relative. Nearby named characters can have persistent identity and detailed behaviour; distant workers can be represented as aggregated activity when individual detail is not relevant. Promotion and demotion must preserve identity and meaningful state.

## Player experience

A starbase should support several connected modes of participation:

1. **Discover** — identify the installation from the system map, learn who operates it, and understand why it matters.
2. **Approach** — observe its scale, traffic, defensive posture, exterior condition, and nearby celestial body.
3. **Request access** — communicate, receive instructions, wait in a holding pattern, or face denial and inspection.
4. **Dock** — use a compatible berth, shuttle, tug, or automated docking process with clear physical and procedural feedback.
5. **Disembark and explore** — walk through hangars, corridors, public districts, and authorized workspaces using the same first-person/VR semantic interaction model.
6. **Participate** — repair, trade, train, research, command, socialize, investigate, accept work, or simply observe.
7. **Respond to change** — experience traffic incidents, shortages, damage, construction, political shifts, emergencies, and other events as they affect the same installation.
8. **Depart** — undock and transition back into the same orbital and galactic world, retaining identity and history.

A base is not required to offer every activity. Its services and access should follow its actual purpose, capabilities, staffing, condition, and political situation.

## Visual and audio identity

The exterior silhouette should communicate function and scale at a distance. Close views should reveal real structural depth: trusses, pressure modules, docking hardware, radiators, antennas, windows, hull plates, service craft, lighting, and signs of age or repair.

Faction and operator design languages should affect engineering choices. A militarized base, commercial hub, research station, remote mining outpost, and civilian refuge should not be interchangeable geometry with different decals.

Interior spaces should use coherent dimensions, collision, lighting, acoustic zones, pressure boundaries, and navigation. Ambient audio should be generated from actual local activity where possible: machinery, ventilation, traffic calls, work crews, public announcements, alarms, and environmental conditions. A cinematic opening may introduce a base with original music and voice, but the cinematic is an introduction to a place the player can then enter—not a substitute for the explorable world.

## First implementation slice: Starbase 01

The first starbase should grow from the existing raWWar hangar-to-shuttle experience rather than become a disconnected sample.

1. Establish one named-but-provisional starbase instance with stable world and entity identities. Do not promote a candidate name or faction to canon without creator confirmation.
2. Build a real 3D exterior silhouette and orbital context using the Renderer/Visualize integration path.
3. Establish the approach volume, traffic/holding space, and one docking interface.
4. Connect the exterior dock to the existing hangar identity; the hangar is a location within the starbase, not a separate unrelated scene.
5. Retain the first-person hangar exploration, Shuttle 07 boarding, walkable cabin, pilot seat, and departure sequence as one continuous Experience.
6. Add a small number of operational systems with real state: berth occupancy, access state, hangar/airlock state, and one maintenance or service activity.
7. Add a handful of named or role-based inhabitants whose actions are visible and tied to work.
8. Test a persistent change—such as a berth becoming occupied, a damaged service door being isolated, or a shuttle being under maintenance—across save/load and observer changes.
9. Demonstrate representation changes from system-scale overview to exterior approach to hangar/interior without losing world or entity identity.
10. Record independent evidence for geometry/presentation, physical behaviour, interaction, persistence, and performance.

The first slice is deliberately small. It proves the reusable seam before adding a sprawling station, large population, complex economy, or galaxy-wide traffic simulation.

## Reuse across the galaxy

Each instance should be data-driven and assembled from shared module and service definitions, but the instance owns its specific identity and authored choices. Variation can include:

- purpose: naval, commercial, industrial, research, civilian, frontier, repair, logistics, diplomatic, or mixed;
- scale: outpost, small station, regional hub, major starbase, or system capital;
- environment: planetary orbit, moon orbit, Lagrange region, asteroid field, deep space, or other explicitly supported setting;
- operator: faction, House, corporation, alliance, independent community, or contested authority;
- condition: new, mature, expanding, under repair, damaged, blockaded, abandoned, or reclaimed;
- architecture: modular spine, ring, cluster, tethered platforms, rotating habitat, carved asteroid, or hybrid construction;
- service capability, population, security posture, traffic volume, and local history.

Variation must be meaningful and reproducible. Generated installations should retain stable seeds/identity and a record of the source rules used to create them. Authored installations may override any generated choice with explicit provenance.

## Technical ownership and non-goals

- **raWWar Experience:** starbase identity, authored layout/content, mission and service meaning, local actors, access rules, and experience lifecycle.
- **Physics:** authoritative physical evolution, contact, forces, motion, and supported environmental behaviour; no graphics API dependency.
- **Renderer:** observer context, representation selection, work budgeting, and backend-neutral frame data; no mutation of Physics state.
- **Visualize:** presentation resources, real-time 3D execution, GPU submission, and visual effects.
- **Host / MicroBundle composition:** provider discovery, lifecycle, authoritative commits, persistence integration, and bridges between the libraries.
- **UserIO / Gesture:** semantic intent from desktop, controller, or VR input; input devices do not directly authorize world state changes.

This document does not introduce a new renderer, physics engine, coordinate convention, public cross-repository DTO, package-version shape, or claim of a finished 3D implementation. It does not authorize releases, deployments, merges, or branch cleanup.

## Acceptance gates

- [ ] One persistent starbase identity is addressable from the galaxy and local world.
- [ ] Coordinate frames, units, transform conventions, and time metadata are explicit and tested.
- [ ] Exterior, dock, hangar, and interior share one world snapshot and stable entity identities.
- [ ] A real 3D Visualize presentation path consumes the agreed Renderer-owned output.
- [ ] Physical state and presentation-only effects are distinguishable.
- [ ] At least one physical or operational state change is authoritative, replayable, and persistent.
- [ ] Docking/access interactions use semantic UserIO intents and explicit authorization.
- [ ] A representation transition preserves identity and meaningful state.
- [ ] One inhabited work routine has observable, testable consequences.
- [ ] Performance evidence separates CPU work, GPU work, and presentation latency.
- [ ] The same archetype can produce a second distinct starbase without copying a bespoke scene implementation.
