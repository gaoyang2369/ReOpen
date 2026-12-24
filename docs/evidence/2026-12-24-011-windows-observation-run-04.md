# Windows observation · Run 04 · Repeat and comparison

[Plan](../plans/2026-12-24-004-windows-observation.md) · [Progress](../progress/2026-12-24-004-windows-observation.md)

2026-12-24. Windows 11 build 26100, PowerShell 7.7.0, Git 2.51.1.windows.1, .NET SDK 10.0.405 on process PATH. Dedicated branch based on `7e5692a43b16397dbe93aef3e636620716d66015`. Tested the code and fixture files in the containing commit. Git blob prefixes for WindowsProcessSource, WindowsProcessReader, FixtureReader, Program and the check project are `7951674`, `d71cb76`, `616cd48`, `1d3d888` and `6e61985`, respectively.

Used the [run 03](2026-12-24-010-windows-observation-run-03.md) environment, local synthetic data and offline restore without any intervening source or fixture edits. In the same shell, captured each invocation's output as lines and checked both exit codes. Reproduction for the comparison after restore follows.

```powershell
$first = dotnet run --project tests/ReOpen.Windows.Checks/ReOpen.Windows.Checks.csproj -c Release --no-restore
if ($LASTEXITCODE) { exit $LASTEXITCODE }
$second = dotnet run --project tests/ReOpen.Windows.Checks/ReOpen.Windows.Checks.csproj -c Release --no-restore
if ($LASTEXITCODE) { exit $LASTEXITCODE }
if ($first.Count -ne 4 -or ($first -join "`n") -cne ($second -join "`n")) { throw 'Unexpected or different output' }
```

| Test | Expected from run 03 | Observed on repeat |
| --- | --- | --- |
| T01 | One of 11 retained and five invalid callers rejected | Passed. Same counts and scope checks. |
| T02 | Six of nine, one parent, one null path and all status transitions | Passed. Same observations, complete empty, partial, failed and retry results. |
| T03 | All three visible, hidden and never-visible cases retained | Passed. Same entry, role, elevation and missing evidence assertions. |
| T04 | Three identical projected rows, two samples, zero open fixture handles | Passed. Both exits zero. Four aggregate output lines matched case-sensitively. |

No failures. Scope is the standalone Windows adapter with controlled inputs. Neither run invoked the live collector. Native access, real tray coverage and integrated presentation remain for controlled review in [Wave B](../plans/2026-12-24-002-application-discovery.md). No classification, launch or recovery claim.
