# Wave E joint regression · 2026-12-25

[Plan](../plans/2026-12-25-018-wave-e-review.md) · [Progress](../progress/2026-12-25-018-wave-e-review.md) · [Exact heads](2026-12-25-030-wave-e-independent-review.md)

## T03 · Isolated combination

Rebuilt from `eed997e` with all 21 disjoint changes from `7bf17dd` and `a40ad79`. Both verifier modes and both specialized Release runs passed with 97 Markdown files, 24 pairs, zero build warnings or errors. ManualReopen remains a separate invocation. Also ran the previous Wave D kit's Run.ps1 and Additional.ps1 on the combined export. Passed 1,400 comparisons, eight future-format host cases, empty backup deletion, conflict handling and both preservation matrices (20 plus 12).

An unshown STA host saved three identities with two Review and two omissions. A second host reopened the same generation. The preview displayed one running, one simulated missing and one review. Passing the decoded generation to the real 016 service with its injected recording delegate produced zero requests when the simulated target had no independent proof. A shortcut alone provided no permission.

Across 100 shuffled selections, partial, failed, unidentified, newly present and invalidated cases each suppressed requests. With valid independent proof and consent the two absent identities generated exactly two requests. Duplicate confirmation returned AlreadyUsed. The refreshed UI saw three running after simulated observations changed. Stored bytes and revision were unchanged. T03 passed. The driver supplies the connection that 017 will own.

## T04 Proof freshness

**Failed. Hold 016 for round 1.** The proof provider can withdraw a decision during the last process scan. The Windows request still uses the cached verdict. The provider is injected and no production UI calls this path yet.

1. Use the 016 inert fixture, matching proof, complete empty observations and the recording delegate. Prepare one Ready item and confirm it once.
2. In observation two, after the execution-time inspection but before returning a complete empty sample, change only the provider record. Keep the selection, file and revision fixed. Do not issue a separate cancellation or selection invalidation.
3. Expect zero requests if the record disappears, becomes elevated, identifies a helper or carries a different digest. Both 016 alone and the combination issued one simulated request per case and returned Unconfirmed. Each case made just two lookups. Repeating confirmation returned AlreadyUsed. The unchanged control issued one request. Invalidation and cancellation issued zero and returned Stale and Cancelled respectively.

At `src/ReOpen.Core/ManualReopen/ManualReopenService.cs` lines 75–84 inspection precedes the last sample. At `src/ReOpen.Windows/ManualReopen/WindowsManualReopen.cs` lines 47 and 91–101 the lease rechecks the file revision without querying current proof after that sample. Existing tests change proof before confirmation. This timing gap is separate from an external process appearing after a scan.

Revalidate the independent proof against the approved image after the last observation while retaining the file lease. Hold on withdrawal, conflicting facts or lookup failure. Preserve selection, cancellation and exclusion checks, one-shot consumption and per-item isolation. Test all four changes and controls with a recording substitute. A versioned binding invalidated by the provider is another option if enforced by the service.

## Replay

Use the external ReOpen-Wave-E-Review-Kit from a checkout containing both heads. Set $kit to its unpacked directory and $root to a new ignored path. Check and Negative passed. For the final probe replay used another fresh Check export with -PrepareOnly. The initial external WPF probe needed an explicit System.IO import. Only the driver changed. Both final Run invocations reproduced exit 2.

```powershell
pwsh -NoProfile -File "$kit/Check.ps1" -Root $root
pwsh -NoProfile -File "$kit/Negative.ps1" -Root $root
pwsh -NoProfile -File "$kit/Run.ps1" -Root $root -Slot 016
pwsh -NoProfile -File "$kit/Run.ps1" -Root $root -Slot all
```

Only temporary synthetic data and injected requests. No live inventory, loader, user application, interactive tray or sign-in test. 011 production has no independent target verifier. 017 must supply a trustworthy source for a controlled demonstration and must keep unknown targets on hold.
