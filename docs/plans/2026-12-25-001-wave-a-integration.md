# Wave A integration

[Progress](../progress/2026-12-25-001-wave-a-integration.md) · [Independent review](2026-12-24-007-wave-a-review.md)

Record the authorized integration of the planning, component and review revisions. Use the primary checkout on `plan/2026-12-25-001-wave-a-integration` for documentation only. Preserve historical evidence and keep the reproduction kit outside the repository. Do not implement the [host milestone](2026-12-24-002-application-discovery.md) here.

| Test | Action | Acceptance |
| --- | --- | --- |
| T01 | Verify each merged PR against the reviewed revisions. | The main history contains every head, with matching parents and changed blobs. |
| T02 | Test a fresh archive of the fetched main commit. | Verify all file hashes, build and repeat all focused checks and the synthetic cross-layer harness. |
| T03 | Decide readiness for Wave B. | Identify the verified base, preserved evidence, limits and live desktop requirements. |

If a revision differs or regression fails, retain the worktrees and withhold Wave B pending review. Any rollback goes through a reviewed revert.
