# Independent Wave E review · 2026-12-25

[Plan](../plans/2026-12-25-018-wave-e-review.md) · [Progress](../progress/2026-12-25-018-wave-e-review.md) · [Joint run](2026-12-25-031-wave-e-joint-regression.md)

## T01 · Verified inputs

Local main, origin/main, git ls-remote and the common ancestor agreed on `eed997edbb38dc598c7699299e6c8253eeeacb7c`. Both heads were direct children with clean worktrees. Inspected git worktree list, status including untracked paths, log, merge-base, diff --check, name-status -M, source, tests and branch records.

| Plan | Head | Scope and original evidence |
| --- | --- | --- |
| 011 | `7bf17dd5dd492188c5b1d059677936512a610c2a` | 12 paths in App, verifier, SnapshotPreview tests and own records including `2026-12-25-028-snapshot-comparison-preview-run-01.md` |
| 016 | `a40ad79ed2df163c39d08ca9931c79f1c2b87581` | 9 paths in ManualReopen under Core and Windows, standalone tests and own records including `2026-12-25-029-manual-reopen-run-01.md` |

No overlap, deletion, rename or out-of-scope change. Verified file counts and every blob against git ls-tree -r for base (167), 011 (173), 016 (175) and base plus both full deltas (181). T01 passed.

## T02 · Submitted checks

PowerShell 7 on Windows, SDK 10.0.405, separate CLI homes, package caches and temporary directories. In fresh git archive exports used SnapshotPreview for 011 and ManualReopen for 016.

```powershell
.\eng\verify.ps1 -DocsOnly
.\eng\verify.ps1
$project = "tests/ReOpen.$suite.Checks/ReOpen.$suite.Checks.csproj"
dotnet restore $project --configfile NuGet.Config
dotnet run --project $project -c Release --no-restore
```

Expected and observed exit 0. Each had 96 Markdown files, 24 pairs and zero Release warnings or errors. The SDK workload advisory did not affect the offline build.

- 011 ran eleven suites. Three saved identities produced one running, one simulated missing and one review. Two review-only tray fixtures survived restart. Duplicate compare, selection changes, damaged files and replacement of identical bytes discarded stale results. Minimum-size list viewports were 87.2 and 69.4 DIP.
- 016 retained the eight baseline suites. The standalone suite denied twelve unsafe proofs, checked local file restrictions and request options, and consumed a batch once across 32 callers. The synthetic consumer distinguished observed, present, failed and unconfirmed results.
- In separate disposable exports changed only the expected startup catalog count from zero to one for 011 and expected request count from one to two for 016. Both direct assertions failed as intended (exit 1 and -532462766 respectively). The 011 common verifier propagated the SnapshotPreview failure with exit 1.

T02 passed for the submitted suites. The additional T04 failure remains open. No real user processes, desktop inventory, reboot or startup changes.
