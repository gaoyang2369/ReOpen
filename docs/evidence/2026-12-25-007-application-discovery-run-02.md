# Application discovery · 2026-12-25 · Run 02

[Plan](../plans/2026-12-24-002-application-discovery.md) · [Progress](../progress/2026-12-24-002-application-discovery.md) · [Initial results and build commands](2026-12-25-006-application-discovery-run-01.md)

## T05 · Controlled tray repeat

**Passed for the revised set.** On 2026-12-25 the user requested checking only the two matched tools after the initial three-tool comparison. Both were reported as tray-only. The third tool remains outside this verdict. The same Release host and environment as Run 01 were used, based on `78622264eef2b3027942d3621f4e54c3e4b458f9` plus the implementation in the commit adding this report.

Loaded the production MainWindow in a standard-user PowerShell 7 STA using WPF 11. The window was displayed without activation. One setup pass fixed the approved pair of distinct labels in memory before either measured refresh. For each trial, manually invoked the Refresh button through its WPF automation peer, waited for completion and checked the selected, rendered list items, decisions, paths, reasons and summary. Only the test window was closed. No screenshot, shortcut lookup or inventory export was used.

Expected both tools once per refresh with zero missed tools, false eligible helpers or duplicate rows. The Eligible summary was zero, so no helper was eligible. Counts refer to matched tool groups. Multiple instances within a group are allowed.

| Refresh | Expected | Observed | Missed | False eligible | Duplicates | Review only |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | 2 | 2 | 0 | 0 | 0 | 2 |
| 2 | 2 | 2 | 0 | 0 | 0 | 2 |

This checks visibility of a known pair on one desktop. It cannot establish recall for arbitrary applications, verify the standalone executable startup path or demonstrate recovery. The live source has no trusted entry resolver. Both tools remained visible for review.
