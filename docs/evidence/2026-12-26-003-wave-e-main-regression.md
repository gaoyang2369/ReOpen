# Wave E main regression · 2026-12-26

[Plan](../plans/2026-12-26-001-wave-e-integration.md) · [Progress](../progress/2026-12-26-001-wave-e-integration.md) · [Review baseline](2026-12-26-002-wave-e-recheck-01.md)

**Passed T01, T02 and T03** on `18eeb9d29c1a05f9b4f07380b1bf66dcff43cc2b`. No new failures against the corrected review baseline.

## T01 · Exact merges

Starting main and common base `eed997edbb38dc598c7699299e6c8253eeeacb7c`. Clean tracked and untracked state on all three branches. GitHub reported each PR merged. Checked `git show -s --format=%P`, `git merge-base`, `git diff --raw --no-abbrev` and `git diff --check`. Each first parent was the previous main, each second parent was the approved head. Every path, mode and object ID in the merge delta matched the reviewed delta.

| PR | Source | Main | Paths |
| --- | --- | --- | --- |
| [#21](https://github.com/gaoyang2369/ReOpen/pull/21) | `7bf17dd5dd492188c5b1d059677936512a610c2a` | `04c0ccb0be9be89e06eca0c038a74c5589c3a230` | 12 |
| [#22](https://github.com/gaoyang2369/ReOpen/pull/22) | `a2118d1ba79b188452e380de37de6f1ca31997a3` | `75ce77128cc014e4a6c14671ec24a6b671f496fd` | 10 |
| [#23](https://github.com/gaoyang2369/ReOpen/pull/23) | `76a06d67449c2916ee2851721ac87c653062b96e` | `18eeb9d29c1a05f9b4f07380b1bf66dcff43cc2b` | 7 |

## T02 · Clean build

Windows, PowerShell 7.7, .NET 10.0.405. Fast-forwarded local main to fetched origin/main. From the repository root with the private archive extracted, run the following with its driver directory as `$kit`.

```powershell
pwsh -NoProfile -File "$kit/Check-Main.ps1" -Revision 18eeb9d29c1a05f9b4f07380b1bf66dcff43cc2b
```

Verified all 187 exported blobs before adding probes. The driver uses private temporary directories, runs `.\eng\verify.ps1 -DocsOnly` and `.\eng\verify.ps1`, then restores ManualReopen and SnapshotPreview with `--configfile NuGet.Config` and runs each in Release with `--no-restore`. Both modes passed with 103 Markdown files and 25 pairs. Build had zero warnings and errors. SDK workload advisory only. Both suites passed, including minimum 500 x 480 DIP, two synthetic tray identities, five two-item controls and 32 confirmation callers.

## T03 · Joint probes

The same driver restored and ran Original, Extra, Probe and Review in Release. Exit 0.

- Expected no data loss. All 32 forward-compatibility cases preserved bytes, all eight future-file combinations prevented writes. 200 permutations across seven comparisons passed. Clear, backup and stale writer checks passed.
- Three identities survived a host restart. Simulation and 100 late guard cases dispatched nothing. One confirmation for two missing, independently approved identities emitted two distinct intercepted requests. Refresh observed three present. History was unchanged.
- During the final observation, missing proof, elevated status, helper role and changed digest each produced Changed with zero requests. Invalidated selection and cancellation produced Stale and Cancelled with zero requests. Unchanged proof produced one Unconfirmed request. Replay returned AlreadyUsed.

No real inventory, launch, tray action, reboot or sign-in tested. The caller must provide independent current proof. A change after the last read remains possible. 017 owns composition and separate live acceptance.
