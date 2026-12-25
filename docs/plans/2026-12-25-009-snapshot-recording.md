# 2026-12-25-009-snapshot-recording · Recording and restart integration

[Progress](../progress/2026-12-25-009-snapshot-recording.md) · [Shared contracts and fixtures](2026-12-25-004-snapshot-planning.md#shared-contracts) · [Map](../README.md)

**Outcome.** Wire history to the running application. Prove a user can save the tools they saw, close ReOpen, reopen the same history and find the previous list before any new sample. Keep the existing manual discovery interaction.

**Gate.** Wave D. Wait for a verified combined revision containing [005](2026-12-25-005-snapshot-model.md), [006](2026-12-25-006-snapshot-store.md), [008](2026-12-25-008-snapshot-history-view.md). Confirm reviewed heads and exact base with the coordinator. Use `plan/2026-12-25-009-snapshot-recording` in `../ReOpen-009-snapshot-recording`.

**Write boundary.** `src/ReOpen.App/Recording/`, `src/ReOpen.App/MainWindow.xaml`, `src/ReOpen.App/MainWindow.xaml.cs`, `src/ReOpen.App/DiscoveryMapping.cs`, `eng/verify.ps1`, `tests/ReOpen.Recording.Checks/`, this plan's progress and new evidence only. Retain all existing checks. Do not edit upstream components outside this boundary. Report upstream defects separately.

**Resources.** Private history root, fake clock, injected capture and unshown STA host. Use an isolated cache and a package-free console check project. Never launch real applications, change startup or collect a live inventory during automated checks.

## Deliverable

Adapt existing DiscoveryMapping once at the host boundary. Use one CaptureDetailed result per accepted request, classify once and feed the preview and policy. Serialize requests, persist only allowed history and route store outcomes to the new control. No dependency on an unmerged entry catalog or comparison engine. Extend verification for Snapshot, SnapshotStore, History and Recording using the existing standalone suite pattern.

## Acceptance

| Test | Task | Verification | Required result |
| --- | --- | --- | --- |
| T01 | Load before recording | Start a fresh instance over seeded storage with a blocked reader and fake clock. Then start with missing, corrupt and future-version data. | No startup inventory or automatic write before opt-in. Previous history loads before a new capture can replace it. Unsupported data is preserved and reported. |
| T02 | Schedule and stop | Advance the fake clock through a slow tick, overlapping manual refresh, explicit save, pause, cancellation and shutdown. Inject an I/O failure. | No overlapping samples or writes, false success or late UI update. A refresh alone does not persist. Repeated partial ticks report a skipped save and still offer explicit partial save. Stop prevents later ticks. A failed save permits retry. |
| T03 | Simulate restart | Record A, dispose the host, create B over the same root and supply partial, failed, empty and changed samples. Reopen again following an interrupted publish. | The prior list remains selectable, including both review-only tools. Protect the previous run across rotation. A deliberate complete empty save is distinguishable from a failed capture. |
| T04 | Verify the complete flow | Exercise confirmed clear including backups and restart. Run the existing suites and all four added checks via the common script, with one deliberately failing fixture in a disposable copy. | No cleared records reappear. No raw identities in logs, no launcher and no startup registration. Expected failure exits nonzero. Document the measured write counts and restoration source. |

## Verification and handoff

Run the first command before implementation and the entire block after it. Use the shared synthetic case where applicable. Exercise the failure paths above and capture sanitized counts.

```powershell
.\eng\verify.ps1
dotnet restore tests/ReOpen.Recording.Checks/ReOpen.Recording.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Recording.Checks/ReOpen.Recording.Checks.csproj -c Release --no-restore
.\eng\verify.ps1 -DocsOnly
```

Completion requires all tests passed with new linked evidence, a documented consumer interface, limitations and a local reviewed commit. If the contract is incomplete, withhold integration and keep the worktree. Remove only disposable fixtures owned by this suite.
