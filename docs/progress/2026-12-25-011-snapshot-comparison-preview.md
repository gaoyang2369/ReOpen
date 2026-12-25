# 2026-12-25-011-snapshot-comparison-preview · Handoff

[Plan](../plans/2026-12-25-011-snapshot-comparison-preview.md) · [Shared agreement](../plans/2026-12-25-004-snapshot-planning.md) · [Map](../README.md)

**Status:** Done. Local Wave E work on `plan/2026-12-25-011-snapshot-comparison-preview` in `../ReOpen-011-snapshot-comparison-preview`.

Clean starting main and linked HEAD `eed997edbb38dc598c7699299e6c8253eeeacb7c`. Verified ancestry against [Wave C](../evidence/2026-12-25-020-wave-c-main-regression.md) and [Wave D](../evidence/2026-12-25-027-wave-d-main-regression.md) before implementation.

| Dependency | Reviewed head |
| --- | --- |
| 005 | `9612d331f358767cc1922bf2d8cb310fd6952dd4` |
| 006 | `1a3196768c232b4a425d01c82a084946f4218f8c` |
| 007 | `e597394647a7a00b911920cdd79878a719ea10f3` |
| 008 | `966337d6fe203a7301df7660eb63fad0cd235f6b` |
| 009 | `c29562551a9dd4319867d6dac367d426514db8cd` |
| 010 | `3695d9ed2fc4490cb95c61c97ee7e913e7705db6` |

Pre-change `.\eng\verify.ps1` passed on Windows 11, PowerShell 7.7.0 and SDK 10.0.405 with private caches and temporary files. Passed 95 Markdown files, 24 plan pairs, project boundaries, Release with no warnings or errors and all eight existing suites.

| Test | Status | Evidence | Checkpoint |
| --- | --- | --- | --- |
| T01 | Passed | [Reference](../evidence/2026-12-25-028-snapshot-comparison-preview-run-01.md#t01) | Three saved, one running, one simulated missing, one review. |
| T02 | Passed | [Invalidation](../evidence/2026-12-25-028-snapshot-comparison-preview-run-01.md#t02) | Selection, concurrent revision, degraded input and backup checks passed. |
| T03 | Passed | [Regression](../evidence/2026-12-25-028-snapshot-comparison-preview-run-01.md#t03) | Both minimum-size layouts, the negative control and all eleven suites passed. |
| T04 | Passed | [Walkthrough](../evidence/2026-12-25-028-snapshot-comparison-preview-run-01.md#t04) | Both review-only tray tools survived restart. |

## Consumer interface

Select a list in History and use Compare now. Show saved restores the historical rows without sampling. [MainWindow](../../src/ReOpen.App/MainWindow.xaml.cs) serializes this request with the existing recorder. [SampleSource](../../src/ReOpen.App/Recording/SampleSource.cs) builds one catalog per worker sample from the user and common Programs directories. The resolver feeds Windows discovery and supplies hints for the same comparison. Catalog errors leave the process scan independent.

[HistoryComparison.Create](../../src/ReOpen.App/Recording/HistoryComparison.cs) accepts the selected generation, view version, fresh sample, source and cancellation token. It asks Core for presence, requests independent assessments only for absent identities and passes new evidence back to Core. No exclusions are configured. Rows expose the Core result and display fields joined by identity. Running requires positive presence. Missing requires independent simulation proof. A confirmed missing file is Unavailable. Other unresolved cases show Review with a reason. Counts partition the saved set and the separate absent count describes presence alone.

The host rechecks storage revision, source status, selection key and view version before displaying results. A new sample clears the old comparison. A changed revision stops recording. The result is a point-in-time preview. No file watcher, persistent comparison, real target verifier, launch control or automatic recovery. Production shortcuts cannot supply proof or establish file loss. Only synthetic checks inject those assessments. No live desktop validation. The earlier unmatched label remains unverified.

**Next action.** Retain the worktree and submit the exact local head for independent coordinator review. Integration and publication remain pending.
