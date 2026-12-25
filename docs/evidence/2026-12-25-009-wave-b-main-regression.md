# Wave B · Main regression · 2026-12-25

[Integration plan](../plans/2026-12-25-003-wave-b-integration.md) · [Progress](../progress/2026-12-25-003-wave-b-integration.md) · [Independent review](2026-12-25-008-wave-b-independent-review.md)

## T01 · History

The local main, origin/main and queried GitHub main started at `78622264eef2b3027942d3621f4e54c3e4b458f9`. GitHub reported no commit status records or workflow runs for either reviewed head. Both PRs targeted main and used the expected source SHA with merge commits.

| PR | Source | Merge | Paths |
| --- | --- | --- | --- |
| [#7 · Discovery](https://github.com/gaoyang2369/ReOpen/pull/7) | `a3dc31fc665a1d21761e8c99defbf9a31708cd2f` | `008d0910f6dd72cd470a5f821d6e5f2aa2781a09` | 11 |
| [#8 · Review](https://github.com/gaoyang2369/ReOpen/pull/8) | `08b2b208490bdd46ce29ea6e178eb2139e6f3018` | `be0c75655d7be23fa476280c2bf9795475a64272` | 5 |

After `git fetch --no-tags origin main`, checked parent pairs, ancestry, changed paths and each source blob using `git show -s --format=%P`, `git merge-base --is-ancestor`, `git diff --name-only` and `git rev-parse`. All matched. Local main advanced by fast-forward.

## T02 · Regression

Windows x64, PowerShell 7.7.0, .NET SDK 10.0.405, offline restore and isolated caches. An initial local wrapper had a parameter quoting error before tests started. Corrected the wrapper outside the project. From the repository root use the archived runner with `pwsh -NoProfile -File <archive>/integration/Check-Main.ps1 -Revision be0c75655d7be23fa476280c2bf9795475a64272`. The runner used a fresh Git archive and matched all 85 files against Git objects. No native desktop scan was run.

Ran `.\eng\verify.ps1 -DocsOnly`, `.\eng\verify.ps1` and `dotnet tests/ReOpen.Checks/bin/Release/net10.0/ReOpen.Checks.dll`. Repeated the focused checks with `dotnet run --project tests/ReOpen.<suite>.Checks/ReOpen.<suite>.Checks.csproj -c Release --no-restore` for Windows, Preview and Discovery. Verified 46 Markdown files, nine plan pairs, project boundaries and a clean Release build. Windows and Discovery outputs matched across two dedicated runs.

| Expected | Observed |
| --- | --- |
| Preserve Core and view behavior | 17 instances in 16 Core groups. Six preview states passed. The host kept 158.9 DIP of list height at its simulated minimum with a 320-character reason. |
| Preserve the discovery matrix | 10 slots, 9 instances, 8 groups, 3 eligible, 3 review and 2 excluded. Eight selected reasons and all 12 reason mappings passed. Without image evidence all eight groups required review. |
| Repeat the independent synthetic probes | 200 permutations, 20 refreshes, 200 overlaps rejected, 10 partial capture retries and zero open handles. No late rows during 300 ms after close. |
| Prove that verification detects incorrect results | In a second disposable copy only, changed the expected summary from 3/3/2 to 4/3/2. Verification failed at the intended assertion with exit 1. The overall harness passed. |

## T03 · Scope

The [first desktop sample](2026-12-25-006-application-discovery-run-01.md) matched two of three tools twice. The [approved repeat](2026-12-25-007-application-discovery-run-02.md) matched the agreed pair twice, both review-only. These are historical observations. No new live test was performed. The unmatched label remains unresolved. The default source cannot establish a trusted launch entry. Persistence, automatic recording and reopening remain outside this release.
