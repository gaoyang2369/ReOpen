# 2026-12-25-009-snapshot-recording · Handoff

[Plan](../plans/2026-12-25-009-snapshot-recording.md) · [Shared agreement](../plans/2026-12-25-004-snapshot-planning.md) · [Map](../README.md)

**Status:** Queued. Hold until 005, 006, 008 are reviewed and available together.

- Branch `plan/2026-12-25-009-snapshot-recording` in `../ReOpen-009-snapshot-recording`.
- Own `src/ReOpen.App/Recording/`, `src/ReOpen.App/MainWindow.xaml`, `src/ReOpen.App/MainWindow.xaml.cs`, `src/ReOpen.App/DiscoveryMapping.cs`, `eng/verify.ps1` and `tests/ReOpen.Recording.Checks/`, this handoff and new evidence.
- Private history root, fake clock, injected capture and unshown STA host. Record the exact starting revision and upstream heads before implementation.

| Test | Status | Evidence | Checkpoint |
| --- | --- | --- | --- |
| T01 | Pending | No run yet | Load before recording |
| T02 | Pending | No run yet | Schedule and stop |
| T03 | Pending | No run yet | Simulate restart |
| T04 | Pending | No run yet | Verify the complete flow |

**Next action.** Await a coordinator-issued base. Do not start from the planning branch alone. No implementation, validation, acceptance or integration has occurred.
