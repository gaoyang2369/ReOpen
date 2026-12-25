using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using ReOpen.App;
using ReOpen.App.History;
using ReOpen.App.Recording;
using ReOpen.Core.Snapshots;
using ReOpen.Windows.Discovery;
using ReOpen.Windows.SnapshotStorage;
using StoreRead = ReOpen.Windows.SnapshotStorage.SnapshotRead;

namespace ReOpen.Recording.Checks;

internal static partial class Program
{
    private sealed class Clock : TimeProvider
    {
        private TimeSpan elapsed;
        private TimeSpan next;
        private Action? tick;
        public override DateTimeOffset GetUtcNow() => DateTimeOffset.UnixEpoch + elapsed;

        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
        {
            next = elapsed + dueTime;
            tick = () =>
            {
                next += period;
                callback(state);
            };
            return new TimerHandle(() => tick = null);
        }

        public void Advance(int seconds)
        {
            elapsed += TimeSpan.FromSeconds(seconds);
            while (tick != null && elapsed >= next) tick();
            Pump();
        }

        private sealed class TimerHandle(Action stop) : ITimer
        {
            public bool Change(TimeSpan dueTime, TimeSpan period) => throw new NotSupportedException();
            public void Dispose() => stop();
            public ValueTask DisposeAsync() { Dispose(); return default; }
        }
    }

    private static void Pump() =>
        Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.ContextIdle, new Action(() => { }));

    private static void Until(Func<bool> done)
    {
        var watch = Stopwatch.StartNew();
        while (!done() && watch.Elapsed < TimeSpan.FromSeconds(10)) Pump();
        Check(done(), "Dispatcher timeout");
    }

    private sealed class Fixture : IHistoryFiles, IDisposable
    {
        private readonly Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
        private readonly DirectoryInfo directory = Directory.CreateTempSubdirectory("Recording-");
        private readonly HistoryFiles files;
        private int active;
        private bool invalid;
        public int Reads, Attempts, Writes, Clears, Deleted, Captures, Enumerations, Prompts;
        public bool Consent;
        public string Active => Path.Combine(directory.FullName, "history.bin");
        public string Backup => Path.Combine(directory.FullName, "history.bak");
        public Clock Clock { get; } = new();
        public StoreRead Last = new(SnapshotStatus.Unavailable);
        public SnapshotHistory History => SnapshotCodec.Decode(Last.Bytes!).History!;
        public Func<ProcessCapture> Next = () => Full;
        public Action? BeforeRead, BeforeCommit;
        public StoreRead? Override;
        public SnapshotStatus Result;
        public string? Expected;

        public Fixture() => files = new(directory.FullName);

        public Host Open(bool wait = true)
        {
            var window = new MainWindow(Capture, this, Clock, _ => { Prompts++; return Consent; });
            var host = new Host(window);
            if (wait) host.Wait();
            return host;
        }

        private T Worker<T>(Func<T> work)
        {
            if (Interlocked.Increment(ref active) != 1 || dispatcher.CheckAccess()) invalid = true;
            try { return work(); }
            finally { Interlocked.Decrement(ref active); }
        }

        private ProcessCapture Capture() => Worker(() =>
        {
            Captures++;
            var capture = Next();
            return capture with { Rows = new CountedRows(capture.Rows, () => Enumerations++) };
        });

        public StoreRead Read() => Worker(() =>
        {
            Reads++;
            BeforeRead?.Invoke();
            return Last = Override ?? files.Read();
        });

        public SnapshotStatus Commit(byte[] bytes, string revision) => Worker(() =>
        {
            Expected = revision;
            Attempts++;
            BeforeCommit?.Invoke();
            Result = files.Commit(bytes, revision);
            if (Result == SnapshotStatus.Committed) Writes++;
            return Result;
        });

        public SnapshotStatus Clear(string revision) => Worker(() =>
        {
            Expected = revision;
            Clears++;
            Result = files.Clear(revision);
            if (Result == SnapshotStatus.Cleared) Deleted++;
            return Result;
        });

        public void Dispose()
        {
            Check(!invalid && active == 0, "Overlapping work or synchronous UI access");
            directory.Delete(recursive: true);
        }
    }

    private sealed class CountedRows(IReadOnlyList<ObservedProcess> rows, Action count)
        : IReadOnlyList<ObservedProcess>
    {
        public int Count => rows.Count;
        public ObservedProcess this[int index] => rows[index];
        public IEnumerator<ObservedProcess> GetEnumerator() { count(); return rows.GetEnumerator(); }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    private sealed class Host(MainWindow window) : IDisposable
    {
        public MainWindow Window => window;
        public SnapshotHistoryView View => window.HistoryView;
        public string Status => ((TextBlock)View.FindName("Status")).Text;
        public bool Off => ((TextBlock)View.FindName("RecordingStatus")).Text == "Recording off";
        public ComboBox Lists => (ComboBox)View.FindName("Lists");
        public ListBox Preview => (ListBox)window.PreviewView.FindName("Applications");
        public Button Button(string name) => name switch
        {
            "Refresh" => (Button)window.PreviewView.FindName("RefreshButton"),
            "ClearEmpty" => window.ClearEmpty,
            "Discard" => window.DiscardCorrupt,
            _ => (Button)View.FindName(name)
        };

        public void Click(string name, bool wait = true)
        {
            Button(name).RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
            if (wait) Wait();
        }

        public void Wait() => Until(() => !window.Busy);
        public void Dispose() => window.Close();
    }
}
