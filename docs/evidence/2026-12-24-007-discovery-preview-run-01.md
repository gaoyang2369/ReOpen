# Discovery preview · Run 01

[Plan](../plans/2026-12-24-006-discovery-preview.md) · [Progress](../progress/2026-12-24-006-discovery-preview.md) · [Synthetic host](../../tests/ReOpen.Preview.Checks/Program.cs)

**2026-12-24 · Passed T01–T04 locally.** Windows x64 build 26100, PowerShell 7.7.0, Git 2.51.1.windows.1, .NET SDK 10.0.405 and Windows Desktop runtime 10.0.16.

Tested the working tree on `plan/2026-12-24-006-discovery-preview` at base `7e5692a43b16397dbe93aef3e636620716d66015`. The commit introducing this report identifies the exact preview and check sources, including the Run 01 fixture. The base had the plan, progress, handoff and observation contract. The initial clean verification passed 23 Markdown files, six plan/progress pairs, project boundaries, Release build and the synthetic discovery contract check.

## Results

| Test | Input and expected behavior | Observed |
| --- | --- | --- |
| T01 | Two Beacon rows in distinct synthetic directories, an unreadable path and a helper. Group sizes 5, 2, 1 and 1. Expect all four labels, paths or fallback, decisions, instance counts and reasons. | Rendered list items kept both Beacon paths distinct and showed “Path unavailable” for the unknown path. The displayed summary read 1 eligible, 2 review and 1 excluded for four rows with nine total instances. Clearing the input list after applying it did not change the view. |
| T02 | A fake presenter drives idle, loading, populated, empty, partial and failed results. Repeat the sample and attempt a click during loading. Expect no duplicate rows, stale selection or launch action. | Two requests reached the handler, both with refresh already disabled. The overlapping click produced no request. Both complete samples showed four rows. Complete empty showed “No running applications found.” Partial showed a warning with one review row and also with zero rows. Failure showed a distinct retry message. Zero-row states cleared selection and reason. Refresh was the only button. |
| T03 | Measure and arrange an unshown control on an STA at 900 × 640 and 320 × 640 DIP. Select all four items, inspect the long label and trace WPF binding warnings and errors. | The first reason appeared automatically. Each selection matched its reason. The long label grew taller at 320 DIP and retained its full tooltip. The one-row partial result updated the counts to 0/1/0 and showed its own reason. No binding warnings or errors were captured. |
| T04 | Verify offline with the separate STA project. Inspect startup, solution membership and production sources for unintended data or actions. | All three commands exited 0. Four solution projects, zero Release warnings or errors and the original synthetic check passed. The separate executable references App without packages. App.xaml still points to the inert MainWindow.xaml and App.xaml.cs remains empty of startup logic. Only the check host supplies fixtures. Preview code has no collector, logging, persistence or launch path. |

## Reproduction

Use the checkout root with the SDK on the process PATH. Keep the CLI home and package cache local to this worktree. Run the first verification on the clean base, then repeat it with the preview and run both project commands.

```powershell
$env:DOTNET_CLI_HOME = Join-Path $PWD '.artifacts/cli'
$env:NUGET_PACKAGES = Join-Path $PWD '.artifacts/packages'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_GENERATE_ASPNET_CERTIFICATE = 'false'
.\eng\verify.ps1
dotnet restore tests/ReOpen.Preview.Checks/ReOpen.Preview.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Preview.Checks/ReOpen.Preview.Checks.csproj -c Release --no-restore
```

For isolation, inspect `git status --short --branch --untracked-files=all`, the full staged diff and the startup files under `src/ReOpen.App/`. Compare the committed paths with `git diff --name-only 7e5692a HEAD`. The dated evidence scan covered local and tracking refs plus linked worktree evidence directories. Sequences 001–006 were in use before writing this file.

## Limits

No failed acceptance checks. No visible window, interactive visual review, real process or tray inventory, live presenter, startup execution or recovery test. The STA checks exercise WPF layout and bindings in memory. The coordinator still needs to review this revision and verify the combined behavior in Wave B.
