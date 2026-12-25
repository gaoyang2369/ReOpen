# 2026-12-25-006-snapshot-store · Atomic per-user history storage

[Progress](../progress/2026-12-25-006-snapshot-store.md) · [Shared contracts and fixtures](2026-12-25-004-snapshot-planning.md#shared-contracts) · [Map](../README.md)

**Outcome.** Keep the last usable history after a failed write or interrupted replacement. Implement Windows storage independently of the v1 JSON implementation. Do not access the live user profile during tests.

**Gate.** Wave C. Start from the local commit containing the [planning agreement](2026-12-25-004-snapshot-planning.md). No sibling branch is required. Use `plan/2026-12-25-006-snapshot-store` in `../ReOpen-006-snapshot-store`.

**Write boundary.** `src/ReOpen.Windows/SnapshotStorage/`, `tests/ReOpen.SnapshotStore.Checks/`, this plan's progress and new evidence only. Leave the solution, verification script, host wiring and all other components untouched. Add no package or project dependency on a sibling plan.

**Resources.** Unique temporary directory per test run, synthetic byte payloads and injected failures. Use an isolated cache and a package-free console check project. Never launch real applications, change startup or collect a live inventory during automated checks.

## Deliverable

Expose a root-injected SnapshotStore in ReOpen.Windows.SnapshotStorage. Read and commit opaque byte arrays using an injected validator returning Valid, Corrupt or Unsupported. Report origin, conflicts and failure categories separately. Serialize updates under a per-root writer lock and require an expected revision to avoid stale overwrites. Provide explicit history clear. Use a tiny fixture validator until the App supplies the codec adapter.

## Acceptance

| Test | Task | Verification | Required result |
| --- | --- | --- | --- |
| T01 | Bound and isolate | Use two fresh test roots. Exercise absent, valid empty history, oversize, unsupported and malformed input with fixed internal file names. | Missing differs from empty and unavailable. No read creates a snapshot. No cross-root writes, traversal, arbitrary filename input or following redirected storage paths. |
| T02 | Publish safely | Stage beside the destination, flush and validate before atomic publication. Inject failure before flush, after flush and before replacement. | An interrupted update leaves the original readable. A first failed save stays absent. Orphaned temporary files never count as committed. |
| T03 | Recover conservatively | Write A then B, corrupt B, reopen through a new instance, repair, then simulate denied access, two corrupt files and a future schema. | Recover verified A with a visible fallback status. A failed repair preserves A. Access errors and newer versions cannot trigger silent downgrade or overwrite. |
| T04 | Contend and clear | Race two writers from one revision, include a stale writer after clear, and repeat fresh instances. Place a sentinel next to owned files. | One update wins. Surface conflict to the loser. Explicit clear covers active, backup and owned temporary history without deleting unrelated files. No stale resurrection or leaked locks. |

## Verification and handoff

Run the first command before implementation and the entire block after it. Use the shared synthetic case where applicable. Exercise the failure paths above and capture sanitized counts.

```powershell
.\eng\verify.ps1
dotnet restore tests/ReOpen.SnapshotStore.Checks/ReOpen.SnapshotStore.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.SnapshotStore.Checks/ReOpen.SnapshotStore.Checks.csproj -c Release --no-restore
.\eng\verify.ps1 -DocsOnly
```

Completion requires all tests passed with new linked evidence, a documented consumer interface, limitations and a local reviewed commit. If the contract is incomplete, withhold integration and keep the worktree. Remove only disposable fixtures owned by this suite.
