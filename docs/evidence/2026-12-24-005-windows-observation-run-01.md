# Windows observation · Run 01 · Baseline

[Plan](../plans/2026-12-24-004-windows-observation.md) · [Progress](../progress/2026-12-24-004-windows-observation.md)

2026-12-24. Windows 11 build 26100, PowerShell 7.7.0, Git 2.51.1.windows.1, .NET SDK 10.0.405. Clean planning commit `7e5692a43b16397dbe93aef3e636620716d66015` on the dedicated plan branch. SDK on process PATH, CLI home and packages under the worktree's ignored `.artifacts` directory.

`git merge-base --is-ancestor 7e5692a43b16397dbe93aef3e636620716d66015 HEAD` and `.\eng\verify.ps1` exited zero as expected. 23 Markdown files, six plan pairs, solution boundaries, offline restore, four Release projects and the synthetic Core check passed with zero warnings or errors. Clean status after verification. The Windows project has no collector or dedicated suite at this revision. T01 through T04 remain untested.

## Expected synthetic results declared before implementation

| Test | Input | Required output |
| --- | --- | --- |
| T01 | One same-user interactive tool, another user, another session, session zero, self, service and unknown owner | Only the tool survives. Unknown ownership makes the read partial. |
| T02 | Vanished process, reused parent, denied path, healthy sibling | No stale edge. Retain verified rows including a null path. Distinguish complete empty, partial and failed samples. |
| T03 | Visible, hidden and never-visible tools with matching, missing or conflicting metadata | All remain. Only a matching, corroborated entry can yield a positive entry signal. |
| T04 | Same fixture through both public methods, repeat the suite | Identical observations and one sample per call, aggregate output only. Inspect for side effects and rerun repository checks. |

No live sample or application interaction. Next, implement and run the isolated Windows checks.
