# Application recovery in v1

## Confirmed scope

Windows 11, same machine, same signed-in user. Remember running applications automatically, including ordinary desktop software and small utilities with no visible window. Offer to reopen all eligible missing apps in one action and support automatic recovery once enabled. No prerequisite manual inventory.

Do not save browser pages, document contents, unsaved edits, window coordinates or process memory. Do not restore system state or rerun terminal commands. No cloud account or network dependency is planned.

## Proposed behavior to validate

1. Collect a local observation every 60 seconds. Retain a few complete generations. An abrupt outage can lose changes since the last successful write.
2. Preserve the previous session before recording the current one. On orderly shutdown, prefer a stable snapshot before windows start disappearing. Always allow selection of an earlier record.
3. Wait about 30 seconds after sign-in to let normal startup settle. Offer a skip action before automatic recovery. Check again immediately before each launch.
4. Reopen approved, missing applications once. Keep uncertain utilities visible for one-time review. Remember exclusions and approvals. Honor deliberate exits during normal use.
5. Report already running, started, unconfirmed, skipped and unavailable entries separately. A failed item must not block the rest. Avoid automatically retrying a suspected crash loop.

The timings, retention count and automatic-recovery default are design choices pending testing. The first implementation milestone is read-only and does not change login behavior.

## How to judge success

Use a user-confirmed list of expected tools. Count missed tools, wrong launches, duplicate launches, prompts and time until the user can work. Include a tray hotkey check because a running process alone does not establish usability. Require zero launches of known helpers, services or excluded entries in the test set. Compare planned restart and an interrupted session separately. Use a disposable test environment for disruptive scenarios.

Start with [discovery](../plans/2026-12-24-002-application-discovery.md). Later plans should cover durable snapshots, controlled recovery, then tray and sign-in integration.
