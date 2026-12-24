# Wave A · Joint regression

[Review plan](../plans/2026-12-24-007-wave-a-review.md) · [Progress](../progress/2026-12-24-007-wave-a-review.md) · [Independent review and revisions](2026-12-24-012-wave-a-independent-review.md)

## T03 · Source composition and reproduction

**Disposition on 2026-12-24.** Existing suites passed together. Two additional probes reproduced release blockers. Withhold the batch pending corrections and independent rechecks.

Windows x64, PowerShell 7, SDK 10.0.405. Used `git archive --format=zip` at 7e5692a and each of 42fb931, 6e0b4ff and 7e7ece9. Used `git diff --name-only` from the shared parent to enumerate changes. Copied all 24 changed files into a fresh, untracked baseline copy. Each path had one owner. Each copied file matched its head via `git hash-object --no-filters` against the corresponding Git blob. No Git integration, index changes in the developer trees or installed applications were required.

Run the following in the isolated combined copy. Repeat the Windows command and compare its output.

```powershell
.\eng\verify.ps1
dotnet tests/ReOpen.Checks/bin/Release/net10.0/ReOpen.Checks.dll
dotnet restore tests/ReOpen.Windows.Checks/ReOpen.Windows.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Windows.Checks/ReOpen.Windows.Checks.csproj -c Release --no-restore
dotnet restore tests/ReOpen.Preview.Checks/ReOpen.Preview.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Preview.Checks/ReOpen.Preview.Checks.csproj -c Release --no-restore
```

All exited zero. Verification counted 30 Markdown files and six pairs, validated project boundaries and built four Release projects with zero compiler errors or warnings. The SDK emitted the same non-blocking workload advisory. Each focused suite reproduced its independent results, including the repeat.

### Synthetic cross-layer check

The separate handoff archive `ReOpen-Wave-A-Repro.zip` contains the frozen `Run.ps1`, `Review.csproj` and `Program.cs`. From the repository root with the four commits available, invoke `pwsh -NoProfile -File <extracted-directory>\Run.ps1`. It creates private copies under `.artifacts/`, repeats the suites and runs a temporary STA harness via `dotnet run --project ReviewHarness/Review.csproj --no-restore -c Release` after offline restore. The harness assertions passed. The runner returned **2**, deliberately flagging the two reproduced defects below. This runner is pinned to the original inputs. Rebuild the isolated comparison for the corrected revisions.

The harness injected the Windows fixture reader, routed detailed rows through Core, mapped decisions by name and applied states to the actual preview without showing a window. The mapper and synthetic role hints were test inputs. They do not exist in the application host.

| Case | Expected | Observed |
| --- | --- | --- |
| 11 slots including a different owner, another session and a service | 8 in scope, one denied path, Partial | 8, Partial, no outstanding fixture handles |
| Case variants, hidden instance, duplicate filename at another path, helper, installer/updater flag, host, elevated and missing path | 7 rows for 8 instances, 2 eligible / 3 review / 2 excluded | Exact counts, distinct paths retained, identical output on 100 permutations with seed 33 |
| Preview selection and refresh | Match mapped counts and reasons, clear stale rows and reasons | 7/7 mapped reasons, correct status for Failed / Partial / Complete empty states and Partial with 7 rows. 100 equal rows remained selectable by index. |
| Two in-scope rows, first optional resolver fails | Preserve verified observations and sibling with Partial for recoverable metadata failures | IOException returned both. COMException escaped. ArgumentException also escaped. No open fixture handles after either escape. Define the provider error boundary explicitly. |
| Direct, verified non-host, non-elevated, unknown role, reserved component | Review / InvalidPath and no usable identity | 5/5 leaves and 3/3 directories incorrectly eligible. All four legitimate lookalikes remained eligible. |

Use synthetic drive-qualified paths only. The tested leaf names were `NUL.exe`, `aux.EXE`, `COM1.exe`, `CON.txt.exe` and `prn.exe`. Directory components were `AUX`, `COM1` and `LPT¹`. Controls were `CONSOLE.exe`, `auxiliary.exe`, `COM10.exe` and `NULL.exe`. No filesystem access is necessary to classify them.

## T04 · Integration risks for Plan 002

- **Map by name.** Core's `ApplicationCandidate.cs:15` and App's `PreviewState.cs:3` order Review and Eligible differently. Numeric casting changed 2 of 3 decisions. Assert all three by name and reject unknown values safely. The probe used the installer branch to test exclusion for the combined installer/updater flag. Keep the production explanation neutral unless a subtype is proven.
- **Respect unknown evidence.** With the resolver omitted, the same synthetic set yielded 7/7 Review. A direct entry alone yielded IncompleteEvidence with host status unknown. Do not manufacture negative evidence. Test what is discoverable separately from what is eligible.
- **Resolve evidence by scope.** A path-only resolver gave one eligible row with two instances for a same-image parent and child. Contradictory shared-host flags on one image produced one eligible and one review row. This does not establish the true roles. Distinguish verified per-instance roles from disputed image-level signals. Keep unresolved evidence conservative and agree on a separate evidence source if necessary.
- **Allocate usable height.** `src/ReOpen.App/Preview/DiscoveryPreview.xaml:5-10,29-46` in a simulated 430 × 215 DIP content area left 18.3 DIP for the list, falling to zero with a 320-character reason. At 430 × 175 the list also collapsed. At 430 × 420 the long-reason case left 145.1 DIP. The unchanged shell in `src/ReOpen.App/MainWindow.xaml:1-3` is nominally 430 × 215. Size the future host or add scrolling so users can select rows and read the reason at its minimum supported size.

These checks cover synthetic inputs and layout measurement only. No live capture, interactive host, persistence, recovery, launch or reboot was tested. Keep [Plan 002](../plans/2026-12-24-002-application-discovery.md) gated on a reviewed, authorized combined revision. Its T05 requires a separately approved controlled tray set and two observed refreshes.
