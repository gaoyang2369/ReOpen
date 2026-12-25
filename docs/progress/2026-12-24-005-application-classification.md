# 2026-12-24-005-application-classification · Application identity and classification

[Plan](../plans/2026-12-24-005-application-classification.md) · [Batch map](../README.md)

**Status:** Done. Integrated through [PR #3](https://github.com/gaoyang2369/ReOpen/pull/3) at `7f0c5a6`. [Main regression](../evidence/2026-12-25-005-wave-a-main-regression.md) passed.

- Base: `7e5692a43b16397dbe93aef3e636620716d66015`.
- Historical branch: `plan/2026-12-24-005-application-classification`. Worktree: `../ReOpen-005`.
- Dependency: [planning](../plans/2026-12-24-003-discovery-planning.md) only. No sibling output required.
- Write scope: `src/ReOpen.Core/Discovery/Classification/`, `tests/ReOpen.Checks/Discovery/` and `tests/ReOpen.Checks/Program.cs`, this file and new plan-specific evidence.

| Test | Status | Evidence | Checkpoint |
| --- | --- | --- | --- |
| T01 | Passed | [Baseline](../evidence/2026-12-24-006-application-classification-run-01.md) | Expected outcomes first |
| T02 | Passed | [Run 03](../evidence/2026-12-25-002-application-classification-run-03.md) | Identity and grouping |
| T03 | Passed | [Run 03](../evidence/2026-12-25-002-application-classification-run-03.md) | Conservative decisions |
| T04 | Passed | [Run 03](../evidence/2026-12-25-002-application-classification-run-03.md) | Decision regression |

## Wave A correction · 2026-12-25

At reviewed HEAD `6e0b4ff8b661510d93709109cc201edc559b316d`, all eight synthetic reserved paths were Eligible with an identity and hint. [Run 03](../evidence/2026-12-25-002-application-classification-run-03.md) reproduced the error and verified the correction.

- T02 checks the stem before the first dot in each component without regard to case. All eight paths now return Review / InvalidPath with null Identity and PathHint. All 24 numbered variants passed and all four near-matches remained eligible.
- T03 preserves the four verified exclusions and their specific reasons even on invalid paths.
- T04 runs these cases separately. The original smoke, matrix and permutations still pass.

## Handoff

The local commit containing this update records the verified revision. Keep the [baseline](../evidence/2026-12-24-006-application-classification-run-01.md), [regression evidence](../evidence/2026-12-24-009-application-classification-run-02.md) and [matrix](../../tests/ReOpen.Checks/Discovery/ClassificationChecks.cs) for review. The matrix has 17 instances in 16 rows, with four Eligible, seven Review and five Excluded. The original smoke check remains separate.

### Wave B mapping

- Pass one [ProcessFacts](../../src/ReOpen.Core/Discovery/Classification/ApplicationCandidate.cs) per observation to [ApplicationClassifier.Classify](../../src/ReOpen.Core/Discovery/Classification/ApplicationClassifier.cs). Supply a corroborated direct entry, verified role, shared-host status and elevation from the same sample. Keep absent signals null and use Unknown for no verified role. Visibility, publisher, PID and parent PID do not determine eligibility.
- Each ApplicationCandidate exposes Identity, Label, PathHint, Role, Decision, Reason and InstanceCount. Map reason codes to local display text. Count returned rows directly. Never regroup by identity alone. A verified helper can share the main binary.
- Identity uses invariant uppercase and backslashes for simple drive-qualified executable paths. Unsupported or missing paths and shared hosts have no key and remain separate. A host can retain its display path. Group known keys by role and use the ordinal-first path spelling. Different reasons within one group yield Review with ConflictingEvidence.
- Verified helpers, services, installers and updaters are excluded first. Otherwise review shared hosts, missing or invalid paths, elevation and missing entry evidence in that order. A direct entry needs explicit non-host and non-elevated signals for eligibility. Unknown risk signals require review. Eligibility grants no launch permission.

**Next action.** Use the merged component in [Plan 002](2026-12-24-002-application-discovery.md). Live tray verification remains pending.
