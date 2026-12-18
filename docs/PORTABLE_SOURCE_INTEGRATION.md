# raWWar portable source integration

**Current implementation checkpoint:** `2b62938c7a1fa964c2638326b9352da344e446e2`.

- Exact-head Build/Contracts [#49970964793](https://github.com/TrentBest/raWWar/actions/runs/49970964793): **PASS**.
- Pinned Repository → FSM_COS source integration [#49970964839](https://github.com/TrentBest/raWWar/actions/runs/49970964839): **PASS**. All six upstream repositories were checked out at immutable revisions, independently verified, and the source-only contract harness completed with **616/616 raWWar contract checks passing**.
- The source contract now uses the actual Repository integration `AssemblyMicroBundleArtifactMaterializer` with separate managed root/provider fixture assemblies. It no longer substitutes a hand-written fixture materializer.
- CiAi exact-commit observer [#49970964747](https://github.com/TrentBest/raWWar/actions/runs/49970964747) was queued at the latest check. The prior exact-head observer [#49965637890](https://github.com/TrentBest/raWWar/actions/runs/49965637890) failed closed with `workflow-definition.content-mismatch`; preserve the trust pin.
- Sith Policy [#49970964749](https://github.com/TrentBest/raWWar/actions/runs/49970964749) failed because the permanent branch inventory still contains five refs rather than exactly `development` and `master`. The three extra refs remain owner-controlled.

## Latest repository-backed closure evidence

The source-only contract materializes the actual raWWar production Experience root and a separate portable provider-declaration artifact:

- The raWWar Experience root declares the world-capability provider as a pinned dependency and requires consumer-scoped preparation before its source-lane Load can complete.
- The raWWar WorldCapability assembly declares the provider contract/version. It does not register a service from Load.
- The shared raWWar WorldCapability.Contracts assembly carries the typed interface between the Experience and host resolver.
- The host resolver supplies the executable RaWWarWorldAuthority instance. This is the intended capability boundary: the portable bundle declares the provider; the host resolves the permitted implementation.

The authority reuses raWWar's existing History V1 contract rather than creating another event identity:

- SimulationEventId V1 binds world seed, simulation-model version, canonical address bytes, event domain, event ordinal, and domain-defined logical-time key.
- The mission-order stream uses the mission.order-issued domain and a fixed-width tick key derived from its event ordinal.
- The bounded RWMO V1 payload records commander, mission, target, order kind, and expected revision in a canonical big-endian encoding.
- InMemoryEventHistory supplies idempotent commit and same-identity/different-payload conflict semantics.
- The host authority enforces expected revision and monotonically increasing event ordinal before accepting an order.

The mission-order replay reducer consumes one already-selected address-scoped History V1 stream. It validates stream identity, contiguous event ordinals, the fixed-width logical-time key, payload version/length/fields, and expected revisions. It produces an immutable snapshot keyed by mission and target, with the latest accepted order for each target. It does not commit events, query storage, infer physical time, or implement checkpoint policy.

The source contract exercises:

1. Resolve the Experience root and provider declaration identities through the Repository REST adapter.
2. Retrieve separate immutable assembly artifacts and verify exact SHA-256 and version pins.
3. Materialize both with the production AssemblyMicroBundleArtifactMaterializer.
4. Preload the transitive dependency closure and validate portable-to-Domain dependency projection.
5. Bind both portable identities to platform-local slots and Domain IDs.
6. Invoke FsmCos.ExecutePortableWithConsumerScopedProviderResolver.
7. Prove the authorized host capability reaches the requesting Experience root during preparation and both production bundles load.
8. Prove a denied request fails during preparation before either bundle loads.
9. Verify order acceptance, idempotent duplicate retry, same-identity/different-payload conflict, stale-revision rejection, invalid-command rejection, and the exact SimulationEventId V1 reference identity.
10. Replay accepted orders into the mission/target snapshot and reject malformed payloads or repeated event identities.

**What this proves:** the actual raWWar root/provider artifacts, shared typed contract, host capability resolver, existing event-history identity/ledger, deterministic mission-order reducer, Repository REST/catalog adapter, digest-pinned managed-assembly materializer, dependency closure/binding path, and consumer-scoped provider composition interoperate against the pinned source graph. The current implementation checkpoint [e1df60a120bcf3fe6c724f4b09777ce4926b3a79](https://github.com/TrentBest/raWWar/commit/e1df60a120bcf3fe6c724f4b09777ce4926b3a79) passed source integration [#49984365695](https://github.com/TrentBest/raWWar/actions/runs/49984365695), **613/613 contract checks**, and Build/Contracts [#49984365784](https://github.com/TrentBest/raWWar/actions/runs/49984365784).

**What it does not prove:** REST is a deterministic test transport, not a live Repository host. InMemoryEventHistory is volatile and runtime-local; durable persistence, restart recovery, multi-host authority, atomic coupling to other mission-state reducers, causal prerequisites, and AnyApp host activation are not established. RaWWarMicroBundle.Arbitrate remains a no-op. The complete playable Experience and a running galaxy are not claimed.

**Trust boundary:** AssemblyMicroBundleArtifactMaterializer loads managed code in-process with Assembly.Load. SHA-256 establishes artifact integrity, not code safety or sandboxing. Use this materializer only with trusted publishers; it is not a safe loader for arbitrary or untrusted uploads.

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

The real raWWar Experience root and world-capability provider assemblies are now exercised through the production assembly materializer and deterministic Repository REST test transport. Consumer-scoped provider allow/deny and a bounded mission-order authority/replay slice are also executable. Do not repeat these completed milestones as if they were still absent.

The remaining gates are:

1. Add explicit tests for optional-provider absence, preparation failure/rollback, and repeated composition/lifecycle behavior where the pinned contracts define those semantics.
2. Connect the typed world capability to an actual supported AnyApp/host resolver and launch lifecycle. The current resolver is a deterministic test host, not a configured live host.
3. Advance beyond mission-order recording: define a bounded deterministic world tick/reducer that consumes domain commands and authoritative observations, records consequences with replayable identity, and does not invent Physics results.
4. Replace or complement the runtime-local `InMemoryEventHistory` with a supported persistence boundary. Define restart recovery, concurrent-writer policy, and atomicity between event acceptance and authoritative state projection before claiming durable world state.
5. Keep the package lane honest: typed portable preparation/provider APIs are validated against pinned development sources, not the currently consumed published FSM_COS `0.1.0-alpha.5` package.
6. Complete the real 3D hangar/Shuttle 07 visitor path through Renderer → Visualize and supported Physics/host contracts. Keep the existing StoryBuilder destination identity and await its canonical scene/beat manifest and return route; do not mint replacements.

Do not add speculative adapters for APIs absent from the pinned source revisions. Keep Repository retrieval, assembly integrity, FSM_COS composition, domain behavior, persistence, physical simulation, and host launch as separate verifiable milestones.

## Visitor-story and rendering boundaries

The source-integration lane does not change Pages. Retain StoryBuilder destination `rawwar-starbase-01`; the raWWar-specific canonical place/scene/revision/beat assignment, immutable authored-scene-beat v1 manifest snapshot provenance, and return route still need to be supplied by StoryBuilder. Do not mint parallel narrative IDs.

The existing StoryBuilder handoff is tracked in [issue #21](https://github.com/TrentBest/StoryBuilder/issues/21). The browser 3D backend gap remains tracked in [Visualize issue #62](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/62); raWWar must not implement a competing renderer or move Physics/host responsibilities into Visualize.

The latest confirmed public Pages deployment remains [run #49469109424](https://github.com/TrentBest/raWWar/actions/runs/49469109424), source `71f7fedbaa7978d63145e2f8d0a22b4c0b971e73`. This portable-source and host-resolved world-authority work has not been deployed. The hangar and Shuttle 07 cabin remain CSS presentation prototypes, not navigable 3D interiors.
