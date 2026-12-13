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
