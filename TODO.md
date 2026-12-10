# raWWar — Maintained Work Queue

**Owner:** raWWar engineering assistant (raWWar repository only)  
**Working branch:** `development`  
**Open draft PRs:** [#10 — ADP integration](https://github.com/TrentBest/raWWar/pull/10), [#14 — exact-source TRX/provenance](https://github.com/TrentBest/raWWar/pull/14), [#15 — CiAi diagnostic bridge](https://github.com/TrentBest/raWWar/pull/15)  
**Last reviewed:** 2026-12-10  
**Purpose:** Durable handoff and execution queue. Update this file as work is completed, priorities change, or the conversation is reset. The repository—not chat history—is the source of truth.

## Operating rules

- Work systematically from the highest-priority actionable item; keep this list current as work proceeds.
- **Branch discipline (creator-defined):** the required persistent branch set is exactly `master` and `development`. Work on `development`. Do not create long-lived integration/release lanes. Inspect transient branches and their unique commits, report branches ready for deletion only when safety is proven, and wait for explicit creator approval before deleting. Never merge to `master` without explicit approval.
- **Repository boundary:** make changes only in `TrentBest/raWWar`. Other repositories are external dependencies. Record the exact requirement/blocker here, but do not open issues, edit files, create branches/PRs, or otherwise perform implementation work in those repositories. The creator coordinates their responsible LLMs.
- Treat creator-authored vision as authoritative. Mark uncertain decisions **Candidate**, **Experiment**, or **Illumination Needed** instead of quietly making them canon.
- raWWar owns game/world meaning. Reuse Workshop capabilities for FSMs, composition, MicroBundles, input, hosting, rendering, persistence and networking where those capabilities actually exist.
- Verify APIs and package versions from their source repositories before depending on them. Do not invent APIs or duplicate generic infrastructure inside raWWar.
- Maintain `examples/README.md` as the usage-example index. When consuming another package, API, schema, or capability, add a checked-in raWWar-side usage example, record the exact verified version/commit, cover important boundaries, link it from relevant docs, and state what it does not prove. Prefer runnable examples and keep them aligned with contract tests; examples are both documentation source material and agent handoff artifacts.
- Record cross-repository needs as `docs/requests/REQUEST-FROM-raWWar-<Dependency>-<Capability>.md`; maintain the convention and active requests in [the request index](docs/requests/README.md). These are raWWar-owned requirements for review by the receiving repository's agent, not assignments or permission to change that repository.
- Keep canonical world state independent from cameras, render loops, GUI, textures and presentation caches. Queries at an explicit logical time should be deterministic and order-independent where the model promises it.
- Add or extend executable contract checks with each meaningful data/model change. Run CI and report actual results; never call a pending run green.
- Do **not** merge PRs or publish NuGet packages without explicit creator approval. A GitHub token is permission to continue engineering, not permission to merge or publish.
- Keep changes reviewable and explain what changed, why, how it was verified, and what remains.

## Current state (verified 2026-12-08)

### Creator direction recorded — 2026-12-08

- [x] Added [Command Headquarters and the Living Base](docs/COMMANDER_HEADQUARTERS_AND_LIVING_BASE.md): underground command bunker, holographic war table (current observation versus historical knowledge), advisors and orders, research leadership and funding, off-duty soldier recreation, nested arcade Experiences, embodied joystick/button interaction, and AnyApp/MyVR/FSM_Execution boundaries.
- [x] Added [Galactic History on Screen and in the Archives](docs/GALACTIC_HISTORY_ON_SCREEN_AND_IN_THE_ARCHIVES.md): school curricula as institutional public history, StoryBuilder-led identification and adaptation of major historical stories, television-first format selection where story length warrants it, films/limited series/anthologies as alternatives, and rediscovered ruins/battlefields/archives. The [Flagship Experience Story](docs/FLAGSHIP_EXPERIENCE_STORY.md) and StoryBuilder request now include an optional Pages path from the current school curriculum to contested archives and recovered sites.
- [x] Expanded the master GDD, Game Design Bible, Narrative Design, Humanity's Long History, Contested History, documentation indexes, and StoryBuilder consumer request to reflect these directions. Added raWWar-owned requests for nested Experience process-group execution and MyVR embodied interaction. These are design/request artifacts, not accepted external contracts or proof of implementation.
- [x] Verified the documentation and navigation changes at exact source head `7c9f06fecdced8571061c6756edfb56d9c9def7a`; build, contract checks, package-content checks, browser syntax checks, candidate event-frame verification, and checked-in usage examples passed in [run #48004778630](https://github.com/TrentBest/raWWar/actions/runs/48004778630). The new local documentation links were checked in the README indexes. This verification covers a documentation-only increment; no game code changed.
- [ ] Review the StoryBuilder request with its owner/agent; the shared contract remains proposed and StoryBuilder owns its implementation. Do not edit StoryBuilder from raWWar.
- [ ] CiAi exact-commit evidence remains fail-closed at [run #48189616824](https://github.com/TrentBest/raWWar/actions/runs/48189616824): required provider evidence discovery completed, but `workflow-definition.content-mismatch` produced `trusted: false`, `workflowEvidenceV2Complete: false`, and `complete: false`. Comparing `.github/workflows/build.yml` with approved revision `4abb6b403a2cda30f0cfc47a8e8ce793e50ba843` shows the unapproved differences are the existing four Node syntax checks and the newly added Formation Coordinator example invocation. This is a workflow-definition trust mismatch, not a failed source build. Do not change `CIAI_APPROVED_WORKFLOW_SHA` without explicit owner approval.
- [ ] Sith Policy remains failed at permanent branch-policy evaluation: [run #48189616963](https://github.com/TrentBest/raWWar/actions/runs/48189616963). The actual inventory remains the canonical `master` + `development` plus three noncanonical branches; preserve the exact-two-branch policy. No branch deletion or rewrite was performed.
- [ ] Verify the actual FSM_Execution, AnyApp, and MyVR contracts in their owning repositories before implementing nested scheduling or hand tracking. Initial read-only inspection: AnyApp's current README describes a manifest-driven desktop host, FSM_COS composition, RuntimeAssembly handoff, and host-owned Experience execution; FSM_Execution's current README is still a minimal `TheSingularityWorkshop.Foundry` placeholder and no process-group API was discoverable in the connected code-search results; MyVR's current README is only a minimal identity header. These are not sufficient API evidence. Resolve the reusable scheduler versus host-execution boundary with the responsible owners; do not invent providers, APIs, or package versions.

### Exact-head verification — formation example increment

- Source head: `39d9d03a18d4a695b248c880cc9a2d1e271e5c1e`.
- Build and contract checks passed: [run #48189616930](https://github.com/TrentBest/raWWar/actions/runs/48189616930). Solution build, local package-content check, executable contract checks, event-frame reference verification, and both checked-in usage examples (including Formation Coordinator) passed.
- CiAi exact-commit evidence failed closed: [run #48189616824](https://github.com/TrentBest/raWWar/actions/runs/48189616824). Required provider evidence discovery succeeded, but the approved workflow-definition comparison returned `workflow-definition.content-mismatch`; the report artifact was retained. No trust baseline was changed.
- Sith Policy failed: [run #48189616963](https://github.com/TrentBest/raWWar/actions/runs/48189616963), because the permanent branch inventory contains five branches rather than exactly `master` and `development`.
- No merge, release, package publication, Pages deployment, privileged dispatch, or branch deletion was performed.


- [x] **Canonical working branch:** `development`; published baseline remains `master`. No merge, release, package publication, or deployment is authorized by this queue.
- [x] **Current branch inventory:** exactly five branches were observed: `development`, `master`, `integration/autonomous-development-pipeline`, `adp/rawwar-diagnostic-evidence-bridge`, and `adp/rawwar-trusted-build-evidence`. The three non-canonical branches violate the exact-two-branch policy. Their associated draft PRs remain open; do not delete or reconcile them without explicit creator approval and a fresh unique-commit/safety review.
- [x] **Open draft PRs:** #10 targets `development` from `integration/autonomous-development-pipeline`; #14 targets `development` from `adp/rawwar-trusted-build-evidence`; #15 targets `development` from `adp/rawwar-diagnostic-evidence-bridge`. All three were open and draft at the latest review. They are separate evidence/integration candidates; none is merged.
- [x] **Latest exact-head build:** [run #47956642168](https://github.com/TrentBest/raWWar/actions/runs/47956642168) passed the solution build and executable contract checks on current `development` head `0cc79d53ccbb11d39dd18478e9a67d099595b976`, including checked-in usage examples and the browser-lab JavaScript syntax checks.
- [x] **Framework target:** both `src/raWWar/raWWar.csproj` and `tests/raWWar.ContractTests/raWWar.ContractTests.csproj` target `.NET 10`. The package and contract-test READMEs correctly state .NET 10; exact-head build/contract run #47956642168 passed.
- [x] **Implemented bounded domain slices:** source includes hierarchical spatial addressing/codec/hash, Cartesian transforms, explicit-time elliptic Kepler orbit queries, stable world-entity/event identity, an internal experimental single-process append-only event journal, narrow resource-balance replay, campaign-opening seed validation, agency policy inputs, inhabited-place snapshots/projections, grid navigation and bounded locomotion progress, formation planning/coordinator contracts, and fighter-pilot station readiness/control-request contracts. Each remains bounded; none establishes a complete continuously running galaxy simulation.
- [ ] **Experience composition remains a real P0 gap:** `RaWWarMicroBundle.Load` validates its context but composes no domain capability; `Arbitrate` returns `false`. The authoring/runtime manifests are not proof of AnyApp artifact closure or end-to-end Experience loading. Preserve this limitation in every demo and document.
- [x] **CiAi evidence lane exists:** `.ciai/repository.json`, `.github/workflows/build.yml`, and `.github/workflows/ciai-evidence.yml` define provider evidence and an exact-commit observer path. This does not by itself authorize autonomous repair, merge, publication, or deployment. Continue to distinguish provider workflow outcome, observer evidence, trust policy, and host authorization.
- [ ] **CiAi observation remains blocked by a fail-closed trust mismatch:** latest exact-head observer [run #48189166160](https://github.com/TrentBest/raWWar/actions/runs/48189166160) resolved the authoritative build and complete provider-job evidence, but reports `workflow-definition.content-mismatch`, `trusted: false`, and `complete: false` against approved workflow revision `4abb6b403a2cda30f0cfc47a8e8ce793e50ba843`. The exact `.github/workflows/build.yml` comparison shows the current file adds the four Node syntax-check commands and the Formation Coordinator example invocation relative to the approved content. This is a workflow-definition trust mismatch, not missing provider build evidence. Keep the observer fail-closed; do not silently change `CIAI_APPROVED_WORKFLOW_SHA`. Obtain explicit owner approval before advancing the approved workflow baseline.
- [x] **Documentation navigation cleanup (2026-12-08):** repaired literal escaped `\\n-` sequences that had collapsed two README navigation bullets onto the preceding paragraph in `README.md` and `docs/README.md`. These are documentation-only commits; source/build inputs are unchanged. Re-run the build against the new exact head before treating that head as verified.
- [x] **Pages deployment authorization updated (2026-12-09):** the creator explicitly authorized raWWar Pages improvements/deployments from `development`. Site changes now deploy automatically through `.github/workflows/pages.yml`; package publication, `master`, trust configuration, and branch cleanup remain separately protected.
- [x] **StoryBuilder handoff recorded and coordinated:** [REQUEST-FROM-raWWar-StoryBuilder-FlagshipPagesExperience](docs/requests/REQUEST-FROM-raWWar-StoryBuilder-FlagshipPagesExperience.md) aligns with the proposed [Cinematic Pages Experience Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/CINEMATIC_PAGES_EXPERIENCE_CONTRACT.md) and [StoryBuilder issue #26](https://github.com/TrentBest/StoryBuilder/issues/26), observed on StoryBuilder development `9cb0f544ce8e8fde68f33f143db691042cef1139`. A consumer-side coordination comment was posted to [issue #26](https://github.com/TrentBest/StoryBuilder/issues/26#issuecomment-7500973996), linking the raWWar request and reaffirming repository ownership boundaries. The 2026-12-08 read-only review also confirmed the newer [Repository Cinematic and Navigation Contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/REPOSITORY_CINEMATIC_AND_NAVIGATION_CONTRACT.md) remains proposed; the local raWWar request now references both shared contracts. The roster lists raWWar as a candidate cockpit/starbase destination and asks for proof of autopilot, flight controls, approach corridor, pad interaction, and live-versus-illustrative elements. StoryBuilder's existing RaWWarEmpireWorkspace source URI is pinned to historical raWWar SHA `ddd4c0b5ce34d4a1291b76824b265701cb32e436`; refresh provenance before treating it as current. StoryBuilder's contract remains proposed until its own review/acceptance path completes.
- [ ] **Shared-Experience design remains active:** issue [#8](https://github.com/TrentBest/raWWar/issues/8) tracks Galactic War design intake, shared world state, multiple life paths, and StoryBuilder-authored records versus runtime occurrences. Reconcile the Pages story with that architecture rather than treating the cinematic as a separate game mode.
- [ ] **Flagship ADP integration remains active:** issue [#9](https://github.com/TrentBest/raWWar/issues/9) tracks the trusted observation → diagnosis → proposal → human authorization → exact-SHA verification loop. A green provider run is not sufficient proof of the full loop.
- [ ] **Physics dependency gate remains active:** issue [#11](https://github.com/TrentBest/raWWar/issues/11) blocks Physics-dependent work until the exact capability and provider evidence are verified. Do not add an unverified Physics package or copy its solver into raWWar.

## P0 — Define the raWWar universe for Autonomous Development

The creator has redirected the primary task from broad sourcebook expansion to defining the actual raWWar universe and giving the Autonomous Development pipeline a coherent world to build against. The books are supporting reference material. The universe, campaign history, structured world data, and first playable slice are the deliverable.

- [x] Add [Universe Foundation and Campaign Zero](docs/UNIVERSE_FOUNDATION.md), separating creator-established facts, candidate contracts, unresolved canon, pipeline sequence, and acceptance gates.
- [x] Add [machine-readable universe canon envelope](data/universe-foundation.json): one galaxy, millions of worlds, an Empire in power for multiple millennia at minimum, an Empress, an active continuing war, multi-day warp preparation, and two shared-world campaign perspectives.
- [x] Add [Imperial Summons campaign seed](data/campaigns/imperial-summons.json): stable semantic IDs, ordered opening beats, conditional execution outcome, knowledge boundaries, and explicit unresolved identities.
- [ ] Obtain creator illumination on the Empire's constitutional structure and founding/continuity; the capital world; player faction identity; Empress identity and summons motive; current war origin, belligerents, and objectives; warp travel constraints; and whether alien civilizations are actors in the main setting.
- [ ] Establish the historical spine from Earth-origin reference through interstellar settlement, galactic integration, imperial consolidation, fractures/successions, and the campaign era. Do not invent exact dates or events.
- [ ] Establish the political atlas: Empire, major factions, constituent polities, local authorities, claims, alliances, rivalries, and dependencies.
- [ ] Establish the first authored galactic region and capital system with stable spatial identities and explicit distinction between observed, inferred, and generated astronomy.
- [ ] Connect selected worlds to populations, resources, food, water, energy, extraction, processing, industry, trade, infrastructure, and military demand.
- [ ] Establish the current conflict's chronology, fronts, actors, political objectives, civilian consequences, and non-battle dimensions.
- [x] Add initial executable validation for the universe envelope and Imperial Summons seed: versioned contracts, stable entity/event identity, resolved actor/location references, ordered opening events, explicit unresolved identities, conditional refusal outcome, and no silent canon invention. Deterministic world reconstruction remains a later gate.
- [ ] Produce the first visual atlas: galaxy context, political relationships, capital-system context, and the opening location.

## P0 — Establish a trustworthy current baseline

- [x] Reconfirmed the canonical working branch is `development` and the published baseline is `master`. The current inventory contains three additional branches associated with open draft PRs; see the current-state section above. No branch deletion, PR merge, or master update is authorized.
- [x] Verified the active raWWar application and contract-test projects target .NET 10. The published MicroBundleDomain `1.0.1` source on `master` targets .NET 8 and is consumed as a compatible dependency; do not confuse the dependency's target framework with raWWar's target.
- [x] Rechecked the raWWar root manifests, `RaWWarMicroBundle`, source inventory, and contract harness. The root currently declares no dependencies, exposes only its own `rawwar` provider identity, performs no domain-capability installation in `Load`, and returns `false` from `Arbitrate`. This is a real composition/host-integration gap, not a complete Experience runtime.
- [x] Source-verified the published MicroBundleDomain 1.0.1 load contract: `IMicroBundleLoadContext` exposes runtime identity and optional configuration lookup; arbitration exposes participating bundles and opaque host `ExperienceContext`. Current MicroBundleDomain `development` adds optional `IMicroBundlePreparable` / typed-provider resolution contracts, but those are not in published 1.0.1. FSM_COS `development` has a matching preparation stage behind `WorkshopEnableTypedProviderPreparation`; raWWar's test project still consumes FSM_COS `0.1.0-alpha.5`, while the inspected FSM_COS development project is `0.1.0-alpha.7`. Do not enable or consume that path until exact source/package compatibility and the host integration are deliberately reconciled. Do not invent a service-registration method on the published load context.
- [ ] Reconcile the Experience authoring manifest, FSM_COS runtime manifest, and AnyApp publication manifest. Define one explicit, tested source of truth for Experience/runtime/bundle identity, exact version pins, configuration, immutable artifact identity, dependency closure, and supported manifestations. The current local package-content check is not end-to-end AnyApp loading proof; see [the manifest bridge investigation](docs/integration/ANYAPP_MANIFEST_BRIDGE.md).
- [x] Confirmed the existing MicroBundleDomain configuration request remains open as a raWWar-owned requirement: [Experience configuration contract](docs/requests/REQUEST-FROM-raWWar-MicroBundleDomain-ExperienceConfiguration.md). It is not evidence that the receiving repository has accepted or implemented it.
- [x] Added the StoryBuilder Pages narrative handoff request and indexed it under [cross-repository capability requests](docs/requests/README.md). The request stays inside raWWar; the creator coordinates the receiving repository's responsible agent.
- [x] Updated the Pages workflow to deploy the pinned Visualize Starbase 01 WebGPU survey with the raWWar site. The exact Visualize source revision and the standalone-sample limitations are recorded in `docs/STARBASE_3D_IMPLEMENTATION_PLAN.md`.
- [x] Latest exact-head build/contract run [#47956642168](https://github.com/TrentBest/raWWar/actions/runs/47956642168) passed on `0cc79d53ccbb11d39dd18478e9a67d099595b976`. Exact-head CiAi observer [#47956642218](https://github.com/TrentBest/raWWar/actions/runs/47956642218) retained its JSON/Markdown report artifact but failed closed on the verified workflow-content trust mismatch (`trusted: false`, `complete: false`); Sith Policy [#47956642153](https://github.com/TrentBest/raWWar/actions/runs/47956642153) failed because the repository still has five branches rather than the required two. The build is green; the evidence trust and branch-governance gates are not. No branches were deleted, no PRs merged, no releases or deployments run.
- [ ] Continue independent raWWar-owned domain work while the external artifact-closure and composition contracts remain unverified. Add executable tests with every meaningful domain change and keep design intent separate from implemented behavior.

## P1 — Make the Experience actually compose

- [ ] Replace the empty MicroBundle scaffold with the smallest real composition that uses an existing Workshop capability. If the current contracts cannot express the needed behavior, document the exact missing platform contract rather than faking it locally.
- [ ] Add contract checks for manifest parsing/validation, identity consistency, declared dependencies, missing capabilities, deterministic loading/arbitration, and invalid configurations as supported by the real API.
- [ ] Ensure the Experience can be loaded by its intended host (AnyApp first) without raWWar taking ownership of host lifecycle or generic manifest machinery. The repository catalog and `ComposeAsync` exist on AnyApp `development`; prove artifact-address closure, immutable identity validation, and actual raWWar manifestation before relying on that path.
- [ ] Ensure packaging remains non-publishing by default; `GeneratePackageOnBuild=false` and no automated NuGet publication without explicit approval.
- [ ] Expand the contract-test README so every stated check matches the actual code and clearly states model limits.
- [x] Added a runnable `KeplerOrbit` usage example under `examples/`, indexed it with the manifest/composition-contract examples, and added the example project to the solution. The example shares the real raWWar project and has a repeatability guard; the workflow now builds the solution and runs the example. A later current-head workflow, [run 38013977906](https://github.com/TrentBest/raWWar/actions/runs/38013977906), completed successfully, including the solution build, local pack verification, executable contract checks, and KeplerOrbit example.

## P1 — Protect authoritative world-state contracts

- [x] Located the actual world-model sources: `docs/SPATIOTEMPORAL_WORLD_MODEL_AND_OBSERVATION.md`, `data/galaxy-generation-contract.json`, and `data/milky-way-reference-model.json`. The first defines the conceptual time-addressed query and observer boundary; the machine-readable galaxy contract records spatial addressing, deterministic identity/event keys, persistence, and explicit unresolved implementation choices. This discovery does not mean the model is implemented or fully reconciled.
- [x] Extended `tests/raWWar.ContractTests/Program.cs` with seven executable assertions covering the declared 10×10×10 spatial address space, reserved cell-42 anchor, ordinal/coordinate round-trips for all 1,000 cells, stable feature identity inputs, event randomness independent of camera/frame/request order, regeneration-versus-persistence separation, and retained reproducibility obligations. Code commit: [`5a0d0e1`](https://github.com/TrentBest/raWWar/commit/5a0d0e12e2f2d145ed72a75d552e456dcd4f6dfd). These checks are included in the successful current-head workflow [run 38013977906](https://github.com/TrentBest/raWWar/actions/runs/38013977906).
- [ ] Extend the executable world-model proof beyond the current Keplerian evaluator: define and test a explicit domain time ranges/units, coordinate transforms, and event/history reconstruction. The top-level 10×10×10 mapping is implemented as `GalaxyCellAddress`; `HierarchicalSpatialAddress` models immutable root-to-leaf paths with value equality and bounds checks. `HierarchicalSpatialAddressCodec` now implements the V1 canonical bytes specified in `data/galaxy-generation-contract.json`, with fixed encoding vectors and rejection tests; stable cross-process hashing is now defined as SHA-256 over the exact canonical V1 bytes, with fixed vectors in the machine-readable contract and executable checks. Added `SquirrelNoise3.Hash(int position, uint seed)` with explicit wrapping uint32 arithmetic and fixed vectors in `data/galaxy-generation-contract.json`; the executable contract test checks every vector. Cross-checked the operation sequence against the GDC 2017 talk record, the Python port, an independent C# port, and a Rust implementation. A third-party C transcription that multiplies by `BIT_NOISE2` conflicts with those references and is treated as a transcription error; SquirrelNoise5 is a separate later algorithm, not a drop-in replacement. The codec and executable contract checks are included in successful current-head workflow [run 38013977906](https://github.com/TrentBest/raWWar/actions/runs/38013977906).
- [ ] Validate stable identity, explicit logical time, coordinate-frame conventions, supported orbit domains, deterministic queries and unsupported cases. Added explicit tests for non-finite time/parameter rejection and a high-eccentricity elliptic boundary; [run 37988442216](https://github.com/TrentBest/raWWar/actions/runs/37988442216) passed these code changes with 180/180 checks, 0 warnings, and 0 errors. The newer queue/documentation commit's run is tracked separately.
- [ ] Keep derived GPU/texture state explicitly packed and bounded; never treat a texel as a full FSM record/history or let camera/rendering operations mutate canonical state.
- [ ] Continue cross-catalogue validation for unique IDs, valid joins, prerequisites, physical capacities, materials, staffing, power/thermal budgets, installed upgrades, ship parts and causal damage/salvage records.
- [ ] Keep every numeric engineering example labeled as candidate/illustrative until the full inventory and constraints reconcile. No fake precision.

## P1 — Soldier Field and Workshop rendering integration

- [x] Moved the Soldier Field browser/WebGPU lab, exoskeleton dossier, 38-part engineering records, cut-sheet generator, and priced/setup-timed research demonstration loop into [samples/SoldierField/WebGpuRunner](samples/SoldierField/WebGpuRunner/README.md). raWWar now owns this Experience-specific content; Visualize keeps neutral rendering examples. The Node 22 lab tests and the full raWWar workflow passed in [run 38456639941](https://github.com/TrentBest/raWWar/actions/runs/38456639941), including the .NET build, local package-content check, executable contracts, reference-byte verifier, and KeplerOrbit example.
- [ ] Treat the lab as a visible Experience experiment only. It is not yet a Visualize-contract consumer, does not use Renderer Event Horizon scheduling, and its telemetry is not GPU execution timing.
- [ ] Connect the Experience-owned soldier presentation data to the actual Visualize resource/frame contracts, then replace the lab-owned horizon cadence with Renderer-produced work/cadence. Preserve stable soldier/part identity and rebuildable GPU projections.
- [ ] Validate one end-to-end slice in AnyApp: authoritative raWWar soldier state → presentation projection → Renderer horizon representation → Visualize backend → host pixels. Do not mark it complete until the same data reaches the running host.

## P2 — Deliver one meaningful first-person vertical slice

- [x] **Pure formation lifecycle:** the deterministic `FormationSlotPlanner` and immutable, host-independent `FormationCoordinator` already implement stable slot assignment, Fall In reservations, explicit position+facing confirmation, blocked/retry, unavailable members, interruption/resume, Fall Out reservations, explicit clearance, and readiness accounting. Contract checks are in `tests/raWWar.ContractTests/FormationSlotPlannerChecks.cs` and `FormationCoordinatorChecks.cs`; see [Formation Coordinator Contract](docs/FORMATION_COORDINATOR_CONTRACT.md). This is organizational state only—not movement, pathfinding, physical observation provenance, Gesture/Physics integration, or a playable scene.
- [x] **Runnable formation proof:** the one-member lifecycle now has a standalone consumer example, included in the solution and run by CI. Exact-head verification is recorded in [Build and Contract run #48189616930](https://github.com/TrentBest/raWWar/actions/runs/48189616930). The example uses deterministic host-supplied observations and does not prove movement.
- [x] Posted the implementation/evidence boundary update to [raWWar issue #7](https://github.com/TrentBest/raWWar/issues/7#issuecomment-7534983001); the issue now has a dated comment distinguishing the completed pure coordinator from the outstanding physical integration.
- [ ] **Physical formation integration:** pursue the host observation adapter only after the Gestures/Physics contract gate in issue #7 is satisfied. Do not duplicate locomotion or infer occupancy from commands.
- [x] **Starbase arrival observer handoff gate:** added immutable raWWar-owned phases and an evidence-checked observer switch that requires full occlusion, target-scene readiness, matching world/revision/frame and stable observer/spawn identities, a valid player pose, and cleared pending input. Rejected handoffs preserve the cinematic observer; reveal failure preserves the last valid observer behind closed eyelids. `StarbaseArrivalSequenceChecks` covers all gates and failure paths. This is domain transition logic only; live host/Renderer/Visualize integration, camera math, spawn resolution, and Physics movement remain open.
- [x] Added a standalone .NET 10 [Formation Coordinator usage example](examples/FormationCoordinator/Program.cs), included it in `raWWar.sln`, and added it to the build workflow and `examples/README.md`. The example explicitly uses host-supplied deterministic observations and states that it does not prove physical movement.
- [ ] Re-establish the station-and-rig prototype only after design readiness is confirmed. A historical prototype/test snapshot at `7ec40343f15a15639951a096165169cf991d7920` passed 195/195 checks in [run 38001820718](https://github.com/TrentBest/raWWar/actions/runs/38001820718), but that prototype was subsequently reverted; do not count it as current implementation.
- [ ] Resolve the relevant creator-owned interaction/control questions before selecting the fighter-pilot implementation slice. See [Open Question 23](docs/OPEN_QUESTIONS.md#23-what-exactly-does-the-pilot-control-rig-measure-and-command) and the [candidate Fighter Pilot Action Slice](docs/FIGHTER_PILOT_ACTION_SLICE.md). The sketch is design-only, not canon or a runnable example.
- [ ] Once selected, trace one role through the whole chain: station state → qualified occupant → physical controls → FSM/procedure → authoritative world action → durable outcome/event → observable feedback.
- [ ] Model requirements and behavior as data and reusable FSM/MicroBundle capabilities where appropriate; avoid a pile of one-off animation scripts.
- [ ] Reintroduce deterministic executable checks alongside the implementation for valid/invalid occupancy, qualification/access, control availability, power/damage failure gates, bounded axes, emergency release, and desktop/VR semantic parity.
- [ ] Add partial/interrupted securing and connection procedure handling with durable action/outcome history; keep semantic interaction separate from desktop/VR presentation.
- [ ] Host the slice through AnyApp first. Keep MyVR as a later manifestation of the same Experience rather than a separate game implementation.

## P2 — Close the highest-value world-model gaps

- [ ] Establish the canonical world event/history contract: initiating cause, logical time, affected identities, pre/post state or changes, causal links, provenance and deterministic replay/reconstruction expectations.
- [ ] Define how expensive world work is scheduled/deferred without dropping consequences or allowing presentation distance to freeze the authoritative world.
- [ ] Reconcile the Wayfarer reference ship's part inventory and mass roll-up before presenting it as a fully sized design; continue center-of-mass/inertia, connections, structure, power, thermal, pressure, access, damage and salvage validation.
- [ ] Promote mature content-lab concepts into authoritative records only when their status and prerequisites are clear; preserve Canon/Candidate/Experiment/Illumination Needed labels.

## P3 — Keep the design experience coherent

- [ ] Maintain the master GDD as the primary reading path; companion documents and the Design Hub are views into the same design knowledge, not competing sources of truth.
- [ ] Keep the visual asset catalogue accurate. Distinguish conceptual diagrams from runtime captures and construction-ready engineering drawings.
- [ ] Add visuals where they materially clarify systems, relationships, timelines, equipment, work and consequences; do not add decorative art in place of a tested model.
- [ ] Keep navigation links valid and clean malformed escaped-newline artifacts when encountered.
- [ ] Maintain clear non-coder explanations alongside technical deep dives: what it is, how it works in raWWar, and which Workshop capability enables it.

## Examples are part of the engineering contract

- Every newly consumed external capability should have a raWWar-side example that shows the intended call/data shape, relevant assumptions, and meaningful success/boundary/failure behavior where applicable.
- Prefer runnable examples that compile against the exact package/source version being claimed. If only a proposed fixture is possible, label it as unverified and explain why.
- Link the complete relevant example set from the architecture/API documentation. Generate or expand documentation from the example set rather than selecting one convenient snippet and treating it as exhaustive.
- Keep examples in the solution or otherwise verify them in CI when practical. Report builds, runs, and contract tests separately; never equate a checked-in example with a passing test or end-to-end integration proof.
- Record negative scope explicitly: what an example does not establish about host loading, execution, persistence, networking, rendering, or release readiness.

## Definition of done for a work item

1. The change fits the Experience/Workshop boundary and preserves the creator's stated vision.
2. The smallest useful behavior or data contract is implemented—not merely described—when implementation is the objective.
3. Relevant executable checks pass, or the exact failure/blocker is recorded.
4. Documentation and catalogue references match the implementation.
5. The current branch/commit and CI status are verified.
6. This queue is updated, and a concise progress note is added to PR #2 when useful.
7. No merge or package publication occurs without explicit approval.

## Handoff for a resumed conversation

Start by reading this file, then inspect the actual current GitHub state (branches, PR #2, latest commit, workflows, open issues, and the files named in the top unchecked items). Treat this file as a prioritized guide, not proof that a task is still outstanding: verify before acting. Continue on `development` unless the creator redirects you. Ask the creator only when a real design decision is blocked on their intent; otherwise make safe, reversible engineering decisions and keep moving.


## Integration investigation update — 2026-10-09

- [x] Added [docs/integration/ANYAPP_MANIFEST_BRIDGE.md](docs/integration/ANYAPP_MANIFEST_BRIDGE.md), recording the three distinct manifest contracts and source links to AnyApp's current implementation.
- [x] Verified AnyApp `development` calls `ComposeAsync` from its launch path; this supersedes older notes that described only a compiled catalog. The compiled catalog still contains only Moniker and Forge.
- [ ] Investigate the repository catalog's dependency-address model before writing an adapter: the catalog queues declared dependencies but its address dictionary is populated only from `ExperienceManifest.Bundles`. An unlisted dependency therefore fails with “No repository address is registered”. The design must resolve this without accidentally changing which bundles are FSM_COS roots.
- [ ] Keep the existing local composition proof scoped accurately: it tests the published FSM_COS alpha.5 adapter with an in-memory catalog, not AnyApp repository retrieval or a game capability.


## Configuration and provider contract clarification — 2026-10-09

- [x] Recorded the creator's intended responsibility chain in [Configuration and Provider Resolution](docs/architecture/CONFIGURATION_AND_PROVIDER_RESOLUTION.md): the Experience supplies parameter-ID/value overrides; the owning MicroBundle defines parameter meaning/defaults/validation and exposes providers; consumers use checked lookup and handle absence explicitly.
- [x] Distinguished parameter IDs, literal values, and provider IDs. Configuration transport is not the semantic configuration contract; missing overrides preserve MicroBundle defaults.
- [ ] Verify the exact MicroBundleDomain provider-lookup API and configuration-source contract from the current source branch before writing implementation against it.
- [ ] Evaluate ProtocolAi as an optional stable-vocabulary aid for parameter/provider identities. Do not add a mandatory dependency without an executable use case; it must not become an LLM/runtime requirement.
- [ ] Add executable checks for default behavior, valid/invalid overrides, duplicate/unknown parameter IDs, provider present/absent, and required versus optional capability handling when the owning API can express them.
- [ ] Continue the AnyApp bridge separately: solve immutable artifact identities for dependency closure without accidentally promoting every dependency to an FSM_COS root.


### API verification note

- [x] Checked the current `TheSingularityWorkshop.MicroBundleDomain` `development` documentation: `IMicroBundleLoadContext.TryGetConfiguration(bundleId, out configuration)` provides opaque configuration bytes, and Adventure 4 demonstrates schema-like `MicroBundleDefinition` / `MicroBundleField` descriptions.
- [ ] **Version boundary remains open:** raWWar currently references NuGet MicroBundleDomain `1.0.1`, while the current Domain `development` getting-started guide describes `2.0.0-alpha.1`. Do not assume development-only configuration APIs exist in 1.0.1; verify the exact published contract or intentionally stage a package upgrade only with its broader integration implications understood.
- [ ] Current source/documentation inspection did not establish a public provider-lookup method named `TryGetProvider`; verify the actual descriptor/provider API from source before implementing lookup. Do not invent an API from the conceptual contract.


## External dependency constraints — raWWar-owned tracking only

- [x] Clarified the repository boundary: this assistant implements only raWWar. Other Workshop repositories are inspected only as needed to verify a dependency contract or identify a blocker; no external implementation work is performed from this lane.
- [ ] When MicroBundleDomain's owner finalizes the Experience override contract, verify the actual published package/API relevant to raWWar before consuming it. The Experience must supply parameter-ID-to-literal-value overrides only; MicroBundles own parameter meaning/defaults/validation and provider availability.
- [ ] When AnyApp's owner resolves artifact closure identity, verify the supported manifest path for raWWar without promoting transitive dependencies into runtime roots accidentally.
- [ ] Keep external blockers concise here and continue raWWar-owned design, data validation, and tests that do not depend on those changes.

## Documentation integrity pass — 2026-10-09

- [x] Removed duplicated paragraphs from `docs/TECHNICAL_DESIGN.md` and clarified the difference between the implemented explicit-time elliptic-orbit slice and still-planned world/renderer/host capabilities. Added links to the relevant world-model docs and manifest bridge.
- [x] Fixed the malformed Milky Way visual-atlas entry in `docs/README.md`.
- [x] Re-checked CI for the latest documentation commit: workflow run [37998973548](https://github.com/TrentBest/raWWar/actions/runs/37998973548) completed successfully for head `7d3e8cd3c950fefe35e535535d45fa39d2f4bfef`.


## Documentation standard alignment — 2026-10-09

- [x] Analyzed the shared [FSM_COS Documentation Standard](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/docs/ecosystem-documentation-standard/DOCUMENTATION_STANDARD.md) on its `docs/ecosystem-documentation-standard` branch. It defines semantic README IDs 00–13, marker colors, reader paths, ownership boundaries, evidence discipline, visuals, runnable-example expectations, and the rule to **edify, not mystify**. The reference is still a proposal under review; do not represent it as merged or universally adopted.
- [x] Reworked the raWWar README around the shared section identifiers and color markers, including a responsibility-first explanation of FSM_COS, the manifest/runtime/host boundary, reader paths, developer commands, examples, implementation status, and Workshop footer.
- [x] Added [Documentation Conformance](docs/DOCUMENTATION_CONFORMANCE.md) to record what has been applied and what remains to be audited.
- [x] Linked the conformance guide from the documentation index.
- [x] Reviewed Experience Architecture's responsibility boundary and added an implementation-evidence table separating package/manifest checks, local FSM_COS composition, orbit-example coverage, and the unimplemented station-and-rig/host integration.
- [x] Clarified Game Design Bible authority and added purpose/owner/audience/evidence metadata to the Bible, GDD, Technical Design, and Production Plan.
- [x] Added scope/status/evidence metadata to Vision and Pillars, Systems Design, Player Roles, and UX and Interaction.
- [x] Updated the conformance audit with concrete findings and a more precise remaining-work list.
- [x] Added status/owner/audience/evidence metadata to `docs/OPEN_QUESTIONS.md`; clarified that unanswered questions are not canon and normalized the Gesture question heading.
- [x] Added status/owner/audience/evidence metadata to `docs/images/README.md`, explicitly separating explanatory artwork from runtime evidence and engineering-ready assets.
- [ ] Complete the line-by-line audit of the GDD and companion design docs for contradictions, source/API accuracy, and link validity; the current pass is not exhaustive.
- [x] Recorded a concrete unresolved campaign-opening/faction-selection conflict as [Open Question 22](docs/OPEN_QUESTIONS.md): faction choice among thirteen doors is not yet reconciled with the player already being a Commander and the Empress's short compliance deadline. Preserved the conflict rather than silently choosing canon.
- [x] Extended the relative Markdown file-target audit to another 12 specialist/design documents; no missing local file targets were found in that historical batch. The later repository-wide inline-link, Markdown fragment, raw HTML attribute, and SVG-reference checks are recorded in the Documentation alignment follow-up below.
- [x] Re-checked CI for the latest documentation commit; the current head's workflow run completed successfully (run [37998973548](https://github.com/TrentBest/raWWar/actions/runs/37998973548)).

## Documentation alignment follow-up — 2026-10-09

- [x] Re-read the current FSM_COS documentation-standard proposal rather than relying only on the prior summary. The proposal emphasizes accurate identity, applicable README section IDs, audience paths, precise boundaries, evidence, visuals, runnable-or-labeled examples, and link validation. It remains a proposal on the FSM_COS documentation branch, not a merged ecosystem mandate.
- [x] Added README section **00 — identity** and real MIT-license / development-CI badges. Deliberately did not add a NuGet release badge: raWWar is an Experience and this branch has not been published as a package release.
- [x] Updated the conformance record to describe the actual section-00 treatment.
- [x] Corrected the public README and PR summary so they no longer imply the faction-selection/Empress-order chronology is settled; both now point to Open Question 22.
- [x] Re-checked CI after the README/conformance updates: PR-triggered run [38000282573](https://github.com/TrentBest/raWWar/actions/runs/38000282573) passed at head `b07d1312584a964878475df31b366fc26bceeaf8`. A subsequent queue-only note cleanup is on the current head and its own run must be checked before reporting the current head green.
- [x] Completed a repository-wide relative inline-Markdown-link target pass across all 102 Markdown files: 263 link targets checked, no missing local file targets found. This does not yet validate heading anchors, reference-style links, raw HTML `href`/`src` attributes, or external URL availability.
- [x] Checked all 21 checked-in SVG assets for `href` / `xlink:href` references; none were present, so there were no local SVG-linked assets to resolve.
- [x] Scanned all 102 Markdown files for raw HTML `href` / `src` attributes and inline Markdown fragment links; none were found in the checked content.
- [ ] Validate reference-style Markdown links and external URL availability, then continue the line-by-line design-contradiction audit.

## Event history and replay contract — 2026-10-09

- [x] Added [Event History, Checkpoints, and Deterministic Replay](docs/EVENT_HISTORY_AND_REPLAY_CONTRACT.md), separating event identity, ordering, commit, replay, checkpoints, and observation-only queries.
- [x] Added a machine-readable `eventHistoryAndReplay` section to `data/galaxy-generation-contract.json`, explicitly marked as a design contract rather than implemented runtime infrastructure.
- [x] Implemented `SimulationEventId` V1 with explicit canonical binary encoding and a fixed SHA-256 reference vector; identity inputs include seed, model version, canonical spatial address, event domain, ordinal, and domain-defined logical-time key.
- [x] Implemented immutable-payload `SimulationEvent` and thread-safe `InMemoryEventHistory` reference ledger with idempotent duplicate commit, conflicting-payload detection, and domain-local deterministic ordering.
- [x] Added executable checks for fixed identity vectors, identity-input sensitivity, payload copying, duplicate retry, conflicting payload, domain isolation/order, address-scoped stream isolation, and concurrent identical commits.
- [x] Added [Durable Event Commit Contract](docs/DURABLE_EVENT_COMMIT_CONTRACT.md) as a design gate for commit outcomes, atomic identity/content binding, crash recovery, ordering/read guarantees, claim boundaries, and minimum acceptance tests. This does not implement durable storage or select a provider.
- [x] Added [Durable Event Store — First Adapter Proposal](docs/DURABLE_EVENT_STORE_IMPLEMENTATION_PROPOSAL.md) as a reviewable Candidate: single-process append-only journal, framed/versioned records, fail-closed recovery, restart-safe deduplication, and a concrete acceptance suite. It is not approved canon or implemented storage.
- [ ] Confirm the first deployment boundary and incomplete-tail recovery policy in the Candidate proposal; then implement the narrow adapter and its real close/reopen, corruption, and fault-injection tests. Do not claim multiplayer/multi-host durability from a local journal.
- [x] Re-checked the durable-store proposal's workflow [run 38014845913](https://github.com/TrentBest/raWWar/actions/runs/38014845913): all seven substantive steps succeeded, including build, local package-content assertions, executable contract checks, and usage examples. This validates the tested repository snapshot, not durable-storage behavior; no journal implementation exists yet.
- [x] Implemented the narrow `ResourceBalanceReplay` reducer: V1 payload is an 8-byte big-endian signed Int64 delta; replay uses checked arithmetic and rejects mixed address streams, mixed world seeds/model versions, out-of-order events, malformed payloads, wrong domains, and overflow. CI run [38007568883](https://github.com/TrentBest/raWWar/actions/runs/38007568883) passed on PR merge commit `468ab1ebfdc15fc2b5f19c35409dc9deb0a924e3`: solution build succeeded with 0 warnings/errors, package-manifest check passed, all 264/264 executable contract checks passed, and the KeplerOrbit example ran successfully. This run predates the package-README follow-up commits; re-check CI for the newest head.
- [x] Added a narrow `ResourceBalanceCheckpoint` experiment with schema version, world seed/model version, address stream, and exact last-event boundary. Added contract checks for full replay versus checkpoint-plus-tail equivalence, duplicate-prefix rejection, and foreign-stream rejection. This is in-memory reference behavior only; durable checkpoint encoding, atomic persistence, migration, and general authoritative state reconstruction remain unimplemented. Current-head workflow [run 38013977906](https://github.com/TrentBest/raWWar/actions/runs/38013977906) passed the build, package-content verification, executable contract checks, and checked-in usage examples.
- [x] Added five further checkpoint boundary checks in commit [`ece499d`](https://github.com/TrentBest/raWWar/commit/ece499d3c6eaab65cd8b40a9e8bfaed52c6a7005): empty capture prefix, unknown schema version, foreign world seed, foreign model version, and unordered tail. These checks are included in the successful `build-and-contracts` workflow [run 38014845913](https://github.com/TrentBest/raWWar/actions/runs/38014845913), which built the solution, verified the package README and both manifests, ran executable contract checks, and ran the checked-in usage examples. This run is green for its tested commit; later documentation-only commits still require their own CI evidence before calling the current head green.
- [ ] Generalize authoritative state reconstruction only after the domain-owned checkpoint schema/migration and event ordering contracts are explicit; do not promote this resource-only experiment into a universal checkpoint API.
- [ ] Keep cross-platform floating-point determinism and checkpoint migration guarantees unclaimed until specified and tested.

## Coordinate frame and transform contract — 2026-10-09

- [x] Added [Coordinate Frames and Transform Contracts](docs/COORDINATE_FRAME_CONTRACT.md), defining required frame metadata, convention disclosure, time validity, and executable transform properties without silently choosing world-wide handedness or axis canon.
- [x] Added a machine-readable `coordinateFrameContract` section to `data/galaxy-generation-contract.json`, explicitly marked as design contract rather than implemented runtime infrastructure.
- [ ] Resolve the canonical world frame, handedness, and axis directions when the creator/world-model and renderer integration require that decision; keep adapters explicit until then.
- [x] Added `CartesianTransform3d` with explicit row-major affine mapping, separate position/direction operations, documented composition order, orthonormal-only inverse, and non-finite input validation.
- [x] Added executable contract checks for fixed rotation/translation vectors, inverse round-trip, composition order, direction semantics, and invalid inputs.
- [ ] Add named source/destination frame metadata, unit compatibility, and a domain-specific time-dependent adapter only after the relevant world/renderer conventions are established.
- [ ] Do not generalize to a frame graph until a real frame pair has fixed reference vectors and tested semantics.


## Fighter-pilot slice status correction — 2026-10-09

- [x] Added [Fighter Pilot Action Slice](docs/FIGHTER_PILOT_ACTION_SLICE.md) as a candidate design sketch and indexed it from `examples/README.md`. It is explicitly not implementation evidence or a commitment to the final rig/control design.
- [x] Corrected the vertical-slice queue after discovering that its earlier `[x]` entries described a historical prototype that was later reverted. The 195/195 result remains valid for that historical code/test head, but the current branch must not claim the prototype or its tests are present without re-verification.
- [ ] Keep runtime work gated on sufficient design illumination and creator decisions; PR #2 remains the existing integration lane and must not be merged without explicit approval.


## Package metadata and verification follow-up — 2026-10-10

- [x] Added a package-specific `src/raWWar/README.md` that describes package contents, manifest boundaries, implementation scope, verification commands, and what the package does not prove.
- [x] Configured `PackageReadmeFile` and local package inclusion for the package README. `GeneratePackageOnBuild=false` remains unchanged; this is not authorization to publish.
- [x] Strengthened the local-pack CI assertion to require `README.md` plus both manifests in the generated `.nupkg`.
- [x] Verified the package README and strengthened pack assertion on code/test head `11c1cc64df6b53cc99bda06d577f1d265b78b241`: [run 38007742839](https://github.com/TrentBest/raWWar/actions/runs/38007742839) passed the build (0 warnings/errors), package README + both manifest assertions, 265/265 executable contract checks, and the KeplerOrbit example. Queue-only head `09cc070fff6ab76dcd52adf09970104bbb65e4c2` also passed [run 38007810881](https://github.com/TrentBest/raWWar/actions/runs/38007810881).

- [x] Added a replay-level duplicate-identity guard to `ResourceBalanceReplay` and an executable contract check. The in-memory ledger already deduplicates identical commits; the reducer now also rejects repeated IDs in caller-supplied sequences so malformed input cannot multiply a recorded consequence. Code/test verification is green: [run 38007742839](https://github.com/TrentBest/raWWar/actions/runs/38007742839) passed on `11c1cc64df6b53cc99bda06d577f1d265b78b241`, with 0 build warnings/errors, package README and both manifests present in the local `.nupkg`, 265/265 executable contract checks passing, and the KeplerOrbit example succeeding. The subsequent queue-only commit `09cc070fff6ab76dcd52adf09970104bbb65e4c2` also passed [run 38007810881](https://github.com/TrentBest/raWWar/actions/runs/38007810881).

## Candidate journal codec experiment — 2026-10-10

- [x] Added an internal-only `CandidateEventFrameCodec` experiment for the proposed RWEJ V1 frame. It bounds the input before parsing, checks magic/version/flags/declared length, validates the frame checksum, uses strict UTF-8 on decode, recreates the event through the existing identity API, and compares the stored event ID.
- [x] Added executable checks for the 160-byte documented frame vector, complete semantic round-trip, truncated header/frame, checksum corruption, unsupported version, nonzero flags, mismatched length, and an oversized declared length.
- [x] Added checks for malformed UTF-8 with a recomputed checksum, an over-limit model field with a recomputed checksum, and stored-ID tampering with a recomputed checksum.
- [x] Kept the codec internal and granted visibility only to the contract-test assembly. This is not a public serialization API and does not implement file I/O, durable commits, recovery across records, deduplication, or crash guarantees.
- [x] Verified the codec and expanded executable contracts on commit `78008e3154de02667f7c2dfa687d2e9c41ab092a`: [CI run 38022077549](https://github.com/TrentBest/raWWar/actions/runs/38022077549) passed with 0 build warnings/errors, package README + both manifest assertions, 287/287 executable contract checks, and the checked-in KeplerOrbit example. The later TODO-only commit should receive its own CI run.
- [ ] Have an independent implementation/reviewer validate the fixed vector and field offsets before freezing the format.

## Durable event format reference vector — 2026-10-10

- [x] Added a reproducible 160-byte candidate journal-frame vector to [Durable Event Record Format — Candidate V1](docs/DURABLE_EVENT_RECORD_FORMAT_CANDIDATE.md), using the existing event-identity fixed vector and a small opaque payload. The document records the expected raw event ID, complete frame bytes, and final SHA-256 checksum.
- [x] Independently calculated the vector with a separate script against the documented field order. This is useful design cross-checking, **not** yet a checked-in executable test or independent code review.
- [ ] Have a second reviewer independently verify offsets, full frame bytes, and checksum before adopting the layout.
- [x] Pinned the vector in executable contract tests and implemented an internal candidate codec experiment.
- [x] Added executable malformed-frame, strict UTF-8, field-bound, and stored-ID validation checks; CI verification is tracked in the codec experiment section above.
- [ ] Have a second reviewer independently verify offsets, full frame bytes, and checksum before adopting the layout; no durable journal store exists yet.

## Candidate event-frame independent layout check — 2026-10-10

- [x] Re-checked both workflow runs for prior head `f5f190c176c889e9428786c980dcc023a644991b`: push run [38022121884](https://github.com/TrentBest/raWWar/actions/runs/38022121884) and PR run [38022124955](https://github.com/TrentBest/raWWar/actions/runs/38022124955) completed successfully. Both ran build, local package-content assertions, executable contract checks, and the checked-in KeplerOrbit example.
- [x] Added [an independent Python reference verifier](tools/verify_candidate_event_frame.py) using only the standard library. It independently assembles the documented 160-byte frame and checks the complete vector, each fixed-vector field boundary, event-ID placement, and checksum; it deliberately does not duplicate the SimulationEventId hashing implementation.
- [x] Added a zero-based offset table and documented the verifier's scope in [Candidate V1 frame format](docs/DURABLE_EVENT_RECORD_FORMAT_CANDIDATE.md).
- [x] Added the reference verifier as a separate CI step. This remains a Candidate format and is not approval to freeze it or evidence of durable file-store behavior.
- [x] Verified independent event-identity recomputation and the complete candidate frame vector in CI: push run [38023828147](https://github.com/TrentBest/raWWar/actions/runs/38023828147) passed on `cb858296c998693eb2535236fa0c3ab08d5a47f1`. Continue to keep the format provisional until a separate human/independent reviewer validates the identity algorithm and format decisions.


## Candidate file journal prototype — 2026-10-10

- [x] Added internal-only `CandidateFileEventJournal`: exclusive file handle, append-only RWEJ frames, `Flush(true)` before returning `Committed`, in-process identity index, identical retry suppression, same-ID/different-content conflict detection, deterministic address-scoped reads, and close/reopen recovery.
- [x] Recovery scans the complete journal and fails closed on truncated headers/frames, unsupported header values, invalid lengths, codec validation failures, and duplicate event identities. It does not silently truncate or repair the file.
- [x] After any append/flush exception, the live instance refuses further operations until it is disposed and reopened; the caller must treat the outcome as uncertain and resolve it through recovery.
- [x] Added real temporary-file contract checks for first commit, no-growth identical retry, payload conflict, distinct event append, close/reopen reconstruction, post-reopen retry/conflict, deterministic ordered reads, truncated-tail rejection, and corruption rejection.
- [x] CI on the candidate journal/test head `5992a48491a31f31d8732c3df406cf07431f9c38` passed: push run [38023943800](https://github.com/TrentBest/raWWar/actions/runs/38023943800) and PR run [38023940298](https://github.com/TrentBest/raWWar/actions/runs/38023940298). The earlier journal-source run [38023933298](https://github.com/TrentBest/raWWar/actions/runs/38023933298) also passed. Verify CI again after this queue update.
- [x] Added explicit tests for exclusive-open behavior and duplicate-record recovery. The current head `156831b62032df4c0f16211f62b621e547f8d4f7` passed [push run 38024000541](https://github.com/TrentBest/raWWar/actions/runs/38024000541). The run built the solution, verified the local package contents, ran executable contract checks, independently verified the event-frame vector, and ran the checked-in usage example.
- [x] Added an internal fault-injection seam and contract check for an exception after frame bytes are written but before `Flush(true)`. It verifies exception propagation, blocking while outcome is uncertain, and idempotent recovery on reopen; both CI workflows passed at `516bc04320c47a9cc03353f5936a2f82e2458994` ([push](https://github.com/TrentBest/raWWar/actions/runs/38025518242), [PR](https://github.com/TrentBest/raWWar/actions/runs/38025519732)). This is not a real flush fault or power-loss simulation.
- [x] Added a child-process clean-exit/restart contract: a child commits an event and exits, then the parent opens a fresh journal instance and verifies reconstruction and idempotent retry. Both CI workflows passed on `85d6b166509dc6974629b3f9393685d56da8f7cb` ([push](https://github.com/TrentBest/raWWar/actions/runs/38026095413), [PR](https://github.com/TrentBest/raWWar/actions/runs/38026096526)). This demonstrates clean process restart only, not process crash, OS crash, or power loss.
- [x] Added a concurrent idempotency contract: 32 simultaneous identical commits against one journal instance produce one `Committed`, 31 `AlreadyCommitted`, and one indexed event. Push CI [38026144191](https://github.com/TrentBest/raWWar/actions/runs/38026144191) and PR CI [38026147318](https://github.com/TrentBest/raWWar/actions/runs/38026147318) both passed on `40e520d0403c0395757e4a1ebde8bc1e82e48a94`. This covers same-process contention, not multi-process writers.
- [x] Added concurrent distinct-event coverage: 32 different events submitted in parallel each report `Committed`, and all 32 remain in the journal's index and ordered reads. Push CI [38026563974](https://github.com/TrentBest/raWWar/actions/runs/38026563974) and PR CI [38026566882](https://github.com/TrentBest/raWWar/actions/runs/38026566882) passed on `cee9c90c0599d82911f1cd93a12dc56defb3d6c1`. This remains same-process concurrency evidence.
- [x] Tightened candidate journal read scoping to include world seed and simulation-model version alongside domain and canonical address. A contract check writes events from two seed/model streams at the same address and confirms each ordered read stays within its requested stream. Push CI [38026655885](https://github.com/TrentBest/raWWar/actions/runs/38026655885) and PR CI [38026658796](https://github.com/TrentBest/raWWar/actions/runs/38026658796) passed on `73d28142faf2081784eec5164a20bc5aab03be6e`.
- [x] Added recovery tests for malformed frame magic, unsupported version, nonzero reserved flags, and an impossible zero-length frame. Both push CI [38027081054](https://github.com/TrentBest/raWWar/actions/runs/38027081054) and PR CI [38027083312](https://github.com/TrentBest/raWWar/actions/runs/38027083312) passed on `979bd39f0ad16d35d2bc23ec95cd4822a366818e`.
- [x] Verified concurrent distinct-event recovery across close/reopen: after 32 distinct concurrent commits plus a separate world/model stream, all 33 events recover and scoped reads remain isolated. Both push CI [38027134725](https://github.com/TrentBest/raWWar/actions/runs/38027134725) and PR CI [38027137424](https://github.com/TrentBest/raWWar/actions/runs/38027137424) passed on `eecbe7f2413741814bd5477e96058c40eb8e0022`. This is clean close/reopen evidence only, not crash or power-loss evidence.
- [x] Added deterministic tie-break coverage for equal logical-time keys: two events are appended in reverse ordinal order, and ordered reads return ascending event ordinal both before and after recovery. Push CI [38027600622](https://github.com/TrentBest/raWWar/actions/runs/38027600622) and PR CI [38027603530](https://github.com/TrentBest/raWWar/actions/runs/38027603530) passed on `885ee823befd28d3593773915deb2f591a87626e`. This is scoped prototype evidence, not a distributed-ordering guarantee.
- [x] Added a recovery test that rejects a declared frame length above the configured maximum before allocation; push [CI](https://github.com/TrentBest/raWWar/actions/runs/38028112078) and PR [CI](https://github.com/TrentBest/raWWar/actions/runs/38028114391) passed on [fd4c2d0b](https://github.com/TrentBest/raWWar/commit/fd4c2d0b83d0bf9ccbddd96b45e2834fab241fa9).
- [x] Added a recovery test that rejects malformed UTF-8 even when the checksum is recomputed; push [CI](https://github.com/TrentBest/raWWar/actions/runs/38028124171) and PR [CI](https://github.com/TrentBest/raWWar/actions/runs/38028127529) passed on [be29a137](https://github.com/TrentBest/raWWar/commit/be29a13778be8c98fcdc6593aa18d964cf06593f).
- [ ] Keep this explicitly **Candidate/Experiment**. The prototype is not a public storage API and does not prove atomic world-state mutation, multi-host durability, or production suitability. Next gate: review recovery invariants and failure model, then add fault tests feasible for the supported OS/filesystem matrix before any adoption decision.


## Universe-first validation checkpoint (2026-11-23)

- Latest validated content/code head: `a809a044715ffcc2670f5f27efbcbff891a61083`.
- Build, executable contract checks, and checked-in examples passed: [run 45278895754](https://github.com/TrentBest/raWWar/actions/runs/45278895754). The new universe-envelope and Imperial Summons assertions ran inside the executable contract step.
- Sith Policy failed: [run 45278895832](https://github.com/TrentBest/raWWar/actions/runs/45278895832), solely at permanent branch policy evaluation. Current branches remain `master`, `development`, and `integration/autonomous-development-pipeline`. The extra branch remains unapproved for deletion and its safe ancestry is not established.
- The campaign seed is a structured opening slice, not a complete campaign or a playable hosted experience. Next priority is creator illumination of the Empire, factions, war, capital, Empress, and warp constraints, then the historical/political/galactic atlases.
- No branch deletion, master merge, release, deployment, privileged workflow dispatch, or package publication.

## .NET 10 migration — 2026-11-29

- [x] Retarget the raWWar runtime, executable contract checks, and KeplerOrbit example from .NET 8 to .NET 10.
- [x] Update the build workflow to install .NET 10 and update the README/example guidance and implementation baseline.
- [ ] Verify the exact resulting development head with the full build, local package-content checks, executable contracts, event-frame verifier, and checked-in example. Do not infer success from the target-framework edits.
- [ ] Keep the Physics provider gate separate: matching target frameworks do not establish a verified Physics dependency, exact candidate evidence, package artifact, or permission to publish.

### Exact-head verification — StoryBuilder Pages coordination increment (2026-12-09)

- Source head: `d2fbd0be380e4d69b1c466216808acf39e7a37f2` on `development`.
- raWWar build and contract checks passed: [run #48226799720](https://github.com/TrentBest/raWWar/actions/runs/48226799720). The authoritative build job completed successfully.
- CiAi exact-commit evidence failed closed: [run #48226799787](https://github.com/TrentBest/raWWar/actions/runs/48226799787). The observer resolved the exact source run and artifacts, built successfully, then rejected the current workflow definition with `workflow-definition.content-mismatch`. This is the existing approved-workflow trust boundary, not a failed raWWar build. Do not change `CIAI_APPROVED_WORKFLOW_SHA` without explicit creator approval.
- Sith Policy failed: [run #48226799833](https://github.com/TrentBest/raWWar/actions/runs/48226799833). Current branch inventory is exactly five: `development`, `master`, `adp/rawwar-diagnostic-evidence-bridge`, `adp/rawwar-trusted-build-evidence`, and `integration/autonomous-development-pipeline`. The three noncanonical branches remain owner-controlled; no deletion or rewrite was performed.
- StoryBuilder issue [#21](https://github.com/TrentBest/StoryBuilder/issues/21) now has the raWWar Pages coordination report. raWWar's own [StoryBuilder Pages coordination](docs/STORYBUILDER_PAGES_COORDINATION.md) maps the visitor journey and narrative provenance while keeping game/runtime authority in raWWar and authored continuity in StoryBuilder. No runtime integration or deployment is claimed.
- Next engineering gate remains a real 3D hangar vertical slice through agreed Renderer → Visualize contracts, with Physics authoritative for supported motion/contact and the host responsible for runtime composition. Do not add raWWar-owned duplicate renderer/physics contracts. MyVR tracked embodiment and the cinematic blink handoff remain planned until their actual provider contracts and end-to-end tests exist.
- **Correction (2026-12-09):** the repository is already public and published. The preceding sentence incorrectly imported a separate repository's publication discussion into raWWar; it is withdrawn. Do not recommend making raWWar public again or treat its visibility as a readiness gate. The remaining work is product/Experience engineering: replace the CSS-only hangar/cabin spatial prototype with a real 3D scene integrated through Renderer → Visualize, add Physics-backed motion/contact where supported, and validate the embodied player/host path. Pages setup/deployment is a separate creator-controlled step; no Pages deployment is claimed here.


## Product focus correction — immersive 3D Experience (2026-12-09)

- raWWar is already a public, published repository. Do not carry over publication/visibility assumptions from other repositories.
- The actual current browser implementation is mixed: the arrival/planet approach is a WebGL2 full-screen shader; hangar and Shuttle 07 cabin locomotion are CSS scene transforms; the in-repository Soldier Field is a separate real WebGPU soldier/research lab, not a starbase.
- Candidate instance identity and exact-revision presentation mapping now live in `data/starbase-01.json`; the Pages build verifies every mapped component against the pinned Visualize geometry and checks the existing world-surface/interactable IDs. Next milestone: an inhabitable 3D hangar slice in the raWWar Experience, preserving stable hangar/airlock/Shuttle 07/cabin/pilot-seat identities and the existing semantic UserIO interactions.
- Integration ownership remains strict: raWWar owns world meaning and authored content; Renderer owns observer-relative frame policy; Visualize owns 3D presentation execution; Physics owns authoritative supported motion/contact; host owns composition/lifecycle; StoryBuilder owns narrative continuity and Pages story composition.
- The CSS prototype remains a fallback until the real scene matches its interaction contract. Do not claim it is 3D, physics-backed, persistent, or MyVR-integrated. Do not duplicate provider implementations or invent cross-repository DTOs.
- Repository visibility is not a blocker. Pages setup/deployment is separate and remains creator-controlled. No publication or privacy change is requested or needed for this work.


## Starbase 01 Pages deployment checkpoint — 2026-12-09

- **Live Experience:** [https://trentbest.github.io/raWWar/](https://trentbest.github.io/raWWar/)
- **Deployed source:** `development` commit [`17b290156d1c6813efcd846808af2aeeaebdc8d7`](https://github.com/TrentBest/raWWar/commit/17b290156d1c6813efcd846808af2aeeaebdc8d7).
- **Pages deployment:** [run 48253794651](https://github.com/TrentBest/raWWar/actions/runs/48253794651) — build artifact and deployment both succeeded.
- **Cross-repository visual verification:** the Pages build ran the pinned Visualize geometry and arrival-camera tests, then verified the raWWar manifest against the actual Visualize geometry: 15 raWWar entities, 109 unique presentation components, 2 existing world surfaces, and 2 semantic interaction targets. All passed.
- **raWWar implementation verification:** [build/contract run 48253794739](https://github.com/TrentBest/raWWar/actions/runs/48253794739) passed, including the executable contract suite (531/531).
- **Pages reliability:** upload and deploy now run in separate jobs. This avoids the upstream `actions/deploy-pages` artifact-visibility race documented in [actions/deploy-pages #451](https://github.com/actions/deploy-pages/issues/451); rerunning a failed same-job upload/deploy can create duplicate named artifacts.
- **CiAi exact-commit observer:** [run 48253794747](https://github.com/TrentBest/raWWar/actions/runs/48253794747) failed closed with `workflow-definition.content-mismatch`. Approved protected revision remains `4abb6b403a2cda30f0cfc47a8e8ce793e50ba843`; no trust approval was changed.
- **Sith Policy:** [run 48253794802](https://github.com/TrentBest/raWWar/actions/runs/48253794802) failed because the branch inventory remains `adp/rawwar-diagnostic-evidence-bridge`, `adp/rawwar-trusted-build-evidence`, `development`, `integration/autonomous-development-pipeline`, and `master`. No branch was deleted; branch cleanup remains creator-controlled.
