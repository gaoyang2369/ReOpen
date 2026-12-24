# 2026-12-24-004-windows-observation · Windows process observation

[Progress](../progress/2026-12-24-004-windows-observation.md) · [Batch agreement](../README.md#handoff-boundaries) · [Integration](2026-12-24-002-application-discovery.md)

**Objective.** Implement the existing [IProcessSource](../../src/ReOpen.Core/Discovery/IProcessSource.cs) in Windows. A current-user tray utility must be observable even when it has never shown a main window. Return process facts in memory. Make no recovery decision.

**Dependencies.** Wave A. Start from the verified planning commit containing this pair, after [planning](2026-12-24-003-discovery-planning.md). No sibling branch is required. Use `plan/2026-12-24-004-windows-observation` in `../ReOpen-004`.

**Write boundary.** `src/ReOpen.Windows/Discovery/` and `tests/ReOpen.Windows.Checks/`, this plan's progress file and its own new evidence. The coordinator owns the shared map.

**Deliverable.** Provide `WindowsProcessSource` in `ReOpen.Windows.Discovery` and a package-free Windows console check project under the assigned test folder. Implement `Capture()` unchanged. Expose a detailed capture from the same sampling path for integration. Each record carries the original observation and optional verified signals about a user-facing launch entry, helper or installer role, shared host or elevation. Unknown signals stay unknown. Resolve entry evidence within the sample, never by joining a later scan on a bare PID. Record the public members and evidence provenance for the integration owner.

Distinguish a successful empty sample from a partial read and a failed capture. Report aggregate limitations without per-process diagnostics. Test all three outcomes in T02.

**Exclusions.** No changes to Core, the WPF host, solution, existing checks or shared scripts. No elevated access, raw command lines, private titles, persistent inventory or real application launches. Use a controllable data source for tests. A manual live comparison belongs to the integration plan.

## Acceptance

| Test | Task | Verification | Expected result |
| --- | --- | --- | --- |
| T01 | Scope and ownership | Feed same-user/current-session, different-owner, different-session, session-zero, self, service and unknown-owner records through the adapter boundary. | Only verified same-user interactive records survive. Reject self and services. An unverified owner cannot pass through. |
| T02 | Races and partial reads | Inject a vanished PID between enumeration and lookup, a reused parent PID, a verified owner with a denied path, and a healthy sibling. | The sample finishes. Ignore stale associations, keep the unreadable path null where identity is established, and preserve the sibling. |
| T03 | Tray visibility and signals | Compare a visible tool, the same tool hidden, and a never-visible tool. Stub corroborated entry metadata and a missing or conflicting source. | All three remain observable. The adapter never uses a window-title requirement. Positive hints have a documented source and missing evidence produces no positive hint. |
| T04 | Read-only adapter checks | Run the Windows suite twice with deterministic fixtures and compare results. Inspect the production path for side effects. | Ordinary and detailed observations agree for a fixed sample. No duplicate sampling per call, private output, mutation, registration or launch. The full repository check stays green. |

## Verification and handoff

Keep the new check executable outside the shared solution for this wave. Its project is `tests/ReOpen.Windows.Checks/ReOpen.Windows.Checks.csproj`. Use the SDK selected for the checkout. Run these commands from its root after the baseline check. Each must exit zero.

```powershell
.\eng\verify.ps1
dotnet restore tests/ReOpen.Windows.Checks/ReOpen.Windows.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Windows.Checks/ReOpen.Windows.Checks.csproj -c Release --no-restore
```

Follow the [execution rules](../README.md#execution-and-review). Explain signal sources, scope checks and unknown values. Reserve live tray claims for integrated testing. Completion requires evidence for all four tests and a local commit ready for review. If a contract cannot be honored, retain the isolated branch, report the mismatch and leave the affected test open. Rollback before integration consists of withholding this branch.
