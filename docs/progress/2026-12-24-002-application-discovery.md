# 2026-12-24-002 · Application discovery handoff

[Plan](../plans/2026-12-24-002-application-discovery.md) · [Batch map](../README.md)

**Status:** Done. [Independent review](../evidence/2026-12-25-008-wave-b-independent-review.md) accepted all five checks for the approved scope at `a3dc31f`. Merged in [PR #7](https://github.com/gaoyang2369/ReOpen/pull/7) and [verified on main](../evidence/2026-12-25-009-wave-b-main-regression.md).

- Branch: `plan/2026-12-24-002-application-discovery`. Worktree: `../ReOpen-002`.
- Required handoffs: [observation](2026-12-24-004-windows-observation.md), [classification](2026-12-24-005-application-classification.md) and [preview](2026-12-24-006-discovery-preview.md).
- Reviewed components: 004 `2a87558`, 005 `5239188`, 006 `7e7ece9`. [Combined baseline](../evidence/2026-12-25-005-wave-a-main-regression.md): `2ae054e933720c5d605bf037f6c553cec5064299`.
- Verified local and remote main at `78622264eef2b3027942d3621f4e54c3e4b458f9` on 2026-12-25. All three reviewed heads are ancestors.
- Scope: App composition, integration checks, joint verification script, this file and new integrated evidence.

| Test | Status | Evidence | Checkpoint |
| --- | --- | --- | --- |
| T01 | Passed | [Run 01](../evidence/2026-12-25-006-application-discovery-run-01.md) | End-to-end reference matrix |
| T02 | Passed | [Run 01](../evidence/2026-12-25-006-application-discovery-run-01.md) | Session and partial-capture behavior |
| T03 | Passed | [Run 01](../evidence/2026-12-25-006-application-discovery-run-01.md) | Tray survival and identity grouping |
| T04 | Passed | [Run 01](../evidence/2026-12-25-006-application-discovery-run-01.md) | Decision reasons and read-only behavior |
| T05 | Passed | [Run 01](../evidence/2026-12-25-006-application-discovery-run-01.md) · [Run 02](../evidence/2026-12-25-007-application-discovery-run-02.md) | Two of two on both refreshes, both Review only |

## Handoff

- [MainWindow](../../src/ReOpen.App/MainWindow.xaml.cs) starts idle and samples off the dispatcher on demand. [Mapping](../../src/ReOpen.App/DiscoveryMapping.cs) preserves unknown facts and Core grouping. The default Windows source has no image resolver. A whole sample can require Review.
- On 2026-12-25 the user limited T05 to the two matched tray tools after the first comparison missed one of three by label. The third remains unverified. No wider discovery claim follows from the repeat.
- Preserve both evidence reports and the [offline checks](../../tests/ReOpen.Discovery.Checks/Program.cs). No live inventory is retained.

**Next action.** Keep review-only applications visible without inferring launch authority. The third tool remains unverified. Neither matched tool was classified as eligible.
