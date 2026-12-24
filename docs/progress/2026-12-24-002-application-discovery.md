# 2026-12-24-002 · Application discovery handoff

[Plan](../plans/2026-12-24-002-application-discovery.md) · [Batch map](../README.md)

**Status:** Queued. Wave B awaits a verified combined baseline. No implementation, live test, review or integration has been completed for this milestone.

- Branch: `plan/2026-12-24-002-application-discovery`. Proposed worktree: `../ReOpen-002`.
- Required handoffs: [observation](2026-12-24-004-windows-observation.md), [classification](2026-12-24-005-application-classification.md) and [preview](2026-12-24-006-discovery-preview.md).
- Record each reviewed SHA and the combined starting SHA here before opening the worktree. The bootstrap and documentation revisions alone cannot run integration.
- Scope: App composition, integration checks, joint verification script, this file and new integrated evidence.

| Test | Status | Evidence | Checkpoint |
| --- | --- | --- | --- |
| T01 | Pending | No run yet | End-to-end reference matrix |
| T02 | Pending | No run yet | Session and partial-capture behavior |
| T03 | Pending | No run yet | Tray survival and identity grouping |
| T04 | Pending | No run yet | Decision reasons and read-only behavior |
| T05 | Pending | No run yet | Controlled real tray comparison |

**Next action.** Wait for all three reviewed components. The coordinator must confirm the combined baseline and reserve a Windows interactive session with an already-running tray utility. Collect only aggregate counts. Keep T05 open if access is unavailable. No retained test data yet.
