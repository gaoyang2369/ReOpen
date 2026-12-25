# Manual reopen · Correction 1 · 2026-12-26

[Plan](../plans/2026-12-25-016-manual-reopen.md) · [Progress](../progress/2026-12-25-016-manual-reopen.md) · [Original run](2026-12-25-029-manual-reopen-run-01.md)

## Reproduction of 018 T04

Started clean at `a40ad79ed2df163c39d08ca9931c79f1c2b87581`, parent `eed997edbb38dc598c7699299e6c8253eeeacb7c`. Read evidence 031 at review commit `cb7e4872e6ad7ad1d60ef4514308f89595a8affe`. Used Windows 11, PowerShell 7.7.0 and SDK 10.0.405 with worktree-private CLI home, package caches and temporary files. The review kit SHA-256 was `772AE996C30AFA1870773E0474DF73023AECCBFDEC4CB10A80BA20C3AA630067`. Use the unpacked kit as `$kit` and fresh ignored directories for both exports.

```powershell
pwsh -NoProfile -File "$kit/Check.ps1" -Root $before -PrepareOnly
pwsh -NoProfile -File "$kit/Run.ps1" -Root $before -Slot 016
.\eng\verify.ps1
```

The original export passed integrity checks across 21 disjoint changes. The probe reproduced exit 2. Each Ready item had two lookups before the final observation and none afterwards. Changing only the proof during observation two allowed an unexpected request. Invalidation and cancellation both suppressed dispatch. The original common verifier passed 96 Markdown files, 24 plan pairs, Release and all common suites.

Added the [T03 regression](../../tests/ReOpen.ManualReopen.Checks/ConsumerChecks.cs) first. Ran the standalone restore and run commands below before editing the service. The new assertion failed with exit -532462766 and identified all four unexpected requests. The selection, file and revision stayed fixed throughout. The four cases did not cancel or invalidate the batch.

## Recheck of 016 T01–T04

Tested the reviewed head plus the source and test changes in this commit. The service retains the same file handle through the last observation and new proof read. Core requires value equality with the approved proof and rechecks selection and cancellation after the callback. Windows retains the existing final locality and revision checks. The injected proof provider must report current facts for the resolved path.

| Proof change during the last complete empty observation | Original requests | Expected and observed after correction |
| --- | --- | --- |
| Record removed | 1 | 0, Changed |
| Elevation required | 1 | 0, Changed |
| Direct application became a helper | 1 | 0, Changed |
| Registered digest changed | 1 | 0, Changed |
| Equal proof supplied as a new record | 1 | 1, Unconfirmed |

T03 also passed five two-item controls. Withdrawal and role change at the final lookup held the first item. A throwing lookup returned Failed. Each allowed only the second item through. Cancellation and invalidation during that lookup suppressed both requests. Replays returned AlreadyUsed. The existing 32-caller race, late exclusions and reappearance checks passed.

```powershell
.\eng\verify.ps1
dotnet restore tests/ReOpen.ManualReopen.Checks/ReOpen.ManualReopen.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.ManualReopen.Checks/ReOpen.ManualReopen.Checks.csproj -c Release --no-restore
.\eng\verify.ps1 -DocsOnly
```

T01 passed with 12 denied proofs and one approved request. T02 passed the path, image, revision and request checks. T04 passed the six-instance consumer fixture with three saved identities, two omissions and distinct observed, present, failed and unconfirmed outcomes. All four commands exited 0. The common verifier passed 97 Markdown files, 24 plan pairs, project boundaries, Release with zero warnings or errors and all common suites. The standalone suite passed T01–T04. The correction is ready for independent recheck.

## Exact commit replay

After committing, run the following from this branch against 011 at `7bf17dd5dd492188c5b1d059677936512a610c2a`. The kit default still selects the vulnerable revision. Require exit 0 from each command, four held cases and one unchanged request per probe. Keep the resulting logs in the ignored worktree for independent review.

```powershell
$manual = git rev-parse HEAD
pwsh -NoProfile -File "$kit/Check.ps1" -Root $after -Manual $manual
pwsh -NoProfile -File "$kit/Run.ps1" -Root $after -Slot 016
pwsh -NoProfile -File "$kit/Run.ps1" -Root $after -Slot all
```

Only inert temporary files, synthetic observations and a recording delegate were used. An independent source can still change after its last read. File verification, evidence and a Windows start do not form an atomic transaction. No real launch, desktop scan, App composition, sign-in change or recovery claim.
