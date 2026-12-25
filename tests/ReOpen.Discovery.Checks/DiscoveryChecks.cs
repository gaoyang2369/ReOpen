using ReOpen.App;
using ReOpen.Core.Discovery.Classification;
using ReOpen.Windows.Discovery;
using static ReOpen.App.Preview.PreviewDecision;

namespace ReOpen.Discovery.Checks;

internal static partial class Program
{
    private static void CheckBoundaries()
    {
        var reader = new FixtureReader(
            new(10, Owner: "other"), new(11, Session: 8), new(12, TokenSession: 8), new(13, DenyToken: true),
            new(14, Vanished: true), new(15, Exited: true), new(16, Path: Tray, Parent: 17, Created: 20),
            new(17, Path: North, Created: 30), new(18, Service: true), new(19, Created: 101));
        var source = new WindowsProcessSource(reader, Resolve);
        ProcessCapture? sample = null;
        Func<ProcessCapture> next = () => sample = source.CaptureDetailed();
        using var host = new PreviewHost(() => next());
        host.Refresh("Incomplete results", 2);
        Check(sample!.Rows is [{ Observation: { ProcessId: 16, ParentProcessId: null } },
                              { Observation.ProcessId: 17 }] && reader.Handles == 0 &&
              host.Rows.Select(row => row.PathHint).SequenceEqual([North, Tray]), "Scope or stale parent leaked.");
        host.Counts(2, 0, 0);

        next = new WindowsProcessSource(new FixtureReader(new Fixture(20, Owner: null))).CaptureDetailed;
        host.Refresh("Incomplete results", 0);
        next = new WindowsProcessSource(new FixtureReader()).CaptureDetailed;
        host.Refresh("No running applications found.", 0);

        var retry = new FixtureReader(new Fixture(21, Path: Tray)) { FailSnapshot = true };
        Exception? failure = null;
        next = new WindowsProcessSource(retry, path => failure is null ? Resolve(path) : throw failure).CaptureDetailed;
        host.Refresh("Could not check", 0);
        retry.FailSnapshot = false;
        failure = new OperationCanceledException();
        host.Refresh("Could not check", 0);
        failure = new InvalidOperationException("Private details");
        host.Refresh("Could not check", 0);
        failure = new UnauthorizedAccessException();
        host.Refresh("Incomplete results", 1);
        Check(host.Rows.Single() is { Decision: Review, Reason: Unknown }, "Lost or invented metadata.");
        failure = null;
        host.Refresh("Select an application", 1);
        Check(host.Rows.Single() == Matrix[4].Row && retry.Samples == 5 && retry.Handles == 0, "Retry failed.");
        Console.WriteLine("PASS T02 scope, stale parent, partial, empty, failure, cancellation, retry and 8 overlaps.");
    }

    private static void CheckIdentity()
    {
        FixtureReader Create(int id, bool stale)
        {
            Fixture[] items =
            [
                new(id, Path: Tray, Window: WindowState.Visible),
                new(id + 1, Path: @"c:/tools/tray.exe", Window: WindowState.Hidden),
                new(id + 2, Path: Tray, Window: WindowState.NeverVisible),
                new(id + 3, Path: North), new(id + 4, Path: South)
            ];
            return new FixtureReader(stale ? [.. items, new(id + 5, Path: Browser)] : items);
        }

        var first = Create(30, true);
        var second = Create(40, false);
        var source = new WindowsProcessSource(first, Resolve);
        using var host = new PreviewHost(() => source.CaptureDetailed());
        host.Refresh("Select an application", 4);
        host.Select(3, Direct);
        var expected = new[] { Matrix[2].Row, Matrix[3].Row, Matrix[4].Row with { InstanceCount = 3 } };
        Check(host.Rows.Take(3).SequenceEqual(expected) && host.Rows[3].PathHint == Browser, "First grouping.");
        source = new WindowsProcessSource(second, Resolve);
        host.Refresh("Select an application", 3);
        host.Counts(2, 1, 0);
        Check(host.Rows.SequenceEqual(expected) && first.Samples == 1 && second.Samples == 1, "Second grouping.");
        host.Select(1, Unknown);
        Console.WriteLine("PASS T03 three visibility cases, two equal names, two samples, stale group removed.");
    }

    private static void CheckReasons()
    {
        var reader = ReferenceReader();
        var source = new WindowsProcessSource(reader);
        using var host = new PreviewHost(source.CaptureDetailed);
        host.Refresh("Incomplete results", 8);
        host.Counts(0, 8, 0);
        Check(host.Rows.Count(row => row.Reason == Unknown) == 7, "Invented default evidence.");

        var entry = new ObservedProcess(new(50, Tray, null), false, true, null, null, false);
        var incomplete = entry with { IsSharedHost = null };
        Check(DiscoveryMapping.ToFacts(incomplete) is { IsSharedHost: null, Role: VerifiedRole.Unknown } &&
              DiscoveryMapping.ToFacts(entry with { HasDirectEntry = null }).HasDirectEntry is null,
            "Unknown signals must stay unknown.");
        CheckReview("Host status or elevation could not be verified.", incomplete);
        CheckReview("Host status or elevation could not be verified.", entry with { IsElevated = null });
        CheckReview("This application is running with elevated permissions.", entry with { IsElevated = true });
        CheckReview("Instances of this application have conflicting evidence.",
            entry, incomplete with { Observation = new(51, Tray, null) });
        CheckReview("The path is not a supported local executable path.",
            entry with { Observation = new(52, @"C:\Tools\NUL.exe", null) });

        var helper = entry with { Observation = new(53, Tray, null), IsHelper = true };
        var roles = DiscoveryMapping.Present(new(CaptureStatus.Complete, [entry, helper]));
        Check(roles.Rows is [{ Decision: Eligible }, { Decision: Excluded }] &&
              roles.Rows[0].PathHint == roles.Rows[1].PathHint, "Same-binary helper was merged.");
        foreach (var role in new[] { VerifiedRole.Service, VerifiedRole.Installer, VerifiedRole.Updater })
        {
            var candidate = ApplicationClassifier.Classify([new(entry.Observation, true, role, false, false)]).Single();
            var row = DiscoveryMapping.ToRow(candidate);
            string reason = role == VerifiedRole.Service ? "This process runs as a service." : Maintenance;
            Check(row.Decision == Excluded && row.Reason == reason, "Incorrect verified exclusion.");
        }
        Console.WriteLine("PASS T04 all 12 reason codes, 8 default reviews, verified roles and unknown signals.");

        static void CheckReview(string reason, params ObservedProcess[] observations)
        {
            var row = DiscoveryMapping.Present(new(CaptureStatus.Complete, observations)).Rows.Single();
            Check(row.Decision == Review && row.Reason == reason, "Incorrect review reason.");
        }
    }

    private static void CheckLayout()
    {
        using var host = new PreviewHost(() => throw new InvalidOperationException());
        host.CheckLongReason();
    }
}
