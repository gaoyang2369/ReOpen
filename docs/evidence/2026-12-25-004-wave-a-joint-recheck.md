# Wave A joint recheck · 2026-12-25

[Plan](../plans/2026-12-24-007-wave-a-review.md) · [Handoff](../progress/2026-12-24-007-wave-a-review.md) · [Revision audit and commands](2026-12-25-003-wave-a-correction-review.md) · [Original joint run](2026-12-24-013-wave-a-joint-regression.md)

## T03 · Isolated composition

**Passed on synthetic inputs.** Rebuilt from planning commit `7e5692a` and the complete changes at `2a87558`, `5239188` and `7e7ece9`. Confirmed the common base with `git merge-base --octopus` and each ancestry with `git merge-base --is-ancestor`. Checked for overlapping paths, renames, deletions and unexpected change types before copying. All 26 paths were disjoint additions or modifications. No Git merge or checkout was involved.

On Windows x64 with PowerShell 7.7.0 and SDK 10.0.405, extracted `git archive --format=zip` snapshots. Verified the lists and contents with `git ls-tree -r` and `git hash-object --no-filters`. Matched 43 base files, 53/49/49 component files respectively and all 65 final files to their expected Git blobs before building. Ran the same verification and focused commands as the independent audit, with separate output and cache directories. The initial suite run and the full reproduction run both passed. The combined copy checked 32 Markdown files, six pairs, four projects with zero build errors or warnings, the Core DLL, two identical Windows runs and the STA preview. All focused counts matched the isolated runs. The SDK emitted the same non-blocking workload advisory.

### Reproduction

Use the separate local handoff `ReOpen-Wave-A-Recheck-2026-12-25.zip`. Extract it outside the checkout. With the reviewed objects available and the SDK on PATH, invoke `pwsh -NoProfile -File <extracted-directory>\Run.ps1` from the ReOpen root. The new runner pins the revisions above and uses a fresh directory under `.artifacts/`. It returned **0**. The old runner for the original defects was not used. The harness adapts the earlier `Program.cs` and `Review.csproj` in a temporary directory after verification. The harness ran these commands.

```powershell
dotnet restore ReviewHarness/Review.csproj --configfile NuGet.Config
dotnet run --project ReviewHarness/Review.csproj -c Release --no-restore
```

### Regression assertions

| Case | Required outcome | Observed |
| --- | --- | --- |
| First optional lookup throws COMException in a two-record capture | Partial with both exact records, preserve the verified path and elevation, clear all four failed hints, keep the sibling's helper evidence | Passed. Preview showed 1 review, 1 excluded and 0 eligible. Ordinary projection agreed. Complete retry restored the entry. |
| Other recoverable lookups | Same result and no leaked handles | IOException, InvalidDataException, UnauthorizedAccessException, Win32Exception and SecurityException all passed. Each of the six scenarios used 3 snapshots for 3 calls and 6 lookups. |
| Contract failure, cancellation or programming error | Propagate the same instance, dispose handles and stop before reading the sibling | ArgumentException, OperationCanceledException and InvalidOperationException passed. A null result instead gave Complete with Review. |
| Five reserved leaves and three directory components | Review / InvalidPath, null identity and hint, one instance, correct preview reason | 8/8 passed individually for `NUL.exe`, `aux.EXE`, `COM1.exe`, `CON.txt.exe`, `prn.exe`, `AUX`, `COM1` and `LPT¹`. |
| Four legal near-matches | Eligible / DirectEntry with exact key, label and hint | 4/4 passed individually for `CONSOLE.exe`, `auxiliary.exe`, `COM10.exe` and `NULL.exe`. Mixed input retained all 12 rows. |
| Fixture reader through adapter, classifier and unshown WPF control | 11 slots, 8 in scope, 7 groups with 2 eligible, 3 review, 2 excluded | All seven matched a fixed decision, reason and instance matrix. Displayed fields, counts and 7/7 selection reasons agreed. Seed 33 preserved results across 100 permutations. |
| Refresh and duplicate rows | Clear stale rows and reasons. Keep equal rows individually selectable. | Failed, Partial and Complete with zero rows, then Partial with seven rows passed. Selecting index 99 in 100 equal rows succeeded. |

### T04 · Remaining integration risks

- The mapping exists only in the harness. Numeric casts still invert two of three decisions. Use explicit named mappings. The synthetic installer branch tests exclusion of the combined installer/updater flag. Use neutral wording when a subtype is unknown.
- With no metadata resolver, all seven groups required review. A direct entry with unknown host status produced IncompleteEvidence. A same-image parent and child grouped as one eligible row with two instances under identical positive hints. Conflicting host flags produced one eligible row and one review row. Preserve unknowns and distinguish instance evidence from path-level evidence.
- At 430 DIP width the measured list heights for 175, 215 and 420 DIP content heights were 0, 18.3 and 223.3 DIP. With a 320-character reason they were 0, 0 and 145.1 DIP, reaching 365.1 at 640. The host must provide usable sizing or scrolling and verify long reasons at minimum size.

No real processes, COM provider, interactive window, application recovery or integrated commit were tested. [Plan 002](../plans/2026-12-24-002-application-discovery.md) remains on hold until authorized integration and verification. T05 separately requires a controlled real tray set and two observed refreshes.
