# 2026-12-25-008-snapshot-history-view · Handoff

[Plan](../plans/2026-12-25-008-snapshot-history-view.md) · [Shared agreement](../plans/2026-12-25-004-snapshot-planning.md) · [Map](../README.md)

**Status:** Done. Local implementation and synthetic verification passed. Independent review and integration are pending.

- Branch `plan/2026-12-25-008-snapshot-history-view` in `../ReOpen-008-snapshot-history-view`.
- Clean start at local plan 004 `43e39bd6391480dc20c97419d360cbd1337f4e9a` above main `0712a6d1c5fd150920cb03619da3e8cafc9ef6ff`. No sibling dependency.
- Offline `.\eng\verify.ps1` passed with SDK 10.0.405, 66 Markdown files, 18 pairs, a clean Release build and all four existing synthetic suites.

| Test | Status | Evidence | Checkpoint |
| --- | --- | --- | --- |
| T01 | Passed | [Run 014](../evidence/2026-12-25-014-snapshot-history-view-run-01.md#t01) | Recording off, distinct empty, unsaved, loading, incomplete, backup and failure states. Three identities and two omissions. |
| T02 | Passed | [Run 014](../evidence/2026-12-25-014-snapshot-history-view-run-01.md#t02) | One selection across equal titles, refresh, removal and reset. No stale reason or launch action. |
| T03 | Passed | [Run 014](../evidence/2026-12-25-014-snapshot-history-view-run-01.md#t03) | Eight requests across start, stop, save, retry and confirmed clear. No overlapping or cancelled writes. |
| T04 | Passed | [Run 014](../evidence/2026-12-25-014-snapshot-history-view-run-01.md#t04) | 100 rows at both sizes, 167.4 and 424.5 DIP viewports. No binding warnings or errors. |

## Consumer interface for 009

- Host [SnapshotHistoryView](../../src/ReOpen.App/History/SnapshotHistoryView.xaml.cs) on the UI thread. It starts off and unsaved. Subscribe before applying `Loading` and reading history. [HistoryState](../../src/ReOpen.App/History/HistoryState.cs) copies its generations. Each generation copies immutable rows with a label, path hint, historical decision and reason. Supply validated presentation data and short, user-safe notices only.
- Call `Apply(HistoryState)` with the full result. Use `NeverSaved` for missing history, `Saved` for one or more generations (including deliberate empty lists), `Unsupported` for a future version and `Error` for failure. Only `Saved` and `Error` accept rows. Errors can include last known lists. Supply `HistorySource.Backup` for fallback and a notice for skipped samples. Recording reflects the host's acknowledged state.
- Use unique opaque ordinal keys. `SelectedKey` survives loading and refresh while present. Otherwise the view chooses Current, then the first complete list in supplied order. Incomplete requires explicit selection. Only a user selection raises `SelectionRequested` with the key. The optional comparison text belongs to its generation.
- `RecordingRequested` carries the desired Boolean. `SaveRequested` asks for a fresh sample. `ClearRequested` follows inline confirmation only. `RetryRequested` asks to reload, never to repeat a write. End each request with `Apply`, including cancellation and failure. Reapplying invalidates a pending confirmation. The host must serialize work, reject late results, handle exceptions and obtain any required empty-save consent.

**Limits and next action.** Retain this worktree and ignored negative fixture for independent review. No host, sampling, timers, file operations, launch or real desktop validation. Release 009 only after review on a combined base with 005 and 006.
