# Windows application recovery architecture

**Status:** accepted project boundaries, proposed runtime design. Only the host shell and the discovery input contract exist at initialization.

## Dependencies

| Project | Allowed references | Responsibility |
| --- | --- | --- |
| ReOpen.Core | .NET base libraries | Observation contracts, identity, classification, snapshot policy and missing-app decisions |
| ReOpen.Windows | Core | Current-session process source, shortcut resolution, atomic local storage and future login and launch adapters |
| ReOpen.App | Core, Windows | WPF composition root, future tray controls, consent and recovery feedback |
| ReOpen.Checks | Core | Synthetic, deterministic checks that never need a real desktop |

Use C# and .NET 10. Keep the core portable and independent of WPF, registry calls and wall-clock reads. Add Windows integration tests separately when the first OS adapter lands. The package-free smoke executable is invoked by [verify.ps1](../../eng/verify.ps1).

## Discovery and application identity

1. Take a read-only process sample. Check owner and interactive session, exclude ReOpen and handle access denial or process exit. Never require a visible main window. [Windows process properties](https://learn.microsoft.com/en-us/windows/win32/cimwin32prov/win32-process) include parent IDs, which can be reused. Validate timing before trusting lineage.
2. Combine path, application registration, known shortcuts, ownership and parent evidence. A missing window, a Microsoft publisher or a location outside the Windows directory is insufficient alone. Helpers such as [WebView2 renderers](https://learn.microsoft.com/en-us/microsoft-edge/webview2/concepts/process-model) can live outside system folders.
3. Return an application candidate with display label, stable identity, decision and reason. Classify as eligible, review or excluded. Exclude service hosts, installers and verified helpers. Unresolved, elevated or ambiguous targets go to review. Never silently elevate.
4. For simple desktop apps, use a normalized full executable path and case-insensitive comparison. Keep same-named binaries in different directories separate. Prefer a registered app ID for packaged apps. Shared hosts, scripts and launchers need a verified entry point. Never infer their command from a raw process argument list.

## Proposed local state

| Data | Lifetime and purpose |
| --- | --- |
| Observation | In memory only. Process ID, optional parent ID and nullable image path. These are diagnostic hints, never durable identity. |
| Snapshot | Version, session key, UTC capture time and deduplicated app entries. Persist only the fields needed to identify and revalidate launches. |
| Preferences | Per-user approvals, exclusions, opt-in and capture interval. Keep separate from historical snapshots. |
| Recovery receipt | Counts and reason codes for the attempt. Do not export private paths by default. |

Use versioned JSON under `%LOCALAPPDATA%\ReOpen` for the initial storage implementation. Write a temporary file on the same volume, flush, validate and publish atomically. Preserve a previous valid generation on corruption, disk failure or interrupted capture. Keep the previous session pinned until recovery is resolved. Suppress shutdown teardown samples without treating a valid, deliberately empty desktop as a failure.

## Login and recovery

A [per-user logon trigger](https://learn.microsoft.com/en-us/windows/win32/taskschd/starting-an-executable-when-a-user-logs-on) is a candidate for a later opt-in integration. Acquire single-instance ownership before capture. Select the previous session, allow startup to settle, then compare eligible entries with live identities. Check exclusions, target validity and presence again before launching each item. Limit concurrency and never close a running application.

If a target moved or its identity changed, ask for review. Mark launch requests as unconfirmed until observed. Suppress retries after a failed attempt and allow the user to skip the entire run. Keep the existing session intact.

## Delivery order

Read-only discovery first, then snapshot durability, then recovery decisions with a fake launcher. Add real launch and startup integration only after isolated verification. The [product scope](../product/2026-12-24-001-application-recovery.md) defines the boundary for v1.
