# P005 source path and retention clarification

[Planning agreement](../plans/2026-12-25-004-snapshot-planning.md) · [Coordinator handoff](../progress/2026-12-25-004-snapshot-planning.md) · [Model plan](../plans/2026-12-25-005-snapshot-model.md)

## T02 · Ownership correction on 2026-12-25

The original ownership check at `43e39bd` compared directory prefixes but missed the runtime data exclusion. Expected the assigned source folder to permit normal Git staging and the pre-commit check without changes to shared protections.

On Windows, `git check-ignore -v --no-index` identified the case-insensitive snapshots exclusion for `src/ReOpen.Core/Snapshots/Model.cs`. None of the other three C source prefixes or the proposed `src/ReOpen.Core/SnapshotModel/Model.cs` matched. Verified `git config --get core.hooksPath` returned `.githooks`.

Used a separate temporary Git index. For each path ran `git read-tree HEAD`, added the same existing tracked C# blob at the probe path with `git update-index --add --cacheinfo`, then ran `git hook run pre-commit`. The original path failed with exit 1. The replacement passed with exit 0. Removed the temporary index and confirmed the real index was unchanged. No hook, ignore rule, application file or developer checkout was modified.

**Verdict.** Original assignment failed the staging check. Replacement passed. Use the new physical folder and retain the namespace. Require a normal staged review and hook pass at handoff. Check tracked source completeness against the worktree, then rerun the model suite from a fresh committed copy.

The partial-slot rule is a contract clarification only. A deliberately saved partial observation must leave the protected complete reference unchanged. The first successful complete save of a new run protects the most recent prior complete generation even after a partial-only run. Verify this in 005 and 009. No implementation verdict follows from this probe.
