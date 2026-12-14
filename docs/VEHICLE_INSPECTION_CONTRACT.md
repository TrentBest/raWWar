# Vehicle inspection catalogue and selection contract

**Status:** Implemented read-only catalogue projection and revisioned selection contract. Physical fleet inventory, production, readiness, hangar assignment, 3D model loading, and vehicle operation remain separate capabilities.

## Domain boundary

raWWar exposes a read-only `VehicleInspectionCatalogue` over the authored `data/vehicles.json` and `data/vehicle-chassis.json` catalogues. It resolves stable vehicle identities to the authored vehicle and chassis facts without turning a catalogue entry into a simulated asset.

Each `VehicleInspectionSubject` exposes:
- stable vehicle ID, name, environment, family, and role;
- authored configuration as a cloned `JsonElement`, preserving JSON value kinds (including numeric values rather than coercing everything to strings);
- crew roles and capacity object;
- readiness dependencies and commander consequence profile;
- electronic-system identities and integration/commissioning model;
- optional cut-sheet identity; and
- its resolved chassis definition.

Each `ChassisInspectionDefinition` exposes:
- stable chassis identity, name, environment, dry mass, payload, crew/passenger seats, and metric dimensions;
- hardpoints;
- power-bus, thermal, mobility, protection, and service profiles;
- resource dependencies and compatible vehicle families.

Nested authored engineering/configuration objects are cloned from their source documents before those documents are disposed. This preserves the authored JSON types and nested shape without inventing a premature component taxonomy or converting mixed unit-bearing strings into guessed numeric values. The catalogue also exposes the chassis catalogue's authored `unitPolicy` verbatim.

## Validation

The loader fails closed when:
- either catalogue has an unexpected schema or missing collection;
- vehicle or chassis identities are duplicated;
- a required domain object or required string/array is missing or malformed;
- a string collection contains invalid or duplicate entries;
- chassis dimensions, dry mass, or payload are non-finite/non-positive, or seat counts are not non-negative integers;
- a vehicle's nested chassis identity differs from its canonical `chassisDefinition`;
- a vehicle references an unknown chassis; or
- vehicle and chassis environments disagree.

Optional `cutSheet` remains absent when the source does not author one. The API does not manufacture a fallback identifier.

## Selection lifecycle

`VehicleInspectionSession` is immutable and revisioned. A caller selects by stable vehicle ID and supplies the revision it observed. Unknown IDs and stale revisions are rejected without changing the selection. Re-selecting the current subject is idempotent; clearing a selection advances the revision.

This is the domain contract for a hangar/fleet *inspection surface*, not a fleet command system. It does not move vehicles, reserve hangar berths, start engines, grant pilot authority, or issue Physics commands.

## First inspection fixture

The current authored catalogue includes ten vehicle subjects. The Vanguard Starfighter (`vehicle.starfighter_mk1`) resolves to `chassis.starfighter_01` in `orbital_space`, with the authored simulation envelope 14 × 9.5 × 4.2 metres, 18 metric tonnes dry mass, 4,500 kg payload, and one crew seat. Its authored configuration includes a numeric missile count; that value remains a JSON number in the inspection projection.

Those values are catalogue/simulation facts, not verified real-world engineering specifications or a verified mesh specification. The catalogue contains no authoritative mesh URI, axis convention, local origin, inspection pivot, or model-load status. A renderer must not fabricate those facts. The starfighter is therefore a valid domain identity for a hangar inspection surface, but not yet a verified 3D preview asset.

## Verification

`VehicleInspectionCatalogueChecks` exercises all ten subjects, unit-policy preservation, the starfighter identity crosswalk and engineering envelope, numeric configuration preservation, mixed string/numeric capacity values, vehicle and chassis engineering profile exposure, successful selection, stale-input rejection, unknown-ID rejection, idempotence, clear semantics, and rejection of missing configuration or conflicting chassis identity.

Run the repository's exact-source build/contract workflow to verify this implementation. A passing domain contract does not establish live AnyApp composition or Renderer/Visualize/Physics integration.


## Browser hangar registry consumer

