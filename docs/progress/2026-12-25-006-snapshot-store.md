# 2026-12-25-006-snapshot-store · Handoff

[Plan](../plans/2026-12-25-006-snapshot-store.md) · [Shared agreement](../plans/2026-12-25-004-snapshot-planning.md) · [Map](../README.md)

**Status:** Queued. Ready for an independent session from the local planning commit.

- Branch `plan/2026-12-25-006-snapshot-store` in `../ReOpen-006-snapshot-store`.
- Own `src/ReOpen.Windows/SnapshotStorage/` and `tests/ReOpen.SnapshotStore.Checks/`, this handoff and new evidence.
- Unique temporary directory per test run, synthetic byte payloads and injected failures. Record the exact starting revision and upstream heads before implementation.

| Test | Status | Evidence | Checkpoint |
| --- | --- | --- | --- |
| T01 | Pending | No run yet | Bound and isolate |
| T02 | Pending | No run yet | Publish safely |
| T03 | Pending | No run yet | Recover conservatively |
| T04 | Pending | No run yet | Contend and clear |

**Next action.** Verify the planning commit, run the baseline and declare the first fixture outcomes. No implementation, validation, acceptance or integration has occurred.
