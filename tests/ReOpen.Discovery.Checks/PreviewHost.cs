using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using ReOpen.App;
using ReOpen.App.Preview;
using ReOpen.Windows.Discovery;

namespace ReOpen.Discovery.Checks;

internal static partial class Program
{
    // Exercise the actual XAML and button on an unshown STA window.
    private sealed class PreviewHost : IDisposable
    {
        private readonly MainWindow window;
        private readonly DiscoveryPreview view;
        private readonly Button button;
        private readonly ListBox list;
        private readonly ManualResetEventSlim release = new();
        private int calls;
        private int accepted;

        public PreviewHost(Func<ProcessCapture> capture)
        {
            var dispatcher = Dispatcher.CurrentDispatcher;
            window = new MainWindow(() =>
            {
                Interlocked.Increment(ref calls);
                Check(!dispatcher.CheckAccess(), "Capture blocked the dispatcher.");
                Check(release.Wait(TimeSpan.FromSeconds(5)), "Dispatcher did not release the capture.");
                return capture();
            });
            view = (DiscoveryPreview)window.Content;
            button = (Button)view.FindName("RefreshButton");
            list = (ListBox)view.FindName("Applications");
        }

        public PreviewRow[] Rows => list.Items.Cast<PreviewRow>().ToArray();
        private string Text(string name) => ((TextBlock)view.FindName(name)).Text;

        public void Refresh(string message, int count)
        {
            Check(button.IsEnabled, "Refresh was disabled.");
            accepted++;
            release.Reset();
            Click();
            try
            {
                Click();
                Layout();
                Check(!button.IsEnabled && Text("Status") == PreviewState.Loading.Message &&
                      list.Items.Count == 0 && Text("Reason") == "", "Incorrect loading state.");
            }
            finally
            {
                release.Set();
            }
            var timer = Stopwatch.StartNew();
            while (!button.IsEnabled && timer.Elapsed < TimeSpan.FromSeconds(10))
                view.Dispatcher.Invoke(DispatcherPriority.ContextIdle, new Action(() => { }));
            Expect(message, count);
            Check(calls == accepted, "Expected one detailed capture per refresh.");
        }

        private void Click() => button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

        public void Expect(string message, int count)
        {
            Layout();
            Check(button.IsEnabled && Text("Status").StartsWith(message, StringComparison.Ordinal) &&
                  list.Items.Count == count, $"Expected {message} with {count} rows.");
            if (count == 0)
                Check(list.SelectedItem is null && Text("Reason") == "", "Stale selection or reason.");
        }

        public void Counts(int eligible, int review, int excluded) =>
            Check(Text("Eligible") == $"Eligible  {eligible}" && Text("Review") == $"Review  {review}" &&
                  Text("Excluded") == $"Excluded  {excluded}", "Incorrect summary.");

        public void Select(int index, string reason)
        {
            list.SelectedIndex = index;
            list.ScrollIntoView(list.SelectedItem);
            Layout();
            Check(list.SelectedIndex == index && Text("Reason") == reason, "Incorrect selection reason.");
        }

        private void Layout()
        {
            // Reserve space for the frame and caption at the host minimum.
            var size = new Size(window.MinWidth - 32, window.MinHeight - 64);
            view.Measure(size);
            view.Arrange(new Rect(size));
            view.UpdateLayout();
            view.Dispatcher.Invoke(DispatcherPriority.ContextIdle, new Action(() => { }));
        }

        public void CheckLongReason()
        {
            string reason = new('W', 320);
            var rows = Matrix.Select(item => item.Row with { Reason = reason });
            view.Apply(PreviewState.Partial(rows));
            Expect("Incomplete results", Matrix.Length);
            Select(0, reason);
            Select(Matrix.Length - 1, reason);
            Check(list.ActualHeight >= 96 && list.ActualWidth > 0 &&
                  list.ItemContainerGenerator.ContainerFromIndex(list.SelectedIndex) is ListBoxItem { ActualHeight: > 0 },
                "List collapsed at the minimum size.");
            Console.WriteLine($"PASS T04 minimum {window.MinWidth} x {window.MinHeight} DIP, " +
                $"list {list.ActualHeight:F1} DIP, 320-character reason and last selection.");
        }

        public void Dispose()
        {
            window.Close();
            release.Dispose();
        }
    }
}
