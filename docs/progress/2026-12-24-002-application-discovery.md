# 2026-12-24-002 · Application discovery handoff

[Plan](../plans/2026-12-24-002-application-discovery.md) · [Batch map](../README.md)

**Status:** Queued. Released for one Wave B session. Implementation and T01 through T05 are pending.

- Branch: `plan/2026-12-24-002-application-discovery`. Proposed worktree: `../ReOpen-002`.
- Required handoffs: [observation](2026-12-24-004-windows-observation.md), [classification](2026-12-24-005-application-classification.md) and [preview](2026-12-24-006-discovery-preview.md).
- Reviewed components: 004 `2a87558`, 005 `5239188`, 006 `7e7ece9`. [Combined baseline](../evidence/2026-12-25-005-wave-a-main-regression.md): `2ae054e933720c5d605bf037f6c553cec5064299`.
- Use the verified main descendant containing this handoff. Record its exact SHA before implementation.
- Scope: App composition, integration checks, joint verification script, this file and new integrated evidence.

| Test | Status | Evidence | Checkpoint |
| --- | --- | --- | --- |
| T01 | Pending | No run yet | End-to-end reference matrix |
| T02 | Pending | No run yet | Session and partial-capture behavior |
| T03 | Pending | No run yet | Tray survival and identity grouping |
| T04 | Pending | No run yet | Decision reasons and read-only behavior |
| T05 | Pending | No run yet | Controlled real tray comparison |

**Next action.** Start T01 with a synthetic reference matrix. Use named mappings and verify the minimum usable window size. Reserve an approved interactive session with an already-running tray utility for T05. Keep T05 blocked if unavailable.
