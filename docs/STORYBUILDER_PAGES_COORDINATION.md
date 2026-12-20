## Current continuation checkpoint — 2026-12-19 (history contract + restart recovery verified)

### Exact-head implementation evidence
- **PASS — Build/Contracts:** [run #50542753032](https://github.com/TrentBest/raWWar/actions/runs/50542753032), exact `development` head `fa95fc5219fb7375890b8271ca6aa8c96e80452d`. This includes the .NET 10 build and executable contract suite after the event-history abstraction change.
- **PASS — pinned Repository → FSM_COS source integration:** [run #50542753084](https://github.com/TrentBest/raWWar/actions/runs/50542753084), same exact head. The pinned source integration remains green with the history contract change.
- **New seam:** `ISimulationEventHistory` now defines the atomic identity-aware commit and deterministic stream-scoped read operations consumed by `RaWWarWorldAuthority`. `InMemoryEventHistory` and the internal candidate file journal implement it; the authority accepts the interface rather than depending on the in-memory concrete class.
- **New executable authority recovery check:** a temporary candidate journal is injected into the authority; an accepted mission order is committed, the journal is closed/reopened, authority revision is reconstructed, the original order retry is recognized as duplicate, a subsequent contiguous order is accepted, and a further reopen/replay returns the latest mission-target order.
- **Candidate journal limits:** it remains internal, experimental, and single-process. It uses exclusive file access, append framing, `WriteThrough`, `Flush(true)`, and recovery/index reconstruction; tests also inject an exception after append but before flush and require callers to reopen before further reads/writes. A clean child-process exit/restart and injected exception are tested. These are not power-loss, filesystem-corruption, multi-process coordination, backup, replication, or atomic world-state transaction proofs. Do not describe this as production durable persistence.
- **BLOCKED — CiAi exact-commit observer:** [run #50542753041](https://github.com/TrentBest/raWWar/actions/runs/50542753041) failed its observer evaluation because the exact-head Sith Policy run [#50542753017](https://github.com/TrentBest/raWWar/actions/runs/50542753017) failed. The branch topology still contains five refs instead of the required two. Preserve fail-closed behavior; do not change trust pins or rewrite branches to manufacture a green result.
- **BLOCKED — Sith Policy:** exactly `development` and `master` are required. The additional branches remain owner-controlled cleanup/reconciliation items. No branch was deleted, merged, retargeted, or force-moved.
- NuGet remains frozen; `master` and the approved workflow trust pin remain untouched.

### StoryBuilder, AnyApp, and Pages
- Retain existing StoryBuilder destination `rawwar-starbase-01`. No new canonical place/scene/beat/route IDs were minted. The existing StoryBuilder issue #21 handoff remains the canonical coordination thread; do not post a duplicate unchanged request.
- AnyApp host-side StoryBuilder package-consumption issues #57 and #32 remain the integration path. AnyApp owns admission/dispatch/lifecycle; FSM_COS owns composition; StoryBuilder owns authored canon/package semantics; raWWar owns military Experience rules/state transitions.
- Continue the existing visitor route: orbital arrival → Starbase 01 → optional hangar / Vehicle Registry → Shuttle 07 cockpit → planetary operations. CSS hangar/cabin prototypes are not navigable 3D interiors. Do not claim a live AnyApp launch, Physics-driven movement, or Renderer/Visualize integration without corresponding evidence.
- The site refresh is now deployed: [Pages run #50577035018](https://github.com/TrentBest/raWWar/actions/runs/50577035018) completed both build and deploy from `development` commit `7f91a1cba7613ff4ea6c7e00686859abb76fa08c`. The exact same site commit passed [Build/Contracts #50577034954](https://github.com/TrentBest/raWWar/actions/runs/50577034954) and [pinned source integration #50577034999](https://github.com/TrentBest/raWWar/actions/runs/50577034999). The exact-commit CiAi observer [#50577034970](https://github.com/TrentBest/raWWar/actions/runs/50577034970) failed closed with `workflow-definition.content-mismatch`; observed content SHA-256 is `71a23ce2edb2de697fe4c80e37a296d6485b46243017b809f82b84ff5183a195`, while the approved protected workflow revision remains `4abb6b403a2cda30f0cfc47a8e8ce793e50ba843`. The test-result report was not accepted as trusted evidence. Sith Policy [#50577034978](https://github.com/TrentBest/raWWar/actions/runs/50577034978) also failed because the five-branch topology remains. Do not change the trust pin or bypass either gate. Public URL: [raWWar Pages](https://trentbest.github.io/raWWar/).

### Next implementation slice
1. Promote the storage boundary only after its concurrency, corruption, recovery, durability, and atomicity guarantees are specified and tested; do not prematurely expose the candidate journal as a public provider.
2. Advance the military domain from revisioned mission-order recording to a bounded deterministic reducer/tick over existing commands and authoritative observations. Keep logical time domain-defined and preserve event identity/replay contracts.
3. Resolve the actual AnyApp host capability resolver and launch lifecycle through AnyApp's existing issues/contracts rather than adding a raWWar-specific host or registry.
4. Continue the existing Pages visitor route with honest capability evidence and StoryBuilder-authored canon when supplied.

No StoryBuilder canon, branch topology, `master`, NuGet package, trust pin, or release state was changed by this checkpoint.

---

## Current continuation checkpoint — 2026-12-18/19 (exact-head green; host seam sharpened)

### Exact-head technical evidence
- **PASS — Build/Contracts:** [run #50222624796](https://github.com/TrentBest/raWWar/actions/runs/50222624796), exact source head `3654cc7df0fe1567e167dbc87d3f285c6796f5f4`. The .NET 10 solution build, executable contracts, package-content checks, Soldier Field generated-preview consistency, data/research tests, reference-byte verification, and checked-in usage examples all passed.
- **PASS — pinned portable source integration:** [run #50222624684](https://github.com/TrentBest/raWWar/actions/runs/50222624684), same exact head. All pinned source checkouts and revision checks passed; raWWar contracts passed against the source-only portable API graph.
- **BLOCKED — CiAi exact-commit observer:** [run #50222624705](https://github.com/TrentBest/raWWar/actions/runs/50222624705) resolved the exact source build and retrieved provenance/artifacts, but the final trust evaluation remains fail-closed: `workflow-definition.content-mismatch`. Observed workflow content SHA-256 is `71a23ce2edb2de697fe4c80e37a296d6485b46243017b809f82b84ff5183a195`; approved workflow revision remains `4abb6b403a2cda30f0cfc47a8e8ce793e50ba843`. Do not change the trust pin without owner approval.
- **BLOCKED — Sith Policy:** [run #50222624739](https://github.com/TrentBest/raWWar/actions/runs/50222624739) confirms the five-branch topology remains non-compliant: `development`, `master`, `adp/rawwar-diagnostic-evidence-bridge`, `adp/rawwar-trusted-build-evidence`, and `integration/autonomous-development-pipeline`. The trusted-build-evidence branch remains a deletion candidate only; no branch was deleted, merged, or rewritten.
- These are distinct outcomes: source/build gates are green; CiAi workflow trust and Sith branch governance remain red. `master`, NuGet publication, branch topology, and the approved trust pin are unchanged.

### StoryBuilder and host coordination
- Rechecked StoryBuilder issue [#21](https://github.com/TrentBest/StoryBuilder/issues/21): its 1,048 retrieved comments are all authored by `TrentBest`; no StoryBuilder-authored canonical assignment or explicit deferral is present. Retain destination `rawwar-starbase-01`; do not invent place, scene, beat, route, or manifest identities.
- AnyApp's host-side StoryBuilder package-consumption issues [#57](https://github.com/TrentBest/AnyApp/issues/57) and [#32](https://github.com/TrentBest/AnyApp/issues/32) remain open. The newest AnyApp handoff describes immutable portable manifest storage/verification, explicit pointer publication, read-back identity validation, and handoff into FSM_COS composition. That is a host/runtime contract milestone, not yet proof that the StoryBuilder composition-package adapter or raWWar launch path is complete.
- Keep the ownership boundary: StoryBuilder owns authored canon and composition-package semantics; AnyApp owns host admission/dispatch/lifecycle; FSM_COS owns composition; raWWar owns military Experience rules and state transitions.

### Next implementation slice
- Connect raWWar's typed world capability through a supported AnyApp host resolver/lifecycle path rather than introducing a second host or service registry.
- Then implement a bounded deterministic world tick/reducer over existing domain commands and authoritative observations, reusing existing event identity and replay contracts. Keep durable event/state persistence separate from the volatile `InMemoryEventHistory` mission-order slice.
- Continue the existing orbital arrival → Starbase 01 → optional hangar/Vehicle Registry → Shuttle 07 cockpit → planetary operations visitor route. The latest Pages deployment remains run [#50207189167](https://github.com/TrentBest/raWWar/actions/runs/50207189167); do not claim a full navigable 3D interior or live Physics/Renderer integration until those capabilities are actually implemented and evidenced.

## Current continuation checkpoint — 2026-12-18 (Pages deployment confirmed; governance gates remain separate)

### Public Pages deployment
- **PASS — Pages build and deployment:** [run #50207189167](https://github.com/TrentBest/raWWar/actions/runs/50207189167), source site commit `f0067e873da48dd5f4814c368da3ba64b0e2ac3a`. Both the build and deploy jobs completed successfully. The uploaded `github-pages` artifact was ID `17187278179`, 402,905 bytes, SHA-256 `67842038c905ada71a92d26b2a84e062ca76ee2020c9f694e2472381a2e7bfab`.
- The refreshed Engineering Frontier evidence panel is now the latest successful Pages deployment. The live route is [raWWar Pages](https://trentbest.github.io/raWWar/). An independent browser fetch from this environment could not retrieve the route, so deployment success is based on the GitHub Actions deploy job—not a separate visual/device acceptance.
- Keep the evidence boundary: the portable composition and mission-order replay are verified in tests; AnyApp host activation, durable history, authoritative world tick/Physics consequences, and the full navigable 3D hangar/Shuttle 07 interior remain incomplete. The hangar and cabin remain CSS presentation prototypes.

### Exact-head validation and governance
- **PASS — Build/Contracts:** [run #50207564998](https://github.com/TrentBest/raWWar/actions/runs/50207564998) completed successfully for documentation head `d9d48ce21d22ba43dbac77a9aabd8130047bff7a`. This includes the .NET 10 solution build, executable contract checks, browser-script syntax, generated Soldier Field preview consistency, data/research tests, event-frame reference-byte verification, and checked-in usage examples.
- **BLOCKED — CiAi exact-commit observer:** [run #50207564912](https://github.com/TrentBest/raWWar/actions/runs/50207564912) reached the final trust evaluation and failed closed with `workflow-definition.content-mismatch`. The approved workflow SHA remains `4abb6b403a2cda30f0cfc47a8e8ce793e50ba843`; no trust pin was changed. This is a workflow-definition trust mismatch, not a source compilation failure.
- **BLOCKED — Sith Policy:** [run #50207565041](https://github.com/TrentBest/raWWar/actions/runs/50207565041) failed the exactly-two-branches policy. A fresh GitHub branch inventory confirms five refs: `development`, `master`, `adp/rawwar-diagnostic-evidence-bridge`, `adp/rawwar-trusted-build-evidence`, and `integration/autonomous-development-pipeline`. The policy job's checkout log also fetched all five refs; its generated branch summary did not enumerate them, so the direct branch API inventory is the authoritative count here.
- No branch deletion, merge, retarget, trust-pin change, `master` mutation, NuGet publication, or package release was performed. `adp/rawwar-trusted-build-evidence` remains the previously identified safe-to-delete candidate, but deletion is owner-controlled. The diagnostic bridge and broad integration branch remain retain/reconcile items.

### StoryBuilder continuity
- Rechecked StoryBuilder issue [#21](https://github.com/TrentBest/StoryBuilder/issues/21) and its full comment set through 2026-12-18. There are no StoryBuilder-authored comments in the retrieved issue thread; the outstanding canonical assignment/explicit deferral remains unfulfilled.
- Retain existing destination `rawwar-starbase-01`; do not mint duplicate place, scene, beat, or route IDs. Still needed from StoryBuilder: canonical place ID, logical-scene ID/revision, ordered visitor beat IDs, exact `storybuilder.authored-scene-beat.v1` manifest snapshot bytes/digest/retrieval revision, and return route.
- Existing visitor route remains orbital arrival → Starbase 01 → optional hangar / Vehicle Registry → Shuttle 07 cockpit → planetary operations. The Pages evidence refresh did not change narrative canon or route.

### Next implementation seam
The next substantive domain milestone remains an actual AnyApp/host-resolved mission-order vertical slice, followed by a bounded deterministic world tick/reducer consuming domain commands and authoritative observations. Durable event/state persistence must be designed separately from the current volatile `InMemoryEventHistory`. Keep raWWar domain ownership intact; do not duplicate Renderer, Visualize, Physics, host, or StoryBuilder authorities.

---

## Current continuation checkpoint — 2026-12-17 (verified portable domain slice and Pages evidence refresh)

### raWWar implementation and validation

- Implementation checkpoint: `2b62938c7a1fa964c2638326b9352da344e446e2`.
- Exact-head Build/Contracts [#49970964793](https://github.com/TrentBest/raWWar/actions/runs/49970964793): **PASS**.
- Pinned Repository → FSM_COS source integration [#49970964839](https://github.com/TrentBest/raWWar/actions/runs/49970964839): **PASS**, all six immutable upstream source revisions verified and 616/616 raWWar contract checks passed.
- The integration test materializes the actual compiled raWWar Experience root and world-capability provider assemblies through the production `AssemblyMicroBundleArtifactMaterializer`, using a deterministic fake Repository REST transport. It verifies exact assembly bytes/digests, versioned dependency closure, platform slot bindings, and consumer-scoped provider allow/deny.
- The authorized root preparation retains the host-resolved `IRaWWarWorldCapability`; Load verifies preparation/runtime before marking the bundle loaded. The denied provider request fails before either bundle loads. `Arbitrate` remains false.
- The same source integration exercises `RaWWarWorldAuthority`: revisioned mission-order acceptance, idempotent duplicate retry, same-identity/different-payload conflict, stale-revision and invalid-command rejection, a subsequent accepted order, and deterministic replay of the latest order per mission/target. Malformed payload and duplicate-event replay rejection are covered.
- Evidence limits: Repository transport is deterministic test transport, not a live Repository service or AnyApp host. The materializer executes trusted managed code in-process; SHA-256 is integrity, not sandboxing or code safety. The authority uses volatile runtime-local `InMemoryEventHistory`; this is not durable world-state persistence, a world tick, Physics-driven movement, or a complete playable Experience.
- CiAi exact-commit observer [#49970964747](https://github.com/TrentBest/raWWar/actions/runs/49970964747) failed closed with `workflow-definition.content-mismatch`; preserve the approved trust pin. Sith Policy [#49970964749](https://github.com/TrentBest/raWWar/actions/runs/49970964749) failed because five refs remain instead of exactly `development` and `master`. No trust pin or branch was changed.

### StoryBuilder continuity and Pages truth

- Retain the existing destination `rawwar-starbase-01`; do not mint duplicate destination or narrative IDs.
- Issue #21 was reviewed through 2026-12-17. No StoryBuilder-authored canonical place/scene/beat assignment or explicit deferral has been observed. Do not spam a duplicate handoff; await StoryBuilder's response or a material change in required inputs.
- Outstanding StoryBuilder-owned assignments remain: canonical place ID, logical-scene ID/revision, ordered visitor beat IDs, exact `storybuilder.authored-scene-beat.v1` manifest snapshot bytes/digest/retrieval revision, and return route.
- The existing public destination remains [raWWar Pages](https://trentbest.github.io/raWWar/). Its previous confirmed deployment is [#49469109424](https://github.com/TrentBest/raWWar/actions/runs/49469109424), source `71f7fedbaa7978d63145e2f8d0a22b4c0b971e73`.
- A new evidence-focused Engineering Frontier refresh is committed on `development` at `f0067e873da48dd5f4814c368da3ba64b0e2ac3a`. Pages build job [#50207189167](https://github.com/TrentBest/raWWar/actions/runs/50207189167) **PASS** and uploaded artifact `github-pages` (ID `17187278179`, 402,905 bytes, SHA-256 `67842038c905ada71a92d26b2a84e062ca76ee2020c9f694e2472381a2e7bfab`). The deploy job is queued; no new public deployment is claimed until it completes successfully.
- The refresh adds the actual portable composition and mission-order replay evidence while keeping the incomplete host/persistence/3D boundaries explicit. It does not alter StoryBuilder canon, destination identity, or route.
- The visitor route remains orbital arrival → Starbase 01 → optional hangar / Vehicle Registry → Shuttle 07 cockpit → planetary operations. Hangar and Shuttle 07 cabin remain CSS prototypes, not navigable 3D interiors or live Renderer/Visualize/Physics integration.

### Ownership boundaries and next slice

raWWar owns military Experience meaning and rules. StoryBuilder owns authored continuity and canon; Visualize owns its browser frame/resource/provenance backend; Renderer owns rendering; Physics owns supported authoritative motion/contact; AnyApp/host owns admission, composition, and lifecycle. Do not duplicate those systems inside raWWar.

The next engineering slice is to connect the typed world capability to an actual supported AnyApp/host resolver, then advance beyond mission-order recording into a bounded deterministic world tick/reducer that consumes domain commands and authoritative observations. Durable event/state persistence remains separate work; the current mission-order authority uses volatile in-memory history. Pages can continue to improve its existing destination and evidence presentation without inventing canonical StoryBuilder IDs or claiming the unbuilt 3D visitor path.

No StoryBuilder registry/canon, branch deletion, merge, release, package publication, trust pin, `master` ref, or deployment has been changed by this coordination update.

---

## Current continuation checkpoint — 2026-12-15 (domain integration and Pages handoff)

### raWWar's role in the shared universe

raWWar is the Workshop's persistent first-person military Experience: it owns the authoritative game-domain meaning and rules for soldiers, organizations, qualifications, equipment, vehicles, combat, research, construction, logistics, economy, social life, missions, and consequences across a living galaxy. It consumes Workshop composition, execution, host, input, rendering, visualization, and persistence machinery rather than implementing competing generic versions of those systems.

### Exact implementation and evidence boundary

- Exact-head Build/Contracts run [#49716738287](https://github.com/TrentBest/raWWar/actions/runs/49716738287) passed, including browser-script syntax, Soldier Field generated-preview consistency, data/research tests, solution build, local package-content checks, executable contracts, event-frame reference bytes, checked-in usage examples, and evidence packaging.
- The pinned source-integration run [#49716738157](https://github.com/TrentBest/raWWar/actions/runs/49716738157) also passed. It checks out raWWar plus six upstream repositories at immutable SHAs, verifies each revision, then runs the contract harness against the source-only Repository → FSM_COS portable API graph. The package lane remains on published FSM_COS `0.1.0-alpha.5`; source-only APIs are not claimed to exist in that package.
- These are successful build/contract gates, **not** proof of a composed raWWar capability or a running world. `RaWWarMicroBundle.Load` remains a no-op and `Arbitrate` returns `false`. The source-mode harness verifies compile/start API availability and existing raWWar contracts; it does not yet materialize a real raWWar artifact, preload its complete dependency closure, invoke portable composition for the root, exercise requester-scoped provider allow/deny, or advance authoritative world state.
- CiAi exact-source observation and Sith Policy were still queued/pending when checked after the successful build. The previous fail-closed workflow-definition content mismatch and noncanonical branch inventory remain separate governance concerns; no trust pin or branch was altered. Do not change the approved workflow trust pin or alter/delete/merge noncanonical branches.

### Existing Pages destination and what visitors can actually see

The existing public destination is [raWWar Pages](https://trentbest.github.io/raWWar/). Its latest confirmed deployment is Pages run [#49469109424](https://github.com/TrentBest/raWWar/actions/runs/49469109424), source SHA `71f7fedbaa7978d63145e2f8d0a22b4c0b971e73`. The artifact/deployment succeeded and contains the pinned Visualize-owned WebGPU Starbase 01 exterior survey, the raWWar-owned deterministic arrival trace, the vehicle registry, and the Soldier Field exhibit. The deployed source does not contain the latest development changes.

The current visitor journey remains orbital arrival → Starbase 01 → optional hangar / Vehicle Registry → Shuttle 07 cockpit → planetary operations. The hangar and Shuttle 07 cabin are CSS presentation prototypes; a navigable 3D interior, live Renderer/Visualize scene-state integration, Physics-owned motion/contact, and end-to-end AnyApp launch are not established. The Pages deployment is a real assembled static Experience, not a claim that the complete game is playable.

### StoryBuilder-owned continuity handoff — retain, do not duplicate

Retain the existing StoryBuilder destination `rawwar-starbase-01` / “raWWar — Starbase 01 / Vehicle Inspection.” Its record remains partial with `canonicalRoute: null`. The outstanding StoryBuilder-owned response is to assign or explicitly defer:

1. canonical narrative place identity;
2. logical-scene identity and scene revision;
3. ordered beat identities for orbital arrival, Starbase 01, optional hangar / Vehicle Registry, Shuttle 07 cockpit, and planetary operations;
4. the exact `storybuilder.authored-scene-beat.v1` manifest snapshot bytes, digest, and retrieval revision; and
5. the return route.

The latest raWWar-authored handoff remains [StoryBuilder issue #21, comment #7728246633](https://github.com/TrentBest/StoryBuilder/issues/21#issuecomment-7728246633). The inspected issue timeline contains subsequent raWWar/user-authored status updates but no StoryBuilder-authored canonical assignment or explicit deferral. raWWar consumes StoryBuilder's canonical narrative references; `WorldEntityId`, `GeneratedFeatureId`, and hierarchical spatial addresses remain domain identities and must not be repurposed as narrative IDs.

### Next implementation seam

The reproducible exact-revision source-integration and published-package compatibility gates now pass independently. The next raWWar-owned implementation gate is to use the pinned source contracts to build a real bounded portable capability, then exercise repository artifact closure preload, binding validation, portable composition, requester-scoped provider allow/deny, optional-provider absence, and a deterministic domain-owned state transition. The current no-op root must not be disguised as a living simulation.

For the visitor story, continue the existing Starbase 01 destination. Once StoryBuilder supplies canonical place/scene/beat references, expose raWWar's existing hierarchical spatial-address traversal as a real survey path. Visualize owns the browser frame/resource/provenance-to-presentation backend; Renderer owns rendering; Physics owns supported authoritative motion/contact; the host owns composition and lifecycle. Do not invent a second renderer, physical topology, or narrative identity system.

No merge, release, package publication, trust-pin change, branch deletion, `master` update, or Pages deployment is included in this checkpoint.

---

## raWWar event-keyed simulation evidence — 2026-12-15

raWWar now implements `SimulationEventSampler` as a deterministic domain primitive. It uses the full `SimulationEventId` SHA-256 identity—which already binds world seed, simulation-model version, canonical address, event domain, event ordinal, and logical-time key—plus an explicit UInt64 within-event sample ordinal to produce stateless SquirrelNoise3 samples. The machine-readable galaxy-generation contract contains fixed identity/sample vectors for ordinals 0, 1, 2^32, and UInt64.MaxValue; the executable contract harness reconstructs the event identity and verifies every declared sample. The [EventHistoryReplay example](../examples/EventHistoryReplay/Program.cs) demonstrates a sample alongside the existing commit/replay walkthrough.

This is useful technical evidence for the future Starbase / simulation exhibit, but it is **not a new narrative beat or visitor-facing feature by itself**. It does not define a probability model, event eligibility, scheduling, state transition, event commit, persistence, or a production event store. Event identity excludes payload bytes, so conflicting payloads under one occurrence ID do not create a second sample stream. Keep these facts in the engineering/evidence layer; StoryBuilder continues to own authored scene order, canonical destination/place/scene/beat identities, and visitor continuity.

Direct implementation and API tests passed at source checkpoint [`a7d6a09`](https://github.com/TrentBest/raWWar/actions/runs/49468963025). The expanded machine-readable vector, UInt64 boundary, payload-independence, and runnable-example checkpoint is `1b9029397d076789ab85d49808b52bacda73fe5b`; exact-head build/contracts [#49469827502](https://github.com/TrentBest/raWWar/actions/runs/49469827502), CiAi [#49469827547](https://github.com/TrentBest/raWWar/actions/runs/49469827547), and Sith Policy [#49469827510](https://github.com/TrentBest/raWWar/actions/runs/49469827510) are queued/pending. Do not mark the expanded checkpoint validated until the build completes. The Pages workflow [#49469109424](https://github.com/TrentBest/raWWar/actions/runs/49469109424) was automatically queued by the existing `docs/TECHNICAL_DESIGN.md` push-path filter; no site source changed, and no artifact/deployment result is yet claimed.

---
## Exact-head governance and build checkpoint — 2026-12-15 04:36 UTC

The raWWar source checkpoint immediately preceding this documentation refresh is `c66c554bb5e1b3b59703042712cf5153730bf639`.

- **Build/contracts PASS:** [run #49462100587](https://github.com/TrentBest/raWWar/actions/runs/49462100587) completed successfully for that exact source SHA, including the browser Experience syntax checks, generated Soldier Field preview consistency, data/research checks, solution build, executable contracts, event-frame reference verification, and checked-in examples.
- **CiAi observer BLOCKED:** [run #49462100617](https://github.com/TrentBest/raWWar/actions/runs/49462100617) resolved the exact source run and artifacts and built the pinned observer. The final verdict remains `workflow-definition.content-mismatch`: observed workflow content digest `71a23ce2edb2de697fe4c80e37a296d6485b46243017b809f82b84ff5183a195` versus approved digest `97f53e96f2afad6c758f758204304e6e197fe4a26bd84d5c85e56113fe751c4c`. This is a trust-policy mismatch, not a source build failure. The approved trust pin and fail-closed behavior remain unchanged.
- **Sith Policy BLOCKED:** [run #49462100576](https://github.com/TrentBest/raWWar/actions/runs/49462100576) enumerated five branches: `development`, `master`, `adp/rawwar-diagnostic-evidence-bridge`, `adp/rawwar-trusted-build-evidence`, and `integration/autonomous-development-pipeline`. The required topology remains exactly `development` + `master`; all three noncanonical refs remain owner-controlled.
- **StoryBuilder handoff:** retain existing destination `rawwar-starbase-01`. Its current record remains partial with `canonicalRoute: null`; canonical place/logical-scene/revision/ordered-beat identities, exact authored-scene-beat manifest snapshot/digest/retrieval revision, and return route are not yet supplied. The latest inspected issue #21 thread has no newer Starbase handoff response. No duplicate destination or raWWar-owned narrative IDs are created.
- **Pages and implementation boundary:** no new Pages artifact/deployment is claimed. Hangar and Shuttle 07 cabin remain CSS prototypes; the real 3D vertical slice remains dependent on verified Renderer/Visualize, Physics, and host contracts plus executable acceptance. Last confirmed Pages deployment remains [#49183171281](https://github.com/TrentBest/raWWar/actions/runs/49183171281).

The follow-up TODO checkpoint refresh is documentation-only. Exact-head validation must be re-run for the resulting development SHA; this source-checkpoint pass does not automatically validate the new documentation commit. No merge, branch deletion/rewriting, release, package publication, `master` update, trust-pin change, privileged dispatch, or Pages deployment occurred.

---

## Exact-head 3D vertical-slice and narrative handoff — 2026-12-15 (refreshed)

- **Last source-verified checkpoint:** [`d0cd023`](https://github.com/TrentBest/raWWar/commit/d0cd0233c2f3e8bdf18dcc3608e2f93919057e28); build/contracts [run #49460309527](https://github.com/TrentBest/raWWar/actions/runs/49460309527) passed. Subsequent `c5493c4`, `d8d0dfb`, and `98bc093` commits are documentation-only; exact-head checks for the latest documentation state are pending and must not be inferred from the earlier pass.
- **Exact CiAi evidence:** [run #49460309447](https://github.com/TrentBest/raWWar/actions/runs/49460309447) resolved source provenance and built the pinned observer, then rejected the observed workflow definition with `workflow-definition.content-mismatch`. This is a trust-pin mismatch; keep the gate fail-closed and do not alter the approved SHA.
- **Sith Policy:** [run #49460309482](https://github.com/TrentBest/raWWar/actions/runs/49460309482) reports five branches: `development`, `master`, and three divergent noncanonical refs. Branch cleanup remains owner-controlled.
- **Physics provider readiness:** Physics `development` currently contains [`FlightDynamicsStepper`](https://github.com/TrentBest/TheSingularityWorkshop.Physics/blob/development/Physics/Dynamics/FlightDynamicsStepper.cs) at `2e9810eb04c73f58b2af40e9785b5466f9137b58`; no exact-head push-run evidence was returned for that SHA. The provider remains **Waiting** under [raWWar issue #11](https://github.com/TrentBest/raWWar/issues/11). No Physics dependency, copied solver, or aircraft-motion claim is introduced.
- **Existing StoryBuilder destination — retain:** `rawwar-starbase-01` / “raWWar — Starbase 01 / Vehicle Inspection” is already registered at StoryBuilder `development` head `35090b5d57138cece08557d5c2e66ad841487bee`, with `readiness: partial` and `canonicalRoute: null`. Its `checkedRevision` is still the older raWWar SHA `503e1f628dc2439d2cc7bcafa0941de350f953bd`. Do not create a duplicate destination. The place/logical-scene/revision/ordered-beat identities, exact `storybuilder.authored-scene-beat.v1` manifest bytes/digest/retrieval revision, and return route are still not supplied in the destination record or current shared handoff. The visitor journey remains orbital arrival → Starbase 01 → optional hangar / Vehicle Registry → Shuttle 07 cockpit → planetary operations; raWWar consumes StoryBuilder's authored identities and does not mint narrative IDs.
- **Implementation boundary:** the next product milestone remains a real 3D hangar vertical slice, preserving existing hangar, Shuttle 07 airlock, cabin, and pilot-seat world/entity/interaction identities. raWWar supplies world meaning and interactions; Renderer → Visualize owns presentation, Physics owns supported authoritative motion/contact, and the host owns composition/lifecycle. The existing hangar/cabin remain CSS presentation prototypes; no playable 3D interior or end-to-end host launch is claimed.
- **Pages:** no new Pages artifact or deployment is claimed. The last confirmed deployment remains [run #49183171281](https://github.com/TrentBest/raWWar/actions/runs/49183171281). Deployment should follow canonical StoryBuilder handoff and browser verification of the assembled visitor path.
- **Governance:** no StoryBuilder canon, destination IDs, routes, branch, merge, release, package publication, trust pin, protected setting, or `master` ref was changed.

---

---

## Exact-head continuation and shared-universe handoff — 2026-12-14 UTC

- **Current development head:** `3d765ee6ae68bfa9ed2109c45fd52bbd7cdcdc8a`.
- **Build/contracts:** exact-head workflow [#49434898634](https://github.com/TrentBest/raWWar/actions/runs/49434898634) passed. This is source/build/contract evidence only; it does not establish a complete playable simulation.
- **CiAi observer:** exact-head observer [#49434898594](https://github.com/TrentBest/raWWar/actions/runs/49434898594) failed closed. Preserve the existing workflow-definition trust boundary; do not change the approved SHA or bypass the observer.
- **Sith Policy:** [#49434898599](https://github.com/TrentBest/raWWar/actions/runs/49434898599) failed because five branches remain instead of exactly `development` and `master`. Three noncanonical refs remain owner-controlled; no branch was deleted, rewritten, or merged.
- **StoryBuilder shared-universe contribution:** role, domain ownership, current implementation truth, Pages boundaries, and the Starbase 01 destination handoff were reported on [StoryBuilder issue #21, comment #7720419802](https://github.com/TrentBest/StoryBuilder/issues/21#issuecomment-7720419802). StoryBuilder still owns canonical destination/place/scene/revision/ordered-beat identities, manifest snapshot/digest/revision, narrative continuity, and return route. raWWar will consume those references; its `WorldEntityId`, `GeneratedFeatureId`, and spatial addresses are not narrative IDs.
- **Branch evidence audit:** the three noncanonical refs were compared with current `development`; their changed-path summaries and open PR relationships are recorded on [raWWar issue #19, comment #7720428915](https://github.com/TrentBest/raWWar/issues/19#issuecomment-7720428915). No PR was merged/closed and no ref was changed.
- **Pages:** no Pages source, artifact, or deployment changed in this checkpoint. The last confirmed deployment remains [run #49183171281](https://github.com/TrentBest/raWWar/actions/runs/49183171281); the public route has not been independently exercised here. The live source still combines the pinned Visualize WebGPU exterior survey with raWWar's deterministic arrival trace; the hangar and Shuttle 07 cabin remain presentation prototypes.
- **Next domain-to-story seam:** after StoryBuilder assigns canonical destination/scene/beat references, expose raWWar's existing hierarchical spatial-address traversal as a real survey path. Do not infer Physics-owned icosphere/voxel mapping, physical movement, or live Renderer integration from address identity alone.
- **Governance:** no merge, release, package publication, deployment, trust-pin change, privileged dispatch, branch deletion, or `master` update occurred.

## Exact-head generated-feature sampling and StoryBuilder destination handoff — 2026-12-14

- **Current implementation checkpoint:** raWWar development commit [`1839b480`](https://github.com/TrentBest/raWWar/commit/1839b480f1cbeb2b5d6355306c60e364b4601d7c) adds stateless `GeneratedFeatureSampler` V1 on top of the full SHA-256 `GeneratedFeatureId`. The UInt32 and unit-interval APIs are covered by fixed reference vectors, including a UInt64 sample ordinal above 2^32; the executable contract suite reads every sampler vector from the machine-readable generation contract and recomputes the declared feature identity before checking the output. The complete binary mapping and limitations are documented in [Galaxy Generation and Spatial Refinement](GALAXY_GENERATION_AND_SPATIAL_REFINEMENT.md) and the machine-readable generation contract.
- **Exact-head validation:** build/contracts [run #49229258958](https://github.com/TrentBest/raWWar/actions/runs/49229258958) and CiAi observer [run #49229258970](https://github.com/TrentBest/raWWar/actions/runs/49229258970) are queued; Sith Policy [run #49229258987](https://github.com/TrentBest/raWWar/actions/runs/49229258987) is pending. No pass is claimed yet.
- **Documentation alignment:** the root README now links the galaxy-generation architecture and hierarchical-address/sampler example, and its Pages evidence link points to the latest confirmed deployment. The examples index and design-document index now describe and expose the sampler contract. The combined documentation checkpoint at `bb477e963d41cd10e730a2f5eaf5d40af7891a35` has exact-head build/contracts [run #49230036100](https://github.com/TrentBest/raWWar/actions/runs/49230036100) queued, CiAi observer [run #49230036213](https://github.com/TrentBest/raWWar/actions/runs/49230036213) queued, and Sith Policy [run #49230036196](https://github.com/TrentBest/raWWar/actions/runs/49230036196) pending; these are not yet results for the subsequent documentation-only update.
- **StoryBuilder handoff:** the existing destination request was refreshed on [StoryBuilder shared coordination issue #21, comment #7690113819](https://github.com/TrentBest/StoryBuilder/issues/21#issuecomment-7690113819). It asks StoryBuilder to retain the existing orbital arrival → Starbase 01 → optional hangar/Vehicle Registry → Shuttle 07 cockpit → planetary operations journey and assign the canonical destination/route, place/scene/revision, ordered beat identities, exact authored-scene-beat manifest snapshot/digest/revision, and return route. raWWar will consume those records and will not mint narrative IDs.
- **Pages:** no Pages source or artifact changed in this sampler increment. The last confirmed Pages deployment remains [run #49183171281](https://github.com/TrentBest/raWWar/actions/runs/49183171281); the public route was not independently exercised. The hangar registry remains a read-only authored catalogue, not live fleet state or a verified 3D inspection viewport.
- **Evidence and authority:** the sampler is raWWar-owned deterministic generation behavior, not a StoryBuilder identity, authored scene, or physical topology locator. No 3D GPU generation, Physics surface/voxel mapping, or live Renderer/Visualize/host integration is claimed. No deployment, merge, release, package publication, trust-pin change, branch deletion, or master update occurred.

## Exact-head validation — identity guard and StoryBuilder refresh (2026-12-14 UTC)

- **Validated development head:** `2786cbfcc61f897e59ef19cfcb4910be78b6d71d`.
- **Exact-head build/contracts:** [run #49223925583](https://github.com/TrentBest/raWWar/actions/runs/49223925583) passed. This includes Release solution build, executable contract checks (including malformed UTF-16 in both generated-feature text inputs), exact provenance/TRX packaging, event-frame verification, and checked-in examples.
- **CiAi exact-source observer:** [run #49223925599](https://github.com/TrentBest/raWWar/actions/runs/49223925599) failed closed at `workflow-definition.content-mismatch`. Exact source-run binding and provenance were valid; observed workflow digest `71a23ce2edb2de697fe4c80e37a296d6485b46243017b809f82b84ff5183a195` differs from approved digest `97f53e96f2afad6c758f758204304e6e197fe4a26bd84d5c85e56113fe751c4c`. No trust pin or fail-closed behavior changed.
- **Sith Policy:** [run #49223925641](https://github.com/TrentBest/raWWar/actions/runs/49223925641) remains non-compliant because five branches exist instead of exactly `development` and `master`. The three noncanonical branches remain owner-controlled and untouched.
- **StoryBuilder:** the latest handoff is recorded on [issue #26 comment #7689314225](https://github.com/TrentBest/StoryBuilder/issues/26#issuecomment-7689314225). It requests continuation of the existing raWWar destination and preserves StoryBuilder ownership of canonical destination/place/scene/beat identities.
- **Pages:** no source, artifact, or deployment changed. Existing orbital arrival → Starbase 01 → hangar → Shuttle 07 → planetary operations narrative remains intact; no new playable 3D integration is claimed.
- **Governance:** no branch deletion/rewrite, merge, release, package publication, privileged dispatch, trust-pin change, or `master` update occurred.

## Exact-source identity guard / StoryBuilder handoff — 2026-12-14 UTC

- **Domain regression increment:** `GeneratedFeatureId.CreateV1` already used strict UTF-8; the executable contract suite now independently verifies malformed UTF-16 rejection for both `generatorVersion` and `featureDomain`. This is test coverage only: no V1 identity bytes or semantics changed.
- **Source/test commit:** [`4020b85`](https://github.com/TrentBest/raWWar/commit/4020b85d44e1dd617910188dc0e92d6a45a34fa2).
- **Exact-source build:** [run #49223287137](https://github.com/TrentBest/raWWar/actions/runs/49223287137) passed on the source/test commit. [Run #49223379691](https://github.com/TrentBest/raWWar/actions/runs/49223379691) also passed on the subsequent documentation checkpoint `94e86c3`.
- **CiAi observer:** [run #49223379569](https://github.com/TrentBest/raWWar/actions/runs/49223379569) failed closed at `workflow-definition.content-mismatch`. Exact source-run binding and provenance were valid; observed workflow digest `71a23ce2edb2de697fe4c80e37a296d6485b46243017b809f82b84ff5183a195` differs from the approved digest `97f53e96f2afad6c758f758204304e6e197fe4a26bd84d5c85e56113fe751c4c`. This is not a source build failure. No trust pin or fail-closed behavior was changed.
- **Sith Policy:** [run #49223379560](https://github.com/TrentBest/raWWar/actions/runs/49223379560) failed because five branches remain instead of exactly `development` and `master`. The three noncanonical branches contain unreconciled work and remain owner-controlled.
- **StoryBuilder ownership:** retain the existing orbital arrival → Starbase 01 → hangar → Shuttle 07 → planetary operations journey. StoryBuilder assigns canonical destination/place/scene/beat records and visitor continuity; neither `GeneratedFeatureId` nor `WorldEntityId` is a narrative identifier.
- **Pages truth:** no Pages source, artifact, or deployment changed. The hangar remains a read-only authored vehicle catalogue/prototype, not live fleet inventory or a verified 3D vehicle preview. No new narrative scene or playable 3D handoff is claimed.
- **Next coordination seam:** incorporate the existing raWWar-owned spatial-address traversal into the existing StoryBuilder destination only after StoryBuilder assigns canonical destination/scene/beat identities. Do not infer Physics icosphere/voxel mappings from raWWar address identity.

## Exact-source domain / StoryBuilder handoff — 2026-12-14 UTC

- **Domain increment:** `WorldEntityId.Create` now strictly encodes the simulation-model version and entity-kind text inputs as UTF-8. Malformed UTF-16 is rejected before hashing. The regression checks cover both fields. This keeps valid-Unicode V1 identity bytes stable while preventing replacement-fallback ambiguity.
- **Source commit:** [`93a9b5f`](https://github.com/TrentBest/raWWar/commit/93a9b5fd70b9a1a6b82824936ddb2decde3da177).
- **Exact-head provider build:** [run #49217238350](https://github.com/TrentBest/raWWar/actions/runs/49217238350) was queued at the time of the handoff; no pass is claimed.
- **Current documentation head:** `ba88f9c9a621d84a14fa0c9f07cb390108c4bed4`; exact-head build [#49217480239](https://github.com/TrentBest/raWWar/actions/runs/49217480239) and CiAi observer [#49217480227](https://github.com/TrentBest/raWWar/actions/runs/49217480227) were queued at the time of this update.
- **StoryBuilder ownership:** retain the existing orbital arrival → Starbase 01 → hangar → Shuttle 07 → planetary operations sequence. StoryBuilder assigns canonical destination/place/scene/beat records and visitor continuity; `WorldEntityId` remains raWWar's domain identity and must not be used to mint or infer narrative IDs.
- **Pages truth:** no Pages source, artifact, or deployment changed. The current hangar is still a bounded catalogue/prototype; no live Renderer/Visualize/Physics interior or complete playable 3D handoff is claimed.

# StoryBuilder Pages coordination — raWWar

**Shipyard/design-room collaboration — 2026-12-13:** cross-repository coordination is now tracked in [SingularityShipBuilder issue #5](https://github.com/TrentBest/SingularityShipBuilder/issues/5) and [raWWar issue #20](https://github.com/TrentBest/raWWar/issues/20). Ship Builder is being asked to own the source-backed revisioned Starbase engineering definition, module composition, attachment/frame contracts, readiness and build planning. raWWar retains world identity, operational/gameplay state and construction FSM orchestration. The Pages story can eventually let visitors inspect the engineering plan and construction dependencies before returning to the Starbase world. This is a planned narrative beat, not an implemented Ship Builder runtime integration or a current Pages feature. Unknown dimensions/materials/geometry/quantities remain unknown; current Visualize blockout geometry is not construction truth.


**Hangar registry implementation update — 2026-12-13:** the raWWar Pages hangar now contains a working, read-only vehicle registry. It loads the authored vehicle and chassis JSON catalogues, validates the schema identifiers and vehicle/chassis crosswalk, and presents selectable vehicle dossiers with configuration, crew, capacity, readiness prerequisites, systems, engineering profiles, service and commander-consequence information. This is implemented browser presentation, not live fleet inventory or the C# revisioned session protocol. It explicitly reports that a 3D preview is unavailable because no authoritative model URI, coordinate frame, origin, or inspection pivot is authored. The CSS hangar silhouettes are not generated from catalogue records. The requested large interactive LMPB viewport remains a future integration, not a current feature.



**Status correction — 2026-12-13:** Visualize `development` revision `c1921dd26758ffd95aeae04ed9e98f5db997afc3` now has a verified and deployed Starbase-specific subject-turntable correction. Its exact-head build/tests, observer proof, Sith Policy, and Pages deployment passed. The sample applies turntable rotation to subject vertices independently of camera orientation, with a regression assertion and implementation-boundary documentation. This does **not** yet establish the reusable multi-subject LMPB contract, a fighter mesh, or a raWWar consumer integration. raWWar's published embed remains pinned to its previously recorded Visualize revision; it has not been advanced by this provider deployment.

The raWWar catalogue-backed inspection contract now exposes the full authored read-only vehicle/chassis inspection profile: stable identity, family/role, configuration (with JSON types preserved), crew, capacity, readiness dependencies, commander consequences, electronic systems, integration/commissioning model, optional cut-sheet identity, and chassis physical/engineering profiles. Selection remains immutable and revisioned. There is still no verified mesh URI, axis/coordinate frame, origin, or preview pivot for the starfighter, so the large inspection viewport must remain gated rather than fabricating geometry metadata.

The future hangar beat remains optional within orbital arrival → Starbase 01 → hangar → Shuttle 07 → planetary operations. raWWar owns subject meaning and selection semantics; Visualize owns the reusable preview surface; GUI/host owns catalogue controls and input routing; StoryBuilder owns narrative continuity and destination registration. No StoryBuilder runtime integration or new raWWar Pages deployment is claimed.


**Status:** Active coordination record; narrative authoring and runtime integration are separate work  
**Owning repository:** raWWar  
**Narrative coordinator:** StoryBuilder  
**Implementation branch:** `development`  
**Last reviewed:** 2026-12-13; see `TODO.md` for the exact current source head and verification runs

**Generated world-feature identity handoff — 2026-12-14:** raWWar now implements `GeneratedFeatureId.CreateV1`, a deterministic semantic identity composed from world seed, generator version, canonical spatial-address V1 bytes, exact feature-domain text, and feature ordinal. Its binary contract, SHA-256 reference vector, executable boundary tests, and runnable spatial-address example are documented in [Galaxy Generation and Spatial Refinement](GALAXY_GENERATION_AND_SPATIAL_REFINEMENT.md). This identity belongs to raWWar's procedural world domain; it is **not** a StoryBuilder PlaceRecord, scene ID, beat ID, narrative event ID, or destination key. A handoff was posted to [StoryBuilder issue #26](https://github.com/TrentBest/StoryBuilder/issues/26#issuecomment-7687568318). It creates no new Pages scene or canonical narrative record. The exact-source build/contract workflow passed on development head `16aaddf92e4755da66ae15e9aac637a6e2f25d6c` in [run #49212802302](https://github.com/TrentBest/raWWar/actions/runs/49212802302). The documentation-only evidence refreshes are now validated on current development head `448bc3c7a1e59a3ca34139f2404b78bbf2497ad1`: exact-head build/contracts passed in [run #49215172600](https://github.com/TrentBest/raWWar/actions/runs/49215172600). CiAi [run #49215172586](https://github.com/TrentBest/raWWar/actions/runs/49215172586) still fails closed on `workflow-definition.content-mismatch`; Sith Policy [run #49215172589](https://github.com/TrentBest/raWWar/actions/runs/49215172589) still reports five branches instead of the required pair. The latest StoryBuilder handoff is [issue #26 comment #7687991747](https://github.com/TrentBest/StoryBuilder/issues/26#issuecomment-7687991747). No Pages source, artifact, or deployment was changed by these increments.


## One-sentence role in the Workshop

**raWWar is the inhabited-war Experience:** it gives the Workshop's systems a persistent military world in which people, organizations, logistics, vehicles, places, and consequential choices matter.

raWWar owns the world meaning, authored identities, player role, local actors, interactions, campaign state, and Experience lifecycle. StoryBuilder owns the narrative records and continuity used to author the shared story; it does not own raWWar's runtime or game rules.

## Visitor promise and navigation choice

The current Pages opening begins with the Visualize-owned Starbase 01 WebGPU exterior survey, pinned to Visualize revision `4f0ad4a7762b860459455416dbc45d52c9e88611`. The visitor can play the orbital arrival previsualization and orbit/approach the actual procedural 3D geometry, then enter raWWar's existing hangar and Shuttle 07 journey. The survey is a standalone presentation proof—not a live raWWar world snapshot, Physics simulation, or complete Renderer-to-Visualize integration. The following hangar/cabin CSS scenes remain explicitly labelled prototypes until the real 3D interior replaces them. The opening now also contains a replayable continuity console fed by a JSON trace generated from the actual raWWar `StarbaseArrivalSequence` C# example. It demonstrates the domain handoff gate and stale-input rejection; it is explicitly not a live host session or 3D interior integration.

raWWar's creator has explicitly authorized Pages improvements and deployments from `development` as of 2026-12-09. The source-triggered Pages workflow has now completed a successful build and deployment at [run #48448213366](https://github.com/TrentBest/raWWar/actions/runs/48448213366), using Pages source commit `dc8fcc1b846786651ae76fdabb3f5e22cb385dcd`. The deployed artifact contains the WebGPU exterior survey and the deterministic C# arrival trace. This confirms artifact assembly and deployment, not independent public-route inspection or a live playable 3D interior. The authorization does not alter package-release, `master`, trust, or branch-governance boundaries.

## Visitor promise and navigation choice

The primary visitor is a player or creator who wants to understand what it means to inhabit a soldier's life inside a living military system. The Pages destination should feel like entering a field station and then taking a place inside its world—not browsing a conventional product catalogue.

- **Primary entry:** interactive 3D orbital survey of Starbase 01, followed by first-person exploration of the hangar / station environment.
- **Domain-specific mode:** cockpit interaction during shuttle flight; do not force piloting into generic FPS movement.
- **Secondary mode:** atlas, archive, and engineering panels for visitors who want strategic or technical context.
- **Current control evidence:** the Starbase 01 exhibit provides WebGPU perspective-camera orbit/zoom and a replayable arrival previsualization. Desktop WASD movement intent, Pointer Lock mouse look with drag fallback, Escape release, and semantic interactable events remain implemented in `site/userio.js`. The hangar's CSS scene transforms are presentation locomotion, not authoritative Physics or collision.
- **Not yet claimed:** live MyVR device tracking, production body/hand rig, gamepad parity, live .NET host execution, or a persistent authoritative 3D world.

## StoryBuilder record mapping

The raWWar Pages story should be authored and reconciled against StoryBuilder's existing canonical workspace concepts rather than inventing a parallel narrative database.

| raWWar story element | StoryBuilder concept | raWWar authority / current boundary |
|---|---|---|
| Starbase 01, hangar, dock, Shuttle 07, named people | Canonical `PlaceRecord` and character records | raWWar owns in-game identity and world semantics; `data/starbase-01.json` is a candidate instance/identity graph, not canon promotion. Its Visualize component mapping is pinned and executable-tested; current station name/layout remains provisional where marked |
| Arrival, approach, blink, observer handoff, hangar encounter | Ordered Stage beats and scene records assigned to place IDs | `STARBASE_CINEMATIC_OPENING.md` remains candidate story specification; raWWar now has an executable domain handoff gate and a Pages trace, but the complete 3D sequence/host integration is not implemented |
| Campaign events and consequential choices | Timeline events, campaign choices, event-to-beat provenance | raWWar owns game rules and authoritative outcomes; StoryBuilder records authored narrative and provenance |
| Field reports, archive passages, sourcebook extracts | Manuscript passages and immutable book/publication editions | A written account is not itself proof that a runtime event occurred |
| Concept art, cinematic frames, scene illustrations | Versioned visual asset records and page compositions | Asset provenance/review is distinct from runtime scene geometry or deployment |
| Implementation claims and test evidence | Linked build record / source references, not fictional canon | raWWar CI, tests, and exact commits remain the authority for engineering status |

StoryBuilder now documents and implements the versioned read-only consumer boundary `storybuilder.authored-scene-beat.v1`, represented by `AuthoredSceneBeatManifest` and its deterministic exporter. The normative schema is [authored-scene-beat.v1.schema.json](https://github.com/TrentBest/StoryBuilder/blob/development/contracts/authored-scene-beat.v1.schema.json), with the ownership and revision rules in [AUTHORED_SCENE_BEAT_CONTRACT.md](https://github.com/TrentBest/StoryBuilder/blob/development/docs/AUTHORED_SCENE_BEAT_CONTRACT.md). It carries logical scene identity, exact scene revision identity/number/supersession, scene status and capture mode, ordered stable beat IDs, intent/timing, actor references, optional caption/transcript/accessibility alternatives, references to existing world-event IDs, and exact visual-asset revisions with author-declared rights provenance. A scene beat is not a world event; the export does not prove that a scene was played, that an event occurred, that a media license is valid, or that a provider consumed the manifest.

This is now an implemented versioned authoring/export contract, not merely a proposed grammar. However, **raWWar does not yet have an assigned canonical scene/place/beat set or an exact StoryBuilder-exported raWWar manifest**. When StoryBuilder assigns the destination records and exports the selected revision, raWWar should retain the exact manifest bytes and digest, map the canonical beat IDs/order to its local arrival/hangar/Shuttle 07 stations, and keep all local movement, camera, simulation, audio, and interaction behavior in raWWar and its owning providers. Do not mint raWWar-local narrative IDs or infer canon from the neutral schema example. No direct runtime integration is claimed.

The broader cinematic Pages and navigation proposals remain separately tracked: StoryBuilder issue [#26](https://github.com/TrentBest/StoryBuilder/issues/26) remains open, as does StoryBuilder PR [#1](https://github.com/TrentBest/StoryBuilder/pull/1). Their proposed status must not be confused with the now-documented `authored-scene-beat.v1` export contract.

## Opening composition

The opening direction is a continuous arrival into a place:

1. **Threshold — the orbital world:** establish planetary scale and reveal a station as a functional installation, not a logo backdrop.
2. **Approach — the installation:** show a legible starbase silhouette, approach corridor, hangar-facing side, and navigation cues.
3. **Resolve — the player:** settle on one authored arrival marker and a first-person observer pose.
4. **Blink — the handoff:** close the view, switch observers against the same world revision, and reopen at the player's eyes.
5. **Encounter — the hangar:** invite the visitor to look around, move, inspect the assigned shuttle, and discover the airlock interaction.
6. **Departure — the cockpit:** boarding and pilot-seat actions remain distinct; the cockpit becomes a domain-specific control environment.
7. **Consequence — the surface:** later connect departure and planetary approach to the same persistent world rather than swapping to a disconnected backdrop.

The current arrival renderer is a procedural WebGL2 shader-based orbital/planetary-to-surface presentation. The current hangar and cabin use CSS scene transforms. The standalone Visualize Starbase 01 WebGPU sample is a separate proof. None of these currently forms a live raWWar-authored scene flowing through the full Renderer → Visualize pipeline. The next cross-repository requirement is recorded in [the raWWar request for a Visualize-owned navigable Starbase interior](requests/REQUEST-FROM-raWWar-Visualize-NavigableStarbaseInterior.md); it is a proposed consumer request, not accepted provider work. The candidate identity graph is now guarded by nine passing positive/negative manifest contract tests in the exact-source build; this validates authored identities and crosswalks, not 3D execution.

## Claim and evidence register

| Claim | Classification | Evidence / limitation |
|---|---|---|
| Semantic desktop FPS input adapter exists | Implemented | `site/userio.js`; Pointer Lock, drag fallback, focus/visibility cleanup, and point-click/FPS separation |
| Hangar and shuttle cabin are explorable Pages prototypes | Implemented, bounded | `site/hangar.js`, `site/ship-interior.js`; CSS presentation transforms, not authoritative movement |
| Orbital arrival has a procedural GPU presentation path | Implemented, bounded | `site/planet-renderer.js`; WebGL2 shader scene, not a connected station world or production 3D runtime |
| Starbase 01 has a standalone WebGPU exterior study | Implemented in Visualize, separate repository | [Visualize Starbase 01 sample](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/tree/development/samples/Starbase01/WebGpuRunner); not consumed by raWWar as a live Renderer frame |
| MyVR is the intended primary embodied manifestation | Planned / architecture target | [First-person reality and platform contract](FIRST_PERSON_REALITY_AND_PLATFORM_CONTRACT.md); no live raWWar MyVR bridge |
| Planet-to-hangar blink handoff | Domain transition gate implemented; live host/render path planned | [Starbase cinematic opening](STARBASE_CINEMATIC_OPENING.md); C# contract enforces continuity and input gates, but the real 3D scene path is still required |
| StoryBuilder runtime narrative integration | Planned | Authoring concepts are available; no runtime connector or shared live workspace is implemented |
| Pages artifact and public deployment | Must be checked per run | A successful build does not authorize or prove deployment; manual deployment remains owner-controlled |

## Shared experience acceptance checklist

- [ ] Opening has Skip / Explore now and Replay.
- [ ] Reduced-motion and keyboard paths are verified; no essential meaning depends on sound.
- [ ] Navigation mode and active pointer capture are clearly explained.
- [ ] FPS scene click captures look but does not also issue point-click movement.
- [ ] Interactables remain keyboard reachable and have visible feedback.
- [ ] Current status and exact source evidence are reachable from the experience.
- [ ] Every cinematic visual is classified as live, simulated, illustrative, or fictional framing.
- [ ] Starbase, hangar, shuttle, player, and arrival marker identities remain stable across the eventual handoff.
- [ ] StoryBuilder-authored narrative facts retain provenance and do not become engineering evidence.
- [ ] Pages artifact build, deployment authorization, public route, and runtime exercise are reported as separate states.

## Next coordinated work

1. Keep the real 3D vertical slice as the technical priority: authored hangar snapshot, stable IDs, actor-derived observer, docked Shuttle 07, and one airlock interaction.
2. Ask the owning Renderer, Visualize, Physics, and host workstreams for contract confirmation; do not add parallel raWWar renderer/physics DTOs.
3. Keep StoryBuilder's record focused on place identity, beat ordering, manuscript/event provenance, and reviewed visual assets. Reconcile narrative after raWWar confirms technical facts.
4. Add an experience declaration only when its schema and validation contract are agreed; do not invent a competing manifest.
5. Preserve Skip/Replay, reduced-motion, keyboard, touch, and silent paths as first-class acceptance gates.
6. Revisit the page after the live scene proof exists; do not claim a full cinematic or production 3D world based on the current prototypes.

## Coordination references

- [StoryBuilder ecosystem narrative charter](https://github.com/TrentBest/StoryBuilder/blob/development/docs/ECOSYSTEM_NARRATIVE_CHARTER.md)
- [StoryBuilder cinematic Pages contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/CINEMATIC_PAGES_EXPERIENCE_CONTRACT.md)
- [StoryBuilder repository cinematic and navigation contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/REPOSITORY_CINEMATIC_AND_NAVIGATION_CONTRACT.md)
- [StoryBuilder coordination index, issue #21](https://github.com/TrentBest/StoryBuilder/issues/21)
- [raWWar first-person reality contract](FIRST_PERSON_REALITY_AND_PLATFORM_CONTRACT.md)
- [raWWar Renderer / Visualize / Physics integration plan](RENDERER_VISUALIZE_PHYSICS_INTEGRATION.md)
- [raWWar Starbase 3D implementation plan](STARBASE_3D_IMPLEMENTATION_PLAN.md)
- [raWWar Starbase cinematic opening](STARBASE_CINEMATIC_OPENING.md)


## StoryBuilder owner handoff — 2026-12-10

The current destination refresh was posted to [StoryBuilder issue #26](https://github.com/TrentBest/StoryBuilder/issues/26) (comment [#7576835129](https://github.com/TrentBest/StoryBuilder/issues/26#issuecomment-7576835129)). The request is to update StoryBuilder's existing raWWar roster entry—not create a competing destination definition—with the Starbase 01 orbital arrival, hangar, Shuttle 07 cockpit/flight, planetary approach, and field-operations journey. It records the cockpit as a domain-specific navigation mode and keeps the destination in progress/candidate status until the 3D interior and runtime seams are proven.

At the time of handoff, raWWar `development` head `346936e2548ccf10f3b13bae7307cfb71c7dba8b` passed build/browser/contract validation ([run #48457224014](https://github.com/TrentBest/raWWar/actions/runs/48457224014)). Pages deployment [run #48456709033](https://github.com/TrentBest/raWWar/actions/runs/48456709033) published source `9cdb21cf6554419b8ef38d28cdf86b75f3212560`; the four commits since that source are documentation-only. Public-route observation and live runtime exercise remain unverified.

The current critical implementation dependency remains a provider-owned navigable 3D interior/observer path. raWWar will not duplicate Renderer or Visualize. The CSS hangar/cabin are still prototypes, the WebGPU exterior remains a standalone Visualize presentation proof, and the C# arrival trace remains a deterministic domain example—not a live host/Physics session.

## Pages review feedback — mobile and science-fiction identity (2026-12-11)

The current Starbase 01 exterior reads as a credible orbital facility but not yet as unmistakably far-future science fiction. The next cinematic pass should establish a stronger civilization-scale visual language and sell the station as a monumental, inhabited, strategically vital port—not simply contemporary industrial hardware in space.

A mobile-specific failure was reported by the owner: the embedded WebGPU starbase was replaced by a URL/unavailable surface on mobile. raWWar has now added a narrow-viewport SVG survey fallback and hides the WebGPU iframe at mobile breakpoints. The fallback is intentionally labeled as a visual survey, not 3D. StoryBuilder should preserve that distinction in the destination narrative and ensure the mobile journey is still coherent, legible, and atmospheric. Actual device/browser verification remains outstanding.

Ownership remains unchanged: raWWar owns the experience content and implementation; StoryBuilder owns narrative continuity and destination registration; Visualize owns 3D presentation execution.


## Live model inspection direction — 2026-12-12

The creator has requested recovery of a reusable **Live Model Preview Builder (LMPB)** pattern from an earlier Unity implementation. The motivating interaction is a hangar/fleet selection surface: compact selectable subject entries paired with one large live 3D inspection viewport for the selected fighter, vehicle, starbase, or other subject. The selected subject can be orbited, zoomed, panned, reset, and inspected from every angle.

This is now recorded as a raWWar consumer request in [REQUEST-FROM-raWWar-Visualize-LiveModelPreviewBuilder.md](requests/REQUEST-FROM-raWWar-Visualize-LiveModelPreviewBuilder.md) and as [Visualize issue #59](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/59). Visualize owns the reusable 3D preview surface and subject/camera presentation behavior; GUI/host owns catalogue controls, accessibility, and input routing; raWWar supplies semantic subject identities, catalogues, selection rules, and diegetic hangar/fleet context. Renderer owns observer-relative representation policy only when an actual Renderer integration is present. A preview turntable is presentation-only and must not imply Physics motion.

A concrete correction is also requested: the current Visualize sample's idle rotation changes camera yaw, which makes the celestial starfield rotate in the viewport. The intended separation is fixed world-oriented stars, optional subject-only turntable rotation around a declared pivot, and an inspection camera that changes only through visitor/host orientation input or authored camera motion. Stars should move on screen only when the observer changes orientation.

StoryBuilder should treat the future fighter/fleet inspection station as a possible diegetic hangar beat within the larger arrival → hangar → Shuttle 07 → planetary operations journey, not as a separate product catalogue page. Do not author it as an implemented scene yet: the LMPB is currently a provider request, and no fighter-selection preview has been delivered. The existing StoryBuilder place/beat/asset provenance model remains the narrative authority; raWWar remains the authority for game meaning and selection semantics.


## Hangar inspection domain handoff — 2026-12-13

raWWar now has a catalogue-backed inspection contract in [VEHICLE_INSPECTION_CONTRACT.md](VEHICLE_INSPECTION_CONTRACT.md). The ten authored vehicle subjects can be resolved by stable ID to their canonical chassis identity, environment, authored metric envelope, and chassis hardpoints. A revisioned inspection session accepts known IDs and rejects stale or unknown selections without mutating state.

**StoryBuilder composition direction:** the hangar can present a diegetic fleet/vehicle index beside one large inspection viewport. The selected record should drive the subject identity and authored facts shown in the exhibit. Keep the distinction between *catalogue subject* and *assigned/available vehicle* explicit: no hangar inventory or production-state authority is implemented by this contract. The inspection viewport is a presentation slot only; it must show a clear unavailable/awaiting-asset state until Visualize confirms a matching model asset and coordinate/pivot metadata.

**First showcase subject:** Vanguard Starfighter (`vehicle.starfighter_mk1`) → `chassis.starfighter_01`, environment `orbital_space`, authored simulation envelope 14 × 9.5 × 4.2 m. These are raWWar catalogue facts, not a verified mesh specification. No mesh URI, axis convention, local origin, inspection pivot, or loadability is claimed.

The existing narrative sequence remains: orbital arrival → Starbase 01 hangar → assigned Shuttle 07 / cockpit → planetary operations. The new inspection surface is an optional hangar discovery and should not interrupt the authored Shuttle 07 path. The LMPB request remains a consumer request to Visualize; raWWar does not implement a renderer, model loader, camera controls, or Physics behavior. This is an implementation handoff for StoryBuilder composition, not a claim of live StoryBuilder runtime integration.


## Exact-head implementation evidence — 2026-12-13

The raWWar-owned vehicle-inspection contract is present on `development` and its exact-head build completed successfully: [run #49142402060](https://github.com/TrentBest/raWWar/actions/runs/49142402060), with 563/563 executable contracts passing. This is source-domain evidence only. It does not mean the fleet/vehicle index, 3D viewport, or a live hangar inspection station has shipped to Pages.

The current Pages artifact has not been redeployed for this increment because no site source changed. StoryBuilder should continue to treat the inspection station as a planned optional hangar beat until a real viewport/provider integration and a new Pages deployment are both verified. Keep the unavailable/awaiting-asset state visible rather than substituting a fabricated starfighter model.


## Expanded vehicle inspection projection — 2026-12-13

The inspection contract has been widened from identity-and-envelope lookup to a source-faithful read-only domain projection. The hangar inspection surface can now receive:

- vehicle identity, environment, family, role, authored configuration, crew roles, capacity, readiness dependencies, commander strengths/weaknesses, electronic-system identities, integration/commissioning requirements, and optional cut-sheet identity;
- chassis dry mass, payload, crew/passenger seating, dimensions, hardpoints, power-bus, thermal, mobility, protection, service, resource dependencies, and compatible families; and
- the authored chassis measurement policy.

Nested configuration and engineering profiles retain their original JSON value kinds and are cloned before the source documents are disposed. The implementation deliberately does not normalize mixed unit-bearing strings, infer component compatibility, evaluate readiness, or create fleet/inventory state. Those are separate domain contracts requiring their own authoritative rules and lifecycle.

**StoryBuilder composition opportunity:** the optional hangar inspection beat can now expose meaningful technical and operational *catalogue facts* alongside a selected subject—crew complement, payload/capacity, systems, readiness prerequisites, and chassis engineering profile—rather than only a name and dimensional silhouette. Keep these as authored specification panels, clearly distinct from a live vehicle status board. A vehicle's listed readiness dependencies are prerequisites, not a readiness verdict; a crew role list is not an assigned crew; a configuration is not proof of assembly; and the inspection profile does not prove a mesh exists.

The hangar now includes a diegetic, data-backed Vehicle Registry panel in `site/index.html` / `site/hangar.js`. It loads the same authored vehicle and chassis catalogues that power the C# inspection projection, validates the canonical crosswalk, and presents selectable read-only dossiers for all ten vehicles. The panel shows configuration, crew, capacity, readiness prerequisites, electronic systems, chassis envelope and engineering profiles, and commander consequences. It pauses the bounded hangar locomotion while open and remains explicitly labelled as catalogue data—not live fleet status.

This completes a first browser-side inspection surface, not the reusable 3D preview. The panel reports that no verified model URI, coordinate frame, origin, or inspection pivot is linked in the catalogue; no Visualize consumer session, Renderer frame, Physics simulation, or StoryBuilder runtime integration is claimed. The Pages workflow now copies the source catalogues into its artifact and runs a dedicated browser-contract test before deployment. The optional beat must not block the established Shuttle 07 path. Public deployment and real-device interaction still require exact-run verification.


## Multi-scale world reveal handoff — 2026-12-14

**Status:** Proposed raWWar-owned experience beat; awaiting StoryBuilder's canonical place/scene/beat assignment. This is not a deployed Pages feature or a StoryBuilder runtime integration.

The new [Multi-Scale GPU Cell World Architecture](MULTISCALE_GPU_CELL_WORLD_ARCHITECTURE.md) creates a strong visual reveal for the flagship Pages experience:

1. Establish the galaxy as a field of stable, addressable regions.
2. Descend into a planet and reveal its geodesic icosphere surface cells.
3. Select one surface region and expose its local terrain/material volume.
4. Place a soldier, tank, and VTOL in the same region; reveal their different physical footprints and interaction-resolution envelopes.
5. Inspect the selected cell's canonical address, topology/volume revision, and sourced physical fields.
6. Transition back out to show that these are different scales of one persistent world, not separate maps.

**Ownership:** raWWar supplies the world identities, archetypes, physical-footprint semantics, and verified data. Physics supplies its own geodesic/voxel primitives and physical evidence. Renderer chooses observer-relative representation/work. Visualize presents the selected geometry/fields. StoryBuilder owns narrative order, canonical destinations, scene/beat IDs, and continuity.

**Required StoryBuilder handoff:** assign the canonical place and scene/beat IDs for this reveal and identify the expected authored-scene-beat v1 payload fields. Do not invent destination IDs or imply that GPU execution exists. The first visual may be an explicitly labelled CPU/reference visualization until an actual GPU backend is implemented and verified.

## Exact-head sampler build repair — 2026-12-14

The latest exact-head build exposed a C# declaration-order error in the new machine-readable sampler-vector test: generationRoot was read before the JSON document root was assigned. The assertion block now follows that initialization in raWWar development commit [3f425611f5c0163fe9a772e84c6aad5651830099](https://github.com/TrentBest/raWWar/commit/3f425611f5c0163fe9a772e84c6aad5651830099). The sampler mapping, fixed vectors, and StoryBuilder ownership boundary are unchanged.

The exact repair SHA passed the complete build/contracts workflow [#49432966025](https://github.com/TrentBest/raWWar/actions/runs/49432966025), including solution build, executable contracts, package-content checks, Soldier Field data/research checks, event-frame verification, and usage examples. Documentation-only follow-ups are on development; their latest exact-head workflows remain queued/in progress, so the documentation head is not yet claimed as validated. The previous Pages deployment remains run [#49183171281](https://github.com/TrentBest/raWWar/actions/runs/49183171281); no new artifact or deployment was produced. StoryBuilder's canonical destination/scene/beat assignment and exact authored-scene-beat manifest remain outstanding. The current candidate route remains orbital arrival → Starbase 01 → optional hangar/Vehicle Registry → Shuttle 07 cockpit → planetary operations.


## Exact documentation-head validation and policy gates — 2026-12-15 00:56 UTC

- **PASS — exact development documentation head:** build and contract workflow [#49433162888](https://github.com/TrentBest/raWWar/actions/runs/49433162888) completed successfully for `da9f3afdfb36f0a8d59cae043bb1ec5c9e23fe51`. The run passed browser Experience syntax checks, Soldier Field preview generation and source-consistency checks, Soldier Field data/research tests, .NET solution build, local package-content checks, executable contracts, event-frame reference-byte verification, checked-in usage examples, and exact-evidence summary.
- **BLOCKED — CiAi exact-commit observer:** [#49433162862](https://github.com/TrentBest/raWWar/actions/runs/49433162862) successfully validated source identity, resolved the exact build run, downloaded provenance and contract artifacts, checked out and built the pinned observer, but failed the final required-workflow policy with `workflow-definition.content-mismatch`. This is a workflow-definition trust/policy mismatch, not a source compilation failure. Do not change `CIAI_APPROVED_WORKFLOW_SHA` or bypass the fail-closed policy without owner approval.
- **BLOCKED — Sith Policy:** [#49433162873](https://github.com/TrentBest/raWWar/actions/runs/49433162873) confirms the branch topology is non-compliant. Current inventory: `development`, `master`, `adp/rawwar-diagnostic-evidence-bridge`, `adp/rawwar-trusted-build-evidence`, and `integration/autonomous-development-pipeline`. Exactly `development` and `master` are required. No branches were deleted, rewritten, merged, or modified; owner disposition is required.
- **Event-history scope:** the checked-in `data/galaxy-generation-contract.json` already documents the stable event identity inputs, in-memory idempotent commit/conflict outcomes, scoped event-history reads, and the narrow resource-balance replay reducer. The same contract explicitly leaves durable atomic persistence, general state reduction, causal prerequisites, and checkpoint-plus-tail reconstruction unresolved. Future work must extend these existing contracts rather than introduce a parallel event identity or clock.
- **StoryBuilder:** the raWWar request remains open for canonical destination/place/logical-scene/revision/ordered-beat assignments and the exact authored-scene-beat manifest snapshot bytes, digest, and retrieval revision. raWWar will not mint narrative IDs or modify StoryBuilder's registry. Latest Pages deployment remains [#49183171281](https://github.com/TrentBest/raWWar/actions/runs/49183171281); no new Pages artifact or deployment is claimed.
- No merge, release, package publication, master mutation, trust-pin change, branch deletion, privileged dispatch, or Pages deployment occurred.


## Mission-order reducer and host-resolved authority handoff — 2026-12-17

The pinned-source implementation materializes the actual raWWar Experience root and a separately digest-pinned provider-declaration MicroBundle. A shared raWWar world-capability contracts assembly carries the typed interface. The provider bundle declares the capability; the host resolver supplies the executable RaWWarWorldAuthority. No service registration is hidden in MicroBundle.Load.

Mission orders reuse the existing raWWar History V1 contract. SimulationEventId V1 derives identity from world seed, model version, canonical address, event domain, event ordinal, and logical-time key. The authority commits through InMemoryEventHistory and preserves idempotent retry plus same-identity/different-payload conflict behavior. The bounded mission-order reducer validates the selected event stream and reconstructs the latest order per mission/target into an immutable snapshot. The ledger remains runtime-local and volatile, not durable.

Exact source integration [#49984365695](https://github.com/TrentBest/raWWar/actions/runs/49984365695) passed 613/613 contract checks; Build/Contracts [#49984365784](https://github.com/TrentBest/raWWar/actions/runs/49984365784) passed. This proves the actual artifacts and source composition path, not a live Repository host, restart recovery, multi-host authority, atomic mission-state persistence, causal prerequisites, AnyApp host activation, or a complete playable world.

The StoryBuilder request remains open: please assign or explicitly defer the canonical place ID, logical scene ID/revision, ordered beat IDs, exact storybuilder.authored-scene-beat.v1 manifest snapshot bytes/digest/retrieval revision, and visitor return route. Retain rawwar-starbase-01; do not create duplicate narrative identities. No new Pages artifact or deployment is claimed. The last confirmed public deployment remains [#49469109424](https://github.com/TrentBest/raWWar/actions/runs/49469109424), source 71f7fedbaa7978d63145e2f8d0a22b4c0b971e73.

The Visualize browser WebGPU backend remains tracked in [Visualize issue #62](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/62). raWWar continues to own the military Experience domain, StoryBuilder the narrative/place/beat identities, Visualize/Renderer the rendering pipeline, and Physics the physical simulation boundary. No competing renderer or placeholder 3D interior is introduced.
