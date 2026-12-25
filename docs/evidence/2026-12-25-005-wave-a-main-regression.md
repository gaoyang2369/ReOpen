# Wave A · Merged main regression · 2026-12-25

[Plan](../plans/2026-12-25-001-wave-a-integration.md) · [Progress](../progress/2026-12-25-001-wave-a-integration.md) · [Previous isolated checks](2026-12-25-004-wave-a-joint-recheck.md)

## T01 · GitHub integration

Starting main was `f628a4db980d6497624b4d59fe5c38f221182a7c`. The five source heads were pushed unchanged. GitHub reported each PR mergeable, with no reported commit statuses or workflow runs. The coordinator used merge commits with the expected source SHA and checked the merged state after each PR.

| PR | Reviewed head | Merge commit | Paths |
| --- | --- | --- | --- |
| [#1](https://github.com/gaoyang2369/ReOpen/pull/1) · 003 | `7e5692a43b16397dbe93aef3e636620716d66015` | `e904f0f6d79a510538006d256db2488c3fd2480c` | 12 |
| [#2](https://github.com/gaoyang2369/ReOpen/pull/2) · 004 | `2a8755870dedb43073cc57d19680736f942a828e` | `b614c7947d06cb9a6a61f6c396aabe5444e51c31` | 11 |
| [#3](https://github.com/gaoyang2369/ReOpen/pull/3) · 005 | `52391886472b1cf40cd821ec7ed927b32f86a37b` | `7f0c5a6f662ee476a8c87cf727ae92c4f26b4c8e` | 8 |
| [#4](https://github.com/gaoyang2369/ReOpen/pull/4) · 006 | `7e7ece9eba12d0dc1cb303adca93a6c541303cac` | `74a16c42341b40429f04442d84c79420189148bf` | 7 |
| [#5](https://github.com/gaoyang2369/ReOpen/pull/5) · 007 | `0815ecd4eca2d0101e81679e8aaa0463efcf5531` | `2ae054e933720c5d605bf037f6c553cec5064299` | 7 |

After `git fetch --no-tags origin main`, verified both parents of each merge with `git show -s --format=%P`, ancestry with `git merge-base --is-ancestor`, and each path and blob against its PR head with `git diff --name-only` and `git rev-parse`. All matched. The primary checkout advanced by fast-forward to `2ae054e933720c5d605bf037f6c553cec5064299`.

## T02 · Actual main

Windows x64, PowerShell 7.7.0, SDK 10.0.405, fresh local CLI and package caches. In the separate integration archive use `pwsh -NoProfile -File <archive>/integration/Check-Main.ps1 -Revision 2ae054e933720c5d605bf037f6c553cec5064299` with the script path resolved from the repository root. It extracted the fetched revision with `git archive` and compared all 71 files against `git ls-tree -r` using `git hash-object --no-filters`. It then ran these checks in the extracted tree. The harness was added only to the temporary copy after the repository suites.

```powershell
.\eng\verify.ps1
dotnet tests/ReOpen.Checks/bin/Release/net10.0/ReOpen.Checks.dll
dotnet restore tests/ReOpen.Windows.Checks/ReOpen.Windows.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Windows.Checks/ReOpen.Windows.Checks.csproj -c Release --no-restore
dotnet run --project tests/ReOpen.Windows.Checks/ReOpen.Windows.Checks.csproj -c Release --no-restore
dotnet restore tests/ReOpen.Preview.Checks/ReOpen.Preview.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Preview.Checks/ReOpen.Preview.Checks.csproj -c Release --no-restore
dotnet restore ReviewHarness/Review.csproj --configfile NuGet.Config
dotnet run --project ReviewHarness/Review.csproj -c Release --no-restore
```

All commands exited zero. The SDK emitted a workload advisory during offline restore. All four projects built with zero compiler errors or warnings. Verification checked 38 Markdown files and seven plan pairs.

| Expected | Observed |
| --- | --- |
| Repeat the portable matrix and corrections | 17 instances, 16 groups, 4 eligible, 7 review, 5 excluded. All 8 invalid paths and 4 legal controls passed individually. |
| Repeat Windows output and isolate resolver faults | Five identical lines on both runs. The harness preserved both rows across six recoverable exceptions, recovered on retry and propagated three contract or cancellation errors with zero leaked handles. |
| Preserve view behavior | Six states, two refreshes, one overlap refused, no binding warnings at 320 and 900 DIP. |
| Reproduce the cross-layer matrix | 11 slots, 8 in scope, 7 groups (2 eligible, 3 review, 2 excluded). All seven selection reasons and 100 permutations passed. Empty, partial, failed and repeated rows passed. |

## T03 · Release decision

Release one [Plan 002 session](../progress/2026-12-24-002-application-discovery.md) after verifying the final handoff revision. Named mappings remain essential because numeric conversion changes two decisions. Without metadata, all seven groups required review. Leave uncertain roles and host facts unknown. At 430 × 215 DIP the list measured 18.3 DIP and collapsed to zero for a long reason. Verify the host at its minimum size.

The harness used fixtures and an unshown STA control. No production wiring, real process or tray observation, recovery, registration or reboot was exercised. T05 needs a separately approved controlled desktop. Preserve the reviewed Git bundle, original and corrected review kits, main verification runner and sanitized results outside the worktrees.
