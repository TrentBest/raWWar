# raWWar ADP build evidence

**Status:** The raWWar provider evidence artifacts and exact-source observer path are implemented on `development`. Exact-source observation succeeded for a historical approved workflow revision; the current development head is fail-closed because its workflow bytes no longer match the approved baseline. This is a read-only evidence lane; it does not authorize repository writes or release operations.


## Current exact-head status — 2026-12-12

| Evidence | Exact result |
|---|---|
| raWWar development head | `2121dd73a1ab18fbb749fb590efb816c7237d99b` (documentation-only tip; last code-bearing head `6ddfd2b80cc8930bcec3f66ec2d8b29e707c52bc`) |
| Last verified provider build/contract run | [#49080130896](https://github.com/TrentBest/raWWar/actions/runs/49080130896) — **success**, 555/555 contracts passed on the code-bearing head |
| Current documentation-tip build | [#49080501112](https://github.com/TrentBest/raWWar/actions/runs/49080501112) — in progress at last review |
| Last completed CiAi exact-source observer | [#49080130875](https://github.com/TrentBest/raWWar/actions/runs/49080130875) — **fail-closed** on the code-bearing head |
| Current documentation-tip observer | [#49080501106](https://github.com/TrentBest/raWWar/actions/runs/49080501106) — in progress at last review |
| Observer reason | `workflow-definition.content-mismatch`; observed content SHA `71a23ce2edb2de697fe4c80e37a296d6485b46243017b809f82b84ff5183a195`, approved content SHA `97f53e96f2afad6c758f758204304e6e197fe4a26bd84d5c85e56113fe751c4c` |
| Approved workflow revision | `4abb6b403a2cda30f0cfc47a8e8ce793e50ba843` |
| Sith Policy | [#49080501270](https://github.com/TrentBest/raWWar/actions/runs/49080501270) — **non-compliant**, five branches present |

The last code-bearing provider build passed, including the exact workflow provenance artifact, local package-content validation, executable contract suite, event-frame verification, and checked-in examples. The only commits after that verified code head update the work queue and this evidence document; the exact documentation-tip build and observer are recorded above. The CiAi observer resolved the exact build and verified provider provenance and required build evidence, but rejected the workflow definition as untrusted. Its report records `workflowProvenanceValid: true`, `requiredEvidenceComplete: true`, `workflowDefinitionTrust.trusted: false`, `testResultReport.valid: false`, and overall `complete: false`. This is a protected workflow-approval mismatch, not a raWWar source-build failure. Keep the observer fail-closed and do not change `CIAI_APPROVED_WORKFLOW_SHA` without explicit creator approval.

The five-branch Sith Policy failure is independent: the three noncanonical branches correspond to open draft PRs #10, #14, and #15. No branch was deleted and no PR was merged. The historical first independently reconciled run below remains valid evidence for its exact source commit and then-approved workflow bytes; it must not be generalized into a claim that the current development head has a trusted CiAi verdict.

## What the provider emits

The raWWar build workflow runs on pushes and pull requests to `master` and `development`, and supports a manually invoked controlled-failure fixture. It now:

1. Records repository, workflow reference and SHA, event identity, run ID/attempt, and actual checkout SHA in a `ciai.workflow-provenance.v1` payload.
2. Uploads that provenance as `rawwar-workflow-provenance-{run_id}-{attempt}`.
3. Executes the real raWWar contract harness and writes one TRX result per actual assertion, including failed assertions and diagnostics.
4. Packages `results.trx` with `provenance.json` in `rawwar-contract-results-{run_id}-{attempt}`.
5. Uploads both artifacts and retains the generated Soldier Field preview artifact.
6. Fails when a required preview, Node test, build, local package validation, contract, event-frame, or example check fails.

The TRX writer's controlled pass/fail fixtures run only in temporary files and are deleted. They never enter provider evidence. The optional workflow-dispatch failure fixture is deliberately opt-in and must not be enabled for ordinary evidence runs.

## First independently reconciled run

| Evidence | Exact result |
|---|---|
| raWWar source commit | `eef1974a87d78eefe2802d77d7f2451f4f2b47a7` |
| raWWar build run | [45549019401](https://github.com/TrentBest/raWWar/actions/runs/45549019401) — succeeded |
| Source contract harness | **406/406 passed** |
| Source provenance artifact ID | `14992029354` |
| Source contract-results artifact ID | `14992453115` |
| CiAi observer run | [45549019399](https://github.com/TrentBest/raWWar/actions/runs/45549019399) — succeeded |
| CiAi observation artifact | `ciai-rawwar-commit-evidence-eef1974a87d78eefe2802d77d7f2451f4f2b47a7` |
| Required workflow result | `.github/workflows/build.yml#45549019401#1` — **passed** |
| Workflow-definition comparison | **trusted against the pinned approved baseline revision** |
| TRX verdict | **CompletePass** |

CiAi independently resolved source run **45549019401, attempt 1**, downloaded the two provider artifacts, matched their identities to that exact run, checked the workflow definition against the pinned baseline, and validated the 406 real TRX results. This is the first end-to-end read-only cross-repository evidence reconciliation for raWWar.

This proves the source build and evidence were reconciled for that exact commit. It does not prove the raWWar Experience is playable or launchable through AnyApp.

## CiAi enrollment

`.ciai/repository.json` declares repository identity `TrentBest/raWWar`, observer profile `rawwar-contracts-v1`, workflow path `.github/workflows/build.yml`, profile-specific artifact names/entries, and the direct MicroBundleDomain capability dependency.

The manifest is declarative. It does not grant write authority or activate autonomous repair.

## Trust boundary

The workflow-side provenance file is a claim made by the workflow, not a self-authenticating attestation. The pinned CiAi observer independently checks provider repository/run/attempt, exact source SHA, artifact identity and archive digest, provenance/TRX payloads, required job result, and workflow bytes against a pinned approved baseline.

The observer workflow itself is still a candidate-controlled repository workflow. The trusted host must independently verify its own pinned observer/workflow revision and retain the resulting decision. A green provider workflow is evidence, not authority. A passing TRX is not authorization to modify a repository. LLM diagnosis is not evidence authentication. Host authorization remains independently enforced for each exact proposed operation; merge, publication, release, and deployment remain separate gates.

## Next integration

The next CiAi slice is to persist the observed run and artifact identities as a durable evidence receipt, then map accepted evidence into one bounded raWWar ADP work group. A controlled failure must demonstrate the full red → diagnostic → bounded proposal → host authorization → isolated change → new exact-SHA green evidence loop before autonomous development is considered operational.
