# ReOpen project map

[Documentation workflow](AGENTS.md) · [Repository guide](../README.md) · [Product scope](product/2026-12-24-001-application-recovery.md) · [System design](architecture/2026-12-24-001-system-design.md) · [User problem](intent/2026-12-24-001-restart-friction.md)

## Snapshot milestone

[Planning and shared contracts](plans/2026-12-25-004-snapshot-planning.md) · [Coordinator handoff](progress/2026-12-25-004-snapshot-planning.md)

[Wave C review](plans/2026-12-25-012-wave-c-review.md) · [Review handoff](progress/2026-12-25-012-wave-c-review.md) · [Round 1 passed](evidence/2026-12-25-019-wave-c-recheck-01.md)

[Wave C integration](plans/2026-12-25-013-wave-c-integration.md) · [Main regression](evidence/2026-12-25-020-wave-c-main-regression.md) · [Handoff](progress/2026-12-25-013-wave-c-integration.md)

[Wave D review](plans/2026-12-25-014-wave-d-review.md) · [Review handoff](progress/2026-12-25-014-wave-d-review.md) · [Initial checks](evidence/2026-12-25-024-wave-d-joint-regression.md) · [Round 1 passed](evidence/2026-12-25-026-wave-d-recheck-01.md)

[Wave D integration](plans/2026-12-25-015-wave-d-integration.md) · [Main regression](evidence/2026-12-25-027-wave-d-main-regression.md) · [Handoff](progress/2026-12-25-015-wave-d-integration.md)

[Wave E review](plans/2026-12-25-018-wave-e-review.md) · [Review handoff](progress/2026-12-25-018-wave-e-review.md) · [Initial regression](evidence/2026-12-25-031-wave-e-joint-regression.md) · [Round 1 passed](evidence/2026-12-26-002-wave-e-recheck-01.md)

[Wave E integration](plans/2026-12-26-001-wave-e-integration.md) · [Main regression](evidence/2026-12-26-003-wave-e-main-regression.md) · [Handoff](progress/2026-12-26-001-wave-e-integration.md)

Wave E passed on main. Wave F has one ready plan, 017.

| Wave and plan | Outcome | Requires | Exclusive implementation scope | Handoff |
| --- | --- | --- | --- | --- |
| C · [2026-12-25-005-snapshot-model](plans/2026-12-25-005-snapshot-model.md) | Snapshot model and history policy | Planning only | `src/ReOpen.Core/SnapshotModel/` | [Snapshot checks](progress/2026-12-25-005-snapshot-model.md) |
| C · [2026-12-25-006-snapshot-store](plans/2026-12-25-006-snapshot-store.md) | Atomic per-user history storage | Planning only | `src/ReOpen.Windows/SnapshotStorage/` | [SnapshotStore checks](progress/2026-12-25-006-snapshot-store.md) |
| C · [2026-12-25-007-entry-evidence](plans/2026-12-25-007-entry-evidence.md) | Read-only application entry evidence | Planning only | `src/ReOpen.Windows/Entries/` | [Entry checks](progress/2026-12-25-007-entry-evidence.md) |
| C · [2026-12-25-008-snapshot-history-view](plans/2026-12-25-008-snapshot-history-view.md) | Snapshot history and controls | Planning only | `src/ReOpen.App/History/` | [History checks](progress/2026-12-25-008-snapshot-history-view.md) |
| D · [2026-12-25-009-snapshot-recording](plans/2026-12-25-009-snapshot-recording.md) | Recording and restart integration | 005, 006, 008 | `src/ReOpen.App/Recording/`, `src/ReOpen.App/MainWindow.xaml`, `src/ReOpen.App/MainWindow.xaml.cs`, `src/ReOpen.App/DiscoveryMapping.cs`, `eng/verify.ps1` | [Recording checks](progress/2026-12-25-009-snapshot-recording.md) |
| D · [2026-12-25-010-recovery-comparison](plans/2026-12-25-010-recovery-comparison.md) | Portable recovery comparison | 005 | `src/ReOpen.Core/Recovery/` | [Comparison checks](progress/2026-12-25-010-recovery-comparison.md) |
| E · [2026-12-25-011-snapshot-comparison-preview](plans/2026-12-25-011-snapshot-comparison-preview.md) | Historical comparison preview | 005, 006, 007, 008, 009, 010 | `src/ReOpen.App/Recording/`, `src/ReOpen.App/History/`, `src/ReOpen.App/MainWindow.xaml`, `src/ReOpen.App/MainWindow.xaml.cs`, `src/ReOpen.App/DiscoveryMapping.cs`, `eng/verify.ps1` | [SnapshotPreview checks](progress/2026-12-25-011-snapshot-comparison-preview.md) |
| E · [2026-12-25-016-manual-reopen](plans/2026-12-25-016-manual-reopen.md) | One-shot request service | Verified D | Core and Windows ManualReopen directories and own tests | [Service checks](progress/2026-12-25-016-manual-reopen.md) |
| F · [2026-12-25-017-reopen-flow](plans/2026-12-25-017-reopen-flow.md) | Confirm and reopen missing tools | Verified 011 and 016 | App, flow tests, verifier and usage docs | [Recovery checks](progress/2026-12-25-017-reopen-flow.md) |

011 includes the preview checks in the verifier. 016 stays disconnected and has a standalone suite. 017 owns the verifier, composition and controlled acceptance. Defer sign-in and automatic recovery until manual recovery works.

## Completed read-only discovery milestone

The integrated local preview explains which tools were found and why. The controlled comparison covered two tray tools. This discovery check did not test recording or launch.

