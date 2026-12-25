# Snapshot history view · 2026-12-25 · Run 01

[Plan 008](../plans/2026-12-25-008-snapshot-history-view.md) · [Handoff](../progress/2026-12-25-008-snapshot-history-view.md) · [Standalone checks](../../tests/ReOpen.History.Checks/Program.cs)

## Setup

Clean local planning baseline `43e39bd6391480dc20c97419d360cbd1337f4e9a` and the 008 working changes committed with this report. Main `0712a6d1c5fd150920cb03619da3e8cafc9ef6ff` was an ancestor. The first sandboxed remote check could not connect. The authorized repeat of `git ls-remote --heads origin refs/heads/plan/2026-12-25-008-snapshot-history-view` returned 0 with no match. No sibling branch supplied code.

Windows, PowerShell 7.7.0, .NET SDK 10.0.405 and offline NuGet configuration. Used process-local CLI home and packages under the worktree's ignored `.artifacts` directory. Baseline `.\eng\verify.ps1` passed 66 Markdown files, 18 pairs, reference boundaries, Release with zero warnings or errors and the Core, Windows, Preview and Discovery checks.

## T01

Expected distinct recording, storage and quality states with no startup writes. The initial display was off and unsaved. Loading blocked save and opt-in. A saved empty generation showed complete with zero entries. The shared fixture began at the presentation boundary with three saved identities (one tray tool and two equal-name portable tools), two Review, one Eligible and two omissions. Clearing the input collections did not change the output. The selected title showed local time with offset. Protected history from backup remained selectable. The incomplete list required explicit selection and retained the incomplete label. Unsupported and failed reads showed errors without empty counts or write access. No write or retry request occurred.

## T02

Expected selection by key with no old reasons. Two older lists had identical titles. Selecting one issued one request. Loading, reordering, renaming and replacing its rows kept the key and updated its reason. The previous comparison disappeared. Removing the key selected Current. Deselecting and applying unsaved history cleared the rows. Duplicate keys were rejected. No application row offered a launch button.

## T03

Expected a single request per accepted action. The local fields, retention and backup disclosure preceded opt-in. Routed Enter, Escape and button events produced one start, one stop, two saves, two retries and two confirmed clears. Duplicate requests, keyboard and button cancellation and confirmation after a refresh produced no extra writes. Save and clear failures retained the three last known rows. Each retry requested a reload before a new explicit request. Pre-commit review found conflicting Stop and Save access keys. After correction the suite also checked the Alt+R recording and Alt+S save markers.

## T04

Expected usable controls and readable text at both sizes. Measured and arranged the unshown WPF control on an STA. Reached the first, last and first rows of 100, including the bottom of the final 320-character explanation. Paths with a 230-character segment and explanations wrapped without horizontal scrolling. List viewports measured 167.4 DIP at 468 × 416 and 424.5 DIP at 900 × 640. The selector, disclosure, recording, save, clear, cancel, confirm and retry controls fit the bounds. No binding warning or error was logged.

## Negative check

Copied only build configuration, source and the standalone project to a fresh ignored `.artifacts/history-negative-014` directory. Changed the expected three saved identities to four there. Repeated the restore and run commands below with separate caches. Restore passed and the runner exited 1 at the intended T01 assertion about three saved identities, two omissions and local time. The working suite retained the correct expectation. The pre-commit recheck in a second fresh copy under `.artifacts/history-negative-014-reviewed` produced the same failure and exit code.

## Acceptance commands

```powershell
dotnet restore tests/ReOpen.History.Checks/ReOpen.History.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.History.Checks/ReOpen.History.Checks.csproj -c Release --no-restore
.\eng\verify.ps1 -DocsOnly
.\eng\verify.ps1
```

**Verdict.** All four commands exited 0. Standalone T01–T04 passed. Documentation checks covered 67 Markdown files and 18 plan pairs. Solution boundaries, Release build (zero warnings and errors) and the four existing suites passed. Core retained 17 instances in 16 groups. Discovery retained 8 groups split 3 eligible, 3 review and 2 excluded. The existing preview retained its 158.9 DIP minimum list height.

**Limits.** Synthetic presentation only. No shown window, physical input, live scan, snapshot storage, restart, startup registration, launch or integration test.
