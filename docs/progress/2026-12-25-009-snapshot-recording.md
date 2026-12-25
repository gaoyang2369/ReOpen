# 2026-12-25-009-snapshot-recording · Handoff

[Plan](../plans/2026-12-25-009-snapshot-recording.md) · [Shared agreement](../plans/2026-12-25-004-snapshot-planning.md) · [Map](../README.md)

**Status:** Done. Round 1 correction verified locally, pending independent re-review. [Wave C regression](../evidence/2026-12-25-020-wave-c-main-regression.md) verified.

- Clean branch `plan/2026-12-25-009-snapshot-recording` in `../ReOpen-009-snapshot-recording` from `05dfc08f4bf7ba382df2ec62c5ea6e546ab78863`. Local main, tracking ref and remote main matched. All three ancestry checks exited 0.
- Reviewed inputs 005 `9612d331f358767cc1922bf2d8cb310fd6952dd4`, 006 `1a3196768c232b4a425d01c82a084946f4218f8c`, 008 `966337d6fe203a7301df7660eb63fad0cd235f6b`.
- Before implementation, PowerShell 7.7.0 and .NET SDK 10.0.405 with isolated offline caches. `.\eng\verify.ps1` passed 80 Markdown files, 20 pairs, project boundaries, Release with zero warnings or errors and Core, Windows, Preview and Discovery checks. Reserved 021 after checking branches and worktrees.

| Test | Status | Evidence | Expected outcome fixed before implementation |
| --- | --- | --- | --- |
| T01 | Passed | [Run 021](../evidence/2026-12-25-021-snapshot-recording-run-01.md#t01) | Read first with recording off. Distinguish missing, empty, saved, backup, corrupt, inaccessible and unsupported. Map all three verdicts by name. Preserve either future slot. |
| T02 | Passed | [Run 021](../evidence/2026-12-25-021-snapshot-recording-run-01.md#t02) | At 60 seconds serialize slow samples and storage. One capture and classification per accepted sample. Refresh never writes. Explicit save resamples. Show repeated partial skips. Stop, cancellation, failure, retry and close leave no late writes or UI results from pending captures. |
| T03 | Passed | [Run 021](../evidence/2026-12-25-021-snapshot-recording-run-01.md#t03) | Reopen one root with three identities including two Review. Retain five plus the pin. Partial, omitted, failed, interrupted and stale attempts cannot rotate it. Confirm a genuine empty complete save. Recover from backup. |
| T04 | Passed | [Correction 025](../evidence/2026-12-25-025-snapshot-recording-correction-01.md#t04) · [Run 021](../evidence/2026-12-25-021-snapshot-recording-run-01.md#t04) | Require exact confirmed revision even for corrupt recovery. Reread after failure. Clear both copies and reopen missing. Count mutations, run all suites and prove both failure exits in a disposable copy. |

## Host contract and limitations

- [MainWindow](../../src/ReOpen.App/MainWindow.xaml.cs) owns a run ID, a recording timer and one dispatcher admission gate. The production constructor uses detailed Windows capture and [HistoryFiles](../../src/ReOpen.App/Recording/HistoryFiles.cs) under the current user's local application data directory in ReOpen. Tests inject a capture delegate, IHistoryFiles, TimeProvider and a confirmation delegate. The existing capture-only constructor remains a storage-free preview.
- [RecordingSample](../../src/ReOpen.App/Recording/RecordingSample.cs) keeps the grouped candidates, UTC capture time and generation ID through consent. A refresh has no save intent. Automatic ticks use a trial 60-second period and drop overlaps. Stop discards pending automatic samples. Close discards pending samples and suppresses UI completion. Synchronous mutations already inside the store may finish.
- [HistoryReport](../../src/ReOpen.App/Recording/HistoryReport.cs) binds a read to its revision. The control receives complete lists in commit order and the separate partial last. Keys are generation GUIDs in N format. Backup requires an explicit save to repair. Conflict stops recording. Retry reloads. Confirmed clear stops the timer. Only Corrupt with a nonblank revision permits the damaged-history prompt. For a revisioned Loaded or Recovered envelope with neither complete nor partial lists, the host offers Clear local history and backup with its own confirmation. A saved empty list still uses inline confirmation.
- Synthetic STA and fixed-drive file tests only. No real desktop, menu, profile data, interactive prompt, power loss, reboot, login changes or launch. A run represents a host lifetime. Multiple writers can invalidate a pending change. Storage still assumes a stable private directory and cooperating writers.

**2026-12-25 correction 01.** Review 014 T04 at `622f2c67c257dcd8c51032041fc70d2de5896d28` found a populated backup unreachable for confirmed deletion from zero-generation history. Reproduced the failure at `08309342e8a4d2b16585dc5fe04bc63969678100` before fixing it. [Round 1](../evidence/2026-12-25-025-snapshot-recording-correction-01.md) covers cancellation, stale revision and renewed consent, active and recovered sources, protected states and regression of T01–T04.

**Next action.** Re-review the corrected 009 head with the updated probe route. Retain the branch and worktree for the coordinator. No integration or release.
