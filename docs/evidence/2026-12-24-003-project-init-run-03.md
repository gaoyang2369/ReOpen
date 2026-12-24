# Project initialization verification • Run 03

[Plan](../plans/2026-12-24-001-project-init.md) · [Progress](../progress/2026-12-24-001-project-init.md) · [Previous run](2026-12-24-002-project-init-run-02.md)

**2026-12-24 · Windows x64 · .NET SDK 10.0.405 · Passed**

The build now restores against the explicit repository [NuGet configuration](../../NuGet.Config). No package feeds or machine-specific credentials are needed. Verified in the ordinary workspace after a successful initial build.

| Test | Required result | Observation |
| --- | --- | --- |
| T01 | Six categories, valid links and matching tests | Passed. Both instruction files and all six categories are present. Two plan/progress pairs carry four and five matching test IDs. The [negative checks](2026-12-24-002-project-init-run-02.md) detected all five invalid cases. |
| T02 | Portable core, expected project references and successful Release build | Passed. All four projects built with zero warnings and zero errors. |
| T03 | Contract can carry related and inaccessible process observations | Passed. The synthetic check returned exit 0 for shared paths, a parent ID and a null image path. |
| T04 | Local hook rejects bad staged data and accepts the reviewed patch | Passed. Hook path is repository-local. See [fixture results](2026-12-24-002-project-init-run-02.md). The scoped review found no personal paths, user inventories, SDK files or generated build artifacts in the index. |

## Repeat from the repository root

```powershell
.\eng\verify.ps1
git config --local --get core.hooksPath
git check-ignore -v .tools/dotnet/dotnet.exe src/ReOpen.App/bin/Release/ReOpen.exe .local/tmp.json
git diff --cached --stat
git diff --cached
git diff --cached --check
git hook run pre-commit
```

The last four commands apply to a staged change. After commit, use `git show --check HEAD` and `git status --short --branch` to inspect the committed state. The scope is repository initialization. No UI, real process enumeration, persistence, reboot or application recovery was tested.
