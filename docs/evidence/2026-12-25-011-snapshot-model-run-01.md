# Snapshot model · Run 01 · 2026-12-25

[Plan](../plans/2026-12-25-005-snapshot-model.md) · [Progress](../progress/2026-12-25-005-snapshot-model.md)

Windows, PowerShell 7.7.0, .NET SDK 10.0.405, offline NuGet configuration and worktree-local CLI home and packages. Tested the working tree over `43e39bd6391480dc20c97419d360cbd1337f4e9a`. Verified main `0712a6d1c5fd150920cb03619da3e8cafc9ef6ff` as an ancestor. No other implementation branch was required. The sandbox could not reach origin on the first check. The read-only retry found no remote 005 head. Local refs and worktrees had evidence through 010.

## Baseline

`.\eng\verify.ps1` passed before edits. All 66 Markdown files, 18 plan pairs, solution boundaries and Release build passed with zero build warnings and errors. Core reported 17 instances in 16 groups. Windows scope, retries and evidence passed. Preview passed six states. Discovery counted eight groups (3 eligible, 3 review, 2 excluded) and all 12 reason mappings.

## T01 · Projection

Expected the shared six-instance case to keep three identities. Observed five grouped candidates, two Review, one Eligible and two omitted groups. The helper shared the tray executable. A reordered sample with new process IDs, lower-case paths and substituted labels retained the same keys. All three survived as Review without trusted entry evidence. Duplicate main groups, inconsistent reasons, mismatched keys and unsupported paths were held out. Passed.

## T02 · Retention

Expected the latest five complete commits plus the previous run's latest when older. Observed exactly that order after six distinct saves with a clock moving backward. Six automatic repeats with changed spelling and instance counts were skipped. A new run with identical content established a new pin. Discarding a proposal modeled a failed publication. The third run still protected the last committed record. Shutdown, unconfirmed empty, automatic empty and all-omitted cases preserved the original object. A confirmed complete empty save had zero entries and zero omissions. Passed.

## T03 · Incomplete observations

Expected only an explicit useful partial save to occupy the incomplete slot. Failed capture, empty partial, all-omitted partial and two automatic partial attempts returned specific skips. Two explicit partial proposals replaced only that slot. With no complete history the default remained absent. A later complete sample kept two identities, left two complete generations including the pin and cleared the partial slot. Passed.

The coordinator clarified retention and source ownership in `7ebfb6495cd9b3c9420afa7c1dfb92cb8306d81b` (planning evidence 015). Repeated after the path correction. With A protected and B latest, C saved only partial data. After encode/decode, A remained protected, B remained latest and C stayed separate. An empty automatic capture in D preserved all three. D's first successful complete save protected B. A full six-record history also survived a partial unchanged.

## T04 · v1

Expected a byte-stable Unicode round trip, valid bounded history and distinct corrupt and unsupported verdicts. Observed 2,647 canonical bytes for six complete generations and one partial. The tray label and both Review decisions survived. A confirmed empty save round-tripped. The suite checked 60 inputs through both Decode and Validate, including malformed UTF-8, duplicate and escaped keys, bad fields, IDs, timestamps, identities, enums, extra metadata, truncation and a future envelope. Validated exactly 4 MiB and rejected one byte more. A compact payload that would expand past the canonical limit was rejected. The cap is on wire size, not total managed heap use.

Review found a token budget that could reject fully populated valid history. Corrected the allowance and exercised all seven slots with 1,024 entries each. The full case passed. A 1,025-entry proposal and an oversized encoding both returned TooLarge. Passed.

## Reproduction and negative control

```powershell
dotnet restore tests/ReOpen.Snapshot.Checks/ReOpen.Snapshot.Checks.csproj --configfile NuGet.Config
dotnet run --project tests/ReOpen.Snapshot.Checks/ReOpen.Snapshot.Checks.csproj -c Release --no-restore
.\eng\verify.ps1 -DocsOnly
.\eng\verify.ps1
```

Used independent copies of the Core and check sources, build props, SDK selection and offline NuGet configuration under ignored worktree artifacts. Changed only the T01 expected saved count from three to four in each copy. The standalone command failed at `T01 projection counts` with exit 1 both before and after the directory correction. The unchanged suite passed. The SDK reported an ASP.NET development certificate on first use. Subsequent commands disabled certificate generation. No trust command ran.

## Scope

The initial physical folder matched the case-insensitive private data rule. Switched only the three owned sources to `src/ReOpen.Core/SnapshotModel/` per the approved correction. Kept the namespace, normal hooks and ignore rules. No shared files or sibling implementation changes. Synthetic inputs and supplied UTC values only. No real desktop inventory, store I/O, crash injection, launch, login registration or reboot. Storage, composition and independent review remain separate.

**Local verdict.** T01 through T04 passed. Documentation-only and full checks passed on 67 Markdown files and 18 pairs, solution boundaries and a Release build with zero warnings and errors. All four baseline suites passed again with unchanged counts. Repeat the standalone commands from a clean export of the reviewed commit before integration.
