# Historical comparison preview · 2026-12-25

[Plan](../plans/2026-12-25-011-snapshot-comparison-preview.md) · [Progress and reviewed inputs](../progress/2026-12-25-011-snapshot-comparison-preview.md) · [Checks](../../tests/ReOpen.SnapshotPreview.Checks/Program.cs)

Windows 11 build 26100, PowerShell 7.7.0, stable SDK 10.0.405. Tested clean main `eed997edbb38dc598c7699299e6c8253eeeacb7c` and that base plus the 011 working changes in this commit. Verified each of the six reviewed heads with `git merge-base --is-ancestor`. Used an existing SDK on the process PATH, offline NuGet.Config, private worktree CLI home, packages, HTTP cache and TEMP/TMP under ignored build output. Disabled telemetry, workload update checks, certificate generation, compiler sharing and MSBuild node reuse.

## T01

Expected one row per saved identity after reopening the store. The six-instance fixture produced five groups, two omissions and three saved identities (two Review and one Eligible). Recreated the unshown WPF host an hour later on the fixture clock. Startup read the list without sampling. Compare now built a fresh catalog and scan, retained both same-name tools separately and assessed only the two absent identities. The tray app matched despite changed case, instance count and process ID. The two local times, counts and bound fields matched. The saved bytes stayed unchanged. Show saved returned to historical decisions without another sample. Passed.

| Scenario | Saved | Running | Missing with synthetic proof | Review | Unavailable |
| --- | ---: | ---: | ---: | ---: | ---: |
| Reopened with one shortcut-only target | 3 | 1 | 1 | 1 | 0 |
| Removed shortcut and independently reported a missing file | 3 | 1 | 0 | 1 | 1 |
| Two expired assessments | 3 | 1 | 0 | 2 | 0 |
| One formerly absent tool returned | 3 | 2 | 1 | 0 | 0 |
| Two review-only tray tools after restart | 2 | 1 | 0 | 1 | 0 |

Absence describes the scan separately. In the first case two were absent and only one had synthetic proof. No action was dispatched.

## T02

Expected stale results to disappear and insufficient evidence to stay uncertain. One catalog build per capture. A denied catalog preserved readable history and returned one running and two Review. Partial catalog diagnostics were independent of scan quality. Incomplete history, partial observation and an unidentified process each preserved one running and held two for review. A failed scan held all three. No assessments ran on the partial, unidentified or failed process samples. Mismatched proof, denied assessment, expired evidence and a removed shortcut produced no simulation. A new Applications refresh removed the comparison.

A blocked scan admitted one request despite a duplicate click. Switching lists and switching away and back both discarded the completion. A thrown capture left saved rows and retry available. A changed primary invalidated the result, then the backup supported a new comparison. Damaging both copies left no stale rows. A separate concurrent commit of identical content changed the revision, discarded the result and stopped opt-in recording. Passed.

## T03

Expected all old and new checks to run and failures to propagate. The clean pre-change verifier passed 95 Markdown files, 24 plan pairs, project boundaries, Release with zero warnings or errors and eight suites. The first new build flagged CS8602 in the post-scan revision check. An explicit null guard resolved it. The standalone restore and Release suite passed. With a 500 × 480 DIP minimum and frame allowance, the unshown tab control retained a scrolling list viewport of 87.2 DIP after reopening and 69.4 DIP on backup. First, last and first rows showed label, path, status and reason with no action button or horizontal scrolling.

For the negative control, copied tracked and nonignored source files into a fresh private directory, excluding build output. In that copy alone changed the startup expectation from zero builds to one and ran `pwsh -NoProfile -File .\eng\verify.ps1` with separate temporary files and caches. Observed the deliberate assertion, then `SnapshotPreview checks failed` and exit 1. The owning suite retained the zero-build expectation.

The final standalone and combined runs exited 0. Both verifier modes passed 96 Markdown files, relative links and 24 plan pairs. Project boundaries and Release passed with zero warnings or errors. All eleven suites passed (Core, Windows, Preview, Discovery, Snapshot, SnapshotStore, History, Recording, Entry, Comparison and SnapshotPreview). This included 79 validator cases, 20 storage races, two catalog scans with 100 queries each and 128 comparison permutations twice. T03 passed.

## T04

Expected both uncertain tray-style tools to remain selectable after a second host opened the same temporary store. Saved two synthetic tools with no direct entries, closed the host and opened another. Both saved rows showed Review before refresh, with one total sample so far. A fresh scan found one running. The other remained visible as absent with no independent verification. Passed.

No opt-in desktop comparison took place. The previously unmatched label remains unverified. All inventories and assessments were synthetic. The new host checks injected a catalog and process source. The separate Entry suite covers shortcut parsing with fixtures. No live menu or inventory, user application launch, reboot, startup registration, real target attestation or interactive desktop validation.

## Commands

Run the first command on the clean baseline, then the final four on the working changes.

```powershell
.\eng\verify.ps1
dotnet restore tests/ReOpen.SnapshotPreview.Checks/ReOpen.SnapshotPreview.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.SnapshotPreview.Checks/ReOpen.SnapshotPreview.Checks.csproj -c Release --no-restore
.\eng\verify.ps1 -DocsOnly
.\eng\verify.ps1
```
