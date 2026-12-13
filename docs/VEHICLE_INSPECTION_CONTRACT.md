# Vehicle inspection catalogue and selection contract

**Status:** Implemented catalogue-backed domain contract; physical hangar inventory, 3D model loading, and vehicle operation remain separate capabilities.

## Domain boundary

raWWar now exposes a read-only `VehicleInspectionCatalogue` over the authored `data/vehicles.json` and `data/vehicle-chassis.json` catalogues. It resolves stable vehicle IDs to their authored chassis definition, environment, role, dimensions, and chassis hardpoints.

The loader fails closed when:
- either catalogue has an unexpected schema or missing collection;
- vehicle or chassis identities are duplicated;
- a vehicle's nested chassis identity differs from its canonical `chassisDefinition`;
- a vehicle references an unknown chassis;
- vehicle and chassis environments disagree; or
- an inspection dimension is missing, non-finite, or non-positive.

The catalogue intentionally does **not** infer production state, ownership, fleet assignment, hangar presence, serviceability, readiness, or a renderable model from authored catalogue membership.

## Selection lifecycle

`VehicleInspectionSession` is immutable and revisioned. A caller selects by stable vehicle ID and supplies the revision it observed. Unknown IDs and stale revisions are rejected without changing the selection. Re-selecting the current subject is idempotent; clearing a selection advances the revision.

This is the domain contract for a hangar/fleet *inspection surface*, not a fleet command system. It does not move vehicles, reserve hangar berths, start engines, grant pilot authority, or issue Physics commands.

## First inspection fixture

The current authored catalogue includes ten vehicle subjects. The Vanguard Starfighter (`vehicle.starfighter_mk1`) resolves to `chassis.starfighter_01` in `orbital_space`, with the authored simulation envelope 14 × 9.5 × 4.2 metres.

Those dimensions are catalogue values, not a verified mesh specification. The catalogue contains no authoritative mesh URI, axis convention, local origin, inspection pivot, or model-load status. A renderer must not fabricate those facts. The starfighter is therefore a valid second *domain identity* for the LMPB request, but not yet a verified 3D preview asset.

## Verification

`VehicleInspectionCatalogueChecks` exercises catalogue coverage, the starfighter identity crosswalk, the authored metric envelope, successful selection, stale-input rejection, unknown-ID rejection, idempotence, clear semantics, and rejection of conflicting chassis identity.

Run the repository's exact-source build/contract workflow to verify this implementation. A passing domain contract does not establish live AnyApp composition or Renderer/Visualize/Physics integration.
