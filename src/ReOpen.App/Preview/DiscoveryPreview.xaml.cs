using System.Windows;
using System.Windows.Controls;

namespace ReOpen.App.Preview;

public partial class DiscoveryPreview : UserControl
{
    public DiscoveryPreview()
    {
        InitializeComponent();
        Apply(PreviewState.Idle);
    }

    // The host completes each request by applying a result on the UI thread.
    public event EventHandler? RefreshRequested;

    public void Apply(PreviewState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        Surface.DataContext = state;
        RefreshButton.IsEnabled = state != PreviewState.Loading;
    }

    private void RequestRefresh(object sender, RoutedEventArgs e)
    {
        if (!RefreshButton.IsEnabled || RefreshRequested is null)
            return;

        Apply(PreviewState.Loading);
        RefreshRequested.Invoke(this, EventArgs.Empty);
    }
}
