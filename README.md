# ReOpen

Resume the Windows tools you had running before a restart, including the small utilities that live in the system tray.

**Status.** On Windows 11, use Applications to refresh the current inventory. In History, save a fresh list or opt into 60-second recording while ReOpen stays open. Restart ReOpen to view earlier lists. Recording starts off each time. Select a saved list and click **Compare now** to check it against a fresh scan. **Show saved** returns to the original list. The app cannot yet reopen tools or start at sign-in.

## Local verification

Use Windows 11, Git, PowerShell and a stable .NET 10 SDK with the Windows Desktop targeting pack. From the repository root run:

```powershell
.\eng\verify.ps1
```

The script looks for an SDK under `.tools/dotnet` in this checkout or the main checkout, then on PATH. It validates the documentation, project boundaries, Release build and synthetic smoke checks. For a documentation-only check use `.\eng\verify.ps1 -DocsOnly`. Build artifacts are ignored. No application under test is launched by the build.

The current projects use the SDK's bundled reference packs. The verification script explicitly selects [NuGet.Config](NuGet.Config) for offline restore. Review package sources when introducing the first external dependency.

## Repository map

| Location | Responsibility |
| --- | --- |
| [docs](docs/README.md) | Intent, product scope, architecture, plans, progress and evidence |
| [ReOpen.Core](src/ReOpen.Core) | Portable contracts and future decision rules |
| [ReOpen.Windows](src/ReOpen.Windows) | Windows adapters and local storage boundary |
| [ReOpen.App](src/ReOpen.App) | WPF host and future tray experience |
| [ReOpen.Checks](tests/ReOpen.Checks) | Dependency-free executable checks on synthetic data |
| [eng](eng) | Repository verification and Git setup |

Read [AGENTS.md](AGENTS.md) before changing the project. Run `.\eng\setup-git.ps1` once in a new clone to enable the repository's staged checks. The hook does not stage files or create commits. Agents review and commit their own completed work.
