using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using ReOpen.App.History;

namespace ReOpen.History.Checks;

internal static class Program
{
    private static readonly DateTimeOffset Capture = new(2026, 12, 24, 20, 30, 0, TimeSpan.Zero);
    private static readonly HistoryRow[] Rows =
    [
        new("Tray", @"C:\Fixture\Tray.exe", HistoryDecision.Review, "Entry unverified."),
        new("Tool", @"C:\Fixture\North\Tool.exe", HistoryDecision.Review, "Check this portable copy."),
        new("Tool", @"C:\Fixture\South\Tool.exe", HistoryDecision.Eligible, "Verified test entry.")
    ];

    private static readonly HistoryGeneration Current =
        new("new", "Tools", Capture, GenerationKind.Current, Rows, omitted: 2);
    private static readonly HistoryGeneration Older =
        new("old", "Tools", Capture, GenerationKind.Older, [Rows[1]], comparison: "One result pending.");
    private static readonly HistoryState Saved = new(HistoryStatus.Saved, [Current, Older]);

    [STAThread]
    private static int Main()
    {
        PresentationTraceSources.Refresh();
        var source = PresentationTraceSources.DataBindingSource;
        using var output = new StringWriter();
        using var listener = new TextWriterTraceListener(output);
        source.Switch.Level = SourceLevels.Warning;
        source.Listeners.Add(listener);
        try
        {
            Check(Thread.CurrentThread.GetApartmentState() == ApartmentState.STA, "Expected STA.");
            ShowStates();
            SelectSafely();
            ExerciseControls();
            MeasureHistory();
            Check(output.ToString().Length == 0, "WPF binding warnings or errors.");
            Console.WriteLine("PASS T04 No binding diagnostics on the unshown STA.");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error.Message);
            return 1;
        }
        finally
        {
            source.Listeners.Remove(listener);
        }
    }

    private static void ShowStates()
    {
        var ui = new Fixture();
        ui.Layout();
        Check(ui.Text("RecordingStatus") == "Recording off" && ui.Text("Status").Contains("No snapshots"),
            "Unexpected initial state.");
        ui.Apply(new(HistoryStatus.Loading));
        Check(ui.Text("Status").Contains("Loading") && !ui.Button("Save").IsEnabled &&
              !ui.Button("Record").IsEnabled, "Loading allowed a write.");

        var empty = new HistoryGeneration("empty", "Empty", Capture, GenerationKind.Current, []);
        ui.Apply(new(HistoryStatus.Saved, [empty]));
        Check(ui.Text("Summary") == "Complete  ·  0 saved  ·  0 omitted" &&
              ui.View.SelectedKey == "empty" && ui.List.Items.Count == 0, "Valid empty list was lost.");

        var rows = Rows.ToList();
        var copy = new HistoryGeneration("copy", "Tools", Capture, GenerationKind.Current, rows, 2);
        var generations = new List<HistoryGeneration> { copy };
        var state = new HistoryState(HistoryStatus.Saved, generations);
        rows.Clear();
        generations.Clear();
        ui.Apply(state);
        Check(ui.List.Items.Count == 3 && ui.Text("Summary") == "Complete  ·  3 saved  ·  2 omitted" &&
              ui.Text("Status").Contains("Local history") &&
              ui.Lists.Text.Contains(Capture.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss zzz")),
            "Expected three saved identities, two omissions and local time.");
        for (int i = 0; i < Rows.Length; i++)
        {
            var fields = ui.Fields(i).Select(block => block.Text).ToArray();
            var row = Rows[i];
            Check(fields.Contains(row.Label) && fields.Contains(row.PathHint) &&
                  fields.Contains(row.Decision.ToString()) && fields.Contains(row.Reason), "Missing history field.");
        }

        var partial = new HistoryGeneration("partial", "Tools", Capture, GenerationKind.Incomplete, [Rows[0]]);
        var pin = new HistoryGeneration("pin", "Tools", Capture, GenerationKind.Protected, [Rows[2]]);
        ui.Apply(new(HistoryStatus.Saved, [partial, pin], source: HistorySource.Backup));
        Check(ui.Lists.Text.StartsWith("Protected") && ui.Text("Status").Contains("Local backup"),
            "Missing protected fallback.");
        ui.Apply(new(HistoryStatus.Saved, [partial], notice: "Automatic save skipped."));
        Check(ui.View.SelectedKey is null && ui.Text("Status").Contains("skipped"), "Partial became default.");
        ui.Lists.SelectedIndex = 0;
        ui.Layout();
        Check(ui.Text("Summary").StartsWith("Incomplete") && ui.List.Items.Count == 1, "Partial mislabeled.");

        foreach (var status in new[] { HistoryStatus.Unsupported, HistoryStatus.Error })
        {
            ui.Apply(new(status));
            Check(ui.Text("Status").Contains(status == HistoryStatus.Error ? "failed" : "Unsupported") &&
                  ui.Text("Summary") == "" && ui.List.Items.Count == 0 &&
                  !ui.Button("Save").IsEnabled && !ui.Button("Clear").IsEnabled, "Unsafe failure display.");
        }
        Check(ui.Actions.Count == 0, "State projection issued a write or retry.");
        Console.WriteLine("PASS T01 Off, unsaved, loading, empty, saved (2 review, 1 eligible, 2 omitted), " +
                          "protected backup, incomplete, unsupported and error. Zero writes.");
    }

    private static void SelectSafely()
    {
        var ui = new Fixture();
        var twin = new HistoryGeneration("twin", "Tools", Capture, GenerationKind.Older, [Rows[0]]);
        Check(twin.Title == Older.Title, "Fixture requires identical display titles.");
        ui.Apply(new(HistoryStatus.Saved, [Current, Older, twin]));
        ui.Lists.SelectedIndex = 1;
        ui.Layout();
        Check(ui.View.SelectedKey == "old" && ui.Lists.Text.StartsWith("Older") &&
              ui.Text("Comparison") == Older.Comparison && ui.Fields(0).Any(t => t.Text == Rows[1].Reason),
            "Wrong older list.");
        var updated = new HistoryGeneration("old", "Renamed", Capture, GenerationKind.Older, [Rows[2]]);
        ui.Apply(new(HistoryStatus.Loading));
        ui.Apply(new(HistoryStatus.Saved, [updated, twin, Current]));
        Check(ui.Lists.SelectedIndex == 0 && ui.View.SelectedKey == "old" &&
              ui.Fields(0).Any(t => t.Text == Rows[2].Reason) && ui.Text("Comparison") == "",
            "Selection did not follow the key through refresh.");
        ui.Apply(new(HistoryStatus.Saved, [twin, Current]));
        Check(ui.View.SelectedKey == "new" && ui.List.Items.Count == 3 &&
              !Descendants<Button>(ui.List).Any(), "Removed selection survived or offered a launch action.");
        ui.Lists.SelectedIndex = -1;
        ui.Layout();
        Check(ui.List.Items.Count == 0, "Deselection retained stale rows.");
        ui.Apply(new(HistoryStatus.NeverSaved));
        Check(ui.View.SelectedKey is null && ui.List.Items.Count == 0 && ui.Text("Summary") == "" &&
              !Descendants<TextBlock>(ui.List).Any(t => Rows.Any(row => row.Reason == t.Text)) &&
              ui.Selections.SequenceEqual(["old"]), "Stale data or spurious selection request.");
        try
        {
            _ = new HistoryState(HistoryStatus.Saved, [Older, updated]);
            throw new InvalidOperationException("Duplicate keys accepted.");
        }
        catch (ArgumentException) { }
        Console.WriteLine("PASS T02 Equal labels, one selection, reorder, replacement, removal and empty. " +
                          "Duplicate keys rejected. No launch control.");
    }

    private static void ExerciseControls()
    {
        var ui = new Fixture();
        ui.Layout();
        var disclosure = ui.Text("Disclosure");
        Check(new[] { "paths", "decisions", "reasons", "locally", "five", "protected", "incomplete", "backup" }
            .All(disclosure.Contains) && ui.Part<TextBlock>("Disclosure").ActualHeight > 0,
            "Missing opt-in disclosure.");
        Check(ui.Button("Record").Content is "_Record", "Expected Alt+R to start recording.");
        ui.KeyPress("Record", Key.Enter);
        ui.Click("Save");
        ui.Click("Record");
        Check(ui.Actions.SequenceEqual(["record True"]) && !ui.Lists.IsEnabled, "Keyboard opt-in or overlap guard failed.");
        ui.Apply(new(HistoryStatus.Saved, [Current], recording: true));
        Check(ui.Text("RecordingStatus") == "Recording on" &&
              ui.Button("Record").Content is "Stop _recording" && ui.Button("Save").Content is "_Save now",
            "Expected recording acknowledgement and distinct Alt+R and Alt+S access keys.");
        ui.Click("Record");
        ui.Apply(Saved);
        ui.Click("Save");
        ui.Click("Save");
        ui.Click("Clear");
        ui.Click("Confirm");
        Check(ui.Actions.SequenceEqual(["record True", "record False", "save"]), "Concurrent request.");
        ui.Apply(new(HistoryStatus.Error, [Current], notice: "Save failed."));
        Check(ui.List.Items.Count == 3 && ui.Text("Status").Contains("Save failed.") &&
              ui.Button("Retry").Visibility == Visibility.Visible, "Failure hid history or retry.");
        ui.Click("Retry");
        ui.Click("Retry");
        ui.Apply(Saved);
        ui.Click("Save");
        ui.Apply(Saved);
        ui.Click("Clear");
        Check(ui.Part<WrapPanel>("Confirmation").Visibility == Visibility.Visible, "Missing confirmation.");
        ui.KeyPress("Cancel", Key.Escape);
        ui.Click("Confirm");
        ui.Click("Clear");
        ui.Click("Cancel");
        Check(ui.List.Items.Count == 3 && ui.Actions.Count == 5, "Cancel cleared history.");
        ui.Click("Clear");
        ui.Apply(Saved);
        ui.Click("Confirm");
        Check(ui.Actions.Count == 5, "Stale confirmation accepted.");
        ui.Click("Clear");
        ui.Click("Confirm");
        ui.Click("Confirm");
        ui.Click("Save");
        ui.Apply(new(HistoryStatus.Error, [Current], notice: "Clear failed."));
        Check(ui.List.Items.Count == 3 && ui.Button("Retry").IsEnabled, "Clear failure lost retry.");
        ui.Click("Retry");
        ui.Apply(Saved);
        ui.Click("Clear");
        ui.KeyPress("Confirm", Key.Enter);
        ui.Apply(new(HistoryStatus.NeverSaved));
        Check(ui.Actions.SequenceEqual(["record True", "record False", "save", "retry", "save",
              "clear", "retry", "clear"]) && ui.List.Items.Count == 0, "Unexpected action sequence.");
        Console.WriteLine("PASS T03 Start/stop, 2 saves, 2 retries, 2 confirmed clears. " +
                          "No duplicate, cancelled or stale writes.");
    }

    private static void MeasureHistory()
    {
        var rows = Enumerable.Range(1, 100).Select(i => new HistoryRow($"Tool {i}",
            $@"C:\Fixture\{new string('x', 230)}\Tool{i}.exe", HistoryDecision.Review,
            new string('r', 320))).ToArray();
        foreach (var (width, height) in new[] { (468, 416), (900, 640) })
        {
            var ui = new Fixture(width, height);
            ui.Apply(new(HistoryStatus.Saved, [new("long", "Tools", Capture, GenerationKind.Current, rows)],
                recording: true));
            var scroll = Descendants<ScrollViewer>(ui.List).Single();
            Check(ui.List.Items.Count == 100 && scroll.ViewportHeight > 60 && scroll.ScrollableHeight > 0 &&
                  scroll.ScrollableWidth == 0, "No usable vertical viewport.");
            ui.InBounds(ui.Lists);
            ui.InBounds(ui.Part<TextBlock>("Disclosure"));
            foreach (string name in new[] { "Record", "Save", "Clear" })
                ui.InBounds(ui.Button(name));
            foreach (int index in new[] { 0, 99, 0 })
            {
                ui.List.SelectedIndex = index;
                ui.List.ScrollIntoView(rows[index]);
                ui.Layout();
                if (index == 99)
                    scroll.ScrollToEnd();
                else
                    scroll.ScrollToTop();
                ui.Layout();
                var fields = ui.Fields(index).ToArray();
                var path = fields.Single(t => t.Text == rows[index].PathHint);
                var reason = fields.Single(t => t.Text == rows[index].Reason);
                Check(path.TextWrapping == TextWrapping.Wrap && reason.TextWrapping == TextWrapping.Wrap &&
                      path.ActualHeight > 20 && reason.ActualHeight > 20 && path.ActualWidth < width &&
                      reason.ActualWidth < width, "Text did not wrap.");
                var end = index == 99 ? reason.TranslatePoint(new Point(0, reason.ActualHeight), ui.List)
                    : fields.First().TranslatePoint(new Point(), ui.List);
                Check(end.Y >= 0 && end.Y <= ui.List.ActualHeight, "Endpoint outside the viewport.");
            }
            Console.WriteLine($"PASS T04 {width} x {height} DIP, {scroll.ViewportHeight:F1} DIP viewport, " +
                              "100 rows, first/last/first, wrapped paths and 320-character reasons.");
            ui.Click("Clear");
            ui.Layout();
            ui.InBounds(ui.Button("Cancel"));
            ui.InBounds(ui.Button("Confirm"));
            ui.Apply(new(HistoryStatus.Error, [Current], recording: true));
            ui.InBounds(ui.Button("Retry"));
        }
    }

    private sealed class Fixture
    {
        private readonly int width;
        private readonly int height;

        public Fixture(int width = 900, int height = 640)
        {
            this.width = width;
            this.height = height;
            View.RecordingRequested += (_, enabled) => Actions.Add($"record {enabled}");
            View.SaveRequested += (_, _) => Actions.Add("save");
            View.ClearRequested += (_, _) => Actions.Add("clear");
            View.RetryRequested += (_, _) => Actions.Add("retry");
            View.SelectionRequested += (_, key) => Selections.Add(key);
        }

        public SnapshotHistoryView View { get; } = new();
        public List<string> Actions { get; } = [];
        public List<string> Selections { get; } = [];
        public ComboBox Lists => Part<ComboBox>("Lists");
        public ListBox List => Part<ListBox>("Applications");
        public T Part<T>(string name) => (T)View.FindName(name);
        public string Text(string name) => Part<TextBlock>(name).Text;
        public Button Button(string name) => Part<Button>(name);
        public void Click(string name) => Button(name).RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));

        public void KeyPress(string name, Key key)
        {
            var args = new KeyEventArgs(Keyboard.PrimaryDevice, new UnshownSource(), 0, key)
            {
                RoutedEvent = key == Key.Escape ? Keyboard.PreviewKeyDownEvent : Keyboard.KeyDownEvent
            };
            Button(name).RaiseEvent(args);
            Check(args.Handled, $"Unhandled {key} on {name}.");
        }

        public void Apply(HistoryState state)
        {
            View.Apply(state);
            Layout();
        }

        public void InBounds(FrameworkElement element)
        {
            var origin = element.TranslatePoint(new Point(), View);
            Check(element.Visibility == Visibility.Visible && element.ActualWidth > 0 && element.ActualHeight > 0 &&
                  new Rect(0, 0, width, height).Contains(new Rect(origin, element.RenderSize)),
                $"Control outside layout: {element.Name}.");
        }

        public IEnumerable<TextBlock> Fields(int index)
        {
            var item = List.ItemContainerGenerator.ContainerFromIndex(index);
            Check(item is not null, $"Unrealized row {index}.");
            return Descendants<TextBlock>(item!);
        }

        public void Layout()
        {
            var size = new Size(width, height);
            View.Measure(size);
            View.Arrange(new Rect(size));
            View.UpdateLayout();
            View.Dispatcher.Invoke(DispatcherPriority.ContextIdle, new Action(() => { }));
        }
    }

    private sealed class UnshownSource : PresentationSource
    {
        public override Visual? RootVisual { get; set; }
        public override bool IsDisposed => false;
        protected override CompositionTarget GetCompositionTargetCore() => null!;
    }

    private static IEnumerable<T> Descendants<T>(DependencyObject parent) where T : DependencyObject
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T match)
                yield return match;
            foreach (var nested in Descendants<T>(child))
                yield return nested;
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
