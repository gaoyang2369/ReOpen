# Application classification · Run 03 · Wave A review correction

[Plan](../plans/2026-12-24-005-application-classification.md) · [Progress](../progress/2026-12-24-005-application-classification.md) · [Original matrix](2026-12-24-009-application-classification-run-02.md)

2026-12-25 · Windows · PowerShell 7.7.0 · .NET SDK 10.0.405 · offline restore

## T02 and T03 · Reproduction

The reviewed HEAD `6e0b4ff8b661510d93709109cc201edc559b316d` was clean and had parent `7e5692a43b16397dbe93aef3e636620716d66015`. Wave A reports 012 and 013 dated 2026-12-24 identified the device-name cases. The original verification passed with 25 Markdown files, six plan pairs, zero build warnings or errors and the original smoke, matrix and order checks.

In a fresh PowerShell session after verification, use `Add-Type -Path ./src/ReOpen.Core/bin/Release/net10.0/ReOpen.Core.dll`. Classify each synthetic observation separately with HasDirectEntry true, IsSharedHost false, IsElevated false, Role Unknown and no publisher or visibility evidence. Inspect Decision, Reason, Identity and PathHint. No synthetic path is passed to the filesystem.

- Under `C:\Synthetic\`, the five leaves were `NUL.exe`, `aux.EXE`, `COM1.exe`, `CON.txt.exe` and `prn.exe`. The other three paths were `C:\AUX\Desk.exe`, `C:\COM1\Desk.exe` and `C:\LPT¹\Desk.exe`.
- Expected Review / InvalidPath with null identity and hint for all eight under the [Microsoft naming conventions](https://learn.microsoft.com/en-us/windows/win32/fileio/naming-a-file#naming-conventions). Observed eight Eligible / DirectEntry rows, each with both fields populated. The prior checks missed all eight errors.
- The controls `CONSOLE.exe`, `auxiliary.exe`, `COM10.exe` and `NULL.exe` under the same synthetic directory were expected and observed Eligible / DirectEntry with both fields populated.

## T04 · Regression and results

Added [CheckDeviceNames](../../tests/ReOpen.Checks/Discovery/ClassificationChecks.cs) separately from the original matrix. Against the unchanged classifier the new suite compiled, then failed at the first reserved leaf with Eligible / DirectEntry instead of Review / InvalidPath (exit -532462766). The independent probe above covered all eight before the fix.

From the worktree root with the SDK on the session PATH, run the baseline script first. For the failing check, build and run after adding only the tests. After the correction run the full script and the DLL again.

```powershell
$env:DOTNET_CLI_HOME = Join-Path $PWD '.artifacts/cli'
$env:NUGET_PACKAGES = Join-Path $PWD '.artifacts/packages'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_GENERATE_ASPNET_CERTIFICATE = 'false'
.\eng\verify.ps1
dotnet build tests/ReOpen.Checks/ReOpen.Checks.csproj -c Release --no-restore --nologo
dotnet tests/ReOpen.Checks/bin/Release/net10.0/ReOpen.Checks.dll
.\eng\verify.ps1
dotnet tests/ReOpen.Checks/bin/Release/net10.0/ReOpen.Checks.dll
```

Tested the changes over the reviewed HEAD. Git blob IDs for the [classifier](../../src/ReOpen.Core/Discovery/Classification/ApplicationClassifier.cs) and [checks](../../tests/ReOpen.Checks/Discovery/ClassificationChecks.cs) were `821bcd4656efbedb0258e14b69fde2d278fc0e56` and `d229a0e7cdb349df6cc2ba3b967ba923a7c82b32` respectively.

| Test | Expected after correction | Observed |
| --- | --- | --- |
| T02 | Reject the eight reserved components without retaining identity or display path. Preserve the four controls. | The repeated probe and assertions agreed. All eight returned Review / InvalidPath with null fields. All four controls retained their exact labels, keys and hints with Eligible / DirectEntry. |
| T02 | Check both device families for digits 1 through 9 and superscripts ¹, ² and ³. | All 24 mixed-case cases passed, including COM directories with an extension and LPT leaves. Each gave one Review / InvalidPath row with no key or hint. |
| T03 | Verified roles take precedence even with an invalid directory. | Helper, service, installer and updater each stayed Excluded with the matching verified reason and null fields. |
| T04 | Preserve T01 smoke coverage, matrix counts and order independence. | Original smoke, 17 instances in 16 rows (4 eligible, 7 review, 5 excluded), reverse order, seeded shuffle and independent signals all passed. |

**Passed locally.** Both final commands exited 0. Verification covered 26 Markdown files, six plan pairs and the four-project Release build with zero warnings and errors. No unexpected failures after correction.

Only synthetic strings were tested on Windows. This lexical check does not establish file existence, device resolution, alias equivalence or launch safety. No real device, application, live process inventory, second OS or integrated workflow was tested. Independent re-review remains pending.
