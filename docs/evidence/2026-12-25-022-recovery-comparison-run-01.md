# Recovery comparison · Run 01 · 2026-12-25

[Plan](../plans/2026-12-25-010-recovery-comparison.md) · [Handoff](../progress/2026-12-25-010-recovery-comparison.md) · [Synthetic checks](../../tests/ReOpen.Comparison.Checks/Program.cs)

## Revision and baseline

Tested the 010 working tree on `05dfc08f4bf7ba382df2ec62c5ea6e546ab78863` with the Recovery sources and standalone checks in this commit. The clean main, origin/main and remote main matched. The first sandboxed remote check exited 128 with a connection failure. The authorized read-only retry found main at the fixed base and no remote 010 ref. Both ancestry checks exited 0 for reviewed 005 `9612d331f358767cc1922bf2d8cb310fd6952dd4` to base and base to 010 HEAD. Checked active refs and worktrees for the day's evidence numbers before reserving 022.

Windows, PowerShell 7.7.0, .NET SDK 10.0.405, worktree-private CLI home, package cache and temporary directory. NuGet.Config clears package sources. Pre-change `.\eng\verify.ps1` exited 0 with 80 Markdown files, 20 plan pairs, project boundaries, Release with zero warnings and errors and all Core, Windows, Preview and Discovery checks passing.

## Commands

From the independent checkout with the isolated environment, run the following commands. The standalone executable references Core only and is outside the solution.

```powershell
dotnet restore tests/ReOpen.Comparison.Checks/ReOpen.Comparison.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Comparison.Checks/ReOpen.Comparison.Checks.csproj -c Release --no-restore
.\eng\verify.ps1 -DocsOnly
.\eng\verify.ps1
```

## Synthetic results

| Test | Expected | Observed |
| --- | --- | --- |
| T01 | Match stable identities once despite PID, case and count changes. Distinguish equal names by drive and directory. Hold ambiguity. | Passed. Six instances in five groups saved two Review and one Eligible with two omissions. Later two present and one absent. Duplicate helpers alone allowed one independently confirmed main proposal. Retired target unavailable. Ambiguous roles, conflicting main groups and both sides of a contradictory key and hint held. |
| T02 | Ignore historical permission and hints. Require independent evidence. Exclusions override every assessment. | Passed. 17 negative assessment cases for a previously Eligible target, each repeated with exclusion. Zero proposals. Exclusions also blocked full proof for present and absent identities. One invalid generation and four invalid entry sets held, including duplicate history and altered hints. |
| T03 | Keep positives but suppress uncertain absence and cancel a proposal if conditions change. | Passed. Four incomplete quality combinations and two unbound cases produced zero proposals. Stable recheck received one. Appearance, degraded capture, new exclusion and lost proof each received zero. New identities becoming eligible during recheck did not expand the original set. |
| T04 | At least 100 permutations, repeated comparisons and exact order, reasons and fake receipts. | Passed. Seed 10, 128 permutations of entries, candidates, exclusions and assessments, twice each. Six rows per comparison, two fresh rechecks and two ordered receipts per simulation, 512 receipts across 256 independent simulations. Encoded history unchanged. |

## Failures and controls within this run

The initial matrix passed. Extending T03 with a non-path key and no hint reproduced a false absence (exit 1). The comparison now withholds absence when neither key nor hint identifies an application. Extending T04 with two case variants of one proof then exposed a false conflict (exit 1). Normalizing both assessment identities before comparing duplicate facts fixed it. The expanded matrix passed with both reproductions retained.

For the negative control, copied just Directory.Build.props, NuGet.Config, Core sources and project, and the comparison sources and project to a new ignored directory under `.artifacts`. Changed the expected T01 group count from five to four only there. A no-index diff showed one changed expectation. Repeated restore and run from the copy. Restore succeeded and the executable reported `FAIL InvalidOperationException: T01 shared fixture` with exit 1. The original test source hash was unchanged.

## Regression and verdict

All four commands exited 0 on the corrected sources. Both documentation passes checked 81 Markdown files and 20 plan pairs. Reference boundaries, Release (zero warnings and errors), Core, Windows, Preview and Discovery all passed. The pre-commit numbering check found 021 in the parallel worktree and 022 only here. T01–T04 passed locally.

## Limits

Only in-memory synthetic observations and target assessments. No OS calls in the comparison, real launch, desktop or menu enumeration, login registration, restart, user data, real policy, UI, storage integration or joint 009/011 execution. The caller supplies target freshness and attestation. Historical metadata does not authenticate a binary. Independent review and integration remain pending.
