# Wave D independent review · 2026-12-25

[Plan](../plans/2026-12-25-014-wave-d-review.md) · [Progress](../progress/2026-12-25-014-wave-d-review.md) · [Combined checks](2026-12-25-024-wave-d-joint-regression.md)

## T01 · Inputs

Local main, origin/main and the queried remote main agreed on `05dfc08f4bf7ba382df2ec62c5ea6e546ab78863`. Both clean plan heads were one commit above it. Their common ancestor was main. No drafts were included.

| Branch under plan/ | Reviewed commit | Changed paths | Branch evidence in docs/evidence |
| --- | --- | --- | --- |
| 2026-12-25-009-snapshot-recording | `08309342e8a4d2b16585dc5fe04bc63969678100` | 12 | `2026-12-25-021-snapshot-recording-run-01.md` |
| 2026-12-25-010-recovery-comparison | `3695d9ed2fc4490cb95c61c97ee7e913e7705db6` | 7 | `2026-12-25-022-recovery-comparison-run-01.md` |

Checked worktree lists and status including untracked paths, git log, merge-base, diff --check, diff --name-status -M and full changes from main against each plan, progress and evidence. 009 owns the recording host, mapper, verifier and recording checks. 010 changes portable recovery and its checks. Both update only their own records. No file overlap, rename, deletion, generated payload or extra evidence number. T01 passed.

## T02 · Independent reruns

Windows, PowerShell 7.7, .NET SDK 10.0.405. Used separate git archives, private CLI homes, package caches and temporary roots. In each export ran the following with the matching suite name.

```powershell
.\eng\verify.ps1 -DocsOnly
.\eng\verify.ps1
$project = "tests/ReOpen.$suite.Checks/ReOpen.$suite.Checks.csproj"
dotnet restore $project --configfile NuGet.Config
dotnet run --project $project -c Release --no-restore
```

Expected success. Both passed with 81 Markdown files, 20 pairs, clean Release builds and baseline Core, Windows, Preview and Discovery. SDK workload advisory only. 009 retains prior checks and adds Snapshot, SnapshotStore, History and Recording. Comparison is standalone as required by 010.

- Recording T01–T04 passed. Three verdicts, seven startup states and both future slots. Ten captures, seven groupings and two of three writes in T02. Eleven of thirteen in T03 with five plus pin and Active / Backup / Active. T04 saw three writes, two successful clears in five attempts and two Missing reopens. Rendering uses the same read as the write token. Stop cannot retract a synchronous commit already entered.
- Comparison T01–T04 passed. Six instances, five groups, three saved, two omitted, then two present and one absent. Seventeen holds repeated with exclusion, one invalid generation and four invalid entry sets. Four incomplete cases and two unknown identities held. One simulated receipt fell to zero on each of four changes. 128 permutations twice gave six ordered rows and two receipts per run. The pure comparison requires fresh independent assessment and explicit simulation policy.
- Negative controls in separate disposable copies changed only the expected saved entry count from three to four for Recording and group count from five to four for Comparison. Both direct runs exited 1 at the shared fixture. The 009 verifier also exited 1 at Recording as expected.

T02 passed for the submitted suites. The additional T04 review case blocks 009 separately. No real inventory, production history, launcher, startup change or OS restart.
