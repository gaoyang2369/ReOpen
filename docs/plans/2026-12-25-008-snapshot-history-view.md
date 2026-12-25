# 2026-12-25-008-snapshot-history-view · Snapshot history and controls

[Progress](../progress/2026-12-25-008-snapshot-history-view.md) · [Shared contracts and fixtures](2026-12-25-004-snapshot-planning.md#shared-contracts) · [Map](../README.md)

**Outcome.** Let users tell which list they are viewing, when it was saved, whether it is incomplete and why an item needs review. Deliver an isolated control. No host wiring, storage, timer or live scan.

**Gate.** Wave C. Start from the local commit containing the [planning agreement](2026-12-25-004-snapshot-planning.md). No sibling branch is required. Use `plan/2026-12-25-008-snapshot-history-view` in `../ReOpen-008-snapshot-history-view`.

**Write boundary.** `src/ReOpen.App/History/`, `tests/ReOpen.History.Checks/`, this plan's progress and new evidence only. Leave the solution, verification script, host wiring and all other components untouched. Add no package or project dependency on a sibling plan.

**Resources.** Unshown WPF STA control with synthetic presentation rows. Use an isolated cache and a package-free console check project. Never launch real applications, change startup or collect a live inventory during automated checks.

## Deliverable

Expose a SnapshotHistoryView in ReOpen.App.History. Supply immutable presentation rows, stable generation selection, an Apply operation and requests for save, recording toggle, history selection and confirmed clear. Distinguish current, protected, older and explicitly incomplete records. Use view-owned input values. No dependency on new snapshot or storage types. Provide a place for future read-only comparison results without an active launch control.

## Acceptance

| Test | Task | Verification | Required result |
| --- | --- | --- | --- |
| T01 | Show states | Exercise disabled recording, never saved, loading, valid empty, saved, incomplete, fallback, unsupported and error states. | Show source, local time and completeness. Never present failure as empty or incomplete as complete. Starting the view raises no write request. |
| T02 | Select safely | Load two generations with equal labels and distinct keys. Select an older item, refresh data, remove it and apply an empty state. | Selection uses generation identity. No stale rows or reasons remain. Review-only rows cannot be launched. |
| T03 | Exercise controls | Use keyboard and button events for opt-in, stop, explicit save and cancel/confirm clear. Inject errors during busy states. | One request per action, no overlapping writes, cancellation leaves history intact and retry stays available. Explain local storage and retention before opt-in. |
| T04 | Measure the control | Use the existing 468 × 416 DIP content budget and a wider layout with long paths, 320-character explanations and 100 rows. | First and last items remain reachable, text wraps or scrolls, controls stay reachable, and there are no binding errors. |

## Verification and handoff

Run the first command before implementation and the entire block after it. Use the shared synthetic case where applicable. Exercise the failure paths above and capture sanitized counts.

```powershell
.\eng\verify.ps1
dotnet restore tests/ReOpen.History.Checks/ReOpen.History.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.History.Checks/ReOpen.History.Checks.csproj -c Release --no-restore
.\eng\verify.ps1 -DocsOnly
```

Completion requires all tests passed with new linked evidence, a documented consumer interface, limitations and a local reviewed commit. If the contract is incomplete, withhold integration and keep the worktree. Remove only disposable fixtures owned by this suite.
