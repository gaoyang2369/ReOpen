# Wave B integration

[Progress](../progress/2026-12-25-003-wave-b-integration.md) · [Discovery](2026-12-24-002-application-discovery.md) · [Review](2026-12-25-002-wave-b-review.md)

Verify the authorized implementation and review merges from the primary checkout. Use `plan/2026-12-25-003-wave-b-integration` for documentation only. Keep test harnesses outside the tracked tree. Do not extend the approved desktop scope.

| Test | Action | Acceptance |
| --- | --- | --- |
| T01 | Verify the remote PRs, merged parents, diff and local fast-forward. | Both reviewed revisions are present with the expected blobs. |
| T02 | Run the complete offline verification and synthetic host checks on fetched main. | The reviewed matrix and failure controls remain reproducible. |
| T03 | Reconcile the discovery handoffs and preserve the scope limit. | Link the tested commit, retain the original and revised live counts, and identify untested behavior. |

On failure retain the worktrees, withhold cleanup and investigate the changed paths. A rollback requires a reviewed revert.
