# Wave B independent review · 2026-12-25

[Review plan](../plans/2026-12-25-002-wave-b-review.md) · [Review handoff](../progress/2026-12-25-002-wave-b-review.md) · [Discovery plan](../plans/2026-12-24-002-application-discovery.md) · [Discovery handoff](../progress/2026-12-24-002-application-discovery.md)

**Disposition.** Accept the read-only discovery milestone at `a3dc31fc665a1d21761e8c99defbf9a31708cd2f` within the user-approved two-tool scope. No blocking defect was found. The third tool from the initial comparison remains unverified. This review adds documentation only. No publication, merge or cleanup occurred.

## Review T01 · Scope and implementation

Checked `git worktree list --porcelain`, `git status --short --branch --untracked-files=all`, `git branch -avv`, `git ls-remote --symref origin HEAD refs/heads/*`, ancestry, `git diff --check` and the full change from main. Both original checkouts were clean. Local main, origin/main and queried remote main matched `78622264eef2b3027942d3621f4e54c3e4b458f9`, the direct parent. Origin's default is main. Reviewed heads 004 at `2a87558`, 005 at `5239188` and 006 at `7e7ece9` are ancestors.

The 11 paths comprise three App files, four Discovery check files, the verification script, progress and two evidence files. No change to Core, Windows or the standalone preview. The check project intentionally uses the Windows check assembly name for fixture access. Its output is isolated by project path. Keep those output folders separate.

The production host starts idle, requests one detailed capture on a worker and applies results on the dispatcher. It ignores completion after close. The mapper uses named decisions, neutral maintenance text and Core grouping. No startup registration, inventory persistence, command collection, app launch or recovery was introduced. The initial test-first sequence is reported by the developer and cannot be reconstructed from a single commit.

## Review T02 · Independent offline execution

Windows x64, PowerShell 7.7.0, .NET SDK 10.0.405. Extracted the reviewed commit with `git archive` into a new directory. All 82 files matched `git ls-tree -r` via `git hash-object --no-filters`. Used offline restore and disposable CLI and package directories. Commands inside the unmodified archive were as follows. Repeat both Windows and Discovery commands to compare their output.

```powershell
.\eng\verify.ps1 -DocsOnly
.\eng\verify.ps1
dotnet tests/ReOpen.Checks/bin/Release/net10.0/ReOpen.Checks.dll
dotnet run --project tests/ReOpen.Windows.Checks/ReOpen.Windows.Checks.csproj -c Release --no-restore
dotnet run --project tests/ReOpen.Preview.Checks/ReOpen.Preview.Checks.csproj -c Release --no-restore
dotnet run --project tests/ReOpen.Discovery.Checks/ReOpen.Discovery.Checks.csproj -c Release --no-restore
```

All exited zero. Verified 43 Markdown files and eight pairs, project boundaries and a four-project Release build with zero warnings and errors. The SDK workload advisory did not affect offline checks. The Core matrix retained 17 instances and 16 rows. The standalone Windows and Discovery repeats produced identical output for their respective suites. Preview passed six states and both binding widths.

| Discovery test | Expected | Observed |
| --- | --- | --- |
| T01 | Match the fixed matrix through the real host | 10 slots, 9 instances, 8 groups. 3 eligible, 3 review, 2 excluded. All eight selection reasons matched. |
| T02 | Preserve scope and distinguish incomplete, failed and empty samples | Stale parent removed, eight overlaps rejected, cancellation and failure allowed retry. |
| T03 | Preserve tray and portable identity across refreshes | Three visibility cases grouped once, two equal names remained distinct, stale group removed. |
| T04 | Preserve decisions, reasons and usable minimum layout | All 12 reasons matched. No verified helper was eligible. All 8 groups required review without image evidence. The list retained 158.9 DIP with a 320-character reason at the simulated 500 × 480 minimum. |

### Additional probes

The separate local archive `ReOpen-Wave-B-a3dc31f-Checks.zip` contains `Run.ps1` and `Program.cs`. From the repository root with the reviewed Git objects and SDK on PATH, use `pwsh -NoProfile -File <extracted-directory>\Run.ps1`. The extra project copies the Discovery project definition into `tests/ReviewB` in a disposable tree. It runs via `dotnet restore tests/ReviewB/Review.csproj --configfile NuGet.Config` and `dotnet run --project tests/ReviewB/Review.csproj -c Release --no-restore`.

- A separate nine-instance fixture yielded eight groups, including distinct missing identities, an invalid path, two roles for the same binary and identical filenames. Two hundred permutations with seed 20261225 were stable. Failed and unknown capture statuses discarded supplied rows.
- The unshown STA host accepted 20 refreshes, rejected 200 immediate overlaps and recovered from ten alternating COM failures. Each failed lookup retained its healthy sibling. Counters and selected reasons changed correctly. Fixture handles returned to zero.
- Closed an unshown window during a paused capture. No late rows appeared during 300 ms of dispatcher observation after release. Worker cancellation was outside this check.
- In a second disposable archive, changed the expected summary from 3/3/2 to 4/3/2. The full verification command returned 1 with the intended Discovery assertion. The reviewed files were unchanged.

## Review T03 · Discovery T05 and recommendation

Checked the original scope adjustment against the user's direction in the development session. No live inventory was read or rerun by this reviewer. The following counts come from the developer's controlled desktop tests.

| Evidence | Expected per refresh | Observed per refresh | Missed | False eligible | Duplicates | Review only |
| --- | --- | --- | --- | --- | --- | --- |
| [Initial comparison](2026-12-25-006-application-discovery-run-01.md), both runs | 3 | 2 | 1 | 0 | 0 | 2 |
| [Approved repeat](2026-12-25-007-application-discovery-run-02.md), both runs | 2 | 2 | 0 | 0 | 0 | 2 |

Accept T05 only for the pair selected before the repeat. The set was narrowed after observing the first result. The original miss remains unexplained. Label matching cannot distinguish a naming mismatch from a missed observation. The evidence measures false eligibility within the comparison and gives no general false-positive rate. The developer exercised the production window in an STA host. Standalone executable startup and application recovery remain untested.

The default production source has no trusted image resolver. Its observations cannot establish direct-entry eligibility, so both matched tools remained visible for review. Keep uncertain evidence conservative. Investigate the third tool separately if the user expands coverage. Before automatic recovery, establish trustworthy launch evidence or an explicit user approval mechanism.

If authorized later, include the reviewed implementation and this documentation in order, then rerun verification on the actual main commit. Preserve both worktrees and the review kit until then. Reassess any changed code or baseline before integration.
