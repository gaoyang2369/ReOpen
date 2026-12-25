# 2026-12-25-010-recovery-comparison · Portable recovery comparison

[Progress](../progress/2026-12-25-010-recovery-comparison.md) · [Shared contracts and fixtures](2026-12-25-004-snapshot-planning.md#shared-contracts) · [Map](../README.md)

**Outcome.** Explain which historical applications are present, absent, uncertain or excluded. Produce an immutable comparison using the accepted snapshot model. Never call a process launcher or read the filesystem.

**Gate.** Wave D. Wait for a verified combined revision containing [005](2026-12-25-005-snapshot-model.md). Confirm reviewed heads and exact base with the coordinator. Use `plan/2026-12-25-010-recovery-comparison` in `../ReOpen-010-recovery-comparison`.

**Write boundary.** `src/ReOpen.Core/Recovery/`, `tests/ReOpen.Comparison.Checks/`, this plan's progress and new evidence only. Leave the solution, common checks, App and Windows unchanged. Consume the reviewed Core model.

**Resources.** In-memory history, current candidates, synthetic target checks and fake sink. Use an isolated cache and a package-free console check project. Never launch real applications, change startup or collect a live inventory during automated checks.

## Deliverable

Accept a selected generation, fresh grouped observations and quality, policy exclusions and an injected current target assessment keyed by stable identity. The assessment is separate from current presence. Model a would-reopen result only when the target was independently corroborated again, allowed by explicit synthetic policy and demonstrably absent. The only execution double belongs in tests.

## Acceptance

| Test | Task | Verification | Required result |
| --- | --- | --- | --- |
| T01 | Compare identities | Change PID, path case, instance count and drive. Include a known helper sharing a path, a portable near-match and a retired target. | At most one proposed action per identity. A helper alone cannot prove the main instance is present. Ambiguous roles and paths are held. |
| T02 | Revalidate evidence | Exercise stale or missing targets, changed metadata, explicit exclusion, shared hosts, elevated applications and previously eligible tampered rows. | No path hint, historical flag, label or old approval suffices. Exclusions win. Missing proof yields review or unavailable with a stable reason. |
| T03 | Fail closed on uncertain samples | Inject partial and failed live captures, incomplete history, unknown identities and a target appearing between comparison and simulated dispatch. | No proposed action from incomplete evidence. Present tools remain present. Rechecking an appearing target suppresses the fake request. |
| T04 | Prove determinism | Shuffle fixtures 100 times, include duplicate groups and run twice with the same inputs. Compare exact reasons and fake sink counts. | Stable ordered output and counts. No OS dependency, real launch, repeated automatic attempts or change to saved data. |

## Verification and handoff

Run the first command before implementation and the entire block after it. Use the shared synthetic case where applicable. Exercise the failure paths above and capture sanitized counts.

```powershell
.\eng\verify.ps1
dotnet restore tests/ReOpen.Comparison.Checks/ReOpen.Comparison.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Comparison.Checks/ReOpen.Comparison.Checks.csproj -c Release --no-restore
.\eng\verify.ps1 -DocsOnly
```

Completion requires all tests passed with new linked evidence, a documented consumer interface, limitations and a local reviewed commit. If the contract is incomplete, withhold integration and keep the worktree. Remove only disposable fixtures owned by this suite.
