# 2026-12-25-011-snapshot-comparison-preview · Handoff

[Plan](../plans/2026-12-25-011-snapshot-comparison-preview.md) · [Shared agreement](../plans/2026-12-25-004-snapshot-planning.md) · [Map](../README.md)

**Status:** Ready. Dependencies passed [together](../evidence/2026-12-25-027-wave-d-main-regression.md).

- Branch `plan/2026-12-25-011-snapshot-comparison-preview` in `../ReOpen-011-snapshot-comparison-preview`.
- Own `src/ReOpen.App/Recording/`, `src/ReOpen.App/History/`, `src/ReOpen.App/MainWindow.xaml`, `src/ReOpen.App/MainWindow.xaml.cs`, `src/ReOpen.App/DiscoveryMapping.cs`, `eng/verify.ps1` and `tests/ReOpen.SnapshotPreview.Checks/`, this handoff and new evidence.
- Synthetic desktop, isolated store, unshown STA and a single optional controlled manual desktop. Record the exact starting revision and upstream heads before implementation.

| Test | Status | Evidence | Checkpoint |
| --- | --- | --- | --- |
| T01 | Pending | No run yet | Replay the reference scenario |
| T02 | Pending | No run yet | Exercise failures and races |
| T03 | Pending | No run yet | Run consolidated regression |
| T04 | Pending | No run yet | Check the user flow |

**Next action.** Use the coordinator-issued final verified main. Work in parallel with 016 without consuming its branch. No implementation yet.
