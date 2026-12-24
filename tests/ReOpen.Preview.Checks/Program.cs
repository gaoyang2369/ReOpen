using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using ReOpen.App.Preview;

namespace ReOpen.Preview.Checks;

internal static class Program
{
    private static readonly PreviewRow[] Rows =
    [
        new("Beacon", @"C:\Fixture\North\Beacon.exe", PreviewDecision.Eligible,
            "A direct entry identifies this tray utility.", 5),
        new("Beacon", @"C:\Fixture\South\Beacon.exe", PreviewDecision.Review,
            "The launch target needs confirmation.", 2),
        new("Unidentified tool", null, PreviewDecision.Review, "The path could not be read.", 1),
        new("Background helper for the synthetic workspace and notification manager",
            @"C:\Fixture\Background\Helper.exe", PreviewDecision.Excluded,
            "Another application manages this helper.", 1)
    ];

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
            ExercisePreview();
            Check(output.ToString().Length == 0, "WPF reported binding diagnostics.");
            Console.WriteLine("PASS T03 STA selection, wrapping at 320 and 900 DIP, no binding warnings or errors.");
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            Console.Error.WriteLine(output);
            return 1;
        }
        finally
        {
            source.Listeners.Remove(listener);
        }
    }

    private static void ExercisePreview()
    {
        var view = new DiscoveryPreview();
        var refresh = (Button)view.FindName("RefreshButton");
        var list = (ListBox)view.FindName("Applications");
        string Text(string name) => ((TextBlock)view.FindName(name)).Text;
        void Click() => refresh.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        void Layout(int width = 900)
        {
            var size = new Size(width, 640);
            view.Measure(size);
            view.Arrange(new Rect(size));
            view.UpdateLayout();
            view.Dispatcher.Invoke(DispatcherPriority.ContextIdle, new Action(() => { }));
        }

        void Expect(string message, int count, bool ready = true)
        {
            Layout();
            Check(Text("Status").StartsWith(message, StringComparison.Ordinal), $"Expected status: {message}");
            Check(list.Items.Count == count && refresh.IsEnabled == ready, $"Unexpected state: {message}");
            if (count == 0)
                Check(list.SelectedItem is null && Text("Reason") == "", "A stale selection survived.");
        }

        void Counts(int eligible, int review, int excluded) =>
            Check(Text("Eligible") == $"Eligible  {eligible}" && Text("Review") == $"Review  {review}" &&
                  Text("Excluded") == $"Excluded  {excluded}", "Incorrect decision counts.");

        int requests = 0;
        view.RefreshRequested += (_, _) =>
        {
            requests++;
            Check(!refresh.IsEnabled, "Refresh must be disabled before notification.");
        };
        Expect("Refresh to see", 0);
        Click();
        Expect("Checking", 0, ready: false);
        Click();
        Check(requests == 1, "Overlapping refresh accepted.");

        var input = Rows.ToList();
        view.Apply(PreviewState.Complete(input));
        input.Clear();
        Expect("Select an application", 4);
        Counts(1, 2, 1);
        Check(Descendants<Button>(view).Single() == refresh, "Unexpected action.");
        Check(Text("Reason") == Rows[0].Reason, "Expected the first reason.");
        for (int i = 0; i < Rows.Length; i++)
        {
            var item = (ListBoxItem)list.ItemContainerGenerator.ContainerFromIndex(i);
            var fields = Descendants<TextBlock>(item).Select(block => block.Text).ToArray();
            var row = Rows[i];
            Check(fields.Contains(row.Label) && fields.Contains(row.PathHint ?? "Path unavailable") &&
                  fields.Contains(row.Decision.ToString()) && fields.Contains($"Instances: {row.InstanceCount}"),
                  $"Missing row details at index {i}.");
            list.SelectedIndex = i;
            Layout();
            Check(Text("Reason") == row.Reason, $"Incorrect reason at index {i}.");
        }
        Console.WriteLine("PASS T01 4 rows, 9 instances, 1 eligible, 2 review, 1 excluded, distinct paths and fallback.");

        TextBlock LongLabel() => Descendants<TextBlock>(list).Single(block => block.Text == Rows[^1].Label);
        double wideHeight = LongLabel().ActualHeight;
        Layout(320);
        var label = LongLabel();
        Check(wideHeight > 0 && label.ActualHeight > wideHeight && label.ActualWidth <= 320 &&
              Equals(label.ToolTip, Rows[^1].Label), "Long label must wrap and remain accessible.");
        Layout();

        Click();
        Expect("Checking", 0, ready: false);
        Check(requests == 2, "Second refresh was lost.");
        view.Apply(PreviewState.Complete(Rows));
        Expect("Select an application", 4);
        Counts(1, 2, 1);
        view.Apply(PreviewState.Complete([]));
        Expect("No running applications found.", 0);
        view.Apply(PreviewState.Partial([Rows[1]]));
        Expect("Incomplete results", 1);
        Counts(0, 1, 0);
        Check(Text("Reason") == Rows[1].Reason, "Partial result retained an old reason.");
        view.Apply(PreviewState.Failed);
        Expect("Could not check", 0);
        view.Apply(PreviewState.Partial([]));
        Expect("Incomplete results", 0);
        Console.WriteLine("PASS T02 six states, two refreshes, one overlap rejected, no duplicate or stale rows.");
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
