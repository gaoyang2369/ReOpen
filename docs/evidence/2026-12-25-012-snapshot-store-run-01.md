# Snapshot store · Run 01 · 2026-12-25

[Plan](../plans/2026-12-25-006-snapshot-store.md) · [Handoff](../progress/2026-12-25-006-snapshot-store.md) · [Checks](../../tests/ReOpen.SnapshotStore.Checks/Program.cs)

## Environment and commands

Tested the 006 working changes in this commit over local planning head `43e39bd6391480dc20c97419d360cbd1337f4e9a`. Both ancestry checks passed from main `0712a6d1c5fd150920cb03619da3e8cafc9ef6ff` through planning to the clean starting HEAD. The remote branch query succeeded with no matching 006 head on retry outside the network sandbox. Evidence 012 was unused across local branches, remote-tracking refs and linked worktrees.

Windows x64 build 26100, NTFS, PowerShell 7.7.0, SDK 10.0.405. Used the supplied SDK in the process PATH and worktree-local CLI and package directories. Each suite invocation used its own GUID directory under the check output with synthetic byte markers and a span validator. No JSON or application identities were needed.

```powershell
.\eng\verify.ps1
dotnet restore tests/ReOpen.SnapshotStore.Checks/ReOpen.SnapshotStore.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.SnapshotStore.Checks/ReOpen.SnapshotStore.Checks.csproj -c Release --no-restore
.\eng\verify.ps1 -DocsOnly
.\eng\verify.ps1
```

Baseline passed 66 Markdown files, 18 plan pairs, reference boundaries, Release with zero warnings and errors and all existing suites. During development a command length limit and an SDK path encoding issue interrupted setup. Separate PowerShell invocations resolved both. The initial test build failed with CS0117 for a hard-link helper unavailable in .NET 10. Using the Windows API in the fixture fixed the build. All four focused checks then passed, including the added failure and contention cases on rerun.

## T01

Expected independent roots, distinct missing, empty and unavailable states, bounded reads and writes and no redirected access. Two absent reads created no directories. A valid empty marker survived reopening. The other root rejected the first root's token and kept its own B. Exactly 4 MiB round-tripped. One byte more was rejected on input and disk. Malformed and future candidates left the active bytes intact. Three invalid roots were rejected. A junction at the root and at an ancestor plus three hard-linked file positions returned Unavailable without changing the target.

## T02

Expected no fabricated first history and no loss of a previous commit. Injected I/O errors before flush, after flush and before publication on first save and update. All six returned Unavailable with no residual stage. Fresh instances saw Missing or A as expected. Six planted valid temporary payloads were ignored. A real sharing violation blocked replacement after validation, preserved A and allowed a fresh retry to publish B.

## T03

Expected verified fallback with no implicit repair or downgrade. Saved A then B and damaged B. A fresh instance returned Recovered with backup A. The stale clear conflicted. A blocked clear, a blocked replacement and an injected access denial all preserved A. Explicit repair restored B while retaining A. Removing B also exposed A. Independently locking either file blocked reads and both mutations. A future marker in either slot was preserved and blocked both mutations. Two corrupt copies yielded no bytes, refused commit and allowed explicit clear.

## T04

Expected one winner per revision and no resurrection after clear. Twenty two-writer races using fresh instances, beginning with an absent root, produced 20 commits and 20 conflicts. Each winner's bytes matched the next read. All 20 stale clears conflicted. A byte-identical rotation invalidated its prior token. Clear removed the active, backup and exact owned stage while retaining the adjacent lookalike sentinel. Three stale saves across clear and repeated clear conflicted. Fresh save succeeded and the lock file reopened exclusively.

## Negative control and regression

Copied the two source projects, the check sources and build configuration into an isolated ignored directory with separate caches. Changed only the first absent read expectation from Missing to Loaded there. The same restore succeeded and the Release check exited 1 with `Expected Loaded, got Missing`. The original expectation stayed unchanged.

Documentation and full verification both passed with 67 Markdown files and 18 pairs. The Release build reported zero warnings and errors. Core kept 17 instances in 16 rows, the Windows checks ended with zero open handles, Preview passed all six states and Discovery retained 9 instances in 8 groups (3 eligible, 3 review, 2 excluded). The separate SnapshotStore suite passed all four checks.

**Verdict.** T01 through T04 passed for this local assignment.

## Limits

Cooperating instances shared a real Windows file gate within one process. No separate-process crash, power cut, disk exhaustion, hostile path swaps, production ACL or physical durability test. Staging and replacement protect individual publications. Clear is ordered and can partially complete on I/O failure. The stamp can change before publication. No live profile, desktop inventory, launcher, restart, startup change, codec integration or host test. Independent review and integration remain pending.
