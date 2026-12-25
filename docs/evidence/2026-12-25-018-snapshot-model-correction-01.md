# Snapshot model · Correction 01 · 2026-12-25

[Plan](../plans/2026-12-25-005-snapshot-model.md) · [Progress](../progress/2026-12-25-005-snapshot-model.md) · [Original run](2026-12-25-011-snapshot-model-run-01.md)

## T04 · Reproduction

The first correction starts at reviewed commit `95aac2f6f0b023d68e811fce9ad3510b25aac606`, with verified ancestor `43e39bd6391480dc20c97419d360cbd1337f4e9a`. Wave C joint review 017 found that treating a future file as corrupt could allow a write or clear when its peer was valid v1. This run covers the portable codec only.

PowerShell 7.7.0, SDK 10.0.405, offline restore, worktree-local CLI home and packages. Before changes the full verification and the original suite passed, including 60 codec cases. Added only synthetic tests before changing Core. Corrected a fixture interpolation compile error before recording the behavioral result. Verified no Core diff, then ran the expanded suite. T01 through T03 passed. T04 failed with exit 1 and six mismatches across 79 cases.

Expected both Decode and Validate to report Unsupported without any decoded history for each future input. Each array uses N opening brackets, one zero and N closing brackets.

| UTF-8 envelope | Original result from both APIs |
| --- | --- |
| Version 2 alone | Unsupported |
| Version 2 before or after data, N = 63 | Unsupported in both orders |
| Version 2147483648 | Corrupt |
| Version 18446744073709551616 | Corrupt |
| Version 2 before or after data, N = 64 | Corrupt in both orders |
| Version 2 before or after data, N = 2,097,136 | Corrupt in both orders |

All nine returned null History. The expected difference concerns replacement protection.

## T04 · Correction and negative control

Only ReadVersion changed in Core. The reader's depth budget follows the already bounded input length, since every nested container needs an opening and closing byte. The probe scans the complete object, including fields following the version. A separate presence flag distinguishes a missing or repeated discriminator from a positive integer beyond Int32 range. The latter compares unequal to v1. No future payload is materialized as a v1 history.

After the fix all 79 codec cases passed. Both APIs returned Unsupported for all nine future examples above, with no History from Decode. Zero, negative, fractional, exponent, null, Boolean and string versions remained corrupt. Escaped duplicate versions, nested-only versions, malformed arrays and trailing objects remained corrupt. Strict v1 checks, valid canonical round trips, the 1,024-entry bound and the 4 MiB boundary passed.

In an isolated copy of the fixed Core and check project with its own CLI home and packages, changed only the expected verdict for 2147483648 from Unsupported to Corrupt. The suite exited 1 at T04 case 13 with exactly one mismatch. Both APIs still returned Unsupported and History was null.

## Commands

```powershell
.\eng\verify.ps1
dotnet restore tests/ReOpen.Snapshot.Checks/ReOpen.Snapshot.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Snapshot.Checks/ReOpen.Snapshot.Checks.csproj -c Release --no-restore
.\eng\verify.ps1 -DocsOnly
.\eng\verify.ps1
```

## Local verdict

T01 through T04 passed on the corrected working tree. The shared fixture still yielded three entries and two omissions. Five recent complete saves plus the pin survived rotation, and a partial-only run left the pin unchanged. Documentation and full verification passed on 68 Markdown files and 18 pairs, with zero Release warnings and errors and all existing synthetic suites passing.

The 20 primary/backup protection cases require an independent coordinator rerun against the new commit. No store integration, real application, startup change, live inventory or reboot was exercised here. Retain the branch and worktree for review.
