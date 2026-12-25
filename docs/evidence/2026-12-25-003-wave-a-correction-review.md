# Wave A correction review · 2026-12-25

[Plan](../plans/2026-12-24-007-wave-a-review.md) · [Handoff](../progress/2026-12-24-007-wave-a-review.md) · [Previous findings](2026-12-24-012-wave-a-independent-review.md) · [Joint recheck](2026-12-25-004-wave-a-joint-recheck.md)

**Decision.** Both previous blockers are closed on the revisions below. All three components are suitable for authorized integration. No product branches were changed. Plan 002 remains gated.

## T01 · Inputs and scope

From review commit `ab38b90`, inspect the primary checkout and each linked checkout with `git worktree list --porcelain`, `git status --short --branch --untracked-files=all`, `git branch -avv` and `git log --all --oneline`. All five were clean. The initial sandbox identity could not inspect linked status, so the checkout owner context was used without modifying Git trust settings. At inspection `git ls-remote --symref origin HEAD refs/heads/main` confirmed the default branch was main. Local main, origin/main and remote main matched `f628a4db980d6497624b4d59fe5c38f221182a7c`.

| Plan | Previous head | Verified head | Full paths changed since planning |
| --- | --- | --- | --- |
| [004](../plans/2026-12-24-004-windows-observation.md) | `42fb931` | `2a8755870dedb43073cc57d19680736f942a828e` | 11 |
| [005](../plans/2026-12-24-005-application-classification.md) | `6e0b4ff` | `52391886472b1cf40cd821ec7ed927b32f86a37b` | 8 |
| [006](../plans/2026-12-24-006-discovery-preview.md) | `7e7ece9` | `7e7ece9eba12d0dc1cb303adca93a6c541303cac` | 7 |

`git merge-base --octopus 2a87558 5239188 7e7ece9` returned `7e5692a43b16397dbe93aef3e636620716d66015`, a descendant of main. Checked full diffs with `git diff --find-renames --name-status` and `git diff --check` from that base. Inspected `git diff 42fb931 2a87558` and `git diff 6e0b4ff 5239188` in full. Each adds one commit changing its implementation, test file, progress and one evidence page. No edits outside the assigned boundaries, shared files, generated output or private inventory. No drift on 006.

Checked evidence across local heads with `git for-each-ref` and `git ls-tree -r`. The 2026-12-24 series ends at 013. The 2026-12-25 corrections use distinct 001 and 002. The 004 report's adapter and runner blobs match `3ee2fea` and `20e8112`. The 005 classifier and suite match `821bcd4` and `d229a0e`. This review uses 003 and 004 for the same day. Developer worktrees retain their own progress records.

## T02 · Independent runs

Windows x64, PowerShell 7.7.0, SDK 10.0.405. Used fresh Git archives with separate offline caches and CLI homes. Ran `.\eng\verify.ps1` on each. Repeated the dedicated commands below only where the matching project exists. All exited zero. Each verification checked six plan pairs and the project graph, built four Release projects with zero warnings and errors and ran the portable checks. A first-run SDK workload verification advisory did not prevent offline restore or execution.

```powershell
dotnet restore tests/ReOpen.Windows.Checks/ReOpen.Windows.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Windows.Checks/ReOpen.Windows.Checks.csproj -c Release --no-restore
dotnet run --project tests/ReOpen.Windows.Checks/ReOpen.Windows.Checks.csproj -c Release --no-restore
dotnet tests/ReOpen.Checks/bin/Release/net10.0/ReOpen.Checks.dll
dotnet restore tests/ReOpen.Preview.Checks/ReOpen.Preview.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Preview.Checks/ReOpen.Preview.Checks.csproj -c Release --no-restore
```

| Plan | Required behavior and observed results | Disposition |
| --- | --- | --- |
| 004 · 28 Markdown files | Both Windows runs returned five identical lines. Retained 1/11 scope and 6/9 race cases, blocked five invalid callers, kept all three visibility cases. Three recoverable pairs and retries, three propagated exceptions and zero open handles. | Accept |
| 005 · 26 files | Both Core runs preserved smoke, ordering and 17 instances in 16 rows (4 eligible, 7 review, 5 excluded). New checks cover 8 reserved names, 24 numbered variants, 4 controls and 4 verified role exclusions. | Accept |
| 006 · 24 files | Preview STA suite preserved 4 rows from 9 instances, six states, two refreshes and one rejected overlap. Selection and wrapping passed at widths 320 and 900 DIP with no binding warnings or errors. | Accept within standalone scope |

## T04 · Review and next action

- **004.** In `WindowsProcessSource.cs`, the additional exception filter is scoped to optional image lookup. Recoverable failures retain verified rows and set Partial. Null is missing evidence. InvalidDataException reports malformed data. ArgumentException, cancellation and unexpected programming errors propagate. The revised checks strengthen the replaced single-row I/O assertion with sibling, retry, projection and disposal checks.
- **005.** In `ApplicationClassifier.cs`, every component is checked before the first dot using ordinal case-insensitive comparison, including numbered COM and LPT variants. Exclusion precedence and original matrix checks remain intact. This lexical policy makes no claim about file existence, aliases or launch safety.
- **006.** Retain the unchanged view. The joint report records the sizing constraint for the host.

After explicit authorization, ensure the 003 planning base is included first, then integrate 004, 005 and 006 in data-flow order. Preserve the 007 review records separately and reconcile handoffs. The components build independently. Repeat verification on the actual combined commit and revisit any changed head or conflict resolution before releasing 002. Retain all five worktrees and review assets. No push, PR, merge, real application launch or live observation occurred.
