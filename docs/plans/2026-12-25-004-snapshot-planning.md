# 2026-12-25-004-snapshot-planning · Snapshot delivery plan

[Progress](../progress/2026-12-25-004-snapshot-planning.md) · [Batch map](../README.md) · [Product scope](../product/2026-12-24-001-application-recovery.md) · [Architecture](../architecture/2026-12-24-001-system-design.md) · [Merged discovery evidence](../evidence/2026-12-25-009-wave-b-main-regression.md)

## Decision and evidence

Plan from verified main `0712a6d1c5fd150920cb03619da3e8cafc9ef6ff` on `plan/2026-12-25-004-snapshot-planning` in `../ReOpen-snapshot-planning`. This assignment changes documentation only. Deliver linked plans and handoffs, a stable split and a local starting commit. Leave the public main at the integrated discovery release.

[MainWindow](../../src/ReOpen.App/MainWindow.xaml.cs) samples only on refresh. [DiscoveryMapping](../../src/ReOpen.App/DiscoveryMapping.cs) converts groups to presentation rows and drops their durable comparison keys. Capture the grouped [ApplicationCandidate](../../src/ReOpen.Core/Discovery/Classification/ApplicationCandidate.cs) values before presentation. [WindowsProcessSource](../../src/ReOpen.Windows/Discovery/WindowsProcessSource.cs) accepts optional image evidence but starts without a resolver. The approved tray pair was visible only for review. Saving only eligible entries would lose both tools. The original third label remains unmatched.

**Next user outcome.** After reopening ReOpen, a user can select a prior tool list, see when it was saved and compare it with a fresh observation. Preserve uncertain tools with usable identities. No actual app launch, command replay, login task, destructive restart or system rollback is in scope.

## Delivery and ownership

- **C, four independent sessions.** 005 owns the in-memory model and codec. 006 owns validated byte storage. 007 owns entry evidence against existing Windows types. 008 owns presentation-only history inputs. No C project imports a sibling's new types. Do not create parallel copies of the history schema. Build the independent projects outside the shared solution.
- **D, up to two sessions.** Release 010 after 005. Release 009 after 005, 006 and 008. They may overlap. The host uses adapters to connect the codec, store and control. The comparison engine touches only Core and its tests. Neither requires 007. Prefer one combined reviewed C base when ready.
- **E, one session.** 011 owns final composition only after 007, 009, 010 and their prerequisites are accepted together. Shared host and verification edits are serial. The coordinator confirms actual ancestry, integration checks and new starting SHAs before dispatch. A missing upstream or changed interface keeps only its consumers on hold.

Each plan owns its progress, evidence and named source and test paths. Document the public surface, error semantics, fixture counts and integration limits in the handoff. Escalate incompatible contract changes to the coordinator. A plan may be withheld without modifying another branch. The existing discovery workflow must continue to pass throughout.

## Shared contracts

These are proposed implementation defaults for testing. They remain reversible before enabling real recording.

1. **Identity and privacy.** Project grouped Core candidates only. Retain one supported, known, non-host identity with its local display path, historical decision and reason. Derive labels from validated paths. Include Review, including unverified portable and tray tools. Omit excluded roles and unresolved identities and count omissions. A verified helper must not replace its main binary. Reject contradictory or ambiguous identities conservatively. Never persist a process inventory, PIDs, parents, titles, arguments, raw shortcut data, tokens or unbounded diagnostics. Keep files local to the signed-in user. Display hints and stored decisions confer no launch permission.
2. **History v1.** One UTF-8 JSON envelope with version, bounded complete generations, a protected previous generation reference and an optional explicitly saved partial record. Give each generation an opaque ID, a random ReOpen run ID, UTC capture time, quality, omission counts and a bounded list of entries. Run IDs represent app lifetimes, not Windows logons. Validate required fields, unique IDs, paths, enum names and references. Cap the envelope at 4 MiB and each generation at 1,024 entries. Reject oversize input without silently trimming. Unknown versions remain untouched.
3. **Retention.** Keep the newest five complete generations in commit order plus one protected prior generation if outside that set. On the first successful complete save of a new run, pin the latest prior complete generation before rotating. A partial-only run cannot change the pin. Preserve that pin through this run. Reads and failed attempts do not advance the run. Suppress identical automatic samples within a run. Skip failed, shutdown and empty automatic samples. A deliberate manual complete empty save is valid after confirmation. An explicit nonempty partial save stays separately labeled and never becomes a complete default. Show skipped reasons, including repeated partial reads. If all identities were omitted, never treat that as a deliberate empty save. Do not turn every observation into an automatic save.
4. **Storage boundary.** Under a supplied private root, 006 accepts bytes and a validation callback. Only 005 understands v1 JSON. Map the codec verdict to Valid, Corrupt or Unsupported at composition. Read returns bytes when valid, source, status and revision for conditional commit or clear. Keep one verified backup, reject stale updates, avoid silent repair or downgrade. Clear only owned data after confirmation. A crash during first save may leave no data, never a fabricated empty history.
5. **Runtime.** Recording is opt-in while ReOpen runs. Start disabled on each run for this milestone. A manual refresh is still read-only. An explicit save takes a fresh sample. A provisional 60-second cadence uses an injectable clock and serialized capture. Explain which local fields will be saved and provide stop and clear. Only the recording host selects the production per-user store under `%LOCALAPPDATA%\ReOpen`. Routine checks use temporary roots and fixtures. No launch, hidden resident service, auto-start or live shortcut enumeration in automated verification.
6. **Evidence and comparison.** A local entry is a hint. The current resolver cannot attest per-instance roles from a path alone. Never infer non-host status, safety or approval from a name, visibility or the existence of a shortcut. Record absence as uncertain after an incomplete scan. Only synthetic tests may provide the full proof for a would-reopen result. Compare history and live identities without executing anything.

## Common fixture and test discipline

Use one hidden tray group with two instances, one portable tool in each of two directories sharing a filename, an excluded helper and a missing-path observation. Give the tray and one portable tool Review and the other portable tool Eligible in fixtures only. Expect six instances in five groups, three saved identities (two Review, one Eligible) and two omissions. With no trusted evidence all three saved identities may require review. In a later complete sample keep the tray and one portable tool. An incomplete observation cannot prove the other tool absent. If a verified backup exists, loss of the current file must still allow its selection.

Use PowerShell 7 and an offline Windows .NET 10 SDK. Keep CLI home, package caches and all synthetic data private to the worktree. Restore each standalone project with the repository NuGet configuration. Keep distinct assembly names and report directories. Use no production profile, shared test port, live app, account or external package. Run the full baseline before and after each assignment. Run the named suite and verify a failing expectation returns nonzero in an isolated copy. Assign new evidence numbers by execution day across branches. For 2026-12-25 reserve 011–014 for the first runs of 005–008 respectively if unused. Recheck before committing. Coordinate further numbers.

## Planning acceptance

| Test | Task | Acceptance |
| --- | --- | --- |
| T01 | Audit the merged source, regression and remaining user gaps. | Identify what can be persisted and what remains uncertain. |
| T02 | Register owners, dependencies and tests. | Four C plans have distinct outputs and resources. D and E have explicit gates. |
| T03 | Check the map, pairs, test IDs, repository build and Git scope. | Only documentation changes. A local commit contains all starting material. |

The execution plans stay queued until their own checks run. Roll back planning by withholding the local documentation branch.
