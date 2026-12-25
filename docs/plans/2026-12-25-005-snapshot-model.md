# 2026-12-25-005-snapshot-model · Snapshot model and history policy

[Progress](../progress/2026-12-25-005-snapshot-model.md) · [Shared contracts and fixtures](2026-12-25-004-snapshot-planning.md#shared-contracts) · [Map](../README.md)

**Outcome.** Represent a useful tool list even when every direct entry is unverified. Deliver immutable history, deterministic projection, retention policy and the v1 codec. Keep I/O and display out of Core.

**Gate.** Wave C. Start from the local commit containing the [planning agreement](2026-12-25-004-snapshot-planning.md). No sibling branch is required. Use `plan/2026-12-25-005-snapshot-model` in `../ReOpen-005-snapshot-model`.

**Write boundary.** `src/ReOpen.Core/SnapshotModel/`, `tests/ReOpen.Snapshot.Checks/`, this plan's progress and new evidence only. Leave the solution, verification script, host wiring and all other components untouched. Add no package or project dependency on a sibling plan.

**2026-12-25 correction.** The [source path check](../evidence/2026-12-25-015-snapshot-path-checks.md) supersedes the original folder assignment at `43e39bd`. Retain the namespace and normal Git checks. For T03 cover a partial-only run between complete saves and assert the pin changes only on a successful complete save.

**Resources.** Fixed UTC clock and synthetic candidates in memory. Use an isolated cache and a package-free console check project. Never launch real applications, change startup or collect a live inventory during automated checks.

## Deliverable

Expose SnapshotHistory, SnapshotGeneration and SnapshotEntry in ReOpen.Core.Snapshots. Provide a pure transition from history, a run ID, UTC timestamp, capture quality and grouped ApplicationCandidate values to a new history or explicit skip reason. Use a portable quality enum. Supply bounded UTF-8 encode, decode and validation operations for the store callback. Document actual public members and one minimal valid fixture.

## Acceptance

| Test | Task | Verification | Required result |
| --- | --- | --- | --- |
| T01 | Freeze the projection matrix | Use the shared fixture, swap input order, vary PID and path case upstream and add a known helper sharing a binary. | Persist exactly the three supported identities, including both review-only entries. Keep decisions and reasons. Exclude the helper and unknown path. No personal metadata outside the allowlist. |
| T02 | Protect prior runs | Simulate runs A and B, six distinct complete samples, repeated identical samples, a clock rollback, shutdown and a third start without a successful write. | Newest complete history is bounded to five plus a separate protected record if needed. No duplicate churn. Previous evidence survives an empty startup, failed write and shutdown. A deliberate complete empty save is distinguishable. |
| T03 | Handle incomplete reads | Replay failed, partial with zero rows, partial with useful rows and explicit user save. Then publish a complete replacement. | Only an explicit nonempty partial save can occupy the separate incomplete slot. It never becomes the default or displaces complete history. |
| T04 | Validate v1 JSON | Round-trip non-ASCII labels and compare canonical bytes. Inject truncation, duplicate keys, path/identity mismatch, invalid enums, unsupported versions, excessive sizes and disallowed fields. | Decode reports valid, corrupt or unsupported without interpreting commands. Reject malformed or oversized input before allocation beyond the cap. Never promote a saved decision. |

## Verification and handoff

Run the first command before implementation and the entire block after it. Use the shared synthetic case where applicable. Exercise the failure paths above and capture sanitized counts.

```powershell
.\eng\verify.ps1
dotnet restore tests/ReOpen.Snapshot.Checks/ReOpen.Snapshot.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Snapshot.Checks/ReOpen.Snapshot.Checks.csproj -c Release --no-restore
.\eng\verify.ps1 -DocsOnly
```

Completion requires all tests passed with new linked evidence, a documented consumer interface, limitations and a local reviewed commit. If the contract is incomplete, withhold integration and keep the worktree. Remove only disposable fixtures owned by this suite.
