# 2026-12-24-003 · Plan the read-only discovery milestone

[Progress](../progress/2026-12-24-003-discovery-planning.md) · [Project map](../README.md)

**Objective.** Turn the queued [discovery milestone](2026-12-24-002-application-discovery.md) into independently verifiable assignments. Preserve its five acceptance tests. The deliverable is a reviewable schedule, paired plans and handoffs, and launch instructions for ready sessions.

**Baseline.** Local main at `f628a4d` from [initialization](2026-12-24-001-project-init.md). Use the separate planning checkout on `plan/2026-12-24-003-discovery-planning`. The working copy in the new project location matches all 34 tracked files at that commit.

**Scope.** Own the documentation map, discovery plans, matching progress files and this plan's verification records. No implementation, test source, build configuration, developer worktree creation, integration or remote operations. Roll back by continuing from the original baseline without adopting this documentation branch.

| Test | Action and verification | Required result |
| --- | --- | --- |
| T01 | Compare the source checkout, Git history, actual interfaces, host, test runner and previous evidence. Run the baseline verification. | Known clean base with a working scaffold. Identify missing product capabilities. |
| T02 | Assign write boundaries, downstream handoffs and resources. Compare the first wave pairwise and trace the original five tests. | No competing edits or unresolved dependencies between ready plans. All original tests retained. |
| T03 | Compare plan/progress names, IDs, statuses, evidence and map entries. Run the repository verification and inspect the staged diff. | Paired records, pending development tests, green checks and documentation-only changes. |

Completion covers planning only. A later implementation session needs a committed baseline containing all assignments. See the [batch table](../README.md) for launch order and ownership.
