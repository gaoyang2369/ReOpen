using System.Runtime.CompilerServices;
using System.Windows;
using ReOpen.App.History;
using ReOpen.App.Preview;
using ReOpen.App.Recording;
using ReOpen.Core.Snapshots;
using ReOpen.Windows.Discovery;
using ReOpen.Windows.SnapshotStorage;

[assembly: InternalsVisibleTo("ReOpen.Windows.Checks")]
[assembly: InternalsVisibleTo("ReOpen.Recording.Checks")]
[assembly: InternalsVisibleTo("ReOpen.SnapshotPreview.Checks")]

namespace ReOpen.App;

public partial class MainWindow : Window
{
    private static readonly TimeSpan Period = TimeSpan.FromSeconds(60);
    private readonly Guid runId = Guid.NewGuid();
    private readonly CancellationTokenSource lifetime = new();
    private readonly SampleSource source;
    private HistoryComparison? comparison;
    private readonly TimeProvider clock;
    private readonly IHistoryFiles? files;
    private readonly Func<string, bool> confirm;
    private HistoryReport? report;
    private ITimer? timer;
    private CancellationTokenSource? recording;
    internal bool Busy { get; private set; }

    public MainWindow() : this(SampleSource.Local(), new HistoryFiles(), TimeProvider.System) { }

    // Discovery-only hosts have no storage capability.
    internal MainWindow(Func<ProcessCapture> capture) : this(capture, null, TimeProvider.System) { }

    internal MainWindow(Func<ProcessCapture> capture, IHistoryFiles? files, TimeProvider clock,
        Func<string, bool>? confirm = null)
        : this(new SampleSource(_ => SampleCatalog.Unavailable, _ => capture()), files, clock, confirm) { }

