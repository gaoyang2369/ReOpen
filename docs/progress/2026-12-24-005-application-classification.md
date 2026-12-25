# 2026-12-24-005-application-classification · Application identity and classification

[Plan](../plans/2026-12-24-005-application-classification.md) · [Batch map](../README.md)

**Status:** Queued. Wave A, available after the planning commit. No implementation or verification has run for this assignment.

- Base: the verified planning commit descended from `f628a4d`. Record its exact SHA when starting.
- Branch: `plan/2026-12-24-005-application-classification`. Proposed worktree: `../ReOpen-005`.
- Dependency: [planning](../plans/2026-12-24-003-discovery-planning.md) only. No sibling output required.
- Write scope: `src/ReOpen.Core/Discovery/Classification/`, `tests/ReOpen.Checks/Discovery/` and `tests/ReOpen.Checks/Program.cs`, this file and new plan-specific evidence.

| Test | Status | Evidence | Checkpoint |
| --- | --- | --- | --- |
| T01 | Pending | No run yet | Expected outcomes first |
| T02 | Pending | No run yet | Identity and grouping |
| T03 | Pending | No run yet | Conservative decisions |
| T04 | Pending | No run yet | Decision regression |

## Handoff

Implementation commit, verified revision, independent review and integration are all pending. No assets or evidence yet. Keep the worktree after completion. Record public classifier inputs and outputs, precedence rules, ambiguous cases and the exact fixture counts.

**Next action.** Start T01 by defining the matrix and its expected outputs in the portable checks. Keep the original executable entry point working.
