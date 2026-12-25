# 2026-12-25-016-manual-reopen · One-shot manual reopen

[Progress](../progress/2026-12-25-016-manual-reopen.md) · [Map](../README.md)

Use `plan/2026-12-25-016-manual-reopen` in `../ReOpen-016-manual-reopen`.

Build a callable manual restore service alongside [011](2026-12-25-011-snapshot-comparison-preview.md) from the same verified main after [015](../progress/2026-12-25-015-wave-d-integration.md). No UI wiring, background recording changes, startup, persisted approvals or live user app launches. Own `src/ReOpen.Core/ManualReopen/`, `src/ReOpen.Windows/ManualReopen/`, `tests/ReOpen.ManualReopen.Checks/`, this progress and fresh evidence. Leave shared projects, existing contracts and verifier to their owners.

## Handoff to 017

Take a selected generation, explicit one-use selections bound to that generation and independently checked local application targets. Inject current observations, target inspection and start requests. Return one outcome per identity. Keep eligibility and exclusions in Core and Windows calls in Windows. Document the callable interface with a compiling consumer test. Keep the production adapter disconnected until 017.

Use 010 presence with fresh observations. Never use AllowSimulation, WouldReopen, a shortcut or saved path as launch permission. For unverified portable tools support explicit selection of the matching executable from disk and show its resolved identity for approval. Revalidate before dispatch. Hold unknown roles, shared hosts, elevated targets, helpers, installers and unsafe or changed files. Document how supported direct apps are distinguished and what remains unprovable.

| Test | Task | Required result |
| --- | --- | --- |
| T01 | Decide from new evidence | Present, excluded, ambiguous, incomplete, failed and unapproved inputs produce zero requests. A supported, confirmed missing direct app produces exactly one. |
| T02 | Exercise the Windows boundary | Restrict requests to verified local direct executables, no stored arguments, shell, elevation or scripts. Reject redirected, changed or mismatched targets. Test via a recording substitute. |
| T03 | Repeat and race | Recheck presence and target before each request. Reappearance, stale selection and cancellation suppress dispatch. One failure does not block the next item. No duplicate attempts or retries. |
| T04 | Prove the supported path | Use temporary synthetic files and fake dispatch to show confirmed, held, failed and unconfirmed outcomes. Include a tray-style utility and same-name tools in different folders. No success claim from dispatch alone. |

## Verification

Use private caches and synthetic fixtures for automated checks. Run the common verifier before and after. Record commands, outcomes and limitations. Complete only when every row passes. On failure keep the previous verified build and withhold integration.

```powershell
.\eng\verify.ps1
dotnet restore tests/ReOpen.ManualReopen.Checks/ReOpen.ManualReopen.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.ManualReopen.Checks/ReOpen.ManualReopen.Checks.csproj -c Release --no-restore
.\eng\verify.ps1 -DocsOnly
```
