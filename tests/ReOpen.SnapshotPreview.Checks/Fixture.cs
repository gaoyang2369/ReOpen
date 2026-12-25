using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using ReOpen.App;
using ReOpen.App.History;
using ReOpen.App.Recording;
using ReOpen.Core.Recovery;
using ReOpen.Windows.Discovery;

namespace ReOpen.SnapshotPreview.Checks;

internal static partial class Program
{
    private sealed class Clock : TimeProvider
    {
        public DateTimeOffset Now = new(2026, 12, 25, 5, 30, 0, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => Now;
        public string Local => Now.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss zzz");
    }

    private sealed class Desktop : IDisposable
    {
        private readonly Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
        private readonly DirectoryInfo root = Directory.CreateTempSubdirectory("SnapshotPreview-");
        public readonly Clock Clock = new();
        public int Builds, Captures, Assessments;
        public CaptureStatus Catalog = CaptureStatus.Complete;
        public string? Shortcut = South;
        public ProcessCapture Scan = Reference;
        public Action? BeforeCapture;
        public Func<string, TargetAssessment>? Proof;
        public HistoryFiles Files => new(root.FullName);
        public string Active => Path.Combine(root.FullName, "history.bin");

        private SampleCatalog Build(CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            Check(!dispatcher.CheckAccess(), "Catalog ran on dispatcher");
            Builds++;
            if (Catalog == CaptureStatus.Failed) throw new UnauthorizedAccessException();
            var hint = Shortcut;
            return new(Catalog, path => string.Equals(path, hint, StringComparison.OrdinalIgnoreCase)
                ? new(path, HasDirectEntry: true) : null);
        }

        private ProcessCapture Capture(Func<string, ImageEvidence?> resolve)
        {
            Captures++;
            BeforeCapture?.Invoke();
            return Scan with
            {
                Rows = Scan.Rows.Select(row => row.Observation.ImagePath is string path
                    ? row with { HasDirectEntry = resolve(path)?.HasDirectEntry } : row).ToArray()
            };
        }

        private TargetAssessment Assess(string key)
        {
            Assessments++;
            return Proof!(key);
        }

        public Host Open()
        {
            var source = new SampleSource(Build, Capture, Proof == null ? null : Assess);
            var host = new Host(new MainWindow(source, Files, Clock, _ => false));
            host.Wait();
            return host;
        }

        public void Dispose()
        {
            root.Delete(recursive: true);
            Check(Builds == Captures, "Expected one catalog per capture");
        }
    }

    private sealed class Host(MainWindow window) : IDisposable
    {
        private SnapshotHistoryView View => window.HistoryView;
        public ComboBox Lists => View.Lists;
        public ListBox Apps => View.Applications;
        public string Summary => View.Comparison.Text;
        public string Status => View.Status.Text;
        public ComparisonLine[] Lines => Apps.Items.Cast<ComparisonLine>().ToArray();
        public bool Recording => View.RecordingStatus.Text == "Recording on";
        public bool CanCompare => View.Compare.Visibility == Visibility.Visible && View.Compare.IsEnabled;

        public void Click(string name, bool wait = true)
        {
            var button = name == "Refresh" ? (Button)window.PreviewView.FindName("RefreshButton")
                : (Button)View.FindName(name);
            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            if (wait) Wait();
        }

        public void Wait()
        {
            var watch = Stopwatch.StartNew();
            while (window.Busy && watch.Elapsed < TimeSpan.FromSeconds(10)) Pump();
            Check(!window.Busy, "Host timeout");
        }

        private static void Pump() =>
            Dispatcher.CurrentDispatcher.Invoke(DispatcherPriority.ContextIdle, new Action(() => { }));

        public void Measure()
        {
            var size = new Size(window.MinWidth - 32, window.MinHeight - 64);
            var tabs = (TabControl)window.Content;
            tabs.Measure(size);
            tabs.Arrange(new Rect(size));
            tabs.UpdateLayout();
            Pump();
            Check(CanCompare && View.Compare.ActualWidth > 0 && View.Compare.TranslatePoint(
                new Point(View.Compare.ActualWidth, 0), tabs).X <= size.Width, "Compare button clipped");
            var scroll = Descendants<ScrollViewer>(Apps).Single();
            Check(scroll.ViewportHeight > 60 && scroll.ScrollableWidth == 0, "List viewport");
            foreach (var index in new[] { 0, Apps.Items.Count - 1, 0 })
            {
                var line = Lines[index];
                Apps.ScrollIntoView(line);
                Apps.UpdateLayout();
                Pump();
                var item = Apps.ItemContainerGenerator.ContainerFromIndex(index);
                Check(item != null && !Descendants<Button>(item).Any(), "Expected a read-only row");
                var texts = Descendants<TextBlock>(item!).Select(block => block.Text).ToArray();
                Check(new[] { line.Label, line.PathHint, line.Decision.ToString(), line.Reason }.All(texts.Contains),
                    "Missing comparison binding");
            }
            Console.WriteLine($"PASS T03 minimum {window.MinWidth} x {window.MinHeight} DIP, " +
                $"{scroll.ViewportHeight:F1} DIP list viewport, first/last/first");
        }

        public void Dispose() => window.Close();
    }

    private static IEnumerable<T> Descendants<T>(DependencyObject parent) where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T match) yield return match;
            foreach (var nested in Descendants<T>(child)) yield return nested;
        }
    }
}
