# 2026-12-25-006-snapshot-store · Handoff

[Plan](../plans/2026-12-25-006-snapshot-store.md) · [Shared agreement](../plans/2026-12-25-004-snapshot-planning.md) · [Map](../README.md)

**Status:** Done. Local implementation and synthetic verification complete.

Branch `plan/2026-12-25-006-snapshot-store` in `../ReOpen-006-snapshot-store` started clean at planning head `43e39bd6391480dc20c97419d360cbd1337f4e9a`, descended from main `0712a6d1c5fd150920cb03619da3e8cafc9ef6ff`. No sibling dependencies. Baseline `.\eng\verify.ps1` passed with SDK 10.0.405, 66 documents, 18 pairs, a clean Release build and all four existing synthetic suites.

| Test | Status | Evidence | Checkpoint |
| --- | --- | --- | --- |
| T01 | Passed | [Run 01](../evidence/2026-12-25-012-snapshot-store-run-01.md#t01) | Two roots, exact size bound, invalid paths, junctions and hard links. |
| T02 | Passed | [Run 01](../evidence/2026-12-25-012-snapshot-store-run-01.md#t02) | Six interruptions, ignored orphans and a blocked replace with retry. |
| T03 | Passed | [Run 01](../evidence/2026-12-25-012-snapshot-store-run-01.md#t03) | Reopened A, retained it on failed repair and clear, protected future data. |
| T04 | Passed | [Run 01](../evidence/2026-12-25-012-snapshot-store-run-01.md#t04) | Twenty races, stale writes rejected, sentinel preserved and gate released. |

## Consumer interface for 009

Use [SnapshotStore](../../src/ReOpen.Windows/SnapshotStorage/SnapshotStore.cs) in `ReOpen.Windows.SnapshotStorage`. Supply a private absolute directory on a local fixed drive and a synchronous `SnapshotValidator(ReadOnlySpan<byte>)`. Adapt the 005 codec to return `SnapshotValidation.Valid`, `Corrupt` or `Unsupported` without throwing on bad data. The host owns root selection, consent, JSON and policy. The per-file limit is 4 MiB.

- `Read()` returns a `SnapshotRead`. Only `Loaded` (Active) and `Recovered` (Backup) carry bytes. Surface recovery and require a deliberate commit to repair. A valid empty history loads normally. `Missing` has no payload. `Corrupt` without a usable copy permits confirmed clear only.
- Pass the exact non-null `Revision` to `Commit(bytes, expectedRevision)` or `Clear(expectedRevision)`. Success returns `Committed` or `Cleared`. On `Conflict`, reread and reconsider the change or renew confirmation. Reread after any mutation attempt because a failed publication or clear can advance the stamp.
- `Unsupported` or `TooLarge` in either slot blocks both mutations. `Unavailable` covers I/O, access, unsafe entries and gate timeouts. These reads return no revision. Invalid constructor arguments are programming errors. Schedule synchronous operations off the UI thread.

## Limits and handoff

The private directory must be stable and used by cooperating writers. Keep the payload-free `history.lock` after clear. Its random stamp prevents stale saves even after another clear. Clear removes only `history.tmp`, `history.bak` and `history.bin` and can fail partway. See [run limits](../evidence/2026-12-25-012-snapshot-store-run-01.md#limits). No host wiring, shared script change or sibling dependency.

**Next action.** Retain this branch and worktree for independent coordinator review. Verify the codec adapter and confirmed clear on the reviewed combined base in 009.
