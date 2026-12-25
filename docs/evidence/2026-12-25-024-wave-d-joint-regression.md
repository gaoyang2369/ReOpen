# Wave D joint regression · 2026-12-25

[Plan](../plans/2026-12-25-014-wave-d-review.md) · [Progress](../progress/2026-12-25-014-wave-d-review.md) · [Pinned inputs](2026-12-25-023-wave-d-independent-review.md)

## T03 · Joint behavior

Used git archive and git ls-tree -r for main `05dfc08`, 009 `0830934` and 010 `3695d9e`. Verified every exported Git blob ID and file count (141, 148 and 147). Copied the 19 disjoint added or modified paths from the two full deltas over the base. Verified all 154 files against the expected map before building. No Git integration or working copy overlays.

Ran both verifier modes and the explicit Release commands from T02 for Recording, Comparison and Entry. All passed. Combined documentation had 82 files and 20 pairs. The validator ran 79 cases, store races had 20 winners and 20 conflicts, both History viewports passed. Replayed Wave C Original and Extra probes via dotnet restore with NuGet.Config and dotnet run -c Release --no-restore. Zero preservation failures across 20 plus 12 cases.

Reproduction commands from the repository root with the external ReOpen-Wave-D-Review-Kit unpacked at $kit and a fresh $root under ignored artifacts.

```powershell
pwsh -NoProfile -File "$kit/Check.ps1" -Root $root
pwsh -NoProfile -File "$kit/Negative.ps1" -Root $root
pwsh -NoProfile -File "$kit/Run.ps1" -Root $root -Slot 009
pwsh -NoProfile -File "$kit/Run.ps1" -Root $root -Slot all
```

The first two scripts passed. Repeated export with -PrepareOnly for final probes. An initial harness build required explicit initialization of unused fixture callbacks under warnings as errors. Corrected the probe only. Both final Run invocations reached the T04 observation and returned 2.

The unshown STA host started off. An opted-in 60-second fake tick saved three identities including two Review, with two omissions. Stop prevented another tick. Reopened and selected by generation ID. Measured both tabs at 468 by 416 DIP. Refresh was read-only. Passed the decoded generation and mapped fresh groups to 010 in the probe. Only the independently corroborated helper-only target qualified for simulation. The tray app was present and the other target was missing on disk by fixture assessment. Across 200 shuffles, each baseline and six variants passed (partial, failed, excluded, absent proof, reappearance, unbound identity). Bytes stayed unchanged.

Partial history held. A complete save pinned the prior run. Fallback comparison, confirmed clear, stale writer rejection and Missing restart passed. Four future shapes in either slot caused no captures, commits or clears on either host run. T03 passed with synthetic inputs. Production comparison wiring belongs to 011. No live shortcuts, visible dialogs, real timer wait, power interruption or app launch tested.

## T04 Retained backup

**Failed, medium priority, 009 only.** Shared contracts 4 and 5 require confirmed clear. The accepted zero-generation file in 009 T01 can coexist with recoverable history. The current Save action does not normally create that file. A confirmed empty list has one generation and is a different, passing case.

1. Save the synthetic three-entry history. Read its revision and conditionally commit `SnapshotCodec.Encode(SnapshotHistory.Empty)` with HistoryFiles. The store accepts the primary and retains the populated backup.
2. Open a new recording host. Expect a way to request confirmed deletion without sampling. Observed Loaded with a revision, no lists, Save enabled, Clear disabled, Discard hidden and zero host clear calls. No deletion was confirmed.
3. Direct conditional storage clear succeeded and reopened Missing. Separately recreate both original files and remove only the fixture primary. Backup recovery returns three entries. This demonstrates retained data when the user cannot request clear. No successful clear was undone.

At `src/ReOpen.App/Recording/HistoryReport.cs` lines 23 and 33, zero lists map to NeverSaved and discard requires Corrupt. The existing History control enables Clear only for Saved (SnapshotHistoryView.xaml.cs line 39). MainWindow.xaml.cs line 61 hides the other action. Both 009 alone and the combined copy reproduced this.

Return to 009 for round 1. Expose a clearly labeled host confirmation for readable, revisioned empty storage, including recovered empty content. Keep Missing, unsupported and unreadable states protected and retain the separate damaged-data consent. Use the displayed revision. Test cancel, concurrent replacement, confirmed deletion of both files and Missing restart with no intervening sample or save. Preserve existing checks. Re-run T01–T04 before accepting 009. 010 may go first after authorization. Keep 011 queued.
