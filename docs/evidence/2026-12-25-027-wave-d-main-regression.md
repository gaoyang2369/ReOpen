# Wave D on main · 2026-12-25

[Plan](../plans/2026-12-25-015-wave-d-integration.md) · [Progress](../progress/2026-12-25-015-wave-d-integration.md) · [Review](2026-12-25-026-wave-d-recheck-01.md)

## T01 · Integrated inputs

Started at `05dfc08f4bf7ba382df2ec62c5ea6e546ab78863`. Checked GitHub merged state and head, fetched main, verified the exact ordered parents with git show and compared git diff --raw --no-abbrev for each change from its common base against the merge relative to its first parent. All paths, modes and blob IDs matched. Fast-forwarded local main.

| PR | Source | Merge | Paths |
| --- | --- | --- | --- |
| #17 | `3695d9ed2fc4490cb95c61c97ee7e913e7705db6` | `557d1920d22290e4d98fe2925eeda977ff5259b3` | 7 |
| #18 | `c29562551a9dd4319867d6dac367d426514db8cd` | `7969bfd9cf57355106df3b8bfca99d0460c18003` | 13 |
| #19 | `6b54c39b934df85d26b6173679c0efdeacbaa3fc` | `bd4521c25b3d4e417c0416068a9ca3fc0eb0edeb` | 7 |

## T02 · Fresh export

Ran the archived driver from the repository root on Windows with PowerShell 7 and SDK 10.0.405.

```powershell
pwsh -NoProfile -File "$archive/integration/Check-Main.ps1" -Revision bd4521c25b3d4e417c0416068a9ca3fc0eb0edeb
```

Expected all checks to exit 0. Verified 160 Git blobs before running both modes of eng/verify.ps1. Passed 88 Markdown files, 21 plan pairs, project boundaries and Release with zero warnings or errors. All common suites passed including 79 validator cases and 20 store races. Separate offline restore and Release runs for Entry, Recording and Comparison passed. Comparison repeated 128 shuffles twice.

## T03 · Joint behavior

The same run passed 200 orders of seven comparisons after a simulated timed save and reopen. Three identities survived including two Review. Partial history, backup, expired consent, confirmed empty-history clear, timer stop and restart passed. Both storage matrices preserved every file (20 plus 12 cases). Eight future-format host cases caused no writes or captures. Driver exited 0.

Synthetic fixtures, temporary history and unshown STA only. No interactive reboot, real user inventory, startup registration or application launch. The harness connected comparison to readback. Production UI composition and launching are still pending.
