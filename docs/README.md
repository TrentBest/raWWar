# raWWar — Design Documentation

This directory is the design and production knowledge base for the raWWar Experience.

## Choose your reading path

The Markdown files are the navigation layer for the Experience: start with the human promise, learn what the player inhabits, then descend into systems and implementation evidence. The asset catalogue and experiments support that journey; they are not a substitute for explaining the game.

1. **Understand the intent** — [Vision and Pillars](VISION_AND_PILLARS.md) for the north star, then the [Game Design Bible](GAME_DESIGN_BIBLE.md) for creator-established design truth.
2. **Explore the Experience** — the [Game Design Document](GAME_DESIGN_DOCUMENT.md) is the comprehensive player-facing and production description; use [Player Roles](PLAYER_ROLES.md), [Persistent Universes](PERSISTENT_UNIVERSES.md), [Narrative Design](NARRATIVE_DESIGN.md), and [UX and Interaction](UX_AND_INTERACTION.md) to explore specific aspects.
3. **Understand the living world** — follow [Systems Design](SYSTEMS_DESIGN.md), [World Model and Observer-Relative Presentation](SPATIOTEMPORAL_WORLD_MODEL_AND_OBSERVATION.md), and the focused world, campaign, logistics, soldier, vehicle, and structure documents below.
4. **Understand the enabling technology** — read [Experience Architecture](EXPERIENCE_ARCHITECTURE.md) before [Technical Design](TECHNICAL_DESIGN.md), then follow the specific FSM_COS, MicroBundle, Gesture, renderer, data, persistence, and host boundaries relevant to the question.
5. **Inspect evidence and next work** — use [Examples](../examples/README.md), [Visual Asset Catalogue](images/README.md), [Production Plan](PRODUCTION_PLAN.md), [TODO](../TODO.md), and [Open Questions](OPEN_QUESTIONS.md). A concept, a generated asset, a passing test, and a hosted playable slice are different evidence levels.

### Quick destinations

- **New to raWWar:** [Flagship Experience Story](FLAGSHIP_EXPERIENCE_STORY.md) → [Game Design Document](GAME_DESIGN_DOCUMENT.md).
- **Need the source of design truth:** [Game Design Bible](GAME_DESIGN_BIBLE.md).
- **Want to understand the platform boundary:** [Experience Architecture](EXPERIENCE_ARCHITECTURE.md).
- **Want to build or verify code:** [Technical Design](TECHNICAL_DESIGN.md) → [Examples index](../examples/README.md) → [Production Plan](PRODUCTION_PLAN.md).
- **Want the commander's daily experience:** [Command Headquarters and the Living Base](COMMANDER_HEADQUARTERS_AND_LIVING_BASE.md) — holographic war table, advisors, research funding, soldiers' downtime, and nested arcade Experiences.
- **Want the galaxy's history on screen and in the archives:** [Galactic History on Screen and in the Archives](GALACTIC_HISTORY_ON_SCREEN_AND_IN_THE_ARCHIVES.md) — school curricula, StoryBuilder adaptation, television series, lost battlefields, and provenance.
- **Want the implemented hangar inspection contract:** [Vehicle Inspection Catalogue and Selection](VEHICLE_INSPECTION_CONTRACT.md) — stable vehicle identity, full read-only authored configuration/crew/capacity/readiness/electronics and chassis engineering projection, preserved JSON value types, and revisioned selection semantics.
- **Want the reusable live model inspection direction:** [Live Model Preview Builder request](requests/REQUEST-FROM-raWWar-Visualize-LiveModelPreviewBuilder.md) — selectable subjects, large orbit/zoom inspection viewport, fixed celestial environment, and Visualize/GUI/Renderer ownership boundaries.
- **Want the multi-scale GPU world architecture:** [Multi-Scale GPU Cell World Architecture](MULTISCALE_GPU_CELL_WORLD_ARCHITECTURE.md) — canonical addresses, icosphere surface cells, sparse local volumes, soldier/vehicle/aircraft footprints, GPU field candidates, and the first proof plan.
- **Want the orbital-world direction:** [Starbase World Archetype](STARBASE_WORLD_ARCHETYPE.md), [Starbase 3D Implementation Plan](STARBASE_3D_IMPLEMENTATION_PLAN.md), and [Starbase 01 Cinematic Opening](STARBASE_CINEMATIC_OPENING.md) — persistent station design, staged 3D proof, and the planet-to-hangar blink handoff contract.
- **Want the immersive player target:** [First-Person Reality and Platform Contract](FIRST_PERSON_REALITY_AND_PLATFORM_CONTRACT.md) — MyVR-first embodiment, desktop FPS parity, browser/WebGPU capability gates, and the real 3D observer pipeline.
- **Want to inspect autonomous-development evidence:** [ADP CI evidence](ADP_CI_EVIDENCE.md) — exact run/attempt provenance, genuine contract TRX, artifact identities, and the independent CiAi trust boundary.
- **Want the flagship Pages story handoff:** [StoryBuilder narrative request](requests/REQUEST-FROM-raWWar-StoryBuilder-FlagshipPagesExperience.md) — orbital arrival, station/hangar, shuttle, pilot handoff, and surface transition.
- **Want the active StoryBuilder coordination record:** [StoryBuilder Pages coordination](STORYBUILDER_PAGES_COORDINATION.md) — maps raWWar's Pages story to canonical places, Stage beats, event/manuscript provenance, visual asset revisions, and verified implementation boundaries.
- **Need to know what is unresolved:** [Open Questions](OPEN_QUESTIONS.md) and [TODO](../TODO.md).

