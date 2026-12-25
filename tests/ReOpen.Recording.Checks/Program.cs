using System.IO;
using System.Windows;
using System.Windows.Threading;
using ReOpen.App.History;
using ReOpen.App.Recording;
using ReOpen.Core.Snapshots;
using ReOpen.Windows.Discovery;
using ReOpen.Windows.SnapshotStorage;

namespace ReOpen.Recording.Checks;

internal static partial class Program
{
    private static ObservedProcess Row(int id, string? path, bool direct = false, bool helper = false) =>
        new(new(id, path, null), false, direct, helper, false, false);

    private static readonly ProcessCapture Full = new(CaptureStatus.Complete,
    [
        Row(1, @"C:\Tools\Tray.exe"), Row(2, @"C:\Tools\Tray.exe"),
        Row(3, @"C:\North\Tool.exe"), Row(4, @"C:\South\Tool.exe", direct: true),
        Row(5, @"C:\Tools\Helper.exe", helper: true), Row(6, null)
    ]);
    private static readonly ProcessCapture Partial = Full with { Status = CaptureStatus.Partial };
    private static readonly ProcessCapture Empty = new(CaptureStatus.Complete, []);
    private static readonly byte[] Future = """{"version":9999999999999}"""u8.ToArray();
    private static readonly byte[] Blank = SnapshotCodec.Encode(SnapshotHistory.Empty);

    private static void Check(bool ok, string message)
    {
        if (!ok) throw new CheckFailure(message);
    }

    private sealed class CheckFailure(string message) : Exception(message);