The Pages hangar now exposes a read-only **Vehicle registry** panel implemented by `site/hangar.js`. It fetches the same checked-in `data/vehicles.json` and `data/vehicle-chassis.json` catalogues, checks the expected schema identifiers and vehicle-to-chassis identity crosswalk, and renders the authored records as selectable dossier entries. The panel exposes authored configuration, crew roles, capacity, readiness prerequisites, electronic-system identities, chassis envelope, hardpoints, power/thermal/mobility/protection profiles, integration/commissioning, service, resource dependencies, compatible families, and commander consequences.

The registry is a browser-side catalogue projection. Its local button selection is not yet wired to the C# `VehicleInspectionSession` revision protocol, a persistent player selection, or a live fleet inventory. Opening the panel pauses the bounded hangar locomotion; closing it restores the hangar interaction. The registry does not issue FSM_UserIO world commands or Physics operations.

The panel deliberately states that the record is an authored configuration, not a built or assigned vehicle. It also reports **3D preview unavailable** because the vehicle catalogue has no verified model URI, coordinate frame, origin, or inspection pivot. The nearby CSS hangar craft silhouettes and Shuttle 07 are presentation geometry, not generated from these catalogue records. The procedural Soldier Field mesh is a separate experiment and is not a substitute starfighter asset.

**Current visual boundary:** the registry provides a real catalogue selector and detailed authored dossier, but it does not yet provide the requested large interactive 3D subject viewport. The next safe integration step is a provider-owned generic preview contract plus a verified subject asset and explicit model-space metadata. Until those exist, keep the preview unavailable rather than synthesizing a fighter from simulation dimensions.


## Browser hangar registry

The Pages hangar now contains a diegetic **Vehicle Registry** panel backed directly by the same authored `data/vehicles.json` and `data/vehicle-chassis.json` files. The Pages assembly copies those source files into `_site/data/`; the browser does not maintain a second hand-authored catalogue.

The panel:
- lists the ten authored vehicle subjects and allows keyboard-accessible local selection;
- validates both schema identifiers and each nested/canonical vehicle-to-chassis identity crosswalk before rendering;
- presents configuration, crew roles, capacity, readiness prerequisites, electronic systems, chassis envelope, hardpoints, and expandable engineering/integration/commander profiles;
- uses DOM text nodes rather than injecting catalogue strings as HTML; and
- pauses the hangar's bounded presentation locomotion while the registry is open.

This is a browser-side read-only catalogue view. It is not a network-backed fleet service, does not call the C# `VehicleInspectionSession` at runtime, and does not create persistent selection state. A displayed crew role is not an assigned crew; a readiness prerequisite list is not a readiness verdict; a configuration is not proof of production or assembly. The panel explicitly reports that no verified model URI, coordinate frame, origin, or inspection pivot is linked in the catalogue, so it does not fabricate a 3D preview.

The Pages workflow runs `tools/vehicle-inspection-browser-contract.test.mjs` before assembling the artifact. That test checks the source catalogues, identity crosswalks, native JSON value types, registry markup/semantics, safe DOM rendering, and the Pages data-copy contract. Passing this contract is structural browser-data evidence; a public deployment and real-device interaction must still be verified separately.


## Browser validator parity

The Pages registry now delegates catalogue loading to `site/vehicle-catalogue-contract.js`. This shared browser contract rejects duplicate vehicle and chassis identities, malformed required records, duplicate string-list entries, invalid physical envelope values, conflicting nested/canonical chassis identities, unknown chassis references, and vehicle/chassis environment mismatches. These checks mirror the identity and required-shape guarantees of the C# `VehicleInspectionCatalogue.Load` path for the fields consumed by the inspection surface.

The Node browser-contract suite executes the same validator against the authored JSON and negative fixtures for duplicate chassis IDs, duplicate vehicle IDs, environment mismatch, conflicting chassis identity, and unknown chassis. The hangar remains a browser-side read-only catalogue projection; it does not invoke the C# revisioned selection session or establish live fleet state.

## Additional browser rejection coverage — 2026-12-13

The browser contract suite now also exercises malformed top-level documents, an empty vehicle catalogue, missing required vehicle/chassis objects, non-finite or non-positive chassis envelope values, and duplicate authored hardpoint/crew entries. These fixtures execute the same `site/vehicle-catalogue-contract.js` validator used by the hangar registry. They strengthen negative-path coverage without changing catalogue facts or claiming live fleet state.
