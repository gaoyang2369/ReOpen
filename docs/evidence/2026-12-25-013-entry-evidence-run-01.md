# Entry evidence · Run 01 · 2026-12-25

[Plan](../plans/2026-12-25-007-entry-evidence.md) · [Progress](../progress/2026-12-25-007-entry-evidence.md) · [Shared fixtures](../plans/2026-12-25-004-snapshot-planning.md#common-fixture-and-test-discipline)

## Revision and method

Windows 11 x64 build 26100, PowerShell 7.7.0 and .NET SDK 10.0.405. The clean 004 base was `43e39bd6391480dc20c97419d360cbd1337f4e9a`. The ancestry check from `0712a6d1c5fd150920cb03619da3e8cafc9ef6ff` exited 0. The authorized remote branch query returned no matching head on retry outside the network sandbox. The new local worktree started at the exact planning revision. No sibling code was used.

Tested the base plus these Git blob prefixes from the working tree. Reproduce with `git hash-object` on the respective files.

| Source | Blob |
| --- | --- |
| [EntryCatalog.cs](../../src/ReOpen.Windows/Entries/EntryCatalog.cs) | `13bfbd211d96` |
| [LocalShortcutReader.cs](../../src/ReOpen.Windows/Entries/LocalShortcutReader.cs) | `a7d3b34e8a82` |
| [ShellLinkMetadata.cs](../../src/ReOpen.Windows/Entries/ShellLinkMetadata.cs) | `5acc020aed6b` |
| [Checks](../../tests/ReOpen.Entry.Checks/Program.cs) | `d4e21a9f8237` |
| [Project](../../tests/ReOpen.Entry.Checks/ReOpen.Entry.Checks.csproj) | `6e61985bd994` |

Used a process-local SDK fallback because PATH lacked dotnet. CLI home and package caches stayed under each working copy's ignored `.artifacts`. The NuGet configuration has no external feeds.

```powershell
.\eng\verify.ps1
dotnet restore tests/ReOpen.Entry.Checks/ReOpen.Entry.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Entry.Checks/ReOpen.Entry.Checks.csproj -c Release --no-restore
.\eng\verify.ps1 -DocsOnly
.\eng\verify.ps1
```

The first verification ran before edits and passed 66 Markdown files, 18 pairs, project boundaries, Release with zero warnings or errors, Core, Windows, Preview and Discovery. The standalone suite requires its own restore and run outside the solution.

## T01

Expected one healthy target despite unavailable roots, denied reads and malformed metadata, with no shortcut changes. The fake reader enumerated one directory and read three links. Five failures covered UNC, relative and missing roots plus denied and broken metadata. One target survived. No roots yielded Failed. A 33-root request stopped at 32 scans and reported Partial.

Four disposable local links under a nested test directory produced one target, two rejections (arguments and disagreeing relative path) and two failures (missing root and malformed sibling). WScript created local fixtures pointing at empty files. Production parsing used read-only streams. The argument-bearing input stopped at byte 76. Content fingerprints and last-write times matched before and after. Removing the target removed the match on rebuild. Every strict prefix of the healthy link failed closed. Network metadata and an out-of-range offset produced no positive. No shell resolution, prompt or execution was requested.

## T02

Expected one unique match by full path. Ten injected links gave two equivalent entries for one target and eight rejections. Renaming and case variation preserved the match. The other drive, friendly name, basename and stale target had no match. Invalid device, stream, dot segment, non-executable, mapped and remote examples yielded no evidence. T01 separately exercised the stored argument flag.

## T03

Expected the shared six instances in five groups. Real Core classification gave one synthetic Eligible, three Review and one Excluded. Two hidden instances grouped for review with unknown host status. Two same-name portable paths stayed distinct. The verified helper stayed excluded even with a direct link, and the missing path remained unresolved. Six additional probes preserved Review for visibility alone, unknown elevation, elevated execution, a shared host, an unverified entry and conflicting facts. Only fixtures independently supplied verified non-host and elevation signals.

## T04

Expected two scans, no query-time reads and no stale hit. The fixture counted two scans and one link read. The same 100 queries returned 50 then zero hits while the first index remained unchanged. The real WindowsProcessSource with a simulated process reader ignored a previous match after an image change at the same synthetic ID.

I/O, COM and malformed data faults each yielded a failed catalog with one aggregate failure and an unknown lookup. The same exceptions thrown inside the optional resolver yielded Partial with the row preserved. Cancellation, argument and unexpected operation errors propagated at both boundaries. Cancellation during a link read also propagated with the supplied token.

In an isolated source copy under `.artifacts`, copied the two dependency projects, standalone checks, build properties and offline configuration without caches. Changed only `hits == 50` to `hits == 51` in the copied runner. Repeated standalone restore and run. T01–T03 passed, then the intended T04 immutable sample counts assertion failed with exit 1. The unmodified suite passed.

## Regression and verdict

All four checks passed. The final standalone restore, Release run, documentation check and full verification exited 0. Both documentation passes covered 67 files and 18 plan/progress pairs. Solution boundaries and Release passed with zero warnings and zero errors. Core retained 17 instances in 16 groups. Windows retained the three recoverable resolver pairs and three propagated errors with zero open handles. Preview passed six states. Discovery retained 9 instances in 8 groups (3 eligible, 3 review and 2 excluded) and all 12 reason mappings.

## Limits

Synthetic checks only. No real application inventory, user menu, desktop, prior user list, launch, reboot, login task or recovery operation. No actual remote resource or physical access denial was needed. The local parser reads a subset of [Shell Link metadata](https://learn.microsoft.com/en-us/openspecs/windows_protocols/ms-shllink) and cannot attest shell identity, process roles, file stability or authority to launch. No app composition or independent integration review was performed.
