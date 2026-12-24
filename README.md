# ReOpen

Resume the Windows tools you had running before a restart, including the small utilities that live in the system tray.

**Status: project scaffold.** The WPF development window is inert. No discovery, startup registration, snapshot writer or restorer is enabled. The next milestone is a read-only application inventory.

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
