# 2026-12-24-006-discovery-preview · Read-only discovery preview

[Plan](../plans/2026-12-24-006-discovery-preview.md) · [Batch map](../README.md)

**Status:** Queued. Wave A, available after the planning commit. No implementation or verification has run for this assignment.

- Base: the verified planning commit descended from `f628a4d`. Record its exact SHA when starting.
- Branch: `plan/2026-12-24-006-discovery-preview`. Proposed worktree: `../ReOpen-006`.
- Dependency: [planning](../plans/2026-12-24-003-discovery-planning.md) only. No sibling output required.
- Write scope: `src/ReOpen.App/Preview/` and `tests/ReOpen.Preview.Checks/`, this file and new plan-specific evidence.

| Test | Status | Evidence | Checkpoint |
| --- | --- | --- | --- |
| T01 | Pending | No run yet | Recognition and counts |
| T02 | Pending | No run yet | Read-only states |
| T03 | Pending | No run yet | WPF binding |
| T04 | Pending | No run yet | Isolation and handoff |

## Handoff

Implementation commit, verified revision, independent review and integration are all pending. No assets or evidence yet. Keep the worktree after completion. Document the view input, refresh event, safe presentation states and any interactive checks still outstanding.

**Next action.** Start T01 with synthetic display rows. Define visible counts and how to distinguish two tools with the same name.
