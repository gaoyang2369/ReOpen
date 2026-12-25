# 2026-12-24-006-discovery-preview · Read-only discovery preview

[Plan](../plans/2026-12-24-006-discovery-preview.md) · [Batch map](../README.md)

**Status:** Done. Implemented and verified locally. Independent review and integration are pending.

- Base: `7e5692a43b16397dbe93aef3e636620716d66015`.
- Branch: `plan/2026-12-24-006-discovery-preview`. Worktree: `../ReOpen-006`.
- Dependency: [planning](../plans/2026-12-24-003-discovery-planning.md) only. No sibling output required.
- Write scope: `src/ReOpen.App/Preview/` and `tests/ReOpen.Preview.Checks/`, this file and new plan-specific evidence.

| Test | Status | Evidence | Checkpoint |
| --- | --- | --- | --- |
| T01 | Passed | [Run 01](../evidence/2026-12-24-007-discovery-preview-run-01.md#results) | Four grouped rows, nine instances, two equal names and one unavailable path. |
| T02 | Passed | [Run 01](../evidence/2026-12-24-007-discovery-preview-run-01.md#results) | Six states, two accepted refreshes and one rejected overlap. |
| T03 | Passed | [Run 01](../evidence/2026-12-24-007-discovery-preview-run-01.md#results) | STA selection and binding checks at 320 and 900 DIP. |
| T04 | Passed | [Run 01](../evidence/2026-12-24-007-discovery-preview-run-01.md#results) | Offline build and synthetic checks passed. Startup unchanged by inspection. |

## Handoff

The commit adding [Run 01](../evidence/2026-12-24-007-discovery-preview-run-01.md) contains the implementation and isolated checks. Retain the local branch and linked worktree for independent review. No shared index changes.

- Host [DiscoveryPreview](../../src/ReOpen.App/Preview/DiscoveryPreview.xaml.cs) on the UI thread. The control starts idle. Subscribe one presenter to `RefreshRequested`. It enters loading and disables refresh before notification.
- Wave B should map each already grouped application to one [PreviewRow](../../src/ReOpen.App/Preview/PreviewState.cs) with a label, optional path hint, presentation decision, readable reason and instance count. Translate reasons in the host. Preserve distinct rows with equal labels.
- Complete each request on the dispatcher with `Apply(PreviewState.Complete(rows))`, `Apply(PreviewState.Partial(rows))` or `Apply(PreviewState.Failed)`. Only a complete, zero-row result means empty. Handle exceptions and cancellation in the presenter so refresh cannot stay disabled. No raw error details belong in the view.

**Next action.** Independently review the containing commit and rerun the [checks](../evidence/2026-12-24-007-discovery-preview-run-01.md#reproduction). Interactive layout and real tray discovery remain for the [integration plan](../plans/2026-12-24-002-application-discovery.md) after all three Wave A outputs are reviewed and integrated.
