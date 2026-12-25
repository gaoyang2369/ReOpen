# 2026-12-24-005-application-classification · Application identity and classification

[Progress](../progress/2026-12-24-005-application-classification.md) · [Batch agreement](../README.md#handoff-boundaries) · [Integration](2026-12-24-002-application-discovery.md)

**Objective.** Turn an in-memory observation set into deterministic application candidates with a reason for every decision. Work entirely from synthetic inputs. This plan owns the existing console test entry point and must retain the bootstrap smoke check.

**Dependencies.** Wave A. Start from the verified planning commit containing this pair, after [planning](2026-12-24-003-discovery-planning.md). No sibling branch is required. Use `plan/2026-12-24-005-application-classification` in `../ReOpen-005`.

**Write boundary.** `src/ReOpen.Core/Discovery/Classification/`, `tests/ReOpen.Checks/Discovery/` and `tests/ReOpen.Checks/Program.cs`, this plan's progress file and its own new evidence. The coordinator owns the shared map.

**Deliverable.** Create a portable `ApplicationClassifier` in `ReOpen.Core.Discovery.Classification`. Accept the existing [observations](../../src/ReOpen.Core/Discovery/IProcessSource.cs) with optional, source-independent facts described in the [batch agreement](../README.md#handoff-boundaries). Return an identity when known, local display label, decision, reason code and grouped instance count. Keep unavailable identity separate from an application key. The integration owner maps Windows evidence to these inputs.

**Exclusions.** Do not change the observation contract, call Windows APIs, inspect machine state or reference the App or Windows projects. No package changes or fixture-only rules tied to sample filenames. PID and publisher alone are insufficient. Do not equate every executable outside a Windows folder with a launchable app.

## Acceptance

| Test | Task | Verification | Expected result |
| --- | --- | --- | --- |
| T01 | Expected outcomes first | Declare expected identities, counts, decisions and reason categories for the common matrix before implementing rules. Run the baseline checks. | Include a tray tool, portable tool, browser family, service, updater, ambiguous shared host and null path. Retain the original smoke test. |
| T02 | Identity and grouping | Repeat a full path with case variations and different PIDs. Include two same-named tools in different directories, two unknown paths, a relative path and a shared host. Shuffle input order. | Group a proven direct app once, keep distinct paths separate and do not create a single fictitious unknown app. Unresolved hosts remain reviewable. Results are stable across orderings. |
| T03 | Conservative decisions | Vary verified role, user-facing entry, elevation and visibility independently. Test conflicting signals and a vendor name shared with a system component. | Known helpers, service roles and installers never become eligible. Elevated, unverified and ambiguous entries require review. Confirmed direct apps retain eligibility when hidden. Every row has an explainable reason. |
| T04 | Decision regression | Run the extended executable through the standard verification command. Assert exact row counts, instance totals, categories and reason codes against the declared matrix. | All fixtures and the original check pass with no OS dependency. A changed expected decision must fail the test. Document the stable output fields for integration. |

## Verification and handoff

Run `.\eng\verify.ps1`. It executes the existing console checks. Reproduce the focused result with `dotnet tests/ReOpen.Checks/bin/Release/net10.0/ReOpen.Checks.dll` after the build.

Follow the [execution rules](../README.md#execution-and-review). Record public classifier inputs and outputs, precedence rules, ambiguous cases and the exact fixture counts. Completion requires evidence for all four tests and a local commit ready for review. If a contract cannot be honored, retain the isolated branch, report the mismatch and leave the affected test open. Rollback before integration consists of withholding this branch.
