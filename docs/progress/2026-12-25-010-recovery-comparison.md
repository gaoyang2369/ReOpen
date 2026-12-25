# 2026-12-25-010-recovery-comparison · Handoff

[Plan](../plans/2026-12-25-010-recovery-comparison.md) · [Shared agreement](../plans/2026-12-25-004-snapshot-planning.md) · [Map](../README.md)

**Status:** Done. [Run 01](../evidence/2026-12-25-022-recovery-comparison-run-01.md) passed locally. Merged in PR #17. See [main regression](../evidence/2026-12-25-027-wave-d-main-regression.md).

- Branch `plan/2026-12-25-010-recovery-comparison` in `../ReOpen-010-recovery-comparison`. Own Core Recovery, Comparison checks, this handoff and run evidence only.
- Clean base `05dfc08f4bf7ba382df2ec62c5ea6e546ab78863` matched main, origin/main and the remote head. Reviewed [005](2026-12-25-005-snapshot-model.md) head `9612d331f358767cc1922bf2d8cb310fd6952dd4` is an ancestor. See [Wave C](../evidence/2026-12-25-020-wave-c-main-regression.md).
- PowerShell 7.7.0 and SDK 10.0.405 with worktree-local caches. Pre-change `.\eng\verify.ps1` exited 0. Passed 80 Markdown files, 20 plan pairs, reference boundaries, Release with zero warnings and errors, Core, Windows, Preview and Discovery.

| Test | Status | Evidence | Expected outcome fixed before implementation |
| --- | --- | --- | --- |
| T01 | Passed | [Run 01](../evidence/2026-12-25-022-recovery-comparison-run-01.md) | Six instances in five groups save three identities with two omissions. Changing PID, case or count keeps presence. Separate directories and drives stay distinct. A same-path helper alone cannot prove presence. Hold ambiguity and propose at most once per identity. |
| T02 | Passed | [Run 01](../evidence/2026-12-25-022-recovery-comparison-run-01.md) | Exclusions win. Require fresh independent identity-bound proof and explicit synthetic allowance. Hold stale, missing, changed, shared, elevated, tampered, conflicting or unverified inputs with exact reasons regardless of saved hints or old permission. |
| T03 | Passed | [Run 01](../evidence/2026-12-25-022-recovery-comparison-run-01.md) | Require complete samples and proven absence. Keep positive presence through partial and failed samples. Unknown identities block unsafe inference. Recompare before fake delivery and cancel on appearance. |
| T04 | Passed | [Run 01](../evidence/2026-12-25-022-recovery-comparison-run-01.md) | Compare exact ordered rows and reasons twice across at least 100 permutations including duplicates. One fake receipt per surviving identity per simulation, no automatic retry or input mutation. |

## Consumer contract for 011

- Call [RecoveryComparison.Compare](../../src/ReOpen.Core/Recovery/RecoveryComparison.cs) in `ReOpen.Core.Recovery` with a selected `SnapshotGeneration` from 005, fresh grouped `IEnumerable<ApplicationCandidate>`, current `CaptureQuality`, excluded identity strings and `IEnumerable<TargetAssessment>`. Supply empty collections when policy or target evidence is absent. Use the actual quality even for an empty result.
- The immutable array of [RecoveryRow](../../src/ReOpen.Core/Recovery/RecoveryRow.cs) values is ordered by ordinal uppercase full identity. Join to the selected generation by Identity for labels and capture time. Keep the selection and sample together. No live-only rows, command lines, launch requests or persistent decisions are returned.
- `Presence` describes the observation independently. `Present` survives degraded samples. `Absent` requires two complete samples. Treat `Ambiguous`, `UnknownIdentity`, `InvalidHistory`, `IncompleteHistory`, `IncompleteCapture` and `FailedCapture` as unresolved. An unbound observation prevents absence for all unmatched identities. A verified same-image helper alone is ignored. Contradictory roles, keys or main classifications hold the affected identities.
- Key each `TargetAssessment` by Identity. Supply `TargetState` (Unknown, Current, Missing, Stale, MetadataChanged or Conflicting) afresh. Only independent attestation of a direct application can supply VerifiedApplicationIdentity. A shortcut or historical path cannot do this. Leave unknown IsSharedHost and IsElevated null. Leave AllowSimulation false outside synthetic checks. No real policy, freshness clock or file inspection is provided.
- `Target` gives a stable `TargetReason`. `Excluded` wins even for present or otherwise confirmed targets. Map `Missing` to unavailable. Review `Unverified`, `Stale`, `MetadataChanged`, `Conflicting`, `SharedHost`, `Elevated`, `IdentityMismatch` and `SimulationNotAllowed`. Equal normalized assessments coalesce. Differences for one identity yield Conflicting. Count presence separately from these reasons.
- Only `Absent` plus `ConfirmedForSimulation` yields `WouldReopen`. Confirmation requires Current, matching independent identity, explicit non-host and non-elevated facts and fresh synthetic opt-in. For a simulated recheck compare again before each original proposal and require that same identity to still qualify. The [test receiver](../../tests/ReOpen.Comparison.Checks/Program.cs) has no production counterpart.

**Limits.** No live detection, launch, time-based freshness verification, retry tracking or startup changes. A coherent forged history cannot establish trust. Input attestations and new evidence at recheck remain the caller's responsibility. The 009 joint probe passed. The comparison UI remains pending.

**Next action.** Compose the preview in 011. Keep simulation separate from manual authorization.
