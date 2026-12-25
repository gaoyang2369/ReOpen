using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ReOpen.App.History;

public partial class SnapshotHistoryView : UserControl
{
    private HistoryState state = new(HistoryStatus.NeverSaved);
    private bool applying;
    private string? preferredKey;

    public SnapshotHistoryView()
    {
        InitializeComponent();
        Apply(state);
    }

    public event EventHandler<bool>? RecordingRequested;
    public event EventHandler? SaveRequested;
    public event EventHandler? ClearRequested;
    public event EventHandler? RetryRequested;
    public event EventHandler<string>? SelectionRequested;

    public string? SelectedKey => (Lists.SelectedItem as HistoryGeneration)?.Key;

    // Complete every action with Apply on the UI thread, including failures.
    public void Apply(HistoryState next)
    {
        ArgumentNullException.ThrowIfNull(next);
        VerifyAccess();
        state = next;
        ShowConfirmation(false);
        var writable = next.Status is HistoryStatus.NeverSaved or HistoryStatus.Saved;
        Record.IsEnabled = writable || next.Recording;
        Record.Content = next.Recording ? "Stop _recording" : "_Record";
        RecordingStatus.Text = next.Recording ? "Recording on" : "Recording off";
        Save.IsEnabled = writable;
        Clear.IsEnabled = next.Status == HistoryStatus.Saved;
        Retry.Visibility = next.Status is HistoryStatus.Error or HistoryStatus.Unsupported
            ? Visibility.Visible : Visibility.Collapsed;

        var message = next.Status switch
        {
            HistoryStatus.Loading => "Loading history…",
            HistoryStatus.NeverSaved => "No snapshots saved yet.",
            HistoryStatus.Unsupported => "Unsupported history version. Your data is unchanged.",
            HistoryStatus.Error => "History operation failed. Retry to reload.",
            _ => "Saved lists"
        };
        var source = next.Source == HistorySource.Backup ? "Local backup" : "Local history";
        Status.Text = $"{source}  ·  {message} {next.Notice}".TrimEnd();

        applying = true;
        try
        {
            Lists.Visibility = next.Generations.Count == 0 ? Visibility.Collapsed : Visibility.Visible;
            Lists.ItemsSource = next.Generations;
            Lists.SelectedItem = next.Generations.FirstOrDefault(item => item.Key == preferredKey)
                ?? next.Generations.FirstOrDefault(item => item.Kind == GenerationKind.Current)
                ?? next.Generations.FirstOrDefault(item => item.Kind != GenerationKind.Incomplete);
            if (next.Status != HistoryStatus.Loading)
                preferredKey = SelectedKey;
            ShowList();
        }
        finally
        {
            applying = false;
        }
    }

    private void SelectList(object sender, SelectionChangedEventArgs e)
    {
        if (applying || !Lists.IsEnabled)
            return;

        preferredKey = SelectedKey;
        ShowList();
        if (preferredKey is string key)
            SelectionRequested?.Invoke(this, key);
    }

    private void ShowList()
    {
        var item = Lists.SelectedItem as HistoryGeneration;
        Summary.Text = item?.Summary ?? (state.Generations.Count > 0 ? "Select a saved list to view it." : "");
        Summary.Visibility = Summary.Text.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        Comparison.Text = item?.Comparison ?? "";
        ComparisonPanel.Visibility = Comparison.Text.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
        if (ReferenceEquals(Applications.ItemsSource, item?.Rows) && item is not null)
            return;
        Applications.ItemsSource = item?.Rows;
        Applications.Visibility = item?.Rows.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        if (item?.Rows.Count > 0)
            Applications.ScrollIntoView(item.Rows[0]);
    }

    private void BeginRequest(string message)
    {
        ShowConfirmation(false);
        Actions.IsEnabled = false;
        Lists.IsEnabled = false;
        Status.Text = message;
    }

    private void ToggleRecording(object sender, RoutedEventArgs e)
    {
        if (!Record.IsEnabled || RecordingRequested is null)
            return;
        BeginRequest(state.Recording ? "Stopping recording…" : "Starting recording…");
        RecordingRequested(this, !state.Recording);
    }

    private void RequestSave(object sender, RoutedEventArgs e)
    {
        if (!Save.IsEnabled || SaveRequested is null)
            return;
        BeginRequest("Saving a fresh snapshot…");
        SaveRequested(this, EventArgs.Empty);
    }

    private void RequestRetry(object sender, RoutedEventArgs e)
    {
        if (!Retry.IsEnabled || Retry.Visibility != Visibility.Visible || RetryRequested is null)
            return;
        BeginRequest("Reloading history…");
        RetryRequested(this, EventArgs.Empty);
    }

    private void ShowConfirmation(bool show)
    {
        Actions.Visibility = show ? Visibility.Collapsed : Visibility.Visible;
        Actions.IsEnabled = !show;
        Lists.IsEnabled = !show;
        Confirmation.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
        Confirmation.IsEnabled = show;
    }

    private void AskToClear(object sender, RoutedEventArgs e)
    {
        if (!Clear.IsEnabled || ClearRequested is null)
            return;
        ShowConfirmation(true);
        Cancel.Focus();
    }

    private void CancelClear(object sender, RoutedEventArgs e)
    {
        if (Confirmation.IsEnabled)
        {
            ShowConfirmation(false);
            Clear.Focus();
        }
    }

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        if (Confirmation.IsEnabled && e.Key == Key.Escape)
        {
            CancelClear(this, e);
            e.Handled = true;
        }
        base.OnPreviewKeyDown(e);
    }

    private void ConfirmClear(object sender, RoutedEventArgs e)
    {
        if (!Confirmation.IsEnabled || ClearRequested is null)
            return;
        BeginRequest("Clearing history…");
        ClearRequested(this, EventArgs.Empty);
    }
}
