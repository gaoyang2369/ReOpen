using System.Runtime.InteropServices;
using System.Security.Principal;
using ReOpen.Core.Discovery;
using ReOpen.Windows.Discovery;

CheckScope();
CheckRaces();
CheckSignals();
CheckProjection();
CheckResolverFailures();

static void Require(bool condition, string check)
{
    if (!condition)
        throw new InvalidOperationException(check);
}

static void CheckScope()
{
    var interactive = new SecurityIdentifier(WellKnownSidType.InteractiveSid, null);
    var service = new SecurityIdentifier(WellKnownSidType.ServiceSid, null);
    var namedService = new SecurityIdentifier("S-1-5-80-1-2-3-4-5");
    Require(TokenFacts.FromGroups("current", 7, [interactive], false).IsInteractiveUser &&
        !TokenFacts.FromGroups("current", 7, [interactive, service], false).IsInteractiveUser &&
        !TokenFacts.FromGroups("current", 7, [namedService, interactive], false).IsInteractiveUser &&
        !TokenFacts.FromGroups("current", 7, [], false).IsInteractiveUser, "T01 token groups");

    var reader = new FixtureReader(
        new(10), new(11, Owner: "other"), new(12, Session: 8), new(13, Session: 0),
        new(1), new(14, Service: true), new(15, Owner: null), new(16, TokenSession: 8),
        new(17, Interactive: false), new(18, DenyToken: true), new(19, Session: null));
    var sample = new WindowsProcessSource(reader).CaptureDetailed();
    Require(sample.Status == CaptureStatus.Partial && sample.Rows is [{ Observation.ProcessId: 10 }],
        "T01 scope");
    Require(reader.PathReads.SequenceEqual([10]) && reader.Opened.SequenceEqual([1, 10, 11, 14, 15, 16, 17, 18])
        && reader.Handles == 0, "T01 prefilter and token check before path");

    Fixture[] invalidCallers = [new(1, Owner: null), new(1, Session: 0), new(1, Service: true),
        new(1, Interactive: false), new(1, DenyToken: true)];
    foreach (var caller in invalidCallers)
    {
        var invalid = new FixtureReader(new Fixture(10)) { Caller = caller };
        Require(new WindowsProcessSource(invalid).CaptureDetailed() is { Status: CaptureStatus.Failed, Rows.Count: 0 }
            && invalid.Samples == 0 && invalid.Handles == 0, "T01 invalid caller");
    }
    Console.WriteLine("PASS T01 scope: 1/11 retained, 5/5 invalid callers blocked.");
}

static void CheckRaces()
{
    var reader = new FixtureReader(
        new(20, Vanished: true), new(21, Parent: 22, Created: 30), new(22, Created: 40),
        new(23, DenyPath: true, Parent: 20), new(24, Exited: true), new(25, Created: 101),
        new(26, Parent: 27, Created: 60), new(27, Created: 50), new(28, Parent: 27, Created: 50));
    var sample = new WindowsProcessSource(reader).CaptureDetailed();
    Require(sample.Status == CaptureStatus.Partial && reader.Handles == 0, "T02 partial and disposed");
    const string path = @"C:\Fixture\Tool.exe";
    ProcessObservation[] expected = [
        new(21, path, null), new(22, path, null), new(23, null, null),
        new(26, path, 27), new(27, path, null), new(28, path, null)
    ];
    Require(sample.Rows.Select(row => row.Observation).SequenceEqual(expected), "T02 rows and parent timing");

    var empty = new WindowsProcessSource(new FixtureReader(new Fixture(30, Owner: "other")));
    Require(empty.CaptureDetailed() is { Status: CaptureStatus.Complete, Rows.Count: 0 }, "T02 empty");
    var unknown = new WindowsProcessSource(new FixtureReader(new Fixture(31, Owner: null)));
    Require(unknown.CaptureDetailed() is { Status: CaptureStatus.Partial, Rows.Count: 0 }, "T02 partial empty");
    var retry = new FixtureReader(new Fixture(32)) { FailSnapshot = true };
    var source = new WindowsProcessSource(retry);
    Require(source.CaptureDetailed() is { Status: CaptureStatus.Failed, Rows.Count: 0 } && retry.Handles == 0,
        "T02 failed");
    retry.FailSnapshot = false;
    Require(source.CaptureDetailed() is { Status: CaptureStatus.Complete, Rows.Count: 1 }, "T02 retry");
    Console.WriteLine("PASS T02 races: 6/9 retained, 1 parent, 1 null path. Empty, partial, failed and retry passed.");
}

