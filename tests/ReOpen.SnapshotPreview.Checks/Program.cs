using System.IO;
using System.Windows.Threading;
using ReOpen.App.History;
using ReOpen.App.Recording;
using ReOpen.Core.Recovery;
using ReOpen.Windows.Discovery;
using ReOpen.Windows.SnapshotStorage;

namespace ReOpen.SnapshotPreview.Checks;

internal static partial class Program
{
    private const string Tray = @"C:\Fixture\Tray.exe";
    private const string North = @"C:\North\Tool.exe";
    private const string South = @"C:\South\Tool.exe";
    private static ObservedProcess Row(int id, string? path, bool helper = false) =>
        new(new(id, path, null), false, null, helper, false, false);

    private static readonly ProcessCapture Reference = new(CaptureStatus.Complete,
    [
        Row(1, Tray), Row(2, Tray), Row(3, North), Row(4, South),
        Row(5, @"C:\Fixture\Helper.exe", true), Row(6, null)
    ]);
    private static readonly ProcessCapture Current = new(CaptureStatus.Complete, [Row(8, Tray.ToLowerInvariant())]);
    private static TargetAssessment Verified(string key) => new(key, TargetState.Current, key, false, false, true);

    [STAThread]
    private static int Main()
    {
        SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext());
        try
        {
            CompareAfterRestart();
            DegradedEvidence();
            Invalidation();
            ConcurrentReplacement();
            TrayPair();
            return 0;
        }
        catch (CheckFailure failure)
        {
            Console.Error.WriteLine($"FAIL {failure.Message}");
            return 1;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine($"FAIL {error.GetType().Name}");
            return 1;
        }
    }

    private sealed class CheckFailure(string message) : Exception(message);
    private static void Check(bool passed, string message)
    {
        if (!passed) throw new CheckFailure(message);
    }

    private static void Counts(Host host, int present, int missing, int review, int unavailable)
    {
        var lines = host.Lines;
        int Count(ComparisonStatus value) => lines.Count(line => line.Decision == value);
        Check(lines.Length == present + missing + review + unavailable &&
            lines.Select(line => line.Result.Identity).Distinct().Count() == lines.Length &&
            Count(ComparisonStatus.Running) == present && Count(ComparisonStatus.Missing) == missing &&
            Count(ComparisonStatus.Review) == review && Count(ComparisonStatus.Unavailable) == unavailable &&
            lines.Count(line => line.Result.WouldReopen) == missing &&
            host.Summary.StartsWith($"{present} running  ·  {missing} missing  ·  {review} review  ·  {unavailable} unavailable"),
            "Unexpected comparison counts");
    }

    private static void CompareAfterRestart()
    {
        using var desktop = new Desktop();
        var time = desktop.Clock.Local;
        using (var seed = desktop.Open())
        {
            Check(!seed.CanCompare && desktop.Builds == 0, "Startup sampled");
            seed.Click("Save");
            var list = (HistoryGeneration)seed.Lists.SelectedItem;
            Check(list.Summary.Contains("3 saved  ·  2 omitted") &&
                list.Rows.Count(row => row.Decision == HistoryDecision.Review) == 2 &&
                list.Rows.Single(row => row.Decision == HistoryDecision.Eligible).PathHint == South,
                "Reference projection");
        }
        var original = File.ReadAllBytes(desktop.Active);
        desktop.Clock.Now = desktop.Clock.Now.AddHours(1);
        desktop.Scan = Current;
        desktop.Proof = key => key == North.ToUpperInvariant() ? Verified(key) : new(key, TargetState.Unknown);
        using var host = desktop.Open();
        Check(host.CanCompare && desktop.Builds == 1 && host.Lists.Text.Contains(time), "Reopened selection");
        host.Click("Compare");
        Counts(host, 1, 1, 1, 0);
        Check(desktop.Assessments == 2 && host.Summary.Contains(desktop.Clock.Local) &&
            host.Lines.Single(line => line.Result.WouldReopen).PathHint == North &&
            host.Lines.Single(line => line.PathHint == South).Reason.Contains("shortcut alone") &&
            host.Lines.Count(line => line.Label == "Tool.exe") == 2, "Proof, time or identity join");
        Console.WriteLine("PASS T01 6 instances, 5 groups, 2 omitted, 3 saved, 1 present, 1 missing (simulation), 1 review, 0 unavailable");
        host.Measure();
        Check(host.Summary.Contains("2 absent"), "Absence count lost");
        host.Click("SavedRows");
        Check(host.Summary == "" && host.Apps.Items[0] is HistoryRow && desktop.Builds == 2,
            "Returning to saved rows sampled or retained results");
        desktop.Shortcut = null;
        desktop.Proof = key => new(key, key == North.ToUpperInvariant() ? TargetState.Missing : TargetState.Unknown);
        host.Click("Compare");
        Counts(host, 1, 0, 1, 1);
        Check(!host.Lines.Any(line => line.Reason.Contains("shortcut")) && desktop.Builds == 3 &&
            original.SequenceEqual(File.ReadAllBytes(desktop.Active)), "Stale shortcut or data changed");
        desktop.Proof = key => new(key, TargetState.Stale);
        host.Click("Compare");
        Counts(host, 1, 0, 2, 0);
        Check(host.Lines.Count(line => line.Reason.Contains("expired")) == 2, "Stale target reason");
        desktop.Scan = new(CaptureStatus.Complete, [Row(7, Tray), Row(8, North)]);
        desktop.Proof = Verified;
        host.Click("Compare");
        Counts(host, 2, 1, 0, 0);
        Check(host.Lines.Single(line => line.Result.WouldReopen).PathHint == South, "Reappeared target");
        host.Click("Refresh");
        Check(host.Summary == "" && desktop.Builds == 6, "Applications refresh kept stale comparison");
        Console.WriteLine("PASS T02 removed target and shortcut, 3 saved, 1 present, 0 missing, 1 review, 1 unavailable");
    }

    private static void DegradedEvidence()
    {
        using var desktop = new Desktop();
        using (var seed = desktop.Open()) seed.Click("Save");
        desktop.Scan = Current;
        desktop.Catalog = CaptureStatus.Failed;
        using (var denied = desktop.Open())
        {
            denied.Click("Compare");
            Counts(denied, 1, 0, 2, 0);
            Check(denied.Summary.Contains("Shortcuts unavailable"), "Missing catalog warning");
        }
        desktop.Proof = Verified;
        desktop.Catalog = CaptureStatus.Partial;
        using var host = desktop.Open();
        foreach (var (scan, presence) in new[]
        {
            (Current with { Status = CaptureStatus.Partial }, Presence.IncompleteCapture),
            (Current with { Rows = [Row(9, Tray), Row(10, null)] }, Presence.UnknownIdentity),
            (new ProcessCapture(CaptureStatus.Failed, []), Presence.FailedCapture)
        })
        {
            desktop.Scan = scan;
            host.Click("Compare");
            var failed = scan.Status == CaptureStatus.Failed;
            Counts(host, failed ? 0 : 1, 0, failed ? 3 : 2, 0);
            Check(host.Summary.Contains("Partial shortcut catalog") && desktop.Assessments == 0 &&
                host.Lines.Where(line => line.Decision == ComparisonStatus.Review)
                    .All(line => line.Result.Presence == presence), "Degraded scan inferred absence");
        }

        desktop.Scan = Current;
        desktop.Proof = key => key == North.ToUpperInvariant()
            ? Verified(South.ToUpperInvariant()) : throw new UnauthorizedAccessException();
        host.Click("Compare");
        Counts(host, 1, 0, 2, 0);
        Check(host.Lines.Single(line => line.PathHint == North).Result.Target == TargetReason.Conflicting,
            "Misbound proof");
        desktop.Scan = Reference with { Status = CaptureStatus.Partial };
        host.Click("Save");
        host.Lists.SelectedIndex = 1;
        desktop.Scan = Current;
        desktop.Proof = Verified;
        host.Click("Compare");
        Counts(host, 1, 0, 2, 0);
        Check(host.Lines.Count(line => line.Result.Presence == Presence.IncompleteHistory) == 2,
            "Partial history inferred absence");
        Console.WriteLine("PASS T02 denied and partial catalogs, incomplete history, partial, unknown and failed scans, misbound and denied assessments");
    }

    private static void Invalidation()
    {
        using var desktop = new Desktop { Proof = Verified };
        using var host = desktop.Open();
        host.Click("Save");
        desktop.Scan = Current;
        host.Click("Save");
        host.Lists.SelectedIndex = 0;
        host.Click("Compare");
        Counts(host, 1, 0, 0, 0);
        host.Lists.SelectedIndex = 1;
        Check(host.Summary == "" && host.Apps.Items.Count == 3, "Stale rows on selection");
        foreach (var back in new[] { false, true })
        {
            using var gate = new ManualResetEventSlim();
            desktop.BeforeCapture = () => Check(gate.Wait(TimeSpan.FromSeconds(5)), "Worker timeout");
            var count = desktop.Captures;
            host.Click("Compare", false);
            host.Click("Compare", false);
            var index = host.Lists.SelectedIndex;
            host.Lists.SelectedIndex = 1 - index;
            if (back) host.Lists.SelectedIndex = index;
            gate.Set();
            host.Wait();
            Check(host.Status.Contains("Selection changed") && host.Summary == "" && host.CanCompare &&
                desktop.Captures == count + 1 && host.Apps.Items[0] is HistoryRow, "Selection race");
        }

        desktop.BeforeCapture = () => throw new IOException();
        host.Click("Compare");
        Check(host.Status.Contains("failed") && host.Summary == "" && host.CanCompare,
            "Capture fault retained results");
        desktop.BeforeCapture = () => File.WriteAllBytes(desktop.Active, [0]);
        host.Click("Compare");
        Check(host.Status.Contains("Local backup") && host.Summary == "" && host.Apps.Items.Count == 3,
            "Did not discard comparison on backup fallback");
        desktop.BeforeCapture = null;
        host.Click("Compare");
        Counts(host, 1, 2, 0, 0);
        host.Measure();
        File.WriteAllBytes(Path.Combine(Path.GetDirectoryName(desktop.Active)!, "history.bak"), [0]);
        host.Click("Compare");
        Check(!host.CanCompare && host.Apps.Items.Count == 0 && host.Summary == "" &&
            host.Status.Contains("damaged"), "Corrupt history retained results");
        Console.WriteLine("PASS T02 selection change, return to original, duplicate request, backup fallback and corrupt history");
    }

    private static void ConcurrentReplacement()
    {
        using var desktop = new Desktop();
        using var host = desktop.Open();
        host.Click("Save");
        host.Click("Record");
        Check(host.Recording, "Recording did not start");
        var before = desktop.Files.Read();
        desktop.BeforeCapture = () =>
            Check(desktop.Files.Commit(before.Bytes!, before.Revision!) == SnapshotStatus.Committed,
                "Concurrent fixture failed");
        host.Click("Compare");
        Check(host.Summary == "" && !host.Recording && host.Status.Contains("History changed") &&
            host.Apps.Items.Count == 3, "Concurrent revision accepted");
        Console.WriteLine("PASS T02 same generation replaced, comparison discarded and recording stopped");
    }

    private static void TrayPair()
    {
        using var desktop = new Desktop
        {
            Scan = new(CaptureStatus.Complete, [Row(1, Tray), Row(2, @"C:\Fixture\Second.exe")]),
            Shortcut = null
        };
        using (var first = desktop.Open()) first.Click("Save");
        desktop.Scan = Current;
        using var second = desktop.Open();
        Check(second.Apps.Items.Count == 2 && second.Apps.Items.Cast<HistoryRow>().All(row =>
            row.Decision == HistoryDecision.Review) && desktop.Captures == 1, "Lost tray pair");
        second.Click("Compare");
        Counts(second, 1, 0, 1, 0);
        Check(second.Lines.Single(line => line.Decision == ComparisonStatus.Review).Result.Presence == Presence.Absent,
            "Unverified absence lost");
        Console.WriteLine("PASS T04 2 saved review-only tray tools after restart, 1 present, 0 simulated missing, 1 review, 0 unavailable");
    }
}
