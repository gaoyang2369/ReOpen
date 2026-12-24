# Wave A · Independent review

[Review plan](../plans/2026-12-24-007-wave-a-review.md) · [Progress](../progress/2026-12-24-007-wave-a-review.md) · [Joint regression](2026-12-24-013-wave-a-joint-regression.md)

**Decision on 2026-12-24.** Request changes on 004 and 005. Accept 006 as a standalone view. Do not release the integration milestone yet. No merge or remote write was performed.

## T01 · Revision and scope audit

Read-only Git checks used `git worktree list --porcelain`, `git branch -avv`, `git status --short --branch --untracked-files=all`, parent and diff inspection, `git diff --check` and `git ls-remote --symref origin HEAD refs/heads/main`. At inspection origin HEAD pointed to main. Local main, its tracking ref and the queried remote main agreed at `f628a4db980d6497624b4d59fe5c38f221182a7c`. The actual base for each reviewed commit is the local planning commit `7e5692a43b16397dbe93aef3e636620716d66015`.

| Assignment and revision | Scope | Verdict |
| --- | --- | --- |
| [004](../plans/2026-12-24-004-windows-observation.md) · `42fb931b6b8f4cfc193400a6f12cb483e9592335` | 10 paths. Windows adapter, synthetic console suite, progress and evidence 005/008/010/011 | Changes required for per-item resolver failure |
| [005](../plans/2026-12-24-005-application-classification.md) · `6e0b4ff8b661510d93709109cc201edc559b316d` | 7 paths. Portable classifier, runner, matrix, progress and evidence 006/009 | Changes required for unsupported path components |
| [006](../plans/2026-12-24-006-discovery-preview.md) · `7e7ece9eba12d0dc1cb303adca93a6c541303cac` | 7 paths. WPF control, synthetic STA suite, progress and evidence 007 | Accept within the assigned view scope |

Each developer worktree was clean at inspection. Every head is one commit above the same parent. No scope overlap, out-of-scope edits, duplicate evidence sequence, generated build output or actual user inventory in the patches. The reported final source blob IDs for 004 and 005 match Git. The 006 report refers to its containing commit. Recorded history alone cannot establish the exact order of edits inside a commit.

## T02 · Independent verification

Tests ran on Windows x64, PowerShell 7, .NET 10.0.405. Fresh source archives of the three heads used separate working directories, CLI homes and offline package caches. Existing build output was excluded. The repository script passed on each isolated archive. It checked 27, 25 and 24 Markdown files respectively, six plan/progress pairs in each, the project graph and four Release projects. The compiler reported zero warnings and errors. The SDK emitted a workload verification advisory without failing offline restore, build or execution.

| Head | Focused rerun | Observed against its fixtures |
| --- | --- | --- |
| 004 | Windows checks twice after offline restore | Same four output lines. 1 of 11 retained, 5 invalid callers blocked. Race fixture retained 6 of 9, 1 known parent, 1 null path. Three visibility cases survived. No open fixture handles. |
| 005 | Existing checks through verification and directly via the Release DLL | Original contract check and all 17 inputs passed. 16 grouped rows, 4 eligible, 7 review, 5 excluded. Ordering, signal and role checks passed. |
| 006 | Standalone preview STA suite after offline restore | 4 rows from 9 instances. Six states, two refreshes, one overlap rejected. Selection and wrapping passed at widths 320 and 900 DIP. No traced binding warnings. Startup files unchanged. |

Run `.\eng\verify.ps1` in each archive and repeat the focused commands under the verification section of the corresponding plan. The separate Windows and preview projects are outside the solution. The repository script alone does not run those two suites.

## T04 · Required changes and independent disposition

### 004 · High priority · Metadata failure loses healthy rows

In `src/ReOpen.Windows/Discovery/WindowsProcessSource.cs:124-133,151-152`, the injected metadata resolver shares a read-failure filter that omits COMException. In the two-row synthetic test an IOException produced Partial with two rows. A COMException from the first resolver invocation escaped the entire capture and the healthy sibling was never returned. No live source or COM provider was used. The default constructor has no resolver, so the failure is specific to the optional enrichment path.

Limit the change to the Windows adapter and its checks. Isolate provider failures at the optional lookup. Preserve the verified observation, clear untrusted evidence, mark Partial and continue. Avoid suppressing cancellation or unrelated programming failures. Specify how malformed provider inputs are represented. Recheck a healthy sibling, null hints, retry, ordinary projection, one snapshot per call and handle disposal. Run both Windows passes plus repository verification.

### 005 · Medium priority · Invalid Windows paths can be eligible

In `src/ReOpen.Core/Discovery/Classification/ApplicationClassifier.cs:47-72,77-96`, a drive-qualified string with a reserved device component passes the current lexical checks. With direct-entry evidence, a non-host signal and no elevation, all five reserved leaves and all three reserved directory cases in the joint report were eligible. This is a defensive input-contract defect observed with synthetic data. No real device was opened. See the [Windows naming rules](https://learn.microsoft.com/en-us/windows/win32/fileio/naming-a-file#naming-conventions).

Limit the change to the portable classification folder and its fixture suite. Validate each component against case-insensitive device names including extensions and the documented numeric variants. Require Review / InvalidPath, no durable identity or usable hint for ordinary invalid inputs. Preserve verified exclusions and legitimate near-matches. Rerun the 17-input matrix, permutations, original checks and added path cases without OS calls.

### 006 · Accept the control, verify the host separately

No blocking violation of the standalone preview plan was found. The future host owns available content height and must handle refresh failure or cancellation. Keep the preview branch and report intact. Do not equate the STA tests with a displayed, interactive window.

## Recommendation

Review the two corrections independently and rerun the joint checks with the new SHAs. After authorization, include the planning foundation first, then 004, 005 and 006. The order follows data flow. The three components build independently. The preview can be accepted before the others. No change to the reviewed branches is implied. A reviewed, combined commit and a controlled tray test are still required for the later milestone.
