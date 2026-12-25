# Application discovery · 2026-12-25 · Run 01

[Plan](../plans/2026-12-24-002-application-discovery.md) · [Progress](../progress/2026-12-24-002-application-discovery.md)

Tested the working tree based on `78622264eef2b3027942d3621f4e54c3e4b458f9` on Windows 11 build 26100, PowerShell 7.7.0 and SDK 10.0.405. The commit adding this report contains the tested implementation and fixtures. Local and remote main matched. Verified each reviewed ancestor with `git merge-base --is-ancestor`.

- Windows `2a8755870dedb43073cc57d19680736f942a828e`
- Core `52391886472b1cf40cd821ec7ed927b32f86a37b`
- Preview `7e7ece9eba12d0dc1cb303adca93a6c541303cac`

## T01 through T04 · Offline integration

Used the linked [synthetic reader](../../tests/ReOpen.Windows.Checks/FixtureReader.cs), the real Windows adapter, Core classifier and unshown STA host. The integration project uses the existing Windows friend assembly name in a separate output directory to access the internal fixture seam. Run each project by its own path.

- T01 passed. Before wiring, nine observations yielded zero of eight expected rows. After wiring the reference matrix passed with three Eligible, three Review and two Excluded. All eight identity and reason pairs, row fields, selections and summary counts matched. Fixed a nullable event signature error (CS8622) before the first passing build.
- T02 passed. Eight refreshes rejected eight overlaps. Each button request used one worker capture. Denied access, exit, disappearance, session and owner mismatches, service tokens and stale parent timing left only the two expected groups. Only a complete zero-row result showed empty. Partial, failed, cancelled and exceptional reads allowed retry.
- T03 passed. Two samples retained three visibility cases as one group and two same-name paths separately. A fourth group disappeared on refresh.
- T04 passed. All twelve reasons checked. Known excluded roles had zero eligible hits. All eight groups required review without metadata. The combined maintenance flag uses a single Core exclusion with neutral display text. At 500 × 480 DIP with 32 × 64 DIP reserved for chrome, the list retained 158.9 DIP with a 320-character reason.
- T05 failed the initial three-tool comparison. The user approved a repeat limited to the two matched tray tools. No shortcut lookup was performed. See [Run 02](2026-12-25-007-application-discovery-run-02.md).

## T05 · Initial controlled comparison

The user approved the current interactive desktop and identified the expected set before testing. A standard-user PowerShell STA loaded the Release WPF MainWindow with its production constructor. The preview was shown without activation. Two separate button invocations used the WPF automation peer. Checked the rendered list, selection, decision, reason and summary without moving the pointer or recording the inventory. Matched normalized executable labels. An unmatched label does not establish why the tool was missing.

| Refresh | Expected | Observed | Missed | False eligible | Duplicates | Review only |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | 3 | 2 | 1 | 0 | 0 | 2 |
| 2 | 3 | 2 | 1 | 0 | 0 | 2 |

## Commands and regression

Used worktree-local CLI and package caches with the offline feed configuration. Ran the following baseline before implementation and again at handoff. The preview project is named `ReOpen.Preview.Checks` in this checkout.

```powershell
.\eng\verify.ps1
dotnet tests/ReOpen.Checks/bin/Release/net10.0/ReOpen.Checks.dll
dotnet restore tests/ReOpen.Windows.Checks/ReOpen.Windows.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Windows.Checks/ReOpen.Windows.Checks.csproj -c Release --no-restore
dotnet run --project tests/ReOpen.Windows.Checks/ReOpen.Windows.Checks.csproj -c Release --no-restore
dotnet restore tests/ReOpen.Preview.Checks/ReOpen.Preview.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Preview.Checks/ReOpen.Preview.Checks.csproj -c Release --no-restore
```

Ran the integration project and final checks separately.

```powershell
dotnet restore tests/ReOpen.Discovery.Checks/ReOpen.Discovery.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Discovery.Checks/ReOpen.Discovery.Checks.csproj -c Release --no-restore
.\eng\verify.ps1 -DocsOnly
.\eng\verify.ps1
```

The expected success runs returned zero. The baseline checked 41 Markdown files and eight plan pairs. Both final verification modes checked 43 files and eight pairs. Full verification exercised Core, Windows, Preview and Discovery. Release built with zero errors or warnings. Core preserved 17 instances in 16 groups (4 Eligible, 7 Review, 5 Excluded). Both Windows runs agreed with zero outstanding fixture handles. Preview retained six states and passed the narrow and wide binding checks.

A deliberate incorrect expected count in the integration test caused `pwsh -NoProfile -File .\eng\verify.ps1` to exit 1 at the Discovery suite. Restored the assertion and reran the project successfully. Review of the host found no startup scan, launch, command or title collection, inventory writer or restoration path. Live checks remain outside verification.
