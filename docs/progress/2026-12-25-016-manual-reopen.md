# One-shot manual reopen · Handoff

[Plan](../plans/2026-12-25-016-manual-reopen.md) · [Map](../README.md) · [Wave D regression](../evidence/2026-12-25-027-wave-d-main-regression.md)

**Status:** Done. Round 1 for 018 T04 passed the local suite and common regression. Independent recheck and integration pending.

Started clean at `eed997edbb38dc598c7699299e6c8253eeeacb7c` on `plan/2026-12-25-016-manual-reopen` in `../ReOpen-016-manual-reopen`. Own only the two ManualReopen directories, the standalone suite and these records.

| Test | Status | Evidence | Checkpoint |
| --- | --- | --- | --- |
| T01 | Passed | [Correction 1](../evidence/2026-12-26-001-manual-reopen-correction-01.md) | Explicit choice, absence, independent proof and confirmation required |
| T02 | Passed | [Correction 1](../evidence/2026-12-26-001-manual-reopen-correction-01.md) | Local image, revision checks and direct request options |
| T03 | Passed | [Correction 1](../evidence/2026-12-26-001-manual-reopen-correction-01.md) | Rechecks, cancellation, isolation and single consumption |
| T04 | Passed | [Correction 1](../evidence/2026-12-26-001-manual-reopen-correction-01.md) | Compiling consumer with a synthetic tray app and two portable tools |

## Round 1 · 2026-12-26

[Run 01](../evidence/2026-12-25-029-manual-reopen-run-01.md) did not cover withdrawal during observation. Reproduced 018 T04 at `a40ad79` and added permanent T03 coverage. The 016 lease now exposes `ReadCurrentProof()` for the same open image. Supply a live lookup on every call. A missing or unequal proof after the last observation returns Changed. A lookup exception fails only that item. The host factory and confirmation API are unchanged.

## Consumer contract for 017

1. Keep one [ManualReopenService](../../src/ReOpen.Core/ManualReopen/ManualReopenService.cs) per selection workflow. [WindowsManualReopen.Create](../../src/ReOpen.Windows/ManualReopen/WindowsManualReopen.cs) takes a current selection reader, a fresh grouped observation with quality and exclusions, an independent proof lookup and an optional request delegate. Always supply a recording delegate in tests. Omitting it selects the disconnected real Windows adapter. The calls are synchronous. Serialize the workflow off the UI thread and provide thread-safe callbacks.
2. Supply the exact selected immutable `SnapshotGeneration` instance. Call `Invalidate()` on any snapshot, file or selection change, including switching away and back. A new `Prepare` also supersedes earlier previews. Pass explicit `FileChoice` pairs of historical identity and newly selected local executable. For a Review tool use a file picker. Never preapprove from a hint, shortcut or simulation result.
3. Provide a fresh `ApplicationProof` only for an independently reviewed direct GUI application with a known matching identity and SHA-256, explicitly non-host and non-elevated. A reviewed list of exact test builds can serve this purpose in a controlled demonstration. Return null where evidence is missing. Do not manufacture a proof by hashing the user's choice. There is no built-in trusted catalog or general way to infer role, privilege or usability from the image.
4. Show the [batch](../../src/ReOpen.Core/ManualReopen/ReopenBatch.cs) generation, Ready identities, resolved paths and image fingerprints for one approval. Pass just the approved keys to that batch's `ConfirmAndRun`. Both preparation and execution tokens can stop pending items. Consume an empty confirmation or invalidate on dismissal. Repeated calls report AlreadyUsed. A different attempt requires a new preview and user action.
5. Keep all rows visible. Present, Excluded, Uncertain, UnsafeTarget and NotSelected are holds. Stale, Changed and Cancelled suppress pending requests. Failed reports an inspection or request failure. Unconfirmed means the request was accepted without subsequent positive presence. Observed means a fresh sample found that identity. It cannot establish which process started or whether a tray action works. See the [consumer check](../../tests/ReOpen.ManualReopen.Checks/ConsumerChecks.cs) and [fixture composition](../../tests/ReOpen.ManualReopen.Checks/Fixture.cs).

**Next action.** Retain this branch for independent review alongside 011. The App, verifier and solution are unchanged. Composition and controlled live acceptance remain with 017 after authorization and integration.
