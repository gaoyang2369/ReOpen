# 2026-12-25-005-snapshot-model · Handoff

[Plan](../plans/2026-12-25-005-snapshot-model.md) · [Shared agreement](../plans/2026-12-25-004-snapshot-planning.md) · [Map](../README.md)

**Status:** Done. Local correction and regression passed after joint review of `95aac2f6f0b023d68e811fce9ad3510b25aac606`.

- Branch `plan/2026-12-25-005-snapshot-model` in `../ReOpen-005-snapshot-model`.
- Clean start at planning `43e39bd6391480dc20c97419d360cbd1337f4e9a`, descendant of main `0712a6d1c5fd150920cb03619da3e8cafc9ef6ff`. No sibling dependencies.
- PowerShell 7.7.0 and SDK 10.0.405. Baseline verified 66 Markdown files, 18 pairs, project boundaries, Release with zero warnings or errors and all four existing synthetic suites.

| Test | Status | Evidence | Expected outcome fixed before implementation |
| --- | --- | --- | --- |
| T01 | Passed | [Run 01](../evidence/2026-12-25-011-snapshot-model-run-01.md) | Six instances in five groups yield two Review, one Eligible and two omissions. Ordering, PID, case and same-binary helper cannot change the retained identities. |
| T02 | Passed | [Run 01](../evidence/2026-12-25-011-snapshot-model-run-01.md) | Six distinct saves retain five plus an older pin in commit order. Suppress repeats, failed writes, shutdown and automatic empties. Only confirmed genuine empty input records an empty generation. |
| T03 | Passed | [Run 01](../evidence/2026-12-25-011-snapshot-model-run-01.md) | Skip failed, empty and automatic partial captures. Isolate an explicit useful partial from complete history and replace with complete data. |
| T04 | Passed | [Correction 01](../evidence/2026-12-25-018-snapshot-model-correction-01.md) · [Run 01](../evidence/2026-12-25-011-snapshot-model-run-01.md) | Round-trip Unicode and canonical bytes. Reject malformed, contradictory, duplicate, extra or oversized v1 data. Decode and Validate must protect positive future integers beyond Int32 and nested future fields in either order, with no usable history. |

## Consumer contract

The physical source directory is [SnapshotModel](../../src/ReOpen.Core/SnapshotModel). Coordinator revision `7ebfb6495cd9b3c9420afa7c1dfb92cb8306d81b` corrected the original ignored path. Namespace `ReOpen.Core.Snapshots` and the starting revision are unchanged.

- [SnapshotHistory](../../src/ReOpen.Core/SnapshotModel/SnapshotHistory.cs) exposes `Empty`, immutable `Complete` in descending commit order, `Latest` (nullable complete default), `ProtectedId` and nullable `Partial`. `RetainedCount` is five. A sixth complete record must be the pin.
- Call `history.Propose(runId, generationId, capturedUtc, quality, intent, candidates)` with a fresh random Guid per ReOpen lifetime, a unique Guid per proposal, a zero-offset DateTimeOffset and grouped ApplicationCandidate values. `CaptureQuality` is Failed, Partial or Complete. Use `SaveIntent.Automatic` only on opted-in ticks, `Manual` on explicit save, `ConfirmedEmpty` only after confirming a genuinely empty complete sample, and `Shutdown` to suppress teardown captures.
- `SnapshotTransition.Skip` is a nullable `SkipReason`. A skip returns the original `History`. Distinguish capture failure, shutdown, partial requiring manual save, empty partial, all omitted, automatic empty, confirmation required, unchanged, invalid input and too large. A proposal with no skip is provisional. Adopt its History only after conditional storage succeeds. Discard failed proposals and reload on conflict.
- `SnapshotGeneration` carries Id, RunId, CapturedUtc, Quality, OmittedCount (groups) and immutable Entries. An explicit useful partial replaces only Partial. The next committed complete save clears it. Only the first complete save in a new run changes the pin. Identical automatic saves compare ordered keys, decisions, reasons and omission count within a run.
- [Projection](../../src/ReOpen.Core/SnapshotModel/SnapshotProjection.cs) accepts the classifier's normalized local executable path and exact uppercase key. `SnapshotEntry` carries Identity, PathHint, Decision and Reason. Label comes from the path. Ambiguous main groups are omitted. Eligible requires DirectEntry. Review supports UnverifiedEntry, IncompleteEvidence and Elevated. All decisions are historical hints. Consumers must establish current evidence separately.
- [SnapshotCodec](../../src/ReOpen.Core/SnapshotModel/SnapshotCodec.cs) returns canonical UTF-8 bytes from `Encode(history)`. `Decode(ReadOnlyMemory<byte>)` returns `SnapshotRead(Verdict, History)`. Only Valid has history. Adapt `Validate(ReadOnlyMemory<byte>)` to the store by mapping `SnapshotVerdict` names Valid, Corrupt and Unsupported. Preserve unsupported bytes. Limits are `MaxBytes` (4 MiB), `SnapshotHistory.MaxEntries` (1,024 per generation) and 32,767 UTF-16 code units per path. v1 requires UTC timestamps ending in Z, exact enum names, unique generation IDs and strictly increasing ordinal entry identities.

Minimal valid v1 history with no saves yet

```json
{"version":1,"complete":[],"protectedId":null,"partial":null}
```

A confirmed empty save has a complete generation with zero entries and omissions. Missing storage is a separate host outcome. No file, UI, current target assessment or launch behavior is provided here.

**2026-12-25 correction 01.** The version probe validates a positive integer token independently of Int32 range and scans the full envelope within the byte limit. Future versions return Unsupported with null History. The v1 depth and field checks are unchanged.

**Next action.** The coordinator should independently rerun the 20 primary/backup protection cases on the corrected HEAD and check healthy v1, malformed and backup controls. Retain this worktree pending review.
