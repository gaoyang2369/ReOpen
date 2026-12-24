# Windows observation · Run 02 · First fixture pass

[Plan](../plans/2026-12-24-004-windows-observation.md) · [Progress](../progress/2026-12-24-004-windows-observation.md)

2026-12-24. Windows 11 build 26100, PowerShell 7.7.0, Git 2.51.1.windows.1, .NET SDK 10.0.405 on process PATH. Dedicated branch based on `7e5692a43b16397dbe93aef3e636620716d66015`. Working tree Git blob prefixes before extra interop checks, in order for WindowsProcessSource, WindowsProcessReader, FixtureReader, Program and the check project: `c65aa73`, `b026903`, `616cd48`, `ebfd0fd`, `6e61985`.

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

All commands exited zero. Repository verification passed 24 Markdown files, six plan pairs, solution boundaries, offline restore, four Release builds (zero warnings and errors) and the original contract check. The separate package-free project restored and ran once.

| Test | Expected with local synthetic fixtures | Observed |
| --- | --- | --- |
| T01 | Only one verified tool among 11, no reads for invalid callers | Passed. One path read, one partial row. Five invalid callers failed before enumeration. |
| T02 | Six of nine retained, one valid parent, one denied path | Passed. Vanished, exited and replaced processes absent. Missing, newer and equal-time parent links absent. Verified denied path null. Complete empty, partial empty, failed and successful retry distinct. |
| T03 | All three visibility cases, only matching evidence forwarded | Passed. Identical visible and hidden rows. Never-visible tool retained. Missing and mismatched metadata produced no hints. Role and unknown elevation checks passed. |
| T04 | Three identical observations, one snapshot per call | Passed within this run. Two calls, two snapshots, zero open fixture handles. Independent repeat still pending. |

Inspection found only snapshot, session, process, token, timing, image query, nonblocking exit check and handle disposal operations in the native path. No window, launch, termination, registration or persistence operations. Output contained aggregate results only. No failures. No native sampling or real tray comparison. Repeat after adding synthetic checks of group interpretation and interop layout.
