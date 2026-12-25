# 2026-12-25-007-entry-evidence · Handoff

[Plan](../plans/2026-12-25-007-entry-evidence.md) · [Shared agreement](../plans/2026-12-25-004-snapshot-planning.md) · [Map](../README.md)

**Status:** Done. Independent Wave C work on `plan/2026-12-25-007-entry-evidence` in `../ReOpen-007-entry-evidence`.

The clean planning base and sole upstream are `43e39bd6391480dc20c97419d360cbd1337f4e9a` (004), descended from Wave B main `0712a6d1c5fd150920cb03619da3e8cafc9ef6ff`. No sibling dependencies. Before implementation, offline `.\eng\verify.ps1` passed with SDK 10.0.405, 66 documents, 18 pairs, zero build warnings or errors and all existing synthetic suites. Discovery returned 9 instances in 8 groups (3 eligible, 3 review, 2 excluded).

| Test | Status | Evidence | Observed checkpoint |
| --- | --- | --- | --- |
| T01 | Passed | [Run 01](../evidence/2026-12-25-013-entry-evidence-run-01.md#t01) | One healthy target beside failures. Four disposable links unchanged. |
| T02 | Passed | [Run 01](../evidence/2026-12-25-013-entry-evidence-run-01.md#t02) | Ten injected links, two equivalent entries, one unique target. |
| T03 | Passed | [Run 01](../evidence/2026-12-25-013-entry-evidence-run-01.md#t03) | Six instances, five groups, one synthetic Eligible, three Review and one Excluded. |
| T04 | Passed | [Run 01](../evidence/2026-12-25-013-entry-evidence-run-01.md#t04) | Two scans, 50 then zero hits per 100 queries. Fault, cancellation and negative controls passed. |

## Consumer contract

Build [EntryCatalog](../../src/ReOpen.Windows/Entries/EntryCatalog.cs) once per sample with `EntryCatalog.Build(roots, cancellation)` on a worker. Supply explicit absolute local menu directories. Pass `catalog.Resolve` to `new WindowsProcessSource(catalog.Resolve)` for that sample only. Lookup is ordinal case-insensitive on the complete backslash path. A hit returns `ImageEvidence(imagePath, HasDirectEntry: true)`. All other facts remain unknown. A miss returns null. Never infer host status, approval or absence from this catalog.

Inspect `catalog.Diagnostics` separately. It counts links visited, unique targets, rejected links and failures. Complete means enumeration finished within bounds. Unsupported entries can still be rejected. Partial preserves available results after failures or limits. Failed means no directory completed and no target survived, including no supplied roots. Recoverable read failures are counted during construction. They do not throw later from lookup or automatically change process capture status. Cancellation and programming errors propagate.

## Limits and next action

The [reader](../../src/ReOpen.Windows/Entries/LocalShortcutReader.cs) accepts local hard-disk volume mappings and skips reparse points and offline paths. The [parser](../../src/ReOpen.Windows/Entries/ShellLinkMetadata.cs) requires local fixed-volume LinkInfo with an existing executable. It rejects arguments, unsupported flags or extra blocks, conflicting encodings and disagreeing relative hints. An opaque shell ID list requires a corroborating relative path. This can miss legitimate cross-drive, localized, redirected, packaged and argument-dependent entries. File checks are point-in-time and cannot prevent concurrent replacement. Bounds are 32 roots, 16 levels below a root, 16,384 items overall and 256 KiB per link.

**Next action.** Retain this branch and worktree for coordinator review of the exact head. Rerun the standalone suite alongside repository verification. Leave wiring and combined regression to 011 after integration approval. No live comparison, integration or publication occurred.
