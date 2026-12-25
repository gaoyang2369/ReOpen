# 2026-12-25-007-entry-evidence · Read-only application entry evidence

[Progress](../progress/2026-12-25-007-entry-evidence.md) · [Shared contracts and fixtures](2026-12-25-004-snapshot-planning.md#shared-contracts) · [Map](../README.md)

**Outcome.** Determine whether a grouped image has a corroborating user-facing entry and explain unresolved cases. This prepares comparison without granting permission to start anything. Do not investigate the unmatched live tool without a separate approved comparison.

**Gate.** Wave C. Start from the local commit containing the [planning agreement](2026-12-25-004-snapshot-planning.md). No sibling branch is required. Use `plan/2026-12-25-007-entry-evidence` in `../ReOpen-007-entry-evidence`.

**Write boundary.** `src/ReOpen.Windows/Entries/`, `tests/ReOpen.Entry.Checks/`, this plan's progress and new evidence only. Leave the solution, verification script, host wiring and all other components untouched. Add no package or project dependency on a sibling plan.

**Resources.** Injected shortcut records and disposable local fixtures only. Use an isolated cache and a package-free console check project. Never launch real applications, change startup or collect a live inventory during automated checks.

## Deliverable

Expose a per-sample immutable catalog in ReOpen.Windows.Entries with a Resolve(string imagePath) method compatible with the existing Func<string, ImageEvidence?>. Separate local Start menu shortcut reading from deterministic matching. Enumerate only explicitly supplied local roots. Inspect stored shortcut metadata without launching, resolving remote targets or persisting arguments. Reject links requiring arguments. Missing host, helper or elevation evidence stays unknown. Record source limitations and an aggregate diagnostic for unavailable catalogs.

## Acceptance

| Test | Task | Verification | Required result |
| --- | --- | --- | --- |
| T01 | Read bounded local inputs | Use an injected reader plus at least one disposable local shortcut fixture. Cover missing roots, denied metadata and malformed links. | No execution, network resolution, prompt or change to the shortcut. Absence stays unknown. One bad entry cannot discard healthy siblings. |
| T02 | Match by target | Test a renamed link, identical filenames on two drives, case variations, duplicate equivalent entries, stale targets and a shortcut with arguments. | Only a corroborated, unambiguous direct local target gets positive entry evidence. Never match by friendly name alone. No argument content is returned, logged or stored. |
| T03 | Preserve uncertainty | Feed verified and unverified host status through real Core classification. Vary hidden state, helper roles, elevation, shared interpreters and conflicting hints. | Direct entry alone cannot establish non-host or approve a launch. Helpers remain excluded. Ambiguous, elevated and unresolved targets remain Review. |
| T04 | Check lifecycle | Build a fresh catalog twice with changed fixtures. Inject a recoverable provider fault and cancellation. Compare counts across 100 synthetic queries. | Use one index per sample, no stale positive after removal and no bare PID join. Honor the existing resolver exception contract. Report aggregate counts only. |

## Verification and handoff

Run the first command before implementation and the entire block after it. Use the shared synthetic case where applicable. Exercise the failure paths above and capture sanitized counts.

```powershell
.\eng\verify.ps1
dotnet restore tests/ReOpen.Entry.Checks/ReOpen.Entry.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Entry.Checks/ReOpen.Entry.Checks.csproj -c Release --no-restore
.\eng\verify.ps1 -DocsOnly
```

Completion requires all tests passed with new linked evidence, a documented consumer interface, limitations and a local reviewed commit. If the contract is incomplete, withhold integration and keep the worktree. Remove only disposable fixtures owned by this suite.
