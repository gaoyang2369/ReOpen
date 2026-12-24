# Application classification · Run 01

[Plan](../plans/2026-12-24-005-application-classification.md) · [Progress](../progress/2026-12-24-005-application-classification.md)

2026-12-24 · Windows · PowerShell 7.7.0 · Git 2.51.1.windows.1 · .NET SDK 10.0.405

## T01 baseline and expectations

The new worktree was clean on `plan/2026-12-24-005-application-classification`. HEAD equaled the planning revision `7e5692a43b16397dbe93aef3e636620716d66015`. With the SDK directory on the session PATH, run from the root with local CLI home and package caches.

```powershell
git status --short --branch
git merge-base --is-ancestor 7e5692a43b16397dbe93aef3e636620716d66015 HEAD
.\eng\verify.ps1
```

Expected the original smoke check and offline build to pass. Observed exit 0, 23 Markdown files, six plan pairs, valid project references, four Release projects, zero warnings and errors. The three synthetic observations passed the original shared-path, parent and null-path assertions.

Before implementing Core, declared [sample v1 and expected records](../../tests/ReOpen.Checks/Discovery/ClassificationChecks.cs) for 17 observations. Expect 16 rows with four eligible, seven review and five excluded. Only the two direct browser instances combine. A helper at the same path stays excluded. Two host rows and two unreadable rows retain separate null identities. The two portable paths remain distinct. Every expected record specifies identity, label, path hint, verified role, decision, reason and count.

Baseline passed. Classifier behavior was untested at this checkpoint. No live sample or application activity was required.
