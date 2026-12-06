# raWWar branch reconciliation

**Snapshot:** 2026-12-05  
**Canonical working branch:** `development`  
**Required permanent branches:** exactly `development` and `master`  
**Authority:** this inventory is evidence for human reconciliation. It does not authorize merges or branch deletion.

## Current branch inventory

The repository currently has five branches:

| Branch | Current tip | Relationship to `development` |
|---|---|---:|
| `development` | `e08bbdf67bafb7ab6547b8e6f64ab4bfecf64188` | canonical working branch |
| `master` | `d0a17a203b8acfbd500dfa1f362f07c6e9362801` | published/released baseline |
| `integration/autonomous-development-pipeline` | `f3ef96c5f8ea80761145497991a44788aed6e9d9` | 104 commits ahead, 573 behind |
| `adp/rawwar-diagnostic-evidence-bridge` | `b361f674549588a5db012cf02e1d7aa58423ce97` | 41 commits ahead, 183 behind |
| `adp/rawwar-trusted-build-evidence` | `6c16d8ea15ec79bc7035b0b2c851babd97693469` | 8 commits ahead, 274 behind |

These are GitHub compare results against the `development` tip shown above. All three ADP branches are diverged, not simple fast-forwards. Their ahead commits are unique work that must be inspected before any branch is retired.

## Open draft pull requests

| PR | Branch | Purpose | Current assessment |
|---|---|---|---|
| [#10](https://github.com/TrentBest/raWWar/pull/10) | `integration/autonomous-development-pipeline` | Broad ADP adoption, world/agency architecture, contract-test TRX and provenance work | 104 unique commits; 573 commits behind. Large, broad reconciliation required. |
| [#14](https://github.com/TrentBest/raWWar/pull/14) | `adp/rawwar-trusted-build-evidence` | Exact-source TRX and workflow provenance producer | 8 unique commits; 274 commits behind. Focused evidence work, but workflow and test changes overlap later work. |
| [#15](https://github.com/TrentBest/raWWar/pull/15) | `adp/rawwar-diagnostic-evidence-bridge` | Exact-run observer bridge for pass and actionable-failure evidence | 41 unique commits; 183 commits behind. Workflow-only diff against current development, with substantial overlap with #14. |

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