## Documentation standard

- [Per-file UML source documentation](UML/README.md) — source-backed type diagrams and an explicit coverage checklist; only the files marked documented have been audited so far.

- [Documentation Conformance](DOCUMENTATION_CONFORMANCE.md) — how raWWar applies the shared Workshop section identifiers, visual markers, evidence rules, architecture boundaries, and example requirements. The referenced [FSM_COS Documentation Standard](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/docs/ecosystem-documentation-standard/DOCUMENTATION_STANDARD.md) is currently a proposal under review; raWWar's conformance work is incremental, not a claim that every companion document has already been audited.

## Authority

The **Game Design Bible** records established design truth and creator decisions.

The **Game Design Document (GDD)** turns that truth into a working description of the player experience and production scope.

System-specific documents expand the design without silently changing canon.

## SURPS living warfare sourcebooks

- [The Russia–Ukraine War: Drone, Robotic, and Industrial Adaptation](books/russia-ukraine-war-drone-robotic-and-industrial-adaptation.md) — contemporary case study of drones, robotics, electronic warfare, industrial adaptation, and the ongoing human and civilian consequences.

- [raWWar SURPS Sourcebook Library](books/index.md) — domain-owned books on warfare and organized force, including historical conflicts, formations, bases, encampments, resupply, medicine, campaigns, and reusable technical manuals. SURPS composition remains explicitly opt-in.
- [Formations I–III](books/formations-i-land-forces.md) — land, naval, and air formations, including ghost-slot training and performance evaluation.
- [Bases and Encampments](books/bases-and-encampments.md) — camp and base layouts from mobile field camps to Roman castra and persistent installations.
- [The Art of Resupply](books/the-art-of-resupply.md) — the supply, repair, and sustainment network that keeps formations and bases operational.
- [Battlefield Medicine and the Casualty Chain](books/battlefield-medicine-and-the-casualty-chain.md) — casualty movement, medic HUD, ghost-action scoring, and fictional suit-integrated emergency equipment.

## Core design

