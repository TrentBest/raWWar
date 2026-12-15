# raWWar Experience

raWWar is a manifest-oriented, first-person war Experience from The Singularity Workshop. It defines game-specific meaning—soldiers, factions, procedures, equipment, world history, and consequences—while consuming reusable Workshop capabilities.

## Package contents

This package contains the raWWar domain assembly plus two distinct manifest files:

- `manifest.json` — Experience authoring metadata, including the path to the runtime manifest.
- `runtime-manifest.json` — machine-oriented runtime identity and declared MicroBundle roots.

The manifests are packaged as content files. Their presence does **not** by itself prove that a host can resolve all artifacts or launch the Experience.

## Current implementation scope

The current source contains bounded, executable domain and mathematical slices:

- **Spatiotemporal identity:** galaxy-cell and hierarchical spatial addresses, canonical address encoding and stable address hashing, deterministic semantic generated-feature identities keyed by world seed/generator version/address/domain/ordinal, Cartesian frame transforms, and explicit-time elliptic Kepler orbits.
- **World identity and history:** stable world-entity identifiers, versioned deterministic event identities with strict UTF-8 validation for identity text, stateless event-keyed SquirrelNoise3 sampling by explicit within-event ordinal, immutable event records, an internal experimental single-process append-only file journal with recovery checks, world/model/domain/address-scoped ordered reads in both the in-memory reference ledger and candidate file journal, and narrow resource-balance replay.
- **People and places:** entity agency policy inputs, inhabited-place snapshots and observer projections, and explicit activity records. A resident activity may bind only to a committed background occurrence at the same canonical place address, world seed, and simulation-model version.
- **Organization and movement:** grid path planning, bounded one-cell locomotion advancement with current-grid revalidation, formation slot planning and coordination from host-supplied observations.
- **Campaign and interaction:** validated authored campaign-opening sequences that preserve unresolved canon, plus a fighter-pilot station contract for occupancy, qualification, restraints, interface readiness, bounded control requests, and emergency release.

These are independently testable contracts and prototypes, not a complete running simulation. In particular, the file journal is internal and single-process; it is not a public multi-process event store or an atomic world-state transaction. The locomotion and formation types plan or track state but do not move rendered actors. The pilot station accepts intent but does not run a flight-control law or move a vehicle. The campaign loader validates authored data but does not itself advance the world.

The MicroBundle root remains a composition scaffold: `RaWWarMicroBundle.Load` does not yet compose a domain capability, and `Arbitrate` returns `false`. Complete capability composition, authoritative world advancement, durable world-state reconstruction, and end-to-end AnyApp loading are not yet established. Consult the [repository README](../../README.md), [Technical Design](../../docs/TECHNICAL_DESIGN.md), [examples index](../../examples/README.md), and [maintained work queue](../../TODO.md) for current boundaries and verification evidence.

## Build and verify

From the repository root with the **.NET 10 SDK**:

```bash
dotnet build raWWar.sln --configuration Release
dotnet run --project tests/raWWar.ContractTests/raWWar.ContractTests.csproj --configuration Release
dotnet run --project examples/KeplerOrbit/raWWar.KeplerOrbitExample.csproj --configuration Release
```

These commands verify the checked-in solution, executable contract checks, and orbit example. They do not prove that AnyApp can retrieve and execute the full Experience.

Package creation is local verification only. NuGet publication is not authorized by this repository's build workflow.
