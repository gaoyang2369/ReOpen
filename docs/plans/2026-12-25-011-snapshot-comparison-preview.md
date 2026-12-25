# 2026-12-25-011-snapshot-comparison-preview · Historical comparison preview

[Progress](../progress/2026-12-25-011-snapshot-comparison-preview.md) · [Shared contracts and fixtures](2026-12-25-004-snapshot-planning.md#shared-contracts) · [Map](../README.md)

**Outcome.** Show the difference between a saved tool list and the current session. Deliver a preview only. Opening applications, sign-in registration and automatic recovery remain future product decisions.

**Gate.** Wave E. Wait for a verified combined revision containing [005](2026-12-25-005-snapshot-model.md), [006](2026-12-25-006-snapshot-store.md), [007](2026-12-25-007-entry-evidence.md), [008](2026-12-25-008-snapshot-history-view.md), [009](2026-12-25-009-snapshot-recording.md), [010](2026-12-25-010-recovery-comparison.md). Confirm reviewed heads and exact base with the coordinator. Use `plan/2026-12-25-011-snapshot-comparison-preview` in `../ReOpen-011-snapshot-comparison-preview`.

**Write boundary.** `src/ReOpen.App/Recording/`, `src/ReOpen.App/History/`, `src/ReOpen.App/MainWindow.xaml`, `src/ReOpen.App/MainWindow.xaml.cs`, `src/ReOpen.App/DiscoveryMapping.cs`, `eng/verify.ps1`, `tests/ReOpen.SnapshotPreview.Checks/`, this plan's progress and new evidence only. Retain all existing checks. Do not edit upstream components outside this boundary. Report upstream defects separately.

**Resources.** Synthetic desktop, isolated store, unshown STA and a single optional controlled manual desktop. Use an isolated cache and a package-free console check project. Never launch real applications, change startup or collect a live inventory during automated checks.

## Deliverable

Join the accepted recording host, entry catalog and comparison engine. Build a catalog once per requested sample. Use a separate target assessment for a saved application absent from the current scan. Where evidence is missing, show Review with a concrete reason. A missing path or a positive shortcut alone must never be treated as permission. Preserve the recording flow and include Entry, Comparison and SnapshotPreview in the common verification command.

## Acceptance

| Test | Task | Verification | Required result |
| --- | --- | --- | --- |
| T01 | Replay the reference scenario | Save a tray candidate and two equal-name tools. Recreate the host with one present, one absent with independently verified synthetic proof and one unresolved. | The view accounts for every saved identity once. The proposed action is simulated only. Show counts, reasons and capture times. No launch UI or launch call. |
| T02 | Exercise failures and races | Change selection during refresh, deny catalog reads, remove the last target and inject corrupt or partial inputs. | No stale selection, invented proof or false certainty of absence. History stays readable without the catalog. No background inventory export. |
| T03 | Run consolidated regression | Run the baseline and every new project from one script. Reopen the store and repeat at minimum size. Check a deliberate suite failure in a disposable copy. | Every suite executes and a failure is visible. No raw paths or desktop lists in reports. Report counts for saved, present, missing, review and unavailable. |
| T04 | Check the user flow | Use a synthetic two-run walkthrough with two tray-style tools. Document any separate opt-in desktop comparison and its sample limits. | Both review-only tools survive readback. The earlier unmatched label stays unverified unless separately approved and measured. No actual reboot or launch is needed. |

## Verification and handoff

Run the first command before implementation and the entire block after it. Use the shared synthetic case where applicable. Exercise the failure paths above and capture sanitized counts.

```powershell
.\eng\verify.ps1
dotnet restore tests/ReOpen.SnapshotPreview.Checks/ReOpen.SnapshotPreview.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.SnapshotPreview.Checks/ReOpen.SnapshotPreview.Checks.csproj -c Release --no-restore
.\eng\verify.ps1 -DocsOnly
```

Completion requires all tests passed with new linked evidence, a documented consumer interface, limitations and a local reviewed commit. If the contract is incomplete, withhold integration and keep the worktree. Remove only disposable fixtures owned by this suite.
