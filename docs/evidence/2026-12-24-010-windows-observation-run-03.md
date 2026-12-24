# Windows observation · Run 03 · Expanded synthetic checks

[Plan](../plans/2026-12-24-004-windows-observation.md) · [Progress](../progress/2026-12-24-004-windows-observation.md)

2026-12-24. Windows 11 build 26100, PowerShell 7.7.0, Git 2.51.1.windows.1, .NET SDK 10.0.405 on process PATH. Dedicated branch based on `7e5692a43b16397dbe93aef3e636620716d66015`. Tested the code and fixture files in the containing commit. Git blob prefixes for WindowsProcessSource, WindowsProcessReader, FixtureReader, Program and the check project are `7951674`, `d71cb76`, `616cd48`, `1d3d888` and `6e61985`, respectively.

```powershell
$env:DOTNET_CLI_HOME = Join-Path $PWD '.artifacts/cli'
$env:NUGET_PACKAGES = Join-Path $PWD '.artifacts/packages'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_GENERATE_ASPNET_CERTIFICATE = 'false'
.\eng\verify.ps1
dotnet restore tests/ReOpen.Windows.Checks/ReOpen.Windows.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Windows.Checks/ReOpen.Windows.Checks.csproj -c Release --no-restore
```

All commands exited zero. Repository verification passed 25 Markdown files, six pairs, reference boundaries, offline restore, Release builds with zero warnings and errors, and the original synthetic check. Standalone restore succeeded. This run adds checks of token groups, a failing metadata source and the native structure layout to the [first pass](2026-12-24-008-windows-observation-run-02.md).

| Test | Expected | Actual |
| --- | --- | --- |
| T01 | Only a same-user interactive process reaches the path reader. Reject self, foreign owner/session, token session mismatch, zero or unknown session, noninteractive, service, missing or inaccessible owner. | Passed. One path read and one accepted row of 11. Five invalid callers blocked before sampling. Synthetic groups accepted interactive membership alone and rejected a service logon, a service-specific SID and no groups. |
| T02 | Preserve six rows including a null path and an intact sibling. Suppress a reused, missing or equal-time parent. | Passed. Six of nine, one earlier parent resolved even when enumerated later. Lookup failure, late exit and post-cutoff replacement dropped. Complete empty, partial empty, failed and retry all matched. Resolver I/O failure retained the known path and marked the result partial. |
| T03 | Three visibility cases survive. Transfer matching target metadata only. | Passed. Visible and hidden results identical. Never-visible tool retained. Case-insensitive match accepted. Missing or conflicting target produced no positive hint. Separate role flags passed through. Unknown elevation remained null. |
| T04 | One sample per method, identical projection and released handles. Validate the native layout. | Passed. Two calls, two snapshots, three matching observations, zero outstanding handles. The x64 structure check passed. Review found no window API, command line, process mutation, disk write, registration, launch or private diagnostic output in the production reader. |

No failed assertions. Only the injected reader ran. Synthetic SIDs and structure size checks do not verify native token access, desktop coverage or actual tray behavior. The [repeat](2026-12-24-011-windows-observation-run-04.md) completes the comparison.
