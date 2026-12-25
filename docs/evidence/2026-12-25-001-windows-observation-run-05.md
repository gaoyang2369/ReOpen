# Windows observation · Run 05 · Wave A resolver correction

[Plan](../plans/2026-12-24-004-windows-observation.md) · [Progress](../progress/2026-12-24-004-windows-observation.md)

2026-12-25. Reviewed HEAD `42fb931b6b8f4cfc193400a6f12cb483e9592335` on base `7e5692a43b16397dbe93aef3e636620716d66015`. Windows 11 x64 build 26100, PowerShell 7.7.0, Git 2.51.1.windows.1, .NET SDK 10.0.405.

## Reproduction before the fix

The clean reviewed revision passed repository verification (27 Markdown files, six pairs, four Release projects and the Core smoke check) and offline restore. The original Windows suite passed alongside a temporary two-row probe in the check runner. The adapter blob remained `7951674`. The temporary runner blob prefix was `f792d64`.

Use the two same-owner, same-session fixtures in [CheckResolverFailures](../../tests/ReOpen.Windows.Checks/Program.cs). The first has known elevation and a verified older parent, the second has a distinct path and valid entry evidence. On the reviewed adapter, throw the indicated exception on the first lookup only, otherwise return matching evidence. Call `CaptureDetailed()` once per case and catch the injected instance in the probe to count lookups and outstanding handles.

| First lookup | Expected | Observed at the reviewed HEAD |
| --- | --- | --- |
| COMException | Partial, both rows, no hints from the failing source | **Failed.** Exception escaped after one lookup. The caller received no result. |
| IOException | Partial, both rows | Passed. Two lookups and two rows. |
| ArgumentException | Propagate a provider contract error | Escaped after one lookup. This behavior is now explicit. |

Each probe used one snapshot and left zero open fixture handles. The probe caught the exception deliberately, so its process exit code was zero despite the COM failure.

## Correction and verification

The containing commit's [source](../../src/ReOpen.Windows/Discovery/WindowsProcessSource.cs) and [runner](../../tests/ReOpen.Windows.Checks/Program.cs) have Git blob prefixes `3ee2fea` and `20e8112`. The permanent checks replace the probe. Only the optional lookup handles COMException and InvalidDataException in addition to the existing read failures. Return null for absent evidence. Use InvalidDataException for malformed metadata. ArgumentException indicates incorrect use of the provider contract.

Use the SDK on process PATH with the following worktree-local settings. The baseline and probe used the same verification, restore and run commands before the fix. The comparison below applies to the corrected revision.

```powershell
$env:DOTNET_CLI_HOME = Join-Path $PWD '.artifacts/cli'
$env:NUGET_PACKAGES = Join-Path $PWD '.artifacts/packages'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_GENERATE_ASPNET_CERTIFICATE = 'false'
$env:DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE = 'true'
.\eng\verify.ps1
dotnet restore tests/ReOpen.Windows.Checks/ReOpen.Windows.Checks.csproj --configfile NuGet.Config
$first = dotnet run --project tests/ReOpen.Windows.Checks/ReOpen.Windows.Checks.csproj -c Release --no-restore
if ($LASTEXITCODE) { exit $LASTEXITCODE }
$second = dotnet run --project tests/ReOpen.Windows.Checks/ReOpen.Windows.Checks.csproj -c Release --no-restore
if ($LASTEXITCODE) { exit $LASTEXITCODE }
if ($first.Count -ne 5 -or ($first -join "`n") -cne ($second -join "`n")) { throw 'Unexpected or different output' }
```

All four commands exited zero. Verification passed 28 Markdown files, six plan pairs, project boundaries, offline restore, four Release projects with zero warnings and errors, and the original Core check.

| Test | Expected | Observed on both passes |
| --- | --- | --- |
| T01 | Preserve scope and caller validation | One of 11 retained, five invalid callers blocked. |
| T02 | Preserve the healthy row and verified observations during a recoverable fault, then recover on refresh | COMException, IOException and InvalidDataException each returned two rows with Partial. All three retries on the same respective source returned Complete with both rows. Original race matrix still retained six of nine, one parent and one null path. |
| T03 | Lose only the failed provider's hints. Preserve explicit error propagation. | All four hints on the first row were null. Paths, parent, elevation and the second row's hints matched exactly. Retry restored the first row's hints. ArgumentException, OperationCanceledException and InvalidOperationException propagated by reference. Three visibility cases passed. |
| T04 | Match ordinary and detailed projections, one sample per call, release all handles | Each recoverable case made three calls, three snapshots and six lookups. Both projected observations matched. Zero outstanding handles after every call including propagation. Five aggregate lines matched case-sensitively. |

**Verdict.** Developer regression passed. Independent Wave A re-review remains pending. Synthetic fixtures only. No native process enumeration, real COM provider, live tray comparison, joint regression or integration was run in this correction.
