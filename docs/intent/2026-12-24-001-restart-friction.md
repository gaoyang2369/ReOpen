# Remember the tools that are easy to forget

A Windows user keeps a changing mix of desktop programs, portable tools and tray utilities running. A forced restart may be necessary to recover from a stalled desktop or to finish an update. The user can remember the browser but may not know the name or location of a screenshot utility until its hotkey stops working.

The request is to discover that set automatically and bring it back after sign-in. A static startup list requires users to remember the tools in advance and opens tools they deliberately stopped. A window-only list misses some utilities after they hide their main window.

## Evidence behind the direction

- [Session Recovery's capture loop](https://github.com/Bilalmesk/session-recovery/blob/32ce0f3ce2786d4dca6223004ed87362462564e7/native/SessionRecovery.Core/WindowsLocalCapture.cs#L339-L377) filters non-visible windows. [Rewake](https://github.com/Anurag-patil-26/Rewake-Windows) also describes visible-window capture.
- [SmartClose](https://github.com/tdebaets/smartclose/blob/bf3e6325e2e4aab127c6aaa130c2796bc86568dd/Source/Process.pas#L638-L655) distinguishes invisible processes. Closing applications is outside ReOpen's goal.
- A prior read-only sample counted 124 processes with readable paths outside the Windows directory, grouped into 59 paths. One path had nine processes. These counts illustrate duplication. They are neither a count of user apps nor a discovery accuracy benchmark. The sample did not validate visibility or tray coverage.

## User outcome

After a reboot, a familiar tool should work without the user searching for its executable. A tool intentionally quit before the last successful snapshot should stay closed. The [product decisions](../product/2026-12-24-001-application-recovery.md) define how we will assess that outcome.
