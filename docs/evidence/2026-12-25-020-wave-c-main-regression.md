# Wave C regression on main · 2026-12-25

[Plan](../plans/2026-12-25-013-wave-c-integration.md) · [Progress](../progress/2026-12-25-013-wave-c-integration.md) · [Re-review](2026-12-25-019-wave-c-recheck-01.md)

## T01 · Integrated sources

The target was main at `0712a6d`. Used normal merges with the expected head SHA. Before each merge checked head, base, mergeability and available status and workflow results. No GitHub status or pull request workflow run was reported for those heads. After each merge checked the remote PR state and merge SHA.

| Plan | PR | Reviewed head | Main result | Paths |
| --- | --- | --- | --- | ---: |
| 004 | [#10](https://github.com/gaoyang2369/ReOpen/pull/10) | `7ebfb64` | `e494ec7` | 19 |
| 006 | [#11](https://github.com/gaoyang2369/ReOpen/pull/11) | `1a31967` | `78aee19` | 8 |
| 007 | [#12](https://github.com/gaoyang2369/ReOpen/pull/12) | `e597394` | `73922fa` | 7 |
| 008 | [#13](https://github.com/gaoyang2369/ReOpen/pull/13) | `966337d` | `feb582e` | 7 |
| 005 | [#14](https://github.com/gaoyang2369/ReOpen/pull/14) | `9612d33` | `d3aa279` | 9 |
| 012 | [#15](https://github.com/gaoyang2369/ReOpen/pull/15) | `6fe9222` | `36261d0` | 7 |

After `git fetch --no-tags origin main`, verified each parent pair and ancestry with `git show -s --format=%P` and `git merge-base --is-ancestor`. Compared each head's change set from its merge base with the resulting first-parent delta using `git diff --name-only`, then `git diff --exit-code` on those paths. All matched. Fast-forwarded local main. Passed.

## T02 · Fresh checkout regression

Tested integrated commit `36261d0dbbd0b8898b9acdb91df938c6119e6298` using Windows, PowerShell 7.7.0 and .NET SDK 10.0.405. From the repository root run `pwsh -NoProfile -File <archive>/integration/Check-Main.ps1 -Revision 36261d0dbbd0b8898b9acdb91df938c6119e6298`. The runner verifies all files from a fresh Git archive against their Git blob IDs, isolates caches and temporary files, runs `.\eng\verify.ps1 -DocsOnly` and `.\eng\verify.ps1`, then restores each standalone project using NuGet.Config and runs it with `dotnet run --project <project> -c Release --no-restore`.

Expected parity with the independent re-review. All 138 blobs matched. 77 Markdown files, 19 plan pairs, reference boundaries, Core, Windows, Preview and Discovery passed. Release produced zero warnings and zero errors. Snapshot passed 79 codec cases. SnapshotStore produced 20 winners and 20 conflicts. Entry returned 50 then zero hits in two sets of 100. History passed both sizes with no binding diagnostics. Passed.

## T03 · Combined synthetic checks

The two archived console probes reference the actual merged projects. Both passed 200 permutations, stale shortcut removal, three saved identities including two Review, six complete generations plus partial, selection, restart simulation, backup fallback, confirmed clear and stale write refusal. Tested both storage slots and both operations. All 20 original and 12 extra unknown-version cases returned Unsupported without a revision and preserved both files byte for byte. Passed.

The probes supply temporary adapters. No production recording, real menu or desktop scan, power loss, OS restart, login task or application launch was exercised. Plan 009 must map validator verdicts by name, handle confirmed recovery when both copies are corrupt and preserve unsupported data. Plan 010 must use fresh synthetic assessments without execution. No downstream implementation is included.