static void CheckSignals()
{
    var visible = new Fixture(40, Window: WindowState.Visible);
    var hidden = visible with { Window = WindowState.Hidden };
    var never = new Fixture(41, Path: @"C:\Fixture\Other.exe", Elevated: true);
    var reader = new FixtureReader(visible);
    var first = new WindowsProcessSource(reader, Match).CaptureDetailed();
    var second = new WindowsProcessSource(new FixtureReader(hidden, never), Match).CaptureDetailed();
    Require(first.Status == CaptureStatus.Complete && first.Rows.Count == 1 &&
        second.Status == CaptureStatus.Complete && second.Rows.Count == 2 && first.Rows[0] == second.Rows[0],
        "T03 visibility independent");
    Require(second.Rows[0] is { HasDirectEntry: true, IsElevated: false } &&
        second.Rows[1] is { Observation.ProcessId: 41, HasDirectEntry: null, IsElevated: true },
        "T03 matching and missing entry");

    var conflict = new WindowsProcessSource(new FixtureReader(never), _ => new(visible.Path, true, true));
    Require(conflict.CaptureDetailed().Rows.Single() is { HasDirectEntry: null, IsHelper: null },
        "T03 mismatched target");
    var roles = new WindowsProcessSource(new FixtureReader(hidden), path =>
        new(path, IsHelper: true, IsInstallerOrUpdater: true, IsSharedHost: true));
    Require(roles.CaptureDetailed().Rows.Single() is
        { HasDirectEntry: null, IsHelper: true, IsInstallerOrUpdater: true, IsSharedHost: true }, "T03 roles");
    var missing = new WindowsProcessSource(new FixtureReader(never with { Elevated = null }));
    Require(missing.CaptureDetailed() is { Status: CaptureStatus.Partial, Rows: [
        { IsElevated: null, HasDirectEntry: null, IsHelper: null, IsInstallerOrUpdater: null, IsSharedHost: null }] },
        "T03 unknown signals");
    Console.WriteLine("PASS T03 visibility: 3/3 retained. Matching, missing, conflicting and role evidence passed.");

    ImageEvidence? Match(string path) => path == visible.Path ? new(path.ToUpperInvariant(), true) : null;
}

static void CheckProjection()
{
    Require(Marshal.SizeOf<NativeMethods.ProcessEntry>() == (IntPtr.Size == 8 ? 568 : 556) &&
        Marshal.OffsetOf<NativeMethods.ProcessEntry>(nameof(NativeMethods.ProcessEntry.ParentId)) ==
            (IntPtr.Size == 8 ? 32 : 24), "T04 PROCESSENTRY32W layout");

    var reader = new FixtureReader(new(50), new(51, Parent: 50, Created: 20), new(52, DenyPath: true));
    int resolutions = 0;
    var source = new WindowsProcessSource(reader, path =>
    {
        resolutions++;
        return new(path, true);
    });
    IProcessSource ordinary = source;
    var rows = ordinary.Capture();
    Require(reader.Samples == 1 && resolutions == 2 && reader.Handles == 0, "T04 ordinary sampling");
    var detailed = source.CaptureDetailed();
    Require(rows.Count == 3 && detailed.Status == CaptureStatus.Partial &&
        rows.SequenceEqual(detailed.Rows.Select(row => row.Observation)) && detailed.Rows[2].HasDirectEntry is null,
        "T04 same rows");
    Require(reader.Samples == 2 && resolutions == 4 && reader.Handles == 0 &&
        reader.Opened.SequenceEqual([1, 50, 51, 52, 1, 50, 51, 52]), "T04 single pass");
    Console.WriteLine("PASS T04 projection: 3/3 identical, 2 samples for 2 calls, 0 open handles.");
}

static void CheckResolverFailures()
{
    var first = new Fixture(60, Elevated: true, Parent: 61, Created: 20);
    var sibling = new Fixture(61, Path: @"C:\Fixture\Sibling.exe");
    var verified = new ObservedProcess(new(first.Id, first.Path, sibling.Id), true, null, null, null, null);
    var healthy = new ObservedProcess(new(sibling.Id, sibling.Path, null), false, true, null, null, false);

    Exception[] recoverable = [new COMException(), new IOException(), new InvalidDataException()];
    foreach (var error in recoverable)
    {
        var reader = new FixtureReader(first, sibling);
        bool fail = true;
        int calls = 0;
        var source = new WindowsProcessSource(reader, path =>
        {
            calls++;
            if (fail && path == first.Path)
                throw error;
            return new(path, HasDirectEntry: true, IsSharedHost: false);
        });

        var partial = source.CaptureDetailed();
        Require(partial.Status == CaptureStatus.Partial && partial.Rows.SequenceEqual([verified, healthy]),
            "T02/T03 preserve verified facts and sibling, clear failed hints");
        Require(reader.Samples == 1 && calls == 2 && reader.Handles == 0, "T04 partial sample");

        var projected = source.Capture();
        Require(projected.SequenceEqual(partial.Rows.Select(row => row.Observation)) &&
            reader.Samples == 2 && calls == 4 && reader.Handles == 0, "T04 partial projection");

        fail = false;
        var retry = source.CaptureDetailed();
        var restored = verified with { HasDirectEntry = true, IsSharedHost = false };
        Require(retry.Status == CaptureStatus.Complete && retry.Rows.SequenceEqual([restored, healthy]) &&
            reader.Samples == 3 && calls == 6 && reader.Handles == 0, "T02/T04 fresh resolver retry");
    }

    Exception[] propagate = [new ArgumentException(), new OperationCanceledException(), new InvalidOperationException()];
    foreach (var error in propagate)
    {
        var reader = new FixtureReader(first, sibling);
        var source = new WindowsProcessSource(reader, _ => throw error);
        try
        {
            source.CaptureDetailed();
            throw new InvalidOperationException("T03 resolver error was suppressed");
        }
        catch (Exception caught) when (ReferenceEquals(caught, error))
        {
            Require(reader.Samples == 1 && reader.Handles == 0 && reader.PathReads.SequenceEqual([first.Id]),
                "T04 stop and dispose on propagation");
        }
    }
    Console.WriteLine("PASS T02-T04 resolver: 3 partial pairs, 3 complete retries, 3 propagated errors, 0 open handles.");
}
