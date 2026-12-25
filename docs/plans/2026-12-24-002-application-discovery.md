# 2026-12-24-002 · Read-only application discovery

[Progress](../progress/2026-12-24-002-application-discovery.md) · [Batch agreement](../README.md#handoff-boundaries) · [Product decisions](../product/2026-12-24-001-application-recovery.md)

**Objective.** On demand, show which applications are running, including tray-only and portable utilities. Explain each eligible, review or excluded decision. Application visibility must not depend on a main window.

**Scope decision, 2026-12-24.** The original queued milestone retains T01 through T05. The [planning assignment](2026-12-24-003-discovery-planning.md) delegates component work to three parallel plans. This plan owns end-to-end evidence. Do not reimplement those components or mark their tests as integrated by inference.

**Gate.** Wave B depends on [observation](2026-12-24-004-windows-observation.md), [classification](2026-12-24-005-application-classification.md) and [preview](2026-12-24-006-discovery-preview.md). Wait for a reviewed combined commit including all three. Verify each recorded head or its integration equivalent and rerun each suite. Use `plan/2026-12-24-002-application-discovery` in `../ReOpen-002` only after release.

**Deliverables and ownership.** Wire the existing view to a manual refresh in the WPF host. Map observation signals to the classifier and candidates to display rows. Own App composition outside Preview, `tests/ReOpen.Discovery.Checks/`, the combined check command in `eng/verify.ps1`, this handoff and its evidence. Retain or explicitly invoke both standalone suites. Keep the existing solution checks. Return upstream defects to their owners.

**Exclusions.** No inventory export, snapshots, app launch, termination, automatic startup, reboot, elevation or command replay. Never log raw inventory. An unknown or failed sample must not appear as a valid empty session.

| Test | Task | Verification | Expected result |
| --- | --- | --- | --- |
| T01 | Fix the reference matrix before wiring. | Compose fake input through the real classifier and presentation mapping. Declare expected rows for the common tray, portable, browser, service, updater, shared-host and unknown-path cases. | Assert decisions, instance totals, reasons and visible counts with no hard-coded production demo rows. |
| T02 | Validate observation boundaries. | Reuse denied-access, disappearing process, wrong-owner, wrong-session and stale-parent cases. Inject partial and failed captures. | Only the current user's interactive observations reach presentation. Partial results are flagged and a later refresh succeeds. |
| T03 | Preserve tray and portable identities. | Replay visible, hidden and never-visible observations. Vary PID and path casing, repeat instances and present equal filenames at distinct paths. Refresh twice. | A hidden candidate survives. Equivalent paths group once, distinct paths remain separate and stale rows disappear. |
| T04 | Prove classification and presentation agree. | Compare every displayed decision and reason with the reference matrix. Check known helpers, services and updaters, ambiguous hosts, unreadable paths, privacy and read-only behavior. | Zero eligible known helpers, no blank reasons, ambiguous items shown for review and no raw command-line storage or replay. |
| T05 | Validate on a controlled interactive Windows desktop. | Declare the expected set before refreshing, including an already-running real tray-only utility. Compare known tools with grouped preview rows twice and inspect the actual view. | Record aggregate expected, observed, missed, false-positive and duplicate counts. Require zero missed expected tools, false eligible helpers and duplicate rows. Record review-only hits separately. |

## Acceptance and rollback

Run `.\eng\verify.ps1` before and after integration. The final command must invoke the portable, Windows fixture, preview and integration checks. Keep live verification manual and separate. Check T05 with a user-approved controlled set, observe only, and retain sanitized counts. If a live desktop or real tray fixture is unavailable, mark T05 Blocked and keep the milestone open. No opening or closing unrelated tools.

Completion requires all five passed rows with new integrated evidence, the tested combined baseline, the exact component revisions and independent review. If wiring fails, retain the branch for diagnosis, keep the inert host on the baseline and withhold integration. No user-state rollback is needed.
