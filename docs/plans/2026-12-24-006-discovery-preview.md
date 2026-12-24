# 2026-12-24-006-discovery-preview · Read-only discovery preview

[Progress](../progress/2026-12-24-006-discovery-preview.md) · [Batch agreement](../README.md#handoff-boundaries) · [Integration](2026-12-24-002-application-discovery.md)

**Objective.** Build a reusable WPF preview that helps someone recognize a forgotten utility and understand why it is listed. Use only presentation fixtures. Leave the bootstrap window and application startup untouched until integration.

**Dependencies.** Wave A. Start from the verified planning commit containing this pair, after [planning](2026-12-24-003-discovery-planning.md). No sibling branch is required. Use `plan/2026-12-24-006-discovery-preview` in `../ReOpen-006`.

**Write boundary.** `src/ReOpen.App/Preview/` and `tests/ReOpen.Preview.Checks/`, this plan's progress file and its own new evidence. The coordinator owns the shared map.

**Deliverable.** Provide a WPF `DiscoveryPreview` control and presentation model under `ReOpen.App.Preview`. Bind to display data from the [batch agreement](../README.md#handoff-boundaries). Expose a refresh request and state-update boundary. In a separate package-free Windows STA check executable, instantiate the control using fixtures and exercise its state transitions. Only the test harness supplies demo rows.

**Exclusions.** No changes to App.xaml, MainWindow.xaml, their code-behind, project files outside the assigned test folder, Windows, Core, shared solution or scripts. Do not instantiate a collector, read real apps, write data or add working restore, termination or startup controls. Avoid opening a user-facing window in automated tests.

## Acceptance

| Test | Task | Verification | Expected result |
| --- | --- | --- | --- |
| T01 | Recognition and counts | Use synthetic eligible, review and excluded rows, including two equal display names at distinct paths and one unknown path. | Show labels, distinguishing local path hints, reasons and decision counts. Counts represent application rows rather than processes. Unknown paths have an explicit fallback. |
| T02 | Read-only states | Drive idle, loading, populated, valid empty, partial and failed states in sequence with a fake presenter. Refresh twice. | An error cannot masquerade as an empty desktop. Replace previous rows without duplication. Reject or serialize overlapping refreshes. No launch action is available. |
| T03 | WPF binding | Use an STA fixture to instantiate the view, apply a populated model, change selection or filters and measure at narrow and wide sizes. Inspect binding diagnostics. | Counts and reasons update, long labels remain accessible and bindings resolve. Record whether an interactive visual pass was performed separately. |
| T04 | Isolation and handoff | Run the synthetic preview suite and standard verification. Inspect the production startup path and report how integration should supply rows. | The shell still opens only its existing inert window. Fixture content is test-only and no live collection, private logging or persistent state is added. |

## Verification and handoff

Keep the new check executable outside the shared solution for this wave. Its project is `tests/ReOpen.Preview.Checks/ReOpen.Preview.Checks.csproj`. Use the SDK selected for the checkout. Run these commands from its root after the baseline check. Each must exit zero.

```powershell
.\eng\verify.ps1
dotnet restore tests/ReOpen.Preview.Checks/ReOpen.Preview.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Preview.Checks/ReOpen.Preview.Checks.csproj -c Release --no-restore
```

Follow the [execution rules](../README.md#execution-and-review). Document the view input, refresh event, safe presentation states and any interactive checks still outstanding. Completion requires evidence for all four tests and a local commit ready for review. If a contract cannot be honored, retain the isolated branch, report the mismatch and leave the affected test open. Rollback before integration consists of withholding this branch.
