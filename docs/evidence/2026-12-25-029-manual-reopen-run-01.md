# Manual reopen · Synthetic run 01 · 2026-12-25

[Plan](../plans/2026-12-25-016-manual-reopen.md) · [Progress and interface](../progress/2026-12-25-016-manual-reopen.md)

## Inputs and commands

Verified a clean linked worktree on `plan/2026-12-25-016-manual-reopen` at main `eed997edbb38dc598c7699299e6c8253eeeacb7c`. Tested that base plus the 016 source and test changes in this commit. Windows 11 build 26100, PowerShell 7.7.0 and local SDK 10.0.405. Set CLI home, package, HTTP, plugin and scratch caches and TEMP/TMP under this worktree's ignored `.artifacts`. Disabled CLI telemetry, workload notifications, shared compilation and MSBuild node reuse. Used the offline NuGet configuration.

```powershell
.\eng\verify.ps1
dotnet restore tests/ReOpen.ManualReopen.Checks/ReOpen.ManualReopen.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.ManualReopen.Checks/ReOpen.ManualReopen.Checks.csproj -c Release --no-restore
.\eng\verify.ps1 -DocsOnly
.\eng\verify.ps1
```

Expected exit 0 for all five commands. Baseline passed 95 Markdown files, 24 plan pairs, project boundaries, Release with zero warnings or errors and all common suites. Standalone restore and Release checks passed before and after adding the late presence and cancellation cases. The common verifier does not include this standalone suite.

## Required and observed behavior

| Test | Expected | Observed |
| --- | --- | --- |
| T01 | Zero requests without complete absence, permission and current proof. One for a supported missing application. | Passed. Positive, excluded, conflicting, unidentified, partial, failed, throwing and duplicate-history cases held. Simulation alone, missing confirmation and 12 absent, conflicting or unsafe proofs produced zero requests. One supported case made one request. |
| T02 | Restrict the target to the checked file with no shell, arguments or elevation request. | Passed. Mismatch, shortcut, command suffix, stream, UNC, traversal, script, DLL, console image, missing file, directory junction and hard link produced no requests. Changed bytes with restored timestamp and a timestamp-only change both held. One matching image produced the exact filename and working directory with empty verb, user name and arguments and shell disabled. |
| T03 | Suppress stale, cancelled, duplicate and newly present requests. Continue after failure. | Passed. Replacement, invalidation, changed proof, partial capture, late exclusion, appearance during inspection or between items and cancellation before or during work suppressed pending requests. Of 32 callers sharing one preview, 31 received AlreadyUsed and one made a request. A throwing request and a throwing inspection each allowed the next item through. A failed post-scan left the request unconfirmed. No retries. |
| T04 | Show a callable service with per-identity receipts and separate observed presence. | Passed. Six instances in five synthetic groups saved three identities, two Review, and omitted two groups. A tray-style app and same-name tools in distinct directories yielded Observed, Present and Failed with two requests. A new explicit preview and confirmation yielded two Present and one Unconfirmed. |

**Negative control.** Exported the base project inputs with `git archive` to a private copy under `.artifacts`, overlaid only the 016 source and standalone suite, changed the T01 expectation from one request to two in the copy and repeated the restore and run above. Restore passed. The intended assertion failed with exit -532462766. The working suite retained its original assertion.

## Boundaries

All inputs were synthetic, including temporary inert GUI PE headers, role attestations and grouped observations. The [recording substitute](../../tests/ReOpen.ManualReopen.Checks/Fixture.cs) received request options. No real inventory, application launch, startup change, reboot, UI wiring or 017 execution occurred.

Only matching canonical paths on supported fixed local volumes with a single link and no offline or reparse component are supported. Windows compares the handle path, volume, file index, write time, content digest and proof. It holds the file open without write or delete sharing during the last sample and request. Presence, cancellation and a path-based Windows start cannot be atomic. External process races and hostile namespace changes remain possible. The service relies on the host for fresh trustworthy evidence. It does not verify the loader, dependencies, an interactive desktop or actual recovery.

**Verdict.** T01–T04 passed with fake dispatch. All five commands exited 0. Docs-only and full verification passed 96 Markdown files and 24 plan pairs. The full run passed project boundaries, Release with zero warnings or errors and all common suites, including 79 validator cases and 20 storage races. Independent review and integration are pending.