    internal MainWindow(SampleSource source, IHistoryFiles? files, TimeProvider clock,
        Func<string, bool>? confirm = null)
    {
        this.source = source;
        this.files = files;
        this.clock = clock;
        this.confirm = confirm ?? (message => MessageBox.Show(this, message, "ReOpen",
            MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes);
        InitializeComponent();
        if (files is null)
        {
            PreviewTab.Content = null;
            Content = PreviewView;
            return;
        }

        HistoryView.CompareRequested += Compare;
        HistoryView.RecordingRequested += Toggle;
        HistoryView.SaveRequested += (_, _) => Save();
        HistoryView.RetryRequested += (_, _) => Reload();
        HistoryView.ClearRequested += (_, _) => Clear();
        Reload();
    }

    private void Apply(string? notice)
    {
        if (lifetime.IsCancellationRequested || report is null) return;
        HistoryView.Apply(report.Present(timer != null, notice), comparison);
        ClearEmpty.Visibility = report.CanClearEmpty ? Visibility.Visible : Visibility.Collapsed;
        DiscardCorrupt.Visibility = report.CanDiscard ? Visibility.Visible : Visibility.Collapsed;
    }

    // All admission and view changes run on the dispatcher. Drop overlaps instead of
    // queuing stale ticks or confirmations. Stop remains available during a slow tick.
    private async void Run(Func<Task<string?>> operation)
    {
        if (lifetime.IsCancellationRequested) return;
        if (Busy)
        {
            Apply("Another check is in progress. Try again.");
            return;
        }
        Busy = true;
        comparison = null;
        HistoryView.SetBusy(true);
        PreviewView.IsEnabled = ClearEmpty.IsEnabled = DiscardCorrupt.IsEnabled = false;
        string? notice = null;
        try
        {
            notice = await operation();
        }
        catch (OperationCanceledException)
        {
            notice = "Cancelled.";
        }
        catch (Exception)
        {
            notice = "Operation failed. Try again.";
        }
        finally
        {
            Busy = false;
            if (!lifetime.IsCancellationRequested)
            {
                HistoryView.SetBusy(false);
                PreviewView.IsEnabled = ClearEmpty.IsEnabled = DiscardCorrupt.IsEnabled = true;
                Apply(notice);
            }
        }
    }

    private void Reload() => Run(async () =>
    {
        HistoryView.Apply(new(HistoryStatus.Loading));
        await Read();
        return null;
    });

    private async Task Read()
    {
        try
        {
            report = await Task.Run(() => HistoryReport.Read(files!));
        }
        catch (Exception)
        {
            report = new(SnapshotStatus.Unavailable, null, SnapshotHistory.Empty);
        }
        if (!report.Writable || report.Status == SnapshotStatus.Recovered) Stop();
    }

    private void Toggle(object? sender, bool start)
    {
        if (!start)
        {
            Stop();
            Apply("Recording stopped.");
            return;
        }
        if (Busy || report?.Writable != true || timer != null || lifetime.IsCancellationRequested)
        {
            Apply("Recording could not start.");
            return;
        }
        if (report.Status == SnapshotStatus.Recovered)
        {
            Apply("Save a fresh snapshot before starting recording.");
            return;
        }
        recording = new();
        var token = recording.Token;
        timer = clock.CreateTimer(_ => Dispatcher.InvokeAsync(() =>
        {
            if (!Busy && !token.IsCancellationRequested) Save(token);
        }), null, Period, Period);
        Apply("Checks every 60 seconds while ReOpen is open.");
    }

    private void Stop()
    {
        recording?.Cancel();
        recording?.Dispose();
        recording = null;
        timer?.Dispose();
        timer = null;
    }

    private void Compare(object? sender, EventArgs e)
    {
        if (Busy || report is not { Writable: true } current || HistoryView.SelectedKey is not { } key)
            return;
        var saved = current.History.Complete.FirstOrDefault(item => item.Id.ToString("N") == key)
            ?? current.History.Partial;
        if (saved == null || saved.Id.ToString("N") != key) return;

        var version = HistoryView.ViewVersion;
        var token = lifetime.Token;
        Run(async () =>
        {
            var (sample, result) = await Task.Run(() =>
            {
                var sample = RecordingSample.Collect(source, clock, runId, current.History, null, token);
                return (sample, HistoryComparison.Create(saved, version, sample, source, token));
            }, token);
            token.ThrowIfCancellationRequested();
            await Read();
            token.ThrowIfCancellationRequested();
            if (report == null || report.Revision != current.Revision || report.Status != current.Status)
            {
                // A fresh revision must not let the timer bypass the existing conflict guard.
                Stop();
                return "History changed. Review the saved lists and compare again.";
            }
            if (version != HistoryView.ViewVersion || key != HistoryView.SelectedKey)
                return "Selection changed. Compare again for this list.";

            PreviewView.Apply(sample.Preview);
            comparison = result;
            return null;
        });
    }

    private void Refresh(object? sender, EventArgs e) => Run(() => Sample(null, lifetime.Token));

    private void Save(CancellationToken? tick = null) => Run(() =>
        Sample(tick.HasValue ? SaveIntent.Automatic : SaveIntent.Manual, tick ?? lifetime.Token));

    private async Task<string?> Sample(SaveIntent? intent, CancellationToken token)
    {
        if (intent != null && report?.Writable != true) return "History is read-only.";
        var history = report?.History ?? SnapshotHistory.Empty;
        RecordingSample sample;
        try
        {
            sample = await Task.Run(() =>
                RecordingSample.Collect(source, clock, runId, history, intent, token), token);
        }
        catch (Exception) when (!token.IsCancellationRequested)
        {
            PreviewView.Apply(PreviewState.Failed);
            return "Capture failed or was cancelled. Nothing saved.";
        }

        token.ThrowIfCancellationRequested();
        PreviewView.Apply(sample.Preview);
        var next = sample.Proposal;
        if (next is null) return null;
        if (next.Skip == SkipReason.ConfirmationRequired && confirm("Save a complete list with no applications?"))
        {
            token.ThrowIfCancellationRequested();
            next = history.Propose(runId, sample.Id, sample.Time, CaptureQuality.Complete,
                SaveIntent.ConfirmedEmpty, sample.Groups);
        }
        if (next.Skip is { } reason) return HistoryReport.Explain(reason);
        return await Mutate(next.History, report!.Revision!, token);
    }

    private void ConfirmEmptyClear(object sender, RoutedEventArgs e)
    {
        if (report?.CanClearEmpty == true)
            Clear("Permanently delete local history and its backup? The backup may contain saved lists.");
    }

    private void ConfirmDiscard(object sender, RoutedEventArgs e)
    {
        if (report?.CanDiscard == true)
            Clear("Permanently delete damaged history and its backup?");
    }

    private void Clear(string? prompt = null) => Run(async () =>
    {
        var current = report!;
        if (prompt != null)
        {
            if (!confirm(prompt)) return null;
        }
        else if (!current.Writable || current.Status == SnapshotStatus.Missing || current.CanClearEmpty)
            return null;

        Stop();
        return await Mutate(null, current.Revision!, lifetime.Token);
    });

    private async Task<string> Mutate(SnapshotHistory? candidate, string revision, CancellationToken token)
    {
        SnapshotStatus status;
        try
        {
            status = await Task.Run(() =>
            {
                var bytes = candidate == null ? null : SnapshotCodec.Encode(candidate);
                token.ThrowIfCancellationRequested();
                return bytes == null ? files!.Clear(revision) : files!.Commit(bytes, revision);
            }, token);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { throw; }
        catch (Exception) { status = SnapshotStatus.Unavailable; }

        // Even a failed replace or clear may advance the stamp. Never promote a proposal.
        if (status == SnapshotStatus.Conflict) Stop();
        if (!lifetime.IsCancellationRequested) await Read();
        return status switch
        {
            SnapshotStatus.Committed when candidate?.Partial != null => "Incomplete list saved separately.",
            SnapshotStatus.Committed => "Complete list saved.",
            SnapshotStatus.Cleared => "History cleared.",
            SnapshotStatus.Conflict => "History changed. Review it before trying again.",
            _ => "History update failed. Check the current history before trying again."
        };
    }

    protected override void OnClosed(EventArgs e)
    {
        lifetime.Cancel();
        Stop();
        PreviewView.RefreshRequested -= Refresh;
        base.OnClosed(e);
    }
}
