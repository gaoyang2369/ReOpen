# Wave C joint regression · 2026-12-25

[Review plan](../plans/2026-12-25-012-wave-c-review.md) · [Handoff](../progress/2026-12-25-012-wave-c-review.md) · [Exact inputs and standalone runs](2026-12-25-016-wave-c-independent-review.md)

## T03 · Combined export and interaction checks

Expected each file to come from its reviewed tip or the unchanged common base. Starting with the 106-file planning correction export, overlaid only the four full change sets from `43e39bd` after checking all 35 paths including the correction. No merges or uncommitted inputs. Verified all 132 combined blobs before generating any build output. Ran the same baseline and all four standalone commands from the independent report. All passed again, including 71 Markdown files, 18 plan pairs, zero Release warnings and errors, 17 Core instances, 8 Discovery groups and zero open Windows handles.

In a separate Probe directory inside the disposable combined copy, used an offline .NET 10 Windows WPF console project referencing Core, Windows and App. Ran `dotnet restore Probe/Review.csproj --configfile NuGet.Config` and `dotnet run --project Probe/Review.csproj -c Release --no-restore`. The external review kit includes the exact synthetic driver. The validator copies the incoming span and maps by named verdict. The view consumes explicit presentation values on an unshown STA.

- A temporary shortcut to an inert file matched, then disappeared on rescan after removing that file. The first catalog remained stable. The real classifier and projection kept three entries, two Review and two omissions across 200 shuffled input orders. A shortcut alone left host status unknown.
- Saved and reloaded six complete generations and a partial through the actual store and codec. Selected the protected record, refreshed in reverse order, retained the key and selected the incomplete record. The next complete run protected the previous complete default.
- Corrupt primary data led to verified backup recovery. Stale clear conflicted. Reapplying the view invalidated an old confirmation. One subsequent confirmed clear succeeded. A stale write failed and reopening reported Missing.

T03 passed. This exercises adapters in a test driver. Recording, real startup, comparison and launch remain unimplemented here.

## T04 · High priority, 005 must preserve unknown versions

**Failed at 95aac2f.** In `src/ReOpen.Core/SnapshotModel/SnapshotCodec.cs` lines 78–79 and 110–126, ReadVersion reads the entire envelope with the reader's default nesting bound and calls GetInt32. An out-of-range positive integer or a deeper unknown field raises a parsing error before the Unsupported return. Decode reports Corrupt. This defeats the shared rule that unknown versions remain untouched.

Reproduce with two separate fresh directories per row and slot. Write the selected JSON to history.bin or history.bak and a known valid v1 history to the other file. Use UTF-8. For the nested field use exactly N opening square brackets, a zero and N closing brackets. Use version 2 and name the other field data. Call Read, then try Commit with valid v1 or Clear independently using the returned revision, or a dummy nonempty token when absent. Expect Unsupported, no revision, both operations blocked and both files byte-identical.

| Object | Observed validator | Preserved across both slots and operations |
| --- | --- | ---: |
| `{"version":2}` | Unsupported | 4/4 |
| Version first, N = 63 | Unsupported | 4/4 |
| `{"version":2147483648}` | Corrupt | 0/4 |
| Version first, N = 64 | Corrupt | 0/4 |
| Version last, N = 64 | Corrupt | 0/4 |

For the affected primary the store returned Recovered. For the affected backup it returned Loaded. Both yielded revisions. Six commits replaced future bytes and six clears removed them. The commit-only run failed six of eight, followed by two 20-case runs with the same 12 failures and exit 1. Only synthetic files were affected. This is a forward-compatibility risk, with no observed loss of actual user data.

**Correction and recheck.** Keep the 4 MiB cap, strict v1 schema, duplicate-key rejection and malformed-input controls. Separate bounded version detection from v1 parsing. Detect positive future integers without Int32 narrowing and protect future fields independently of ordering or depth. Never silently treat an unreadable future discriminator as permission to replace data. Add portable Decode and Validate regressions in `tests/ReOpen.Snapshot.Checks/CodecChecks.cs`. Repeat the full matrix against the real store. Require 20/20 protected and healthy v1, malformed and backup controls unchanged.

## Release guidance

After separate authorization, take the corrected planning history through 7ebfb64 first. 006, 007 and 008 can proceed independently in that order. 006 protects both slots when given Unsupported. Keep the store independent of JSON. 007 supplies only corroboration and deliberately misses some valid links. 008 supplies presentation and request handling only. Take corrected 005 after re-review, then the coordinator record and combined rerun. No publication or integration occurred.

For 009 map Verdict to Validation by name, since Valid and Corrupt have opposite numeric order. Distinguish a missing store from valid empty history. If both files are corrupt, storage allows confirmed clear but the generic Error state only offers retry. Provide an explicitly confirmed host recovery option for that revision, while keeping Unsupported and unavailable data protected. Recheck this during 009. No change to 008's generic error gate is required. Keep 010 on hold until a verified 005 base exists. Keep 011 gated on all six upstream plans.
