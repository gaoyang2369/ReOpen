# Snapshot recording correction 01 · 2026-12-25

[Plan](../plans/2026-12-25-009-snapshot-recording.md) · [Progress](../progress/2026-12-25-009-snapshot-recording.md) · [Original run](2026-12-25-021-snapshot-recording-run-01.md)

## Reproduction

Windows, PowerShell 7.7.0 and SDK 10.0.405 with isolated CLI home, packages and temporary roots. Clean 009 head `08309342e8a4d2b16585dc5fe04bc63969678100` on `05dfc08f4bf7ba382df2ec62c5ea6e546ab78863`. Inspected evidence 024 at review commit `622f2c67c257dcd8c51032041fc70d2de5896d28`. The original common verification passed 81 Markdown files, 20 pairs and eight suites.

Used the original Wave D kit with a fresh ignored output directory and default pinned heads.

```powershell
pwsh -NoProfile -File "$kit/Check.ps1" -Root $root -PrepareOnly
pwsh -NoProfile -File "$kit/Run.ps1" -Root $root -Slot 009
```

Export checks passed. The probe exited 2. The unshown host saved three synthetic entries. A conditional commit of the encoded empty history left those entries in the backup. The next read returned Loaded and a revision but no lists. Clear was disabled and damaged-data deletion hidden. No clear reached storage. Direct conditional deletion worked. In the reconstructed fixture, removing the primary recovered three entries. The new in-tree assertion failed before the fix with `No confirmed clear for retained backup` and exit 1.

## T04

Expected a distinct confirmation for readable zero-generation storage. The host now checks the status, revision and absence of both complete and partial generations. It sends the displayed revision to the existing conditional clear and rereads after the attempt.

- One host seed save, two direct fixture commits for setup and concurrent replacement. No additional host capture or save. Cancel preserved both files byte for byte. An obsolete confirmation returned Conflict. A new confirmation used the reread revision.
- Three of four host clears succeeded across the renewed confirmation, original pair with a populated backup, and recovered zero-generation backup with damaged primary. All three reopened Missing without active, backup or stage files.
- Missing, unsupported, unavailable, corrupt and two readable states without revisions did not expose or accept the new action. A user-confirmed empty sample produced one saved generation and cleared through inline confirmation. The earlier clear suite still observed two successes in five calls including the dedicated damage path. Passed.

## T01–T04 regression

Ran on the reviewed head plus this correction.

```powershell
dotnet restore tests/ReOpen.Recording.Checks/ReOpen.Recording.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Recording.Checks/ReOpen.Recording.Checks.csproj -c Release --no-restore
.\eng\verify.ps1 -DocsOnly
.\eng\verify.ps1
```

Expected and observed exit 0 for each command. 82 Markdown files, 20 plan pairs, project boundaries, Release with zero warnings or errors and all eight suites passed. T01 again protected both future slots. T02 observed ten captures, seven groupings and two writes in three attempts. T03 observed eleven writes in thirteen attempts, five plus the protected list and Active / Backup / Active sources. The separate partial list retained the normal clear action. In an isolated copy changing the T03 expected entry count from three to four produced `FAIL Shared fixture` and exit 1 from both the direct suite and common verifier.

## Independent replay instructions

Use a fresh output root and pass the full corrected SHA to `Check.ps1 -Recording`. In a disposable copy of the external probe, find the host button `ClearEmpty`, check that it is visible and enabled, set the fixture consent, raise its click and wait. Expect one prompt and one conditional clear. Run both 009 and all slots. The original driver only knows Clear and Discard.

Only synthetic data, unshown STA windows, injected confirmation and temporary files. No production profile, live inventory, menus, visible dialog, app launch, login changes, power interruption or real restart. An external writer can invalidate confirmation. The user must then review the current state again. Independent sign-off remains with 014.