| Order and full plan ID | Deliverable and gate | Write boundary and shared resources | Acceptance and handoff |
| --- | --- | --- | --- |
| Preparation · [2026-12-24-003-discovery-planning](plans/2026-12-24-003-discovery-planning.md) | Partition the existing milestone after initialization | Coordinator owns the map, plans and initial handoffs | [Planning checks](progress/2026-12-24-003-discovery-planning.md) confirm disjoint scopes |
| A · [2026-12-24-004-windows-observation](plans/2026-12-24-004-windows-observation.md) | Read-only adapter from the planning commit | Windows/Discovery and Windows.Checks only. Use simulated process access. | [Observation checks](progress/2026-12-24-004-windows-observation.md) cover session scope, races and hidden tools |
| A · [2026-12-24-005-application-classification](plans/2026-12-24-005-application-classification.md) | Portable decision rules from the planning commit | Core/Discovery/Classification and existing Checks runner. Use deterministic inputs. | [Classification checks](progress/2026-12-24-005-application-classification.md) cover identity, ambiguity and helpers |
| A · [2026-12-24-006-discovery-preview](plans/2026-12-24-006-discovery-preview.md) | WPF preview from the planning commit | App/Preview and Preview.Checks only. Use a private STA and synthetic rows. | [Presentation checks](progress/2026-12-24-006-discovery-preview.md) cover counts, states and binding |
| B · [2026-12-24-002-application-discovery](plans/2026-12-24-002-application-discovery.md) | Wire and validate all three reviewed outputs on a combined baseline | App composition, integration checks and shared verification. Reserve one controlled interactive desktop. | [Milestone checks](progress/2026-12-24-002-application-discovery.md) include a real tray comparison |

Wave A is integrated. See the [integration plan](plans/2026-12-25-001-wave-a-integration.md), [handoff](progress/2026-12-25-001-wave-a-integration.md) and [main regression](evidence/2026-12-25-005-wave-a-main-regression.md). [Plan 002](progress/2026-12-24-002-application-discovery.md) passed independent review for the approved two-tool comparison. Wave B is integrated. See the [integration plan](plans/2026-12-25-003-wave-b-integration.md), [handoff](progress/2026-12-25-003-wave-b-integration.md) and [main regression](evidence/2026-12-25-009-wave-b-main-regression.md).

## Handoff boundaries

- Keep [IProcessSource and ProcessObservation](../src/ReOpen.Core/Discovery/IProcessSource.cs) unchanged in Wave A. These already carry PID, nullable image path and nullable parent PID. A null path is allowed. Process IDs are temporary and a hidden window is never a reason to discard an application.
- Windows owns provenance. A detailed sample reports complete, partial or failed, plus rows. Unverified owners and services never cross the live boundary. Optional facts include a corroborated direct launch entry, verified helper, installer or updater role, shared host and elevation. Missing evidence stays unknown. Classification owns equivalent portable meanings and defensively rejects service facts in synthetic or alternate inputs. Wave B maps these types explicitly. No Wave A project imports another branch's new types.
- Core owns identity and reasons. A verified direct application without conflicting signals can be **Eligible** for review as a recovery candidate. Known helpers, services and installers are **Excluded**. Uncertain, elevated or ambiguous targets need **Review**. A candidate never grants launch permission.
- The view consumes a label, nullable local path hint, decision, user-readable reason and instance count. Use distinct idle, loading, populated, empty, partial and error states. Summary counts use grouped rows. Wave B translates reasons and binds refresh. No production fixture data.
- Common examples: a verified tray tool hidden from the taskbar, two portable tools with the same name at different paths, a repeated browser executable with a distinct helper, a service, an updater, a shared interpreter and an unreadable path. Each branch keeps its own minimal fixtures. A real tool without sufficient evidence must remain visible for review.

## Execution and review

1. Follow [Git ownership](../AGENTS.md) and [documentation rules](AGENTS.md). Establish a clean baseline with `.\eng\verify.ps1`. Keep build output, CLI home and package caches private to the worktree. Use the offline configuration and a .NET 10 SDK. No new feeds, ports or databases are needed.
2. Record the tested commit or base plus working-tree revision, commands, test IDs, expected and actual counts, limits and next action. Create dated evidence with a plan-specific slug. Check the date's evidence numbers across active branches, reserve distinct numbers with the coordinator, and recheck before integration. Link reports from the owning progress file. Do not publish real names, paths, PIDs, titles or command lines.
3. Report implementation, verification, independent review and integration separately. Retain each local worktree. The coordinator reviews the exact heads, reruns their checks and reconciles evidence numbers. Suggested review order is observation, classification, preview.
4. Release Wave B only from a verified commit containing all three reviewed outputs after authorized integration. Record the exact revisions. If a head changes, repeat affected checks. No individual Wave A branch is a valid substitute. No merges or pushes are implied by this schedule.

## Completed foundation

[2026-12-24-001-project-init](plans/2026-12-24-001-project-init.md) · [Handoff](progress/2026-12-24-001-project-init.md) · [SDK check](evidence/2026-12-24-001-project-init-run-01.md) · [Restore check](evidence/2026-12-24-002-project-init-run-02.md) · [Passed](evidence/2026-12-24-003-project-init-run-03.md)

## Independent review

[2026-12-24-007 Wave A review](plans/2026-12-24-007-wave-a-review.md) · [Review status](progress/2026-12-24-007-wave-a-review.md) · [Correction review](evidence/2026-12-25-003-wave-a-correction-review.md) · [Joint recheck](evidence/2026-12-25-004-wave-a-joint-recheck.md)

[Wave B review](plans/2026-12-25-002-wave-b-review.md) · [Review handoff](progress/2026-12-25-002-wave-b-review.md)
