# raWWar branch reconciliation

**Latest audit:** 2026-12-15 UTC  
**Canonical working branch:** `development`  
**Required permanent branches:** exactly `development` and `master`  
**Authority:** this inventory is evidence for human reconciliation. It does not authorize merges or branch deletion.

## Latest exact comparison and disposition

The latest development source checkpoint for this refresh is `ac6f80ee093e3140def4f9f40371a66e5cc73712`. GitHub's exact branch comparisons against that commit reported:

| Branch | Tip | Ahead of development | Behind development | Current disposition |
|---|---|---:|---:|---|
| `integration/autonomous-development-pipeline` | `f3ef96c5f8ea80761145497991a44788aed6e9d9` | 104 | 877 | Unique docs, requests, and old observation tooling remain unreviewed; not deletion-ready. |
| `adp/rawwar-diagnostic-evidence-bridge` | `b361f674549588a5db012cf02e1d7aa58423ce97` | 41 | 487 | Workflow-only delta remains for focused comparison; not deletion-ready. |
| `adp/rawwar-trusted-build-evidence` | `6c16d8ea15ec79bc7035b0b2c851babd97693469` | 8 | 578 | TRX writer/tests are present on development; build-workflow delta remains for focused comparison. |

### PR #10 — integration/autonomous-development-pipeline

The current tree comparison identifies ten paths that exist only on this branch:

- `.github/workflows/ciai-repository.yml`
- `docs/AUTONOMOUS_DEVELOPMENT_INTEGRATION.md`
- `docs/CROSS_DOMAIN_CONTRACT_AND_EVENT_LIFECYCLE.md`
- `docs/SHARED_EXPERIENCE_ARCHITECTURE.md`
- `docs/SOCIETY_GOVERNANCE_AND_CIVIL_INSTITUTIONS.md`
- `docs/requests/REQUEST-FROM-raWWar-GUI-LLM-ComposedDecisionSurface.md`
- `docs/requests/REQUEST-FROM-raWWar-WebPage-AuthenticatedDecisionInboxAndNotifications.md`
- `global.json`
- `tools/write_build_observation.py`
- `tools/test_write_build_observation.py`

The core source additions from this branch are already represented on development: `WorldEntityId`, `WorldEntityAgencyPolicy`, `InhabitedPlaceSnapshot`, `InhabitedPlaceActivity`, and `WorldEntityContractsChecks`. The current `InhabitedPlaceActivity.Create` is stricter than the branch copy: it requires the exact background occurrence to be declared by the place and verifies both events are committed to event history. Do not reintroduce the older copies.

The ten branch-only paths are not automatically safe to discard. The architecture documents and receiving-repository requests need review for current relevance and updated source baselines. The old observation script/schema and workflow need comparison with the current CiAi evidence producer/observer before being classified as superseded.

### PR #14 — adp/rawwar-trusted-build-evidence

The branch diff is limited to `.github/workflows/build.yml` plus the TRX writer, writer checks, and contract harness integration. The TRX writer and tests are present on development; only the workflow delta remains a focused reconciliation item. Do not merge the old branch wholesale.

### PR #15 — adp/rawwar-diagnostic-evidence-bridge

The branch diff is limited to `.github/workflows/build.yml` and `.github/workflows/ciai-evidence.yml`. These workflow changes need exact semantic comparison with the current provider/observer contract and the approved workflow provenance. The trust mismatch must remain fail-closed; do not alter approval pins to make the branch pass.

### Owner action still required

No branch is deletion-ready. Preserve all three noncanonical refs until every unique document, request, script, and workflow behavior has been explicitly adopted, superseded, or rejected with evidence. Once that review is complete, report exact deletion-ready refs for the owner to remove manually.

---

# raWWar branch reconciliation

**Snapshot:** 2026-12-06  
**Canonical working branch:** `development`  
**Required permanent branches:** exactly `development` and `master`  
**Authority:** this inventory is evidence for human reconciliation. It does not authorize merges or branch deletion.

## Current branch inventory

The repository currently has five branches:

| Branch | Current tip | Relationship to `development` |
|---|---|---:|
| `development` | `57cbcd00a27c47c168343511fb5b70a7340a1c7e` | canonical working branch |
| `master` | `d0a17a203b8acfbd500dfa1f362f07c6e9362801` | published/released baseline |
| `integration/autonomous-development-pipeline` | `f3ef96c5f8ea80761145497991a44788aed6e9d9` | 104 commits ahead, 577 behind |
| `adp/rawwar-diagnostic-evidence-bridge` | `b361f674549588a5db012cf02e1d7aa58423ce97` | 41 commits ahead, 187 behind |
| `adp/rawwar-trusted-build-evidence` | `6c16d8ea15ec79bc7035b0b2c851babd97693469` | 8 commits ahead, 278 behind |

These are GitHub compare results against the `development` tip shown above. All three ADP branches are diverged, not simple fast-forwards. Their ahead commits are unique work that must be inspected before any branch is retired.

## Open draft pull requests

| PR | Branch | Purpose | Current assessment |
|---|---|---|---|
| [#10](https://github.com/TrentBest/raWWar/pull/10) | `integration/autonomous-development-pipeline` | Broad ADP adoption, world/agency architecture, contract-test TRX and provenance work | 104 unique commits; 577 commits behind. Large, broad reconciliation required. |
| [#14](https://github.com/TrentBest/raWWar/pull/14) | `adp/rawwar-trusted-build-evidence` | Exact-source TRX and workflow provenance producer | 8 unique commits; 278 commits behind. Focused evidence work, but workflow and test changes overlap later work. |
| [#15](https://github.com/TrentBest/raWWar/pull/15) | `adp/rawwar-diagnostic-evidence-bridge` | Exact-run observer bridge for pass and actionable-failure evidence | 41 unique commits; 187 commits behind. Workflow-only diff against current development, with substantial overlap with #14. |

All three PRs are still open and draft. They are not merge-ready merely because their historical checks passed. Their branch heads and the current `development` have moved independently.

## Reconciliation order

1. Keep `development` as the only active source of current work and `master` as the immutable published baseline.
2. Treat PR #10 as a source of potentially valuable architecture and implementation commits. Review its unique source files individually; do not merge the whole branch to recover selected work.
3. Compare PR #14's TRX writer/tests with the current `development` contract harness. Retain only missing, still-correct capabilities after running them against the current build.
4. Compare PR #15's observer trigger and exact-run binding with the current CiAi observer contract. Its workflow changes overlap #14 and must not be stacked blindly.
5. Reconcile the protected workflow approval pin separately. The current exact-commit evidence run reports `workflow-definition.content-mismatch`: the approved content hash is `97f53e96f2afad6c758f758204304e6e197fe4a26bd84d5c85e56113fe751c4c`, while the observed workflow content hash is `9020e7183337d09774a7baed36d2e8e5019e4689911566e8b503aac7c1cc140e`. This is an explicit human approval decision, not an automated repair.
6. Before adopting any versioned evidence/schema name from an old PR, reconcile it with the owner's pre-1.0.0 contract-version rule. The PR #15 discussion explicitly records that versioned `.v1` schema names are not to be introduced before the first 1.0.0 release; do not revive those names or create a parallel v2 shape.
7. Once every unique commit has either been deliberately retained on `development` or explicitly rejected, report the three extra branch names for the owner to delete manually.

## Safety and status

- The Sith Policy workflow correctly fails while these five branches exist.
- No branch has been merged or deleted as part of this inventory.
- No PR has been closed, converted, or approved.
- No workflow approval pin, repository variable, secret, credential, release, or deployment has been changed.
- The Pages workflow remains gated to manual dispatch.

## Evidence links

- [Current development build and contracts #1885](https://github.com/TrentBest/raWWar/actions/runs/47581200502) — passed.
- [Exact-commit evidence #306](https://github.com/TrentBest/raWWar/actions/runs/47581200482) — failed closed because the observed workflow definition differs from the protected approved content.
- [Sith Policy #809](https://github.com/TrentBest/raWWar/actions/runs/47581200459) — failed because five branches exist.
- [PR #10](https://github.com/TrentBest/raWWar/pull/10), [PR #14](https://github.com/TrentBest/raWWar/pull/14), [PR #15](https://github.com/TrentBest/raWWar/pull/15) — open draft candidates; none is authorized for merge.
