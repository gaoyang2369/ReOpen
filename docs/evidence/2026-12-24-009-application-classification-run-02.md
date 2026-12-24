# Application classification · Run 02

[Plan](../plans/2026-12-24-005-application-classification.md) · [Progress](../progress/2026-12-24-005-application-classification.md) · [Baseline](./2026-12-24-006-application-classification-run-01.md)

2026-12-24 · Windows · PowerShell 7.7.0 · Git 2.51.1.windows.1 · .NET SDK 10.0.405

Tested the working changes on `7e5692a43b16397dbe93aef3e636620716d66015` in `../ReOpen-005`. Source revisions below are Git blob IDs from `git hash-object` before staging. The containing commit records the complete change.

| File | Revision |
| --- | --- |
| [Candidate and facts](../../src/ReOpen.Core/Discovery/Classification/ApplicationCandidate.cs) | `8c8af4a70953eca9a053bb8501bbfdc349e287e3` |
| [Classifier](../../src/ReOpen.Core/Discovery/Classification/ApplicationClassifier.cs) | `f5389dea6448e71fcd3e69a821f7f3f726932352` |
| [Matrix v1](../../tests/ReOpen.Checks/Discovery/ClassificationChecks.cs) | `ec9d84b7a1598bd8d16881021cde6173425d6028` |
| [Runner](../../tests/ReOpen.Checks/Program.cs) | `5fb41a3819bdfc16b78316f21391481517ca361b` |

## T01 to T03 · Synthetic results

T01 retained the original three-observation smoke test. The matrix blob was recorded before either new Core file existed. The console check compares complete records with multiplicity, including the label, path hint, identity, role, decision, reason and instance count.

| Synthetic inputs | Expected identity and grouping | Expected decision and reason | Observed |
| --- | --- | --- | --- |
| Hidden tray tool | One full path | Eligible, DirectEntry | Exact match, 1 row |
| Two portable tools with the same filename | Two distinct full paths | Eligible, DirectEntry | Exact match, 2 rows |
| Browser pair with different IDs, case and separators | One full path, two instances | Eligible, DirectEntry | Exact match, 1 row |
| Same-binary helper and separate child | Two helper groups outside the direct group | Excluded, VerifiedHelper | Exact match, 2 rows |
| Service, updater and installer with entry evidence | Three separate paths and verified roles | Excluded, VerifiedService, VerifiedUpdater and VerifiedInstaller respectively | Exact match, 3 rows |
| Shared host twice | Null keys, separate rows with local hints | Review, SharedHost | Exact match, 2 rows |
| Two unreadable paths and one relative path | Null keys and hints, three independent instances | Review, MissingPath twice and InvalidPath once | Exact match, 3 rows |
| Elevated tool and uncorroborated tool | Two distinct paths | Review, Elevated and UnverifiedEntry respectively | Exact match, 2 rows |

**T02 passed.** Expected and observed 17 instances in 16 rows. Empty input returned zero rows. Reversal and seed-42 shuffling preserved the full ordered result. Changing only PID and casing kept one identity. Seven additional malformed, non-local or command-like inputs each returned InvalidPath with no key.

**T03 passed.** Expected and observed four Eligible, seven Review and five Excluded rows. Zero eligible helpers. The same publisher appeared on direct and system entries. Visible, hidden and unknown visibility gave identical direct decisions. Missing or false entry evidence gave UnverifiedEntry. Unknown elevation or host status on a direct entry gave IncompleteEvidence. An elevated helper and a pathless service stayed excluded. A mixed elevated and ordinary pair produced one Review row with ConflictingEvidence in both orders.

## T04 · Regression

From the worktree root, use the offline configuration and .NET 10 on the session PATH. The baseline restored the projects. The focused build and both positive checks around the negative control exited zero.

```powershell
$env:DOTNET_CLI_HOME = Join-Path $PWD '.artifacts/cli'
$env:NUGET_PACKAGES = Join-Path $PWD '.artifacts/packages'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_GENERATE_ASPNET_CERTIFICATE = 'false'
dotnet build tests/ReOpen.Checks/ReOpen.Checks.csproj -c Release --no-restore --nologo
dotnet tests/ReOpen.Checks/bin/Release/net10.0/ReOpen.Checks.dll
.\eng\verify.ps1
dotnet tests/ReOpen.Checks/bin/Release/net10.0/ReOpen.Checks.dll
```

For the negative control, temporarily change only the tray decision in `Expected` from Eligible to Review and repeat the focused build and check. Expected a nonzero result. The smoke test passed, then the record assertion failed with `Missing exact candidate` for the tray row and exit code -532462766. Restored the original bytes, checked the matrix blob ID and rebuilt. All checks passed again.

**T04 passed.** The full script and the separate DLL command both exited 0. Verification covered 25 Markdown files, six plan pairs, project boundaries and all four Release projects with zero warnings and errors. Both invocations passed the original smoke check, the exact matrix and the ordering and signal checks. No unexpected failures.

## Limits

Only synthetic .NET inputs ran on Windows. No second operating system, live process source, actual tray detection, UI, cross-branch mapping, persistence, startup or recovery was tested. Path comparison is lexical and cannot establish file existence, alias equivalence or launch safety. Independent review and integrated testing remain pending.
