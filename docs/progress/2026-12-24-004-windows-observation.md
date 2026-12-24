# 2026-12-24-004-windows-observation · Windows process observation

[Plan](../plans/2026-12-24-004-windows-observation.md) · [Batch map](../README.md)

**Status:** Queued. Wave A, available after the planning commit. No implementation or verification has run for this assignment.

- Base: the verified planning commit descended from `f628a4d`. Record its exact SHA when starting.
- Branch: `plan/2026-12-24-004-windows-observation`. Proposed worktree: `../ReOpen-004`.
- Dependency: [planning](../plans/2026-12-24-003-discovery-planning.md) only. No sibling output required.
- Write scope: `src/ReOpen.Windows/Discovery/` and `tests/ReOpen.Windows.Checks/`, this file and new plan-specific evidence.

| Test | Status | Evidence | Checkpoint |
| --- | --- | --- | --- |
| T01 | Pending | No run yet | Scope and ownership |
| T02 | Pending | No run yet | Races and partial reads |
| T03 | Pending | No run yet | Tray visibility and signals |
| T04 | Pending | No run yet | Read-only adapter checks |

## Handoff

Implementation commit, verified revision, independent review and integration are all pending. No assets or evidence yet. Keep the worktree after completion. Explain signal sources, scope checks and unknown values. Reserve live tray claims for integrated testing.

**Next action.** Start T01 with an injectable ownership/session fixture. Capture an expected inclusion table before writing the OS adapter.
