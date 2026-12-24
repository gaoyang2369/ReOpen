# 2026-12-24-002 • Read-only application discovery

**Objective:** derive a reviewable application list from process observations, including hidden and tray-only tools. Depends on [project initialization](2026-12-24-001-project-init.md). Proposed branch `plan/2026-12-24-002-application-discovery`, worktree `../ReOpen-002`. [Progress](../progress/2026-12-24-002-application-discovery.md).

**Deliverable:** a read-only preview of eligible, review and excluded entries, with reasons. Keep paths local to the preview. No durable app inventory, startup registration, termination, reboot or launch. Avoid shelling out to Task Manager or requiring administrator privileges.

| Test | Acceptance criterion |
| --- | --- |
| T01 | Synthetic fixtures include a tray-only utility, a portable app, a browser family, a service, an updater, a shared host and an unreadable entry. Declare expected decisions before coding. |
| T02 | The Windows source limits observation to the current user and interactive session. Access failures and disappearing processes do not abort the sample. Use test doubles for inaccessible cases. |
| T03 | A tray-only candidate survives with no main window. Repeated instances collapse by identity and equal filenames at different paths remain distinct. |
| T04 | Known services, helpers and updaters are excluded. Ambiguous hosts go to review. Every decision has a reason. No raw command line is stored or replayed. |
| T05 | Compare the preview with a known test set including a real tray app. Record expected count, misses, false positives and duplicates. No unrelated tools are opened, closed or logged. |

Done when all five tests have evidence, the controlled set has no missed eligible tools or duplicate entries, and no known helper is eligible. If the interactive desktop cannot be observed, mark T05 Blocked. Synthetic results alone do not establish tray coverage.
