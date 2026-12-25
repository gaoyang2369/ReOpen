# Recording and restart checks · 2026-12-25

[Plan](../plans/2026-12-25-009-snapshot-recording.md) · [Progress](../progress/2026-12-25-009-snapshot-recording.md)

Windows, PowerShell 7.7.0, .NET SDK 10.0.405. Tested base `05dfc08f4bf7ba382df2ec62c5ea6e546ab78863` plus the 009 working changes. The clean checkout passed `.\eng\verify.ps1` before development with 80 Markdown files, 20 pairs, solution checks, zero Release warnings and errors and four suites. Initial sandbox remote lookup failed to connect. The authorized read-only retry matched main and returned no 009 head. No other network input.

## T01

Expected startup to load previous lists without sampling or writing and block unsupported data. The unshown STA host rejected record, save and refresh during a blocked seeded read. After release one list was selected with recording off. One explicit seed write. Missing, loaded empty, populated, backup, corrupt, locked and unsupported states were distinguishable. Valid, Corrupt and Unsupported matched by name. A future version beyond Int32 in either slot preserved both files byte for byte after action attempts and retry. Backup did not trigger repair. Closing during a blocked read left the view unchanged. Passed.

## T02

Expected one sample per admitted request, no concurrent worker operations and no implicit refresh save. With a fake clock the first tick waited 60 seconds. Two incomplete ticks reported skips and allowed Save now. Overlaps during a blocked capture and commit were dropped. Stop, a cancelled collector, an injected write exception, reread, retry, duplicate suppression and close during capture passed. Ten collector calls, seven input enumerations for completed samples, two cancelled before grouping and one collector exception. Two committed writes in three attempts. Worker checks detected no dispatcher I/O or concurrent access. Passed.

## T03

Expected the prior complete list to remain selectable across host lifetimes. One temporary root held six synthetic instances grouped into five preview rows, three saved identities (two Review, one Eligible), two omitted groups. Failed, automatic empty, declined empty, empty partial and all-omitted input made no commit. An explicit useful partial left the pin unchanged. An open read handle interrupted replacement after the stamp advanced. Reopen used Active. A changed backup caused Conflict and stopped automatic recording. Six successful complete saves retained the latest five and the protected original. A new partial retained that pin and confirmed genuine empty rotated it. Reopen distinguished the saved empty generation. Removing Active yielded seven selectable lists from Backup. Explicit save restored Active. Eleven committed writes in thirteen attempts. Passed.

## T04

Expected fresh confirmation for each revision and no data after clear. Three saves committed. Five clear calls produced two successes, two stale conflicts and one sharing failure. A stale confirmation could not be replayed. Corrupt recovery rejected a missing revision and required its own consent. Both successful clears reopened Missing with no active, backup or staging file. The payload-free lock belongs to the store. Passed.

## Commands and regression

```powershell
dotnet restore tests/ReOpen.Recording.Checks/ReOpen.Recording.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Recording.Checks/ReOpen.Recording.Checks.csproj -c Release --no-restore
.\eng\verify.ps1 -DocsOnly
.\eng\verify.ps1
```

Expected exit 0 for all four commands. All passed with private CLI home, package cache and temporary directory. 81 Markdown files, 20 pairs, solution references, Release with zero warnings or errors, Core, Windows, Preview, Discovery, Snapshot (79 validator cases), SnapshotStore (20 winners and 20 conflicts), History (two viewport sizes, no binding diagnostics) and Recording passed. The four Recording scenarios committed 17 out of 20 save attempts in total. Counts exclude fixture setup, lock writes, staging and backup operations.

In a separate ignored copy of the source, changed only the T03 expected saved entry count from three to four. Repeated the restore and direct run, then invoked `pwsh -NoProfile -File .\eng\verify.ps1`. Expected two nonzero exits. Both reported `FAIL Shared fixture` and exited 1. The common script reported Recording checks failed after earlier suites passed. The normal tree retained three. No unexpected suite failures.

Only synthetic samples and temporary roots were used. The STA windows were never shown. Assertions and aggregate messages omit local identities. No production data, real inventory, shell enumeration, live timer wait, dialog interaction, power loss, OS restart, startup registration or app launch tested. An already entered synchronous commit cannot be recalled by a stop request. Host closure during collection was simulated. Independent review and combined Wave D verification remain separate.
