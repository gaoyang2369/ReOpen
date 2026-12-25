# Snapshot planning checks

[Plan](../plans/2026-12-25-004-snapshot-planning.md) · [Progress](../progress/2026-12-25-004-snapshot-planning.md) · [Index](../README.md)

Windows, PowerShell 7.7.0 and the offline .NET 10.0.405 SDK. Starting revision `0712a6d1c5fd150920cb03619da3e8cafc9ef6ff`. The assignment covers planning and the existing baseline only.

## T01 · Scope audit

Expected a verified boundary between discovery and recovery. Compared `git log --first-parent`, the [integrated results](2026-12-25-009-wave-b-main-regression.md), [mapping](../../src/ReOpen.App/DiscoveryMapping.cs), [host](../../src/ReOpen.App/MainWindow.xaml.cs) and [process source](../../src/ReOpen.Windows/Discovery/WindowsProcessSource.cs). Refresh projects the groups into display rows without durable keys. The default source has no entry resolver. Both approved tray tools were Review. Saving eligible rows alone would lose them. The shared contract therefore takes grouped candidates before display mapping and preserves known Review identities without granting permission to launch. Passed.

## T02 · Ownership and order

Expected independent initial work and explicit downstream requirements. Used `Get-Content -Raw` on all seven plan and progress pairs and compared their branches, test project commands, pending counts and dependency links against the assignment list. Checked the eight source and test directory prefixes for 005 through 008. Each has a distinct directory, test assembly and worktree. None owns the shared host, solution or baseline verifier. The two D plans can overlap once their respective prerequisites are accepted. Only 009 and then 011 own shared host and verification edits. Observed seven queued plans and 28 pending checks. Passed.

## T03 · Verification and scope

Expected complete linked test tables, a passing existing baseline and a documentation-only diff. Ran `.\eng\verify.ps1 -DocsOnly` and `.\eng\verify.ps1`. Observed 66 Markdown files and 18 plan pairs. Release build completed with zero warnings and zero errors. Core, Windows, Preview and Discovery checks passed. Compared `git diff --cached --name-only` with the explicit list of 18 documents and inspected `git diff --cached --stat`, `git diff --cached` and `git diff --cached --check`. Scope is the map, eight plan pairs and this evidence. Passed.

No new live scan, storage, recording, comparison or launch was exercised. The historical reduced tray sample does not resolve the original third label. The proposed cadence and retention are test defaults. Each implementation plan needs separate evidence.
