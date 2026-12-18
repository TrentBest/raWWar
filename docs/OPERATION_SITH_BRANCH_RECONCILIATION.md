# Operation Sith Branch Reconciliation

**Audit date:** 2026-12-18  
**Canonical branches:** `development` (active source), `master` (published/immutable)  
**Current disposition:** NON-COMPLIANT — five live refs; exactly two are permitted. One extra ref is now classified as a safe-to-delete candidate pending owner action.

This document is a live reconciliation ledger, not a historical assertion that branches are clean. The owner retains branch deletion and canonical-branch authority. Never force-move or delete a ref as a shortcut to satisfy the count.

## Latest inventory confirmation — 2026-12-18

A fresh GitHub API branch listing confirms exactly five live refs: `development`, `master`, `adp/rawwar-diagnostic-evidence-bridge`, `adp/rawwar-trusted-build-evidence`, and `integration/autonomous-development-pipeline`. The [latest Sith Policy run #50207565041](https://github.com/TrentBest/raWWar/actions/runs/50207565041) remains non-compliant. Its job log fetched all five refs but produced an empty generated branch array; use the direct inventory above for the exact names/count rather than treating the job's missing enumeration as a zero-branch result.

The [exact-head Build/Contracts run #50207564998](https://github.com/TrentBest/raWWar/actions/runs/50207564998) passed. The [CiAi exact-commit observer #50207564912](https://github.com/TrentBest/raWWar/actions/runs/50207564912) failed closed with `workflow-definition.content-mismatch`; the approved trust pin was not changed. These governance failures do not invalidate the independent build pass or the successful Pages deployment [#50207189167](https://github.com/TrentBest/raWWar/actions/runs/50207189167).

## Live branch inventory

| Branch | Compared with `development` at `2b62938c7a1fa964c2638326b9352da344e446e2` | Unique delta observed | Disposition |
|---|---:|---|---|
| `development` | Active source | Current implementation and documentation | Retain |
| `master` | Published branch | Protected publication history | Retain; do not mutate |
| `adp/rawwar-diagnostic-evidence-bridge` | 41 ahead / 617 behind; diverged | `.github/workflows/build.yml`, `.github/workflows/ciai-evidence.yml` | Retain pending workflow-contract review |
| `adp/rawwar-trusted-build-evidence` | 8 ahead / 708 behind; diverged | TRX writer/check files are byte-identical to development; Program behavior is adopted; branch build workflow is older .NET 8 | **Safe to delete candidate**; owner review required, no deletion performed |
| `integration/autonomous-development-pipeline` | 104 ahead / 1007 behind; diverged | Broad historical integration including CiAi repository contract, Pages workflow, site, domain source, docs, tests, and evidence tooling | Retain pending file-by-file reconciliation; do not merge wholesale |

The three noncanonical refs are all divergent. Their ahead counts represent unique commits, not proof that those commits should be merged. Their behind counts show that they are substantially out of date relative to current development. The trusted-build branch's unique functional changes are now confirmed present in development; the diagnostic bridge still contains unadopted dispatch-marker/actionable-failure workflow behavior, and the broad integration branch still needs full file-by-file reconciliation.

## Current exact-head evidence

At development checkpoint `2b62938c7a1fa964c2638326b9352da344e446e2`:

- [Build and Contracts #49970964793](https://github.com/TrentBest/raWWar/actions/runs/49970964793) — **PASS**.
- [Pinned Repository → FSM_COS source integration #49970964839](https://github.com/TrentBest/raWWar/actions/runs/49970964839) — **PASS**, including 616/616 raWWar contract checks.
- [Sith Policy #49970964749](https://github.com/TrentBest/raWWar/actions/runs/49970964749) — **FAIL as expected** because five refs exist instead of exactly two.
- [CiAi exact-commit observer #49970964747](https://github.com/TrentBest/raWWar/actions/runs/49970964747) — **FAIL CLOSED** on workflow-definition content mismatch. Do not weaken or replace the approved workflow trust pin to obtain a green result.

These are separate gates. A passing source build does not waive branch policy or CiAi evidence trust.

## Reconciliation procedure

For each noncanonical ref:

1. Inspect its complete unique commit/file delta against current `development`, including workflow semantics, tests, documentation, assets, and source.
2. Identify which useful changes are already present on `development`, which should be adopted through a reviewed and tested change, and which are obsolete or intentionally abandoned.
3. For adopted work, record the exact destination commit or PR and its validation evidence.
4. For obsolete work, record why it is superseded and the evidence supporting that conclusion.
5. Only then report the exact branch as **safe to delete** and notify the owner.

## Current branch dispositions

- **Safe-to-delete candidate:** `adp/rawwar-trusted-build-evidence`. Its TRX writer/check files are byte-identical to development; its Program behavior is present in the newer development harness; its build workflow is the older .NET 8 version. See the detailed comparison in [issue #19](https://github.com/TrentBest/raWWar/issues/19). Owner action is still required to delete it.
- **Retain:** `adp/rawwar-diagnostic-evidence-bridge`. It contains unadopted exact CiAi candidate dispatch/marker behavior and a `workflow_run` + controlled-failure observer accepting typed `ActionableFailure` evidence. Reconcile with current CiAi/FSM_Execution contracts before adoption or supersession.
- **Retain:** `integration/autonomous-development-pipeline`. Its broad 104-commit delta has not yet received complete file-by-file reconciliation. Do not merge wholesale or delete.

## Authority and safety

- No branch has been deleted, force-moved, merged, or retargeted by this audit.
- Do not merge the old integration branch wholesale; reconcile its unique work by file and domain.
- Do not mutate `master`, publish NuGet packages, or change release versions as part of branch cleanup.
- Pages publication remains a separate, owner-authorized and evidence-gated action.
- Keep this ledger synchronized with the live branch inventory and the exact comparison checkpoint whenever reconciliation advances.
