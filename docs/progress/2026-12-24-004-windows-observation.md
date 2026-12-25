# 2026-12-24-004-windows-observation · Windows process observation

[Plan](../plans/2026-12-24-004-windows-observation.md) · [Batch map](../README.md)

**Status:** Done. Developer regression passed. Awaiting independent Wave A re-review. [Baseline](../evidence/2026-12-24-005-windows-observation-run-01.md) passed.

- Base: `7e5692a43b16397dbe93aef3e636620716d66015`.
- Branch: `plan/2026-12-24-004-windows-observation`. Worktree: `../ReOpen-004`.
- Dependency: [planning](../plans/2026-12-24-003-discovery-planning.md) only. No sibling output required.
- Write scope: `src/ReOpen.Windows/Discovery/` and `tests/ReOpen.Windows.Checks/`, this file and new plan-specific evidence.

| Test | Status | Evidence | Checkpoint |
| --- | --- | --- | --- |
| T01 | Passed | [Run 03](../evidence/2026-12-24-010-windows-observation-run-03.md) · [Run 04](../evidence/2026-12-24-011-windows-observation-run-04.md) · [Run 05](../evidence/2026-12-25-001-windows-observation-run-05.md) | One of 11 retained, five invalid callers blocked |
| T02 | Passed | [Run 03](../evidence/2026-12-24-010-windows-observation-run-03.md) · [Run 04](../evidence/2026-12-24-011-windows-observation-run-04.md) · [Run 05](../evidence/2026-12-25-001-windows-observation-run-05.md) | Six of nine retained, one valid parent, one null path, distinct sample states |
| T03 | Passed | [Run 03](../evidence/2026-12-24-010-windows-observation-run-03.md) · [Run 04](../evidence/2026-12-24-011-windows-observation-run-04.md) · [Run 05](../evidence/2026-12-25-001-windows-observation-run-05.md) | Three visibility cases retained, missing or mismatched evidence stays unknown |
| T04 | Passed | [Run 03](../evidence/2026-12-24-010-windows-observation-run-03.md) · [Run 04](../evidence/2026-12-24-011-windows-observation-run-04.md) · [Run 05](../evidence/2026-12-25-001-windows-observation-run-05.md) | One sample per call, identical output across two runs, read-only inspection passed |

[First fixture pass](../evidence/2026-12-24-008-windows-observation-run-02.md) preceded extra checks of service groups, layout and metadata failure. Retain the branch, worktree, fixtures and all five reports.

## Wave A correction · 2026-12-25

At reviewed HEAD `42fb931b6b8f4cfc193400a6f12cb483e9592335`, a COMException during the first optional lookup escaped before the second row. IOException retained both rows. [Run 05](../evidence/2026-12-25-001-windows-observation-run-05.md) reproduces this T02/T03 failure and verifies the correction. Both failures now preserve two verified observations with Partial, clear only the failed hints and recover on retry. T04 confirmed projection parity, one snapshot per call and zero outstanding handles.

The resolver returns null for absent evidence and signals malformed metadata with InvalidDataException. ArgumentException indicates a provider contract violation. It propagates along with cancellation and unexpected programming errors. The process read filter is unchanged.

## Integration handoff

- Use [WindowsProcessSource](../../src/ReOpen.Windows/Discovery/WindowsProcessSource.cs) in `ReOpen.Windows.Discovery`. Call `CaptureDetailed()` once per refresh. `ProcessCapture.Status` is `Complete`, `Partial` or `Failed`. Only complete with zero rows represents an empty sample. A bad caller or failed snapshot yields failed. Individual read losses yield partial, potentially with zero rows. `Capture()` projects observations only and loses status.
- Each item in `ProcessCapture.Rows` is an `ObservedProcess`. Its `Observation` is the unchanged Core record. The [reader](../../src/ReOpen.Windows/Discovery/WindowsProcessReader.cs) uses a Tool Help snapshot and session prefilter. It checks the caller and candidate process tokens for matching user SID and positive session, interactive membership and absence of service logon or service SIDs. Self is excluded. Elevation comes from TokenElevation. A denied image query retains a verified row with a null path.
- The same process handle provides token, creation time, image and zero-time exit check. Processes created at or after the pre-snapshot cutoff are skipped. Only accepted, strictly older parents in the same sample survive. Clock changes can affect timing checks. A process can still exit after its last check.
- `IsElevated`, `HasDirectEntry`, `IsHelper`, `IsInstallerOrUpdater` and `IsSharedHost` are nullable. The default reader supplies elevation only. An optional read-only `Func<string, ImageEvidence?>` receives a verified row's image path during capture. Supply corroborated facts only, leaving disputed facts null. A different `TargetPath` discards all image hints. No later PID lookup, visibility inference or live shortcut catalog is used.
- No live desktop, native enumeration or real tray comparison was run. Protected processes can cause partial results. [Standalone checks](../../tests/ReOpen.Windows.Checks/Program.cs) remain outside the solution.

**Next action.** Re-review the correction against the original two-row probe and repeat the standalone and repository checks. The coordinator owns the shared map and the [integration gate](../plans/2026-12-24-002-application-discovery.md).
