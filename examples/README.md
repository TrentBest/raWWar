# raWWar Examples

This directory is the **usage-example source of truth** for raWWar-owned code and consumed Workshop contracts. Examples should be practical, copyable, and traceable to the implementation or dependency version they demonstrate.

## Examples

| Example | What it demonstrates | Verification boundary |
|---|---|---|
| [Event history and resource replay](EventHistoryReplay/Program.cs) | Explicit event construction and commit, idempotent retry versus identity conflict, address/domain-scoped ordered reads, and narrow resource-balance reconstruction. | Standalone .NET 10 example referencing the actual raWWar project. The ledger is volatile and process-local; this is not durable persistence or general world-state replay. |
| [HierarchicalSpatialAddress](HierarchicalSpatialAddress/Program.cs) | Building a multi-level address; traversing parents and root-to-leaf prefixes; testing strict ancestry, inclusive containment, sibling separation, canonical V1 round-trip, stable address hashing, and the five-input semantic generated-feature identity V1 reference vector. | Standalone .NET 10 example included in the solution and referencing the actual raWWar project; executable contract checks live in [the contract-test program](../tests/raWWar.ContractTests/Program.cs). This demonstrates address and semantic identity contracts—not physical coordinates, Physics surface-cell mapping, generated galaxy content, or GPU execution. |
| [CartesianTransform](CartesianTransform/Program.cs) | Transforming points versus directions, applying an orthonormal inverse, and rejecting unsupported scaled inverses. | Standalone .NET 10 example referencing the actual raWWar project; contract-test coverage is in [the contract-test program](../tests/raWWar.ContractTests/Program.cs). |
| [Formation coordinator lifecycle](FormationCoordinator/Program.cs) | Fall In reservation, position/facing confirmation, occupied readiness, Fall Out reservation, and explicit physical clearance. | Standalone .NET 10 example referencing the actual raWWar project; observations are deterministic host-supplied fixtures, not locomotion or Physics/Gesture evidence. The solution build and workflow run this example. |
| [Starbase arrival observer handoff](StarbaseArrival/Program.cs) | Executes the real raWWar handoff state machine, demonstrates rejection of stale input, then performs the occluded observer switch and first-person reveal. Emits a machine-readable trace for the Pages experience. | Standalone .NET 10 example referencing the actual raWWar project; it is a deterministic domain trace, not a live camera, host, Renderer/Visualize frame, Physics simulation, or playable 3D scene. The solution and CI run this example. |
| [KeplerOrbit](KeplerOrbit/Program.cs) | Constructing an immutable elliptic orbit, querying explicit logical times, checking repeatability, and rejecting non-finite logical time and eccentricity outside the supported elliptic domain. | The project is in the solution and references the real raWWar project. Matching numerical contract checks live in [the contract-test program](../tests/raWWar.ContractTests/Program.cs). Run the example with the command below. |
| [Authoring manifest](../manifest.json) and [runtime manifest](../runtime-manifest.json) | Separating Experience metadata from FSM_COS root bundle IDs and requested versions. | Manifest-shape and identity checks are in the contract-test program. This is not AnyApp publication-manifest or end-to-end host-loading proof. |
| [Workshop composition contract](../data/workshop-composition-contract.json) | Recording ownership boundaries, current verified FSM_COS contract, proposed reusable capabilities, and explicit non-publication status as data. | Architecture assertions are in the contract-test program. Proposed capabilities are not implemented capabilities. |

The examples demonstrate focused implemented slices, not a complete galaxy simulation, durable event store, distributed exactly-once processing, checkpoint migration, or host-level world advancement.

## Visual research lab (browser experiment)

- [Soldier Field — six embedded soldier views and live Event Horizon Scaling Lab](../samples/SoldierField/WebGpuRunner/README.md) — static procedural-mesh previews display directly in GitHub; the optional WebGPU page adds population controls, stable semantic part records, derived cut sheets, and a fictional priced/setup-timed head-scientist research loop. The WebGPU page stress-tests instanced populations across eight illustrative horizons. It is not a .NET usage example, does not yet consume Visualize contracts or Renderer scheduling, and its browser timings are not GPU execution measurements.

## In-progress first-person slice

- [Fighter Pilot Action Slice](../docs/FIGHTER_PILOT_ACTION_SLICE.md) — the station-readiness contract is implemented and covered by executable checks in [`FighterPilotStation.cs`](../src/raWWar/Interaction/FighterPilotStation.cs) and the [contract-test program](../tests/raWWar.ContractTests/Program.cs). It accepts bounded pilot intent but does not assign an aircraft, run a flight-control law, advance physical state, or launch a playable experience. The next provider handoff is gated on verified Physics capability and compatible target frameworks; see [Technical Design](../docs/TECHNICAL_DESIGN.md). No runnable flight example exists yet.

## Run the executable examples

From the repository root:

```sh
dotnet run --project examples/FormationCoordinator/raWWar.FormationCoordinatorExample.csproj
dotnet run --project examples/StarbaseArrival/raWWar.StarbaseArrivalExample.csproj
dotnet run --project examples/KeplerOrbit/raWWar.KeplerOrbitExample.csproj
dotnet run --project examples/CartesianTransform/raWWar.CartesianTransformExample.csproj
dotnet run --project examples/HierarchicalSpatialAddress/raWWar.HierarchicalSpatialAddressExample.csproj
dotnet run --project examples/HierarchicalSpatialAddress/raWWar.HierarchicalSpatialAddressExample.csproj
dotnet run --project examples/EventHistoryReplay/raWWar.EventHistoryReplayExample.csproj
```

## Rules for future examples

When raWWar consumes another Workshop package, API, schema, data catalogue, or capability:

1. Add a checked-in example **from raWWar's perspective** showing the actual intended use. Prefer a runnable example; if the contract cannot yet run, label it explicitly as a proposal or fixture.
2. Record the exact dependency/package version or source commit the example was verified against. Do not make development-branch APIs look available in a published package.
3. Include realistic success, boundary, and failure cases where applicable—not just the shortest happy path.
4. Link the example from this index and the relevant architecture/API documentation. Documentation should draw from the full relevant example set, not repeat a lone illustrative snippet.
5. Keep examples aligned with executable contract tests. Where practical, build/run examples in CI; do not claim verification merely because a file exists.
6. State what the example does **not** prove, especially for external hosting, persistence, networking, rendering, or release readiness.

The example is also a handoff artifact: another agent should be able to inspect how raWWar expects to consume a capability without reverse-engineering intent from prose alone. Examples demonstrate usage; the owning package's source and published contract remain authoritative.
