# raWWar portable source integration

**Status:** both compatibility lanes passed on exact development head `c48f913009e80f42a43c08b3bb6403a8126a5346`. Pinned source integration [run #49716738157](https://github.com/TrentBest/raWWar/actions/runs/49716738157) and ordinary build/contracts [run #49716738287](https://github.com/TrentBest/raWWar/actions/runs/49716738287) succeeded. This closes the build-compatibility gate; it does not represent a completed portable composition or running Experience.

## Why there are two build lanes

raWWar currently has two different dependency realities, and they must not be conflated:

- **Published-package compatibility:** the ordinary build and contract workflow uses the published FSM_COS `0.1.0-alpha.5` package. This is the currently available compatibility baseline.
- **Pinned development-source integration:** the new `.github/workflows/source-integration.yml` checks out the exact source revisions below and builds/runs the raWWar contract harness with `WorkshopUseRepositorySources=true` and `WorkshopEnableTypedProviderPreparation=true`.

The source-only portable interfaces are not thereby available from the published packages. Do not change the package lane to pretend otherwise.

The composition contract harness deliberately compiles against each lane's real root-request shape:
- source mode uses versioned `MicroBundleManifestEntry` roots from the pinned development source;
- package mode uses `MicroBundleDependencyRequest.Unconfigured(bundleId)`, the API exposed by FSM_COS `0.1.0-alpha.5`.

The checked-in runtime manifest's declared version is validated against the raWWar root descriptor in both lanes. The package API does not carry that version in its root request, so package-mode local composition must not be described as artifact-version resolution.

## Exact source inputs

| Repository | Pinned revision | Role in this build graph |
|---|---|---|
| [FSM_API](https://github.com/TrentBest/FSM_API) | `10357ca26470d7a2e72c7107f093b6b83210bfb1` | FSM_COS behavioral foundation |
| [FSM_UserIO](https://github.com/TrentBest/FSM_UserIO) | `fcb32c62bb3afdc26b3635e3533da4f8c16a3de4` | platform-neutral semantic interaction contracts consumed by FSM_COS |
| [MicroBundleDomain](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain) | `fdd45a1ba460b246b673c18d43534aa5aa4dabb3` | portable identity/dependency and preparation/provider contracts |
| [FSM_COS](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS) | `fdba4c384c7be4d30c4c21c70bb18439aa08bc57` | source-only `IPortableFsmCos` composition surface |
| [FSM_REST](https://github.com/TrentBest/TheSingularityWorkshop.FSM_REST) | `5e46afdd442ab1d767164bcfd2f14389628575f6` | source dependency of the Repository REST adapter |
| [MicroBundleRepository](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository) | `7fadef355044abdf3c84ed4462da6dfaf6e8e8b1` | `RestPortableMicroBundleCatalog` and artifact materialization integration |

All six refs are checked out by immutable commit SHA, then independently verified before the source-mode build.

## Exact-head verification

At `c48f913009e80f42a43c08b3bb6403a8126a5346`, the pinned source integration workflow completed successfully as run #5 (`49716738157`), including all six immutable checkouts, SHA verification, .NET setup, and the source-mode contract harness. The ordinary build and contract workflow completed successfully as run #2242 (`49716738287`), including solution build, local package-content checks, executable contract checks, Soldier Field data/research tests, checked-in usage examples, and evidence packaging. These are separate successful engineering gates; neither is a Pages deployment, NuGet publication, portable artifact materialization, nor live simulation proof.

## What the new lane proves

The contract-test project switches from the published FSM_COS package to source project references when `WorkshopUseRepositorySources=true`. It also references the Repository FSM_COS adapter. A source-mode module initializer fails the run if the pinned graph does not expose:

- `IPortableFsmCos.ExecutePortable`;
- `IPortableFsmCos.ExecutePortableWithConsumerScopedProviderResolver`;
- `RestPortableMicroBundleCatalog.PreloadClosureAsync`; and
- the catalog's published `Bindings` view.

The lane also runs the existing raWWar executable contract harness against that source graph. The ordinary build workflow remains the independent package-compatibility check.

## What it does not prove yet

This is a compile-and-start integration gate, **not** an end-to-end portable Experience composition. It does not yet:

- materialize a real raWWar artifact through Repository;
- resolve and verify a complete raWWar dependency closure;
- bind materialized portable identities to platform-local runtime slots and Domain IDs in an actual host session;
- invoke `ExecutePortable` for a real raWWar root;
- exercise requester-scoped provider grants with both allow and deny cases;
- prove optional-provider absence, rollback/failure behavior, or successful raWWar capability preparation; or
- advance an authoritative world state.

`RaWWarMicroBundle.Load` remains a no-op and `Arbitrate` returns `false`. The current raWWar root is not yet a composed living Experience.

## Next implementation gate

1. Implement a real portable raWWar root and the first bounded domain capability using the exact source contracts.
2. Materialize and verify the immutable artifact closure through `RestPortableMicroBundleCatalog`.
3. Exercise portable composition, dependency projection parity, requester identity, provider allow/deny, and optional-provider absence.
4. Add a domain-owned state transition with deterministic tests before describing a running world.

Do not add speculative adapters for APIs that are absent from the pinned source revisions. Keep repository artifact retrieval, FSM_COS composition, domain capability behavior, and host launch as separate verifiable milestones.

## Visitor-story and rendering boundaries

The source-integration lane does not change Pages. Retain StoryBuilder destination `rawwar-starbase-01`; StoryBuilder's authored-scene-beat v1 contract is available, but the raWWar-specific canonical place/scene/revision/beat assignment, immutable manifest snapshot provenance, and return route still need to be reflected in the existing destination. Do not mint parallel narrative IDs.

The latest raWWar handoff remains [StoryBuilder issue #21, comment #7728246633](https://github.com/TrentBest/StoryBuilder/issues/21#issuecomment-7728246633). The browser 3D backend gap remains tracked in [Visualize issue #62](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/62); raWWar must not implement a competing renderer or move Physics/host responsibilities into Visualize.

The latest confirmed public Pages deployment remains [run #49469109424](https://github.com/TrentBest/raWWar/actions/runs/49469109424), source `71f7fedbaa7978d63145e2f8d0a22b4c0b971e73`. This new source-integration work has not been deployed.