- [Game Design Bible](GAME_DESIGN_BIBLE.md) — authoritative living design.
- [Universe Foundation and Campaign Zero](UNIVERSE_FOUNDATION.md) — creator-established galactic setting facts, unresolved canon boundaries, and the first Autonomous Development world target.
- [Imperial Summons campaign seed](../data/campaigns/imperial-summons.json) — first structured campaign entry point for the Autonomous Development pipeline.
- [Game Design Document](GAME_DESIGN_DOCUMENT.md) — comprehensive living master GDD.
- [Public Design Hub](DESIGN_HUB.md) — future WebPage presentation of the raWWar design.
- [Experience Architecture](EXPERIENCE_ARCHITECTURE.md) — how raWWar fits into FSM_API, MicroBundles, FSM_COS, AnyApp, UserIO, and the Workshop Renderer, including what raWWar deliberately does not reinvent.
- [Vision and Pillars](VISION_AND_PILLARS.md) — north star and non-negotiable principles.
- [Formation Assembly, Drill-Field Presentation, and Fall Out](FORMATION_ASSEMBLY_AND_RELEASE.md) — candidate visual and lifecycle contract for assembling soldiers into slots, recursively forming squads/platoons, and physically releasing positions.
- [Formation Coordinator Contract](FORMATION_COORDINATOR_CONTRACT.md) — deterministic formation-local slot planning, command-versus-observation separation, lifecycle invariants, interruption handling, and coordinator test matrix.
- [Player Roles](PLAYER_ROLES.md) — occupations, roles, and qualification-driven participation.
- [Persistent Universes](PERSISTENT_UNIVERSES.md) — long-term persistent-world vision.
- [Authored Galaxies, Campaigns, and Lineage](AUTHORED_GALAXIES_CAMPAIGNS_AND_LINEAGE.md) — deliberate single-player campaign construction, reproducible multiplayer generation, civilization ancestry, validation, and distribution.
- [Mapping the Milky Way](MAPPING_THE_MILKY_WAY.md) — evidence-backed galactic reference, Solar System placement, procedural population expansion, motion across time, and truthful navigation presentation.
- [Navigation Frames and Chart Evolution](NAVIGATION_FRAMES_AND_CHART_EVOLUTION.md) — how Earth-origin, Solar-System, stellar, and galactocentric chart frames evolve with navigation equipment, standards, uncertainty, and historical knowledge.
- [Contested History, Betrayal, and the Politics of Memory](CONTESTED_HISTORY_BETRAYAL_AND_MEMORY.md) — victor-written narratives, conflicting battle accounts, evidence provenance, betrayal, propaganda, cover-ups, and player-led historical investigation.
- [Embodied Interaction, Mechs, and Engineering Operations](EMBODIED_INTERACTION_MECHS_AND_ENGINEERING_OPERATIONS.md) — integrated overview of physical in-world UI, shared FPS/VR/input semantics, breathing Gesture guidance, componentized mechs, engineering logs, lockout/tagout, and measured renderer performance.
- [Diegetic Interaction and Physical Interfaces](DIEGETIC_INTERACTION_AND_PHYSICAL_INTERFACES.md) — physical controls, mounted screens, desktop/VR semantic parity, damageable interfaces, and repair work.
- [Mechs, Machines, and the Evolution of Warfare](MECHS_MACHINES_AND_WARFARE_EVOLUTION.md) — pilotable battle mechs and branching combat, industrial, research, extraction, and exotic-environment platforms.
- [Mech Cockpit and Pilot Interaction](MECH_COCKPIT_AND_PILOT_INTERACTION.md) — boarding, physical controls, optional motion-capture harness, interface failures, and shared desktop/VR actions.
- [Rendering Performance and GPU Budgets](RENDERING_PERFORMANCE_AND_GPU_BUDGETS.md) — mesh joining versus instancing, GPU budgets, VR frame deadlines, and reproducible benchmark requirements.
- [Humanity's Long History and the Discoverable Past](HUMANITYS_LONG_HISTORY_AND_DISCOVERABLE_PAST.md) — speculative history from Earth to the galactic Empire, science-fiction guardrails, and deep discoverable archives.
- [Galactic History on Screen and in the Archives](GALACTIC_HISTORY_ON_SCREEN_AND_IN_THE_ARCHIVES.md) — public curricula, historical adaptations, television series, and in-world discovery.
- [Command Headquarters and the Living Base](COMMANDER_HEADQUARTERS_AND_LIVING_BASE.md) — the commander's operational loop, research leadership, soldier recreation, nested Experiences, and platform boundaries.
- [Open Questions](OPEN_QUESTIONS.md) — unresolved design questions requiring elicitation.

## Spatiotemporal and runtime contracts

These documents define the world-model rules and implementation gaps. A design contract is not evidence that the runtime feature is already implemented.

- [Spatiotemporal World Model and Observer-Relative Presentation](SPATIOTEMPORAL_WORLD_MODEL_AND_OBSERVATION.md) — stable identity, explicit-time motion, observation-only queries, authoritative history, and rendering as a projection.
- [Coordinate Frames and Transform Contracts](COORDINATE_FRAME_CONTRACT.md) — required frame metadata, transform conventions, logical-time validity, and tests; canonical world-wide axes and handedness remain open.
- [Event History, Checkpoints, and Deterministic Replay](EVENT_HISTORY_AND_REPLAY_CONTRACT.md) — event identity versus ordering, idempotent commits, checkpoint boundaries, and replay acceptance tests.
- [Galaxy Generation and Spatial Refinement](GALAXY_GENERATION_AND_SPATIAL_REFINEMENT.md) — canonical hierarchical addresses, semantic generated-feature identity, stateless deterministic sampling, and the boundaries between generation, physics, persistence, discovery, and presentation.
- [Machine-readable galaxy generation contract](../data/galaxy-generation-contract.json) — executable-contract metadata, including address/identity/sampler reference vectors and explicitly unimplemented physical-generation requirements.

## Visual atlas

- [Visual Asset Catalogue](images/README.md)
- [Embodied mech control and engineering](images/rawwar-embodied-mech-control.svg) — shared action semantics, pilot control loop, physical engineering procedures, and performance limits.
- [Milky Way reference layers](images/rawwar-milky-way-reference-layers.svg) — observed data, inferred galactic structure, generated populations, and player-facing representation kept separate.
- [Advisor agency and consequences](images/rawwar-advisor-agency.svg) — how an advisor's agency, earned experience, warnings, physical outcomes, and persistent history connect.
- [Work kanban lifecycle](images/rawwar-work-kanban.svg) — the board as a projection of real work, with evidence-based transitions and blockers.
- [Science floor construction](images/rawwar-science-floor-construction.svg) — the physical prerequisites between proposing a lab and operating it.
- [Ship damage and salvage](images/rawwar-ship-damage-and-salvage.svg) — part hierarchy, directional effects, causal system failures, and surviving wreck components.
- [Faction ship design languages](images/rawwar-faction-ship-languages.svg) — candidate ship silhouettes showing how doctrine changes engineering, not just paint.
- [Authored campaign and civilization lineage](images/rawwar-authored-campaign-lineage.svg) — curated single-player and generated multiplayer creation paths, converging on one world contract and a branching human lineage graph.
- [Campaign history discoveries](../data/campaign-history-discoveries.json) — a data contract for physical evidence, archive access, contradictory records, and layered discovery.
- [Starship sizing, damage, and salvage](STARSHIP_SIZING_DAMAGE_AND_SALVAGE.md) — candidate reference ship, what is sized now, what remains unknown, and how to model persistent destruction.
- [Faction ship design languages](FACTION_SHIP_DESIGN_LANGUAGES.md) — how shared human missions produce recognizable faction-specific ship architecture, industrial signatures, tradeoffs, refits, and repair histories.
- [Experience architecture](images/rawwar-experience-architecture.svg) — what raWWar owns versus reusable Workshop machinery.
- [Engineering base cutaway](images/rawwar-base-cutaway.svg) — facilities, staffing, logistics, and infrastructure as one system.
- [Gesture sequence](images/rawwar-gesture-sequence.svg) — semantic intent becoming physical procedure and visible action.

## Production design

- [Systems Design](SYSTEMS_DESIGN.md) — systemic behavior and simulation concepts.
- [Narrative Design](NARRATIVE_DESIGN.md) — story, factions, environmental storytelling, and ambient life.
- [Art Direction](ART_DIRECTION.md) — original visual language, soldiers, equipment, vehicles, and environments.
- [Audio Direction](AUDIO_DIRECTION.md) — sound and music direction.
- [UX and Interaction](UX_AND_INTERACTION.md) — player interaction and information presentation.
- [Multiplayer Design](MULTIPLAYER_DESIGN.md) — cooperative, competitive, and persistent multiplayer.
- [Technical Design](TECHNICAL_DESIGN.md) — architecture, simulation, renderer, data, and persistence boundaries.
- [Production Plan](PRODUCTION_PLAN.md) — workstreams, capability milestones, and definition of done.

## Design discipline

Every document should distinguish:

- **Canon** — directly established by the creator.
- **Candidate** — proposed design awaiting confirmation.
- **Experiment** — something being tested.
- **Open question** — deliberately unresolved.

The purpose of this layer is to **edify, not mystify**: someone new to the project should be able to understand what raWWar is, why it works this way, and what remains to be discovered before reading implementation code.

## Working rule

The design should lead the implementation.

If implementation exposes a better possibility, record the possibility here first rather than allowing an implementation convenience to silently become game design.

- [Workshop Composition Boundary](WORKSHOP_COMPOSITION_BOUNDARY.md) — ownership rules for reusable Workshop MicroBundles versus raWWar domain content.


## Medicine and healing sourcebooks

- [Medicine and Healing: History, Practice, and Play](books/medicine-and-healing.md) — the new LOD 2 foundation for the raWWar medicine series, connecting historical healing, battlefield casualty care, medic roles and HUD design, fantasy restoration, and future medicine. It distinguishes clinical reality from fictional technology and game mechanics.

- [Healing Across the Centuries](books/healing-across-the-centuries.md) — a comparative world history of healing, care work, medical knowledge, institutions, war, public health, disability, and recovery.
- [Formations IV: Mounted and Cavalry Forces](books/formations-iv-mounted-and-cavalry.md) — mounted organizations, rider/mount relationships, remount and animal logistics, dismounted transitions, welfare, and historical variation.

- [Formations V: Mechanized and Armored Forces](books/formations-v-mechanized-and-armored-forces.md) — crewed platforms, dismounted personnel, readiness, maintenance, recovery, sustainment, and infrastructure as one formation system.

- [Formations VI: Orbital and Space Forces](books/formations-vi-orbital-and-space-forces.md) — orbital formation organization, trajectories as time-dependent states, station keeping, communications delay, autonomy, logistics, rescue, and shared infrastructure.

- [Formations VII: Amphibious and Littoral Forces](books/formations-vii-amphibious-and-littoral-forces.md) — cross-domain sea-to-shore organization, littoral infrastructure, riverine systems, sustainment, and civilian dependencies.


- [Formations VIII: Special Operations and Irregular Forces](books/formations-viii-special-operations-and-irregular-forces.md) — distinguishes specialized regular units from irregular organizations, resistance, insurgency, partisans, militias, auxiliaries, and clandestine civic networks, with emphasis on civilian agency, accountability, and transition.


- [Formations IX: Engineering and Construction Forces](books/formations-ix-engineering-and-construction-forces.md) — engineering formations, temporary crossings, bridge trains, floating bridges, ferries, route and field infrastructure, repair, recovery, and project handover.
- [Formations X: Armadas and Flotillas](books/formations-x-armadas-and-flotillas.md) — fleet organization from flotillas to armadas, escorts, transports, auxiliaries, coalition command, maritime sustainment, and civilian shipping.
- [Planetary Assault and Expeditionary Doctrine](books/planetary-assault-and-expeditionary-doctrine.md) — science-fiction planetary arrival and expeditionary doctrine, orbital-to-surface transitions, foothold services, local authority, logistics, civilian protection, and escalation.


## Resource and interstellar warfare sourcebooks

- [Military Resources and Sustainment](books/military-resources-and-sustainment.md)
- [Extraction, Materials, and Industrial Foundations](books/extraction-materials-and-industrial-foundations.md)
- [Orbital Industry and Strategic Resource Networks](books/orbital-industry-and-strategic-resource-networks.md)
- [Interstellar Economies and Multi-System War](books/interstellar-economies-and-multi-system-war.md)

- [Military Industry and Wartime Production](books/military-industry-and-wartime-production.md) — arsenals, shipyards, aerospace and orbital production, mobilization, workforce, bottlenecks, repair, and wartime industrial policy.


## Repository governance

- [Branch Reconciliation](BRANCH_RECONCILIATION.md) — current exact-two-branch inventory, diverged ADP branch comparisons, open draft PRs, and human-controlled reconciliation order.
