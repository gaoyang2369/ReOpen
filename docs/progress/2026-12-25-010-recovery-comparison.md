# 2026-12-25-010-recovery-comparison · Handoff

[Plan](../plans/2026-12-25-010-recovery-comparison.md) · [Shared agreement](../plans/2026-12-25-004-snapshot-planning.md) · [Map](../README.md)

**Status:** Queued. Prerequisites passed the [main regression](../evidence/2026-12-25-020-wave-c-main-regression.md).

- Branch `plan/2026-12-25-010-recovery-comparison` in `../ReOpen-010-recovery-comparison`.
- Own `src/ReOpen.Core/Recovery/` and `tests/ReOpen.Comparison.Checks/`, this handoff and new evidence.
- In-memory history, current candidates, synthetic target checks and fake sink. Record the exact starting revision and upstream heads before implementation.

| Test | Status | Evidence | Checkpoint |
| --- | --- | --- | --- |
| T01 | Pending | No run yet | Compare identities |
| T02 | Pending | No run yet | Revalidate evidence |
| T03 | Pending | No run yet | Fail closed on uncertain samples |
| T04 | Pending | No run yet | Prove determinism |

**Next action.** Use the coordinator-issued final main commit and a dedicated worktree. Run independently of 009. Record the exact base and baseline before implementation.
