# raWWar portable source integration

**Current status (2026-12-17):** exact-head build/contracts [#49964828821](https://github.com/TrentBest/raWWar/actions/runs/49964828821) and pinned source integration [#49964828990](https://github.com/TrentBest/raWWar/actions/runs/49964828990) both passed on `ee4110e99b884541538c1b97c0c0598ea0ffb1fc`. The source lane now executes a repository-backed provider-closure contract, not merely compile/start checks. CiAi exact-commit evidence [#49964828851](https://github.com/TrentBest/raWWar/actions/runs/49964828851) failed closed on `workflow-definition.content-mismatch`; Sith Policy [#49964828928](https://github.com/TrentBest/raWWar/actions/runs/49964828928) was queued at the last check. New documentation commits require their own exact-head validation.

## Latest repository-backed closure evidence

The source-only test `PortableRepositoryClosureContract` uses the actual `RestMicroBundleRepository` and `RestPortableMicroBundleCatalog` adapter, a deterministic fake REST transport, fixed artifact fixture bytes, a SHA-256/revision-validating fixture materializer, and the platform slot index.

The contract exercises:

1. Resolve portable identity through Repository.
2. Retrieve the pinned artifact payload and validate exact bytes, digest, and revision.
3. Preload the transitive dependency closure.
4. Bind portable identities to platform-local slots and Domain IDs.
5. Invoke `FsmCos.ExecutePortableWithConsumerScopedProviderResolver`.
6. Prove the declared typed provider is available to the authorized requester.
7. Prove a denied request fails during preparation before either bundle loads.

**What this proves:** the Repository REST/catalog adapter, closure/binding path, and consumer-scoped provider composition interoperate in the pinned source graph.

**What it does not prove:** the materializer is a deterministic test fixture, not production assembly loading or a live Repository host. The test does not materialize the actual raWWar root, establish production host composition, or advance authoritative world state. `RaWWarMicroBundle.Load` remains a no-op and `Arbitrate` returns false.

## Why there are two build lanes

raWWar has two different dependency realities, and they must not be conflated:

- **Published-package compatibility:** the ordinary build and contract workflow uses the published FSM_COS `0.1.0-alpha.5` package. This is the currently available compatibility baseline.
- **Pinned development-source integration:** `.github/workflows/source-integration.yml` checks out the exact source revisions below and builds/runs the raWWar contract harness with `WorkshopUseRepositorySources=true` and `WorkshopEnableTypedProviderPreparation=true`.

The source-only portable interfaces are not thereby available from the published packages. Do not change the package lane to pretend otherwise.

The composition contract harness compiles against each lane's real root-request shape:
- source mode uses versioned `MicroBundleManifestEntry` roots from the pinned development source;
- package mode uses `MicroBundleDependencyRequest.Unconfigured(bundleId)`, the API exposed by FSM_COS `0.1.0-alpha.5`.

The checked-in runtime manifest's declared version is validated against the raWWar root descriptor in both lanes. The package API does not carry that version in its root request, so package-mode local composition must not be described as artifact-version resolution.

## Exact source inputs

| Repository | Pinned revision | Role in this build graph |
|---|---|---|
| [FSM_API](https://github.com/TrentBest/FSM_API) | `10357ca26470d7a2e72c7107f093b6b83210bfb1` | FSM_COS behavioral foundation |
| [FSM_UserIO](https://github.com/TrentBest/FSM_UserIO) | `fcb32c62bb3afdc26b3635e3533da4f8c16a3de4` | platform-neutral semantic interaction contracts |
| [MicroBundleDomain](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain) | `fdd45a1ba460b246b673c18d43534aa5aa4dabb3` | portable identity/dependency and preparation/provider contracts |
| [FSM_COS](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS) | `fdba4c384c7be4d30c4c21c70bb18439aa08bc57` | source-only portable composition surface |
| [FSM_REST](https://github.com/TrentBest/TheSingularityWorkshop.FSM_REST) | `5e46afdd442ab1d767164bcfd2f14389628575f6` | source dependency of Repository REST adapter |
| [MicroBundleRepository](https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleRepository) | `7fadef355044abdf3c84ed4462da6dfaf6e8e8b1` | Repository catalog and artifact materialization integration |

All six refs are checked out by immutable commit SHA, then independently verified before the source-mode build.

## Exact-head verification

At `ee4110e99b884541538c1b97c0c0598ea0ffb1fc`, build/contracts [#49964828821](https://github.com/TrentBest/raWWar/actions/runs/49964828821) and pinned source integration [#49964828990](https://github.com/TrentBest/raWWar/actions/runs/49964828990) both completed successfully. The six immutable source revisions and their SHA checks passed in the source lane.

CiAi [#49964828851](https://github.com/TrentBest/raWWar/actions/runs/49964828851) failed closed because the observed workflow definition does not match the approved protected revision. Preserve the fail-closed policy; do not change `CIAI_APPROVED_WORKFLOW_SHA` without owner approval. Sith Policy [#49964828928](https://github.com/TrentBest/raWWar/actions/runs/49964828928) was queued at the last check; the branch inventory has five refs rather than the required two.

## Remaining implementation gates

1. Implement a real portable raWWar root and the first bounded domain capability using the exact source contracts.
2. Replace the fixture materializer with the Repository's supported production artifact/assembly materialization path, if the pinned APIs and trust model support it.
3. Exercise real raWWar-root closure, platform binding, portable composition, requester-scoped provider allow/deny, optional-provider absence, and failure/rollback semantics.
4. Add a domain-owned deterministic state transition with explicit event identity and replayable outcomes before describing a running world.

Do not add speculative adapters for APIs absent from the pinned source revisions. Keep repository artifact retrieval, FSM_COS composition, domain capability behavior, and host launch as separate verifiable milestones.

## Visitor-story and rendering boundaries

The source-integration lane does not change Pages. Retain StoryBuilder destination `rawwar-starbase-01`; the raWWar-specific canonical place/scene/revision/beat assignment, immutable authored-scene-beat v1 manifest snapshot provenance, and return route still need to be supplied by StoryBuilder. Do not mint parallel narrative IDs.

The existing StoryBuilder handoff is tracked in [issue #21](https://github.com/TrentBest/StoryBuilder/issues/21). The browser 3D backend gap remains tracked in [Visualize issue #62](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/62); raWWar must not implement a competing renderer or move Physics/host responsibilities into Visualize.

The latest confirmed public Pages deployment remains [run #49469109424](https://github.com/TrentBest/raWWar/actions/runs/49469109424), source `71f7fedbaa7978d63145e2f8d0a22b4c0b971e73`. This source-integration work has not been deployed. The hangar and Shuttle 07 cabin remain CSS presentation prototypes, not navigable 3D interiors.
