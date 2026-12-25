# Wave C independent review · 2026-12-25

[Plan](../plans/2026-12-25-012-wave-c-review.md) · [Progress](../progress/2026-12-25-012-wave-c-review.md) · [Joint regression](2026-12-25-017-wave-c-joint-regression.md)

## T01 · Provenance and scope

Expected four isolated submissions on the original planning base plus the coordinator correction. Ran `git worktree list`, `git branch -avv`, per-tree `git status --short --branch --untracked-files=all`, ignored source and test checks, `git ls-remote --heads origin main`, `git merge-base --octopus`, `git log`, `git diff --name-status -M` and `git diff --check`. All six starting trees were clean. Ignored source and test entries were confined to build output. Confirmed local main, tracking ref and remote main at `0712a6d1c5fd150920cb03619da3e8cafc9ef6ff`. All five tips had common ancestor `43e39bd6391480dc20c97419d360cbd1337f4e9a`, itself above main.

| Plan | Reviewed Git object | Paths | Submission evidence |
| --- | --- | ---: | --- |
| [004](../plans/2026-12-25-004-snapshot-planning.md) | `7ebfb6495cd9b3c9420afa7c1dfb92cb8306d81b` | 5 | 015 |
| [005](../plans/2026-12-25-005-snapshot-model.md) | `95aac2f6f0b023d68e811fce9ad3510b25aac606` | 8 | 011 |
| [006](../plans/2026-12-25-006-snapshot-store.md) | `1a3196768c232b4a425d01c82a084946f4218f8c` | 8 | 012 |
| [007](../plans/2026-12-25-007-entry-evidence.md) | `e597394647a7a00b911920cdd79878a719ea10f3` | 7 | 013 |
| [008](../plans/2026-12-25-008-snapshot-history-view.md) | `966337d6fe203a7301df7660eb63fad0cd235f6b` | 7 | 014 |

Checked each matching handoff and evidence in its submitted tree. All four contain T01–T04 and unique evidence IDs. Each implementation changes only its named source and check directories, its own progress and one evidence file. No shared host, project configuration, verification or hook edits. All three 005 sources are tracked under the corrected SnapshotModel folder. The five 007 source and test blob prefixes match its report. No overlap, deletion or rename. Passed.

## T02 · Independent executions

PowerShell 7.7.0 on Windows with offline SDK 10.0.405. Used a separate `git archive --format=zip` per tip. Checked files against `git ls-tree -r` by Git blob ID before building. Used separate temporary directories, CLI homes and package caches. For each export ran `.\eng\verify.ps1` then `dotnet restore tests/ReOpen.<suite>.Checks/ReOpen.<suite>.Checks.csproj --configfile NuGet.Config` and `dotnet run --project tests/ReOpen.<suite>.Checks/ReOpen.<suite>.Checks.csproj -c Release --no-restore`. Suite names below replace the variable.

All four baseline runs passed 67 Markdown files, 18 pairs, reference boundaries and the Core, Windows, Preview and Discovery suites. Release reported zero warnings and errors. The SDK printed a nonblocking workload verification advisory. Each dedicated run passed. Each single changed expectation in a separate fresh copy failed with exit 1 at the intended assertion.

| Plan and suite | Verified files | Observed | Negative control |
| --- | ---: | --- | --- |
| 005 Snapshot | 112 | Three saved, two omitted. Six complete plus one partial. Pin survived a partial-only run. 60 codec cases and 4 MiB bound passed. | Expected four saved instead of three. |
| 006 SnapshotStore | 112 | Six interruptions, six orphans, two junction paths, three hard links, backup recovery, 20 winners and 20 conflicts. | Expected Loaded on first missing read. |
| 007 Entry | 111 | Four unchanged links, two equivalent entries for one target, 50 then zero hits in two sets of 100 queries, three recoverable and three propagated faults. | Expected 51 first hits. |
| 008 History | 111 | Confirmed selection, stale confirmation rejection, 100 rows at 468 × 416 and 900 × 640 DIP, 167.4 and 424.5 DIP viewports. No binding diagnostics. | Expected four saved in the summary. |

Passed for submitted tests. The new T04 case in the joint report overrides the 005 readiness claim. No physical crash, separate-process durability, real user shortcuts, shown window, actual restore or startup behavior was tested.