    [STAThread]
    private static int Main()
    {
        SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext());
        try
        {
            Loading();
            Schedule();
            Restart();
            Clear();
            EmptyBackup();
            EmptyClearGuards();
            return 0;
        }
        catch (CheckFailure error)
        {
            Console.Error.WriteLine($"FAIL {error.Message}");
            return 1;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine($"FAIL {error.GetType().Name}");
            return 1;
        }
    }

    private static void Loading()
    {
        Check(HistoryFiles.Validate(Blank) == SnapshotValidation.Valid &&
              HistoryFiles.Validate([0]) == SnapshotValidation.Corrupt &&
              HistoryFiles.Validate(Future) == SnapshotValidation.Unsupported, "Validator mapping");
        using var f = new Fixture();
        using (var host = f.Open())
        {
            Check(host.Off && host.Status.Contains("No snapshots") && f.Last.Status == SnapshotStatus.Missing,
                "Missing history");
            host.Click("Save");
        }
        using var gate = new ManualResetEventSlim();
        f.BeforeRead = () => gate.Wait(TimeSpan.FromSeconds(5));
        using (var host = f.Open(false))
        {
            Until(() => f.Reads == 3);
            f.Clock.Advance(120);
            host.Click("Record", false);
            host.Click("Save", false);
            host.Click("Refresh", false);
            Check(host.Window.Busy && host.Status.Contains("Loading") && !host.Button("Save").IsEnabled &&
                  !host.Button("Refresh").IsEnabled && f.Captures == 1 && f.Attempts == 1, "Startup gate");
            gate.Set();
            host.Wait();
            Check(host.Off && host.Lists.Items.Count == 1 && f.Captures == 1, "Startup selection");
        }
        f.BeforeRead = null;
        File.WriteAllBytes(f.Active, Blank);
        using (var host = f.Open())
            Check(host.Status.Contains("empty history file") && host.Button("Save").IsEnabled, "Valid empty");
        using (File.Open(f.Active, FileMode.Open, FileAccess.Read, FileShare.None))
        using (var host = f.Open())
        {
            Check(host.Status.Contains("Cannot access") && !host.Button("Save").IsEnabled &&
                  host.Button("Discard").Visibility == Visibility.Collapsed, "Inaccessible history");
            host.Click("Discard");
        }
        foreach (var slot in new[] { f.Active, f.Backup })
        {
            var other = slot == f.Active ? f.Backup : f.Active;
            File.WriteAllBytes(other, Blank);
            File.WriteAllBytes(slot, Future);
            using var host = f.Open();
            Check(host.Status.Contains("Unsupported") && !host.Button("Save").IsEnabled &&
                  !host.Button("Clear").IsEnabled && host.Button("Discard").Visibility == Visibility.Collapsed,
                "Future slot");
            foreach (var action in new[] { "Record", "Save", "Clear", "Confirm", "Discard", "Retry" })
                host.Click(action);
            Check(host.Off && f.Prompts == 0 && f.Clears == 0 && f.Attempts == 1 &&
                  File.ReadAllBytes(slot).SequenceEqual(Future) && File.ReadAllBytes(other).SequenceEqual(Blank),
                "Future preservation");
        }
        File.WriteAllBytes(f.Active, [0]);
        File.WriteAllBytes(f.Backup, Blank);
        using (var host = f.Open())
        {
            host.Click("Record");
            f.Clock.Advance(120);
            Check(host.Off && host.Status.Contains("Local backup") && f.Attempts == 1, "Silent repair");
        }
        File.WriteAllBytes(f.Backup, [1]);
        using (var host = f.Open())
            Check(host.Status.Contains("damaged") && !host.Button("Clear").IsEnabled, "Damage");
        gate.Reset();
        var reads = f.Reads;
        f.BeforeRead = () => gate.Wait(TimeSpan.FromSeconds(5));
        var late = f.Open(false);
        Until(() => f.Reads > reads);
        var loading = late.Status;
        late.Dispose();
        gate.Set();
        late.Wait();
        Check(late.Status == loading && late.Button("Discard").Visibility == Visibility.Collapsed,
            "Read completed after close");
        Console.WriteLine("PASS T01 three verdicts, blocked read, seven states, two future slots, one seed write.");
    }

    private static void Schedule()
    {
        using var f = new Fixture();
        using (var host = f.Open())
        {
            host.Click("Refresh");
            Check(f.Captures == 1 && f.Attempts == 0 && host.Preview.Items.Count == 5, "Read-only refresh");
            f.Next = () => Partial;
            host.Click("Save");
            Check(f.Captures == 2 && f.History.Partial != null && host.Button("Clear").IsEnabled &&
                  host.Button("ClearEmpty").Visibility == Visibility.Collapsed, "Fresh save");
            host.Click("Record");
            f.Clock.Advance(59);
            Check(f.Captures == 2, "Early tick");
            foreach (var seconds in new[] { 1, 60 })
            {
                f.Clock.Advance(seconds);
                host.Wait();
                Check(host.Status.Contains("Incomplete capture skipped") && f.Writes == 1 &&
                      host.Button("Save").IsEnabled, "Repeated partial");
            }
            Check(f.Captures == 4, "Tick cadence");
            using var gate = new ManualResetEventSlim();
            f.Next = () => { gate.Wait(TimeSpan.FromSeconds(5)); return Full; };
            f.Clock.Advance(60);
            Until(() => f.Captures == 5);
            f.Clock.Advance(120);
            host.Click("Refresh", false);
            host.Click("Save", false);
            host.Click("Record", false);
            gate.Set();
            host.Wait();
            f.Clock.Advance(120);
            Check(host.Off && f.Captures == 5 && f.Attempts == 1, "Overlap and stop");
            f.Next = () => throw new OperationCanceledException();
            host.Click("Save");
            Check(f.Attempts == 1 && host.Button("Save").IsEnabled, "Cancelled sample");
            f.Next = () => Full;
            f.BeforeCommit = () => throw new IOException();
            var reads = f.Reads;
            host.Click("Save");
            Check(host.Status.Contains("update failed") && f.Reads == reads + 1 && f.Writes == 1,
                "Failed write and reload");
            gate.Reset();
            f.BeforeCommit = () => gate.Wait(TimeSpan.FromSeconds(5));
            host.Click("Record");
            f.Clock.Advance(60);
            Until(() => f.Attempts == 3);
            f.Clock.Advance(60);
            host.Click("Save", false);
            host.Click("Refresh", false);
            gate.Set();
            host.Wait();
            f.Clock.Advance(60);
            host.Wait();
            Check(f.Writes == 2 && f.Attempts == 3 && f.Captures == 9 && f.Enumerations == 7 &&
                  host.Status.Contains("No changes") && f.History.Latest?.CapturedUtc == f.Clock.GetUtcNow()
                      .AddSeconds(-120), "Serialized retry and duplicate suppression");
        }
        using var release = new ManualResetEventSlim();
        f.Next = () => { release.Wait(TimeSpan.FromSeconds(5)); return Partial; };
        var late = f.Open();
        Check(late.Off, "Recording persisted");
        late.Click("Save", false);
        Until(() => f.Captures == 10);
        late.Dispose();
        var status = late.Status;
        release.Set();
        late.Wait();
        f.Clock.Advance(180);
        Check(late.Status == status && late.Preview.Items.Count == 0 && f.Captures == 10 && f.Attempts == 3,
            "Late result");
        Console.WriteLine($"PASS T02 {f.Captures} captures, {f.Enumerations} grouped, {f.Writes}/{f.Attempts} writes.");
    }

    private static void Restart()
    {
        using var f = new Fixture();
        using (var a = f.Open())
        {
            a.Click("Save");
            Check(f.History.Latest is { Entries.Length: 3, OmittedCount: 2 } &&
                  a.Preview.Items.Count == 5, "Shared fixture");
        }
        var first = f.History.Latest!;
        using (var b = f.Open())
        {
            var list = (HistoryGeneration)b.Lists.SelectedItem;
            Check(list.Rows.Count(r => r.Decision == HistoryDecision.Review) == 2 &&
                  list.Rows.Count(r => r.Decision == HistoryDecision.Eligible) == 1 &&
                  list.Rows.Select(r => r.PathHint).Distinct().Count() == 3 && f.Captures == 1,
                "Review retention");
            b.Click("Record");
            f.Next = () => Empty;
            f.Clock.Advance(60);
            b.Wait();
            b.Click("Record");
            b.Click("Save");
            f.Consent = true;
            foreach (var sample in new[] { Empty with { Status = CaptureStatus.Failed },
                         Empty with { Status = CaptureStatus.Partial },
                         Full with { Rows = Full.Rows.Skip(4).ToArray() } })
            {
                f.Next = () => sample;
                b.Click("Save");
            }
            Check(f.Prompts == 1 && f.Attempts == 1, "Invalid empty save");
            f.Next = () => Partial;
            b.Click("Save");
            Check(f.History.ProtectedId == null && f.History.Latest!.Id == first.Id &&
                  f.History.Partial?.Entries.Length == 3 && b.Lists.Items.Count == 2, "Partial pin");
            f.Next = () => Full with { Rows = Full.Rows.Take(3).ToArray() };
            var revision = f.Last.Revision;
            using (File.Open(f.Active, FileMode.Open, FileAccess.Read, FileShare.Read))
                b.Click("Save");
            Check(f.Result == SnapshotStatus.Unavailable && revision != f.Last.Revision &&
                  f.History.ProtectedId == null && f.History.Latest!.Id == first.Id, "Interrupted publish");
        }
        Guid newest;
        using (var b = f.Open())
        {
            Check(f.Last.Source == SnapshotSource.Active && f.History.Latest!.Id == first.Id &&
                  f.History.Partial != null, "Reopen following interruption");
            var revision = f.Last.Revision;
            File.WriteAllBytes(f.Backup, Blank);
            b.Click("Record");
            f.Clock.Advance(60);
            b.Wait();
            Check(b.Off && f.Result == SnapshotStatus.Conflict && f.Expected == revision &&
                  f.History.ProtectedId == null && b.Status.Contains("changed"), "Stale save");
            var ids = new List<Guid>();
            for (int i = 0; i < 6; i++)
            {
                b.Click("Save");
                ids.Add(f.History.Latest!.Id);
                Check(f.History.ProtectedId == first.Id && f.History.Partial == null &&
                      f.History.Latest.Entries.Length == 2, "Rotation pin");
            }
            newest = ids[^1];
            Check(f.History.Complete.Select(g => g.Id).SequenceEqual(ids.Skip(1).Reverse().Append(first.Id)) &&
                  f.History.Complete.Take(5).Select(g => g.RunId).Distinct().Count() == 1 &&
                  f.History.Latest!.RunId != first.RunId, "Five plus pin");
            b.Lists.SelectedIndex = 5;
            Check(b.View.SelectedKey == first.Id.ToString("N") &&
                  b.Lists.SelectedItem is HistoryGeneration { Kind: GenerationKind.Protected, Rows.Count: 3 },
                "Protected selection");
        }
        using (var c = f.Open())
        {
            f.Next = () => Partial;
            c.Click("Save");
            Check(f.History.ProtectedId == first.Id && f.History.Complete.Length == 6 &&
                  f.History.Partial != null, "Partial rotated existing pin");
            f.Next = () => Empty;
            c.Click("Save");
            Check(f.Prompts == 2 && f.History.ProtectedId == newest && f.History.Partial == null &&
                  f.History.Latest is { Entries.Length: 0, OmittedCount: 0 }, "Confirmed empty");
        }
        using (var d = f.Open())
            Check(d.Lists.SelectedItem is HistoryGeneration { Kind: GenerationKind.Current, Rows.Count: 0 } &&
                  d.Button("Clear").IsEnabled && d.Button("ClearEmpty").Visibility == Visibility.Collapsed,
                "Reopened deliberate empty");
        File.Delete(f.Active);
        using (var recovery = f.Open())
        {
            Check(f.Last.Source == SnapshotSource.Backup && f.History.Latest!.Id == newest &&
                  recovery.Lists.Items.Count == 7 && !File.Exists(f.Active), "Recover lists");
            f.Next = () => Full;
            recovery.Click("Save");
            Check(f.Last.Source == SnapshotSource.Active && f.History.ProtectedId == newest, "Explicit repair");
        }
        Console.WriteLine($"PASS T03 {f.Writes}/{f.Attempts} writes, five plus pin, Active / Backup / Active.");
    }

    private static void Clear()
    {
        using var f = new Fixture();
        using (var host = f.Open())
        {
            host.Click("Save");
            host.Click("Save");
            host.Click("Clear");
            host.Click("Cancel");
            host.Click("Confirm");
            Check(f.Clears == 0, "Cancelled clear");
            host.Click("Record");
            host.Click("Clear");
            var old = f.Last.Revision;
            File.WriteAllBytes(f.Backup, Blank);
            host.Click("Confirm");
            host.Click("Confirm");
            Check(host.Off && f.Result == SnapshotStatus.Conflict && f.Expected == old &&
                  old != f.Last.Revision && f.Clears == 1 && f.Last.Source == SnapshotSource.Active,
                "Obsolete confirmation");
            old = f.Last.Revision;
            using (File.Open(f.Active, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                host.Click("Clear");
                host.Click("Confirm");
            }
            Check(f.Result == SnapshotStatus.Unavailable && old != f.Last.Revision &&
                  host.Status.Contains("failed"), "Failed clear reload");
            host.Click("Confirm");
            Check(f.Clears == 2, "Reused confirmation");
            host.Click("Save");
            Check(File.Exists(f.Backup), "Missing backup before clear");
            old = f.Last.Revision;
            host.Click("Clear");
            host.Click("Confirm");
            Check(f.Expected == old && f.Deleted == 1 && host.Lists.Items.Count == 0, "Confirmed clear");
        }
        CheckMissing(f);
        File.WriteAllBytes(f.Active, [0]);
        File.WriteAllBytes(f.Backup, [1]);
        f.Override = new(SnapshotStatus.Corrupt);
        using (var blocked = f.Open())
        {
            blocked.Click("Discard");
            Check(f.Prompts == 0 && blocked.Button("Discard").Visibility == Visibility.Collapsed,
                "Missing revision");
            f.Override = null;
            blocked.Click("Retry");
            Check(blocked.Button("Discard").Visibility == Visibility.Visible, "No damage recovery");
            blocked.Click("Discard");
            Check(f.Prompts == 1 && f.Clears == 3, "Declined recovery");
            f.Consent = true;
            var revision = f.Last.Revision;
            File.WriteAllBytes(f.Active, [2]);
            blocked.Click("Discard");
            Check(f.Result == SnapshotStatus.Conflict && f.Expected == revision &&
                  revision != f.Last.Revision && f.Deleted == 1, "Stale damage recovery");
            blocked.Click("Discard");
            Check(f.Prompts == 3 && f.Deleted == 2 &&
                  blocked.Button("Discard").Visibility == Visibility.Collapsed, "Confirmed damage recovery");
        }
        CheckMissing(f);
        Console.WriteLine($"PASS T04 {f.Writes}/{f.Attempts} writes, {f.Deleted}/{f.Clears} clears, two Missing reopens.");
    }

    private static void EmptyBackup()
    {
        using var f = new Fixture();
        using (var seed = f.Open()) seed.Click("Save");
        var files = new HistoryFiles(Path.GetDirectoryName(f.Active)!);
        var revision = files.Read().Revision!;
        Check(files.Commit(Blank, revision) == SnapshotStatus.Committed, "Zero-generation primary");
        var backup = File.ReadAllBytes(f.Backup);
        Check(SnapshotCodec.Decode(backup).History?.Latest?.Entries.Length == 3, "Populated backup");

        using (var host = f.Open())
        {
            Check(f.Last.Status == SnapshotStatus.Loaded && f.Last.Revision != null && host.Lists.Items.Count == 0 &&
                  !host.Button("Clear").IsEnabled && host.Button("Discard").Visibility == Visibility.Collapsed,
                "Loaded zero generations");
            Check(host.Button("ClearEmpty") is { Visibility: Visibility.Visible, IsEnabled: true },
                "No confirmed clear for retained backup");
            host.Click("ClearEmpty");
            Check(f.Prompts == 1 && f.Clears == 0 && File.ReadAllBytes(f.Active).SequenceEqual(Blank) &&
                  File.ReadAllBytes(f.Backup).SequenceEqual(backup), "Declined empty history clear");

            var displayed = f.Last.Revision;
            Check(files.Commit(Blank, displayed!) == SnapshotStatus.Committed, "Concurrent replacement");
            f.Consent = true;
            host.Click("ClearEmpty");
            Check(f.Prompts == 2 && f.Expected == displayed && f.Result == SnapshotStatus.Conflict &&
                  f.Last.Revision != displayed && f.Deleted == 0 && host.Status.Contains("changed"),
                "Stale empty history clear");
            displayed = f.Last.Revision;
            host.Click("ClearEmpty");
            Check(f.Prompts == 3 && f.Expected == displayed && f.Deleted == 1 &&
                  host.Button("ClearEmpty").Visibility == Visibility.Collapsed, "Renewed confirmation");
        }
        CheckMissing(f);

        // Clear the original pair with a populated backup, then a recovered empty history.
        File.WriteAllBytes(f.Active, Blank);
        File.WriteAllBytes(f.Backup, backup);
        using (var loaded = f.Open()) loaded.Click("ClearEmpty");
        CheckMissing(f);
        File.WriteAllBytes(f.Active, [0]);
        File.WriteAllBytes(f.Backup, Blank);
        using (var recovered = f.Open())
        {
            Check(f.Last.Status == SnapshotStatus.Recovered && recovered.Lists.Items.Count == 0 &&
                  recovered.Button("ClearEmpty").Visibility == Visibility.Visible &&
                  recovered.Button("Discard").Visibility == Visibility.Collapsed, "Recovered empty history");
            recovered.Click("ClearEmpty");
        }
        CheckMissing(f);
        Check(f.Captures == 1 && f.Attempts == 1 && f.Writes == 1 && f.Prompts == 5 &&
              f.Clears == 4 && f.Deleted == 3, "Unexpected capture, save or clear");
        Console.WriteLine("PASS T04 zero generations: one seed, no resampling, 3/4 clears, three Missing reopens.");
    }

    private static void EmptyClearGuards()
    {
        using var f = new Fixture { Consent = true };
        foreach (var status in new[] { SnapshotStatus.Missing, SnapshotStatus.Loaded, SnapshotStatus.Recovered,
                     SnapshotStatus.Unsupported, SnapshotStatus.Unavailable, SnapshotStatus.Corrupt })
        {
            f.Override = new(status, Bytes: Blank, Revision: status is SnapshotStatus.Loaded or
                SnapshotStatus.Recovered ? null : "fixture");
            using var host = f.Open();
            Check(host.Button("ClearEmpty").Visibility == Visibility.Collapsed, "Unexpected clear entry");
            host.Click("ClearEmpty");
        }
        Check(f.Clears == 0 && f.Prompts == 0, "Empty clear guard bypass");

        f.Override = null;
        f.Next = () => Empty;
        using (var saved = f.Open())
        {
            saved.Click("Save");
            Check(f.Prompts == 1 && f.Writes == 1 && saved.Lists.Items.Count == 1 &&
                  saved.Button("ClearEmpty").Visibility == Visibility.Collapsed, "Saved empty generation");
            saved.Click("Clear");
            Check(f.Clears == 0, "Inline confirmation bypass");
            saved.Click("Confirm");
            Check(f.Prompts == 1 && f.Deleted == 1 && f.Captures == 1, "Saved empty list clear");
        }
        CheckMissing(f);
        Console.WriteLine("PASS T04 six guarded states and one confirmed empty list cleared inline.");
    }

    private static void CheckMissing(Fixture f)
    {
        using var fresh = f.Open();
        Check(f.Last.Status == SnapshotStatus.Missing && fresh.Lists.Items.Count == 0 &&
              !File.Exists(f.Active) && !File.Exists(f.Backup) &&
              !File.Exists(Path.ChangeExtension(f.Active, "tmp")), "Cleared data returned");
    }
}
