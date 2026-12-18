# raWWar Experience

raWWar is a manifest-oriented, first-person war Experience from The Singularity Workshop. It defines game-specific meaning—soldiers, factions, procedures, equipment, world history, and consequences—while consuming reusable Workshop capabilities.

## Package contents

This package contains the raWWar domain assembly plus two distinct manifest files:

- `manifest.json` — Experience authoring metadata, including the path to the runtime manifest.
- `runtime-manifest.json` — machine-oriented runtime identity and declared MicroBundle roots.

The manifests do **not** by themselves prove that a host can resolve all artifacts or launch the Experience.

## Current implementation scope

The current source contains bounded, executable domain and mathematical slices:

- **Spatiotemporal identity:** galaxy-cell and hierarchical spatial addresses, canonical address encoding and stable address hashing, deterministic semantic generated-feature identities, Cartesian frame transforms, and explicit-time elliptic Kepler orbits.
- **World identity and history:** stable world-entity identifiers, versioned deterministic event identities, stateless event-keyed SquirrelNoise3 sampling, immutable event records, an internal experimental single-process append-only file journal with recovery checks, ordered world/model/domain/address-scoped reads, and narrow resource-balance replay.
- **People and places:** entity agency policy inputs, inhabited-place snapshots and observer projections, and explicit activity records bound to committed background occurrences.
- **Organization and movement:** grid path planning, bounded one-cell locomotion advancement with current-grid revalidation, formation slot planning and coordination from host-supplied observations.
- **Campaign and interaction:** validated authored campaign-opening sequences, plus a fighter-pilot station contract for occupancy, qualification, restraints, interface readiness, bounded control requests, and emergency release.
- **Portable Experience capability:** in the pinned development-source lane, the real `RaWWarMicroBundle` implements portable identity and consumer-scoped preparation. It pins the world-capability provider artifact by SHA-256, verifies the requesting bundle, provider contract, runtime identity, and world identity, retains the host-resolved typed capability, and permits Load only after successful preparation.
- **Mission-order authority and replay:** `RaWWarWorldAuthority` accepts bounded Hold/Advance/Withdraw/SecureObjective commands against an expected revision, derives identity using the existing SimulationEventId V1 contract, and records the command in `InMemoryEventHistory`. `RaWWarMissionOrderReplay` validates and reconstructs the latest order per mission/target from the ordered event stream.

These are independently testable contracts and bounded prototypes, not a complete running simulation. Mission-order history is currently volatile and runtime-local. The candidate file journal is internal and single-process; it is not a public multi-process event store or an atomic world-state transaction. The locomotion and formation types do not move rendered actors. The pilot station accepts intent but does not run a flight-control law or move a vehicle.

## Portable composition evidence and limits

The pinned Repository → FSM_COS source-integration contract uses the production `AssemblyMicroBundleArtifactMaterializer` with the actual compiled raWWar Experience root and world-capability provider assemblies. It retrieves them through a deterministic fake REST transport, verifies their exact assembly bytes/digests and versioned dependency closure, binds platform slots, and executes consumer-scoped provider authorization.

The authorized path prepares and loads both bundles and exercises mission-order acceptance/replay. The denied path rejects provider preparation before either bundle loads. This is a real assembly/composition contract test, not a live Repository service or AnyApp host launch. `Assembly.Load` executes managed code in-process; SHA-256 establishes integrity, not sandboxing or code safety. Use only with trusted publishers.

There are two dependency lanes:

- The ordinary package-compatible build uses the published FSM_COS `0.1.0-alpha.5` package.
- The typed portable provider/preparation integration is validated against exact pinned development sources. Those source-only APIs must not be described as available from the published package lane.

The root's `Arbitrate` method still returns `false`. There is no complete authoritative world tick, integrated physical simulation, durable world-state reconstruction, or end-to-end AnyApp launch. See [Portable Source Integration](../../docs/PORTABLE_SOURCE_INTEGRATION.md), [Technical Design](../../docs/TECHNICAL_DESIGN.md), [Event History and Replay](../../docs/EVENT_HISTORY_AND_REPLAY_CONTRACT.md), and the [maintained work queue](../../TODO.md) for current boundaries and evidence.

## Build and verify

From the repository root with the **.NET 10 SDK**:

```bash
dotnet build raWWar.sln --configuration Release
dotnet run --project tests/raWWar.ContractTests/raWWar.ContractTests.csproj --configuration Release
dotnet run --project examples/KeplerOrbit/raWWar.KeplerOrbitExample.csproj --configuration Release
```

These commands verify the checked-in solution, executable contract checks, and orbit example. They do not prove that AnyApp can launch a complete playable Experience.

Package creation is local verification only. NuGet publication is not authorized by this repository's build workflow.
