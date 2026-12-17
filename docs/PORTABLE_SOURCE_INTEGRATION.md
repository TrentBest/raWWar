# raWWar portable source integration

**Current implementation checkpoint:** `2b62938c7a1fa964c2638326b9352da344e446e2`.

- Exact-head Build/Contracts [#49970964793](https://github.com/TrentBest/raWWar/actions/runs/49970964793): **PASS**.
- Pinned Repository → FSM_COS source integration [#49970964839](https://github.com/TrentBest/raWWar/actions/runs/49970964839): **PASS**. All six upstream repositories were checked out at immutable revisions, independently verified, and the source-only contract harness completed with **616/616 raWWar contract checks passing**.
- The source contract now uses the actual Repository integration `AssemblyMicroBundleArtifactMaterializer` with separate managed root/provider fixture assemblies. It no longer substitutes a hand-written fixture materializer.
- CiAi exact-commit observer [#49970964747](https://github.com/TrentBest/raWWar/actions/runs/49970964747) was queued at the latest check. The prior exact-head observer [#49965637890](https://github.com/TrentBest/raWWar/actions/runs/49965637890) failed closed with `workflow-definition.content-mismatch`; preserve the trust pin.
- Sith Policy [#49970964749](https://github.com/TrentBest/raWWar/actions/runs/49970964749) failed because the permanent branch inventory still contains five refs rather than exactly `development` and `master`. The three extra refs remain owner-controlled.

## Latest repository-backed closure evidence

The source-only test `PortableRepositoryClosureContract` now uses the actual `RestMicroBundleRepository`, `RestPortableMicroBundleCatalog`, and `AssemblyMicroBundleArtifactMaterializer`. It supplies two separate managed test assemblies: a portable raWWar root fixture and its typed provider fixture. A deterministic fake REST transport serves their exact bytes and content-addressed identities; it does not replace the materializer.

The contract exercises:

1. Resolve each portable identity through the Repository REST adapter.
2. Retrieve each immutable assembly artifact and verify exact SHA-256 and version pins.
3. Load the managed assembly bytes through the production `AssemblyMicroBundleArtifactMaterializer`.
4. Discover the exact public parameterless portable MicroBundle matching each ontology and version.
5. Preload the transitive dependency closure and validate the portable-to-Domain dependency projection.
6. Bind portable identities to platform-local slots and Domain IDs.
7. Invoke `FsmCos.ExecutePortableWithConsumerScopedProviderResolver`.
8. Prove the authorized typed provider is available to the requesting root during preparation and both bundles load.
9. Prove a denied request fails during preparation before either bundle loads.

**What this proves:** the real Repository REST/catalog adapter, digest-pinned managed-assembly materializer, transitive closure/binding path, and consumer-scoped provider composition interoperate in the pinned source graph. The exact source job completed with 616/616 raWWar contract checks passing.

**What it does not prove:** this is still a deterministic test transport and two dedicated test fixture assemblies, not a live Repository host or the actual raWWar Experience artifact. It does not establish AnyApp host activation, a running game world, or authoritative world advancement. `RaWWarMicroBundle.Load` remains a no-op and `Arbitrate` returns false.

**Trust boundary:** `AssemblyMicroBundleArtifactMaterializer` loads managed code in-process with `Assembly.Load`. SHA-256 establishes artifact integrity, not code safety or sandboxing. This materializer must only be used with trusted publishers; it is not a safe loader for arbitrary or untrusted uploads.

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

At `2b62938c7a1fa964c2638326b9352da344e446e2`, Build/Contracts [#49970964793](https://github.com/TrentBest/raWWar/actions/runs/49970964793) and pinned source integration [#49970964839](https://github.com/TrentBest/raWWar/actions/runs/49970964839) both completed successfully. The source run verified all six immutable upstream revisions and executed 616/616 raWWar contract checks, including real managed-assembly materialization and provider allow/deny.

CiAi [#49970964747](https://github.com/TrentBest/raWWar/actions/runs/49970964747) was queued at the latest check. The previous completed exact-commit observer [#49965637890](https://github.com/TrentBest/raWWar/actions/runs/49965637890) failed closed because observed workflow content differs from the approved protected workflow. Preserve fail-closed behavior; do not change `CIAI_APPROVED_WORKFLOW_SHA` without owner approval.

Sith Policy [#49970964749](https://github.com/TrentBest/raWWar/actions/runs/49970964749) failed: the branch inventory remains five refs instead of the required pair. Branch disposition remains owner-controlled.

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
