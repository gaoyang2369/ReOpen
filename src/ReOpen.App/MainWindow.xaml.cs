using System.Runtime.CompilerServices;
using System.Windows;
using ReOpen.App.Preview;
using ReOpen.Windows.Discovery;

[assembly: InternalsVisibleTo("ReOpen.Windows.Checks")]

namespace ReOpen.App;

public partial class MainWindow : Window
{
    private readonly Func<ProcessCapture> capture;
    private bool closed;

    public MainWindow() : this(new WindowsProcessSource().CaptureDetailed) { }

    internal MainWindow(Func<ProcessCapture> capture)
    {
        this.capture = capture;
        InitializeComponent();
    }

    private async void Refresh(object? sender, EventArgs e)
    {
        // The view disables refresh before raising this event and stays busy until Apply.
        PreviewState result;
        try
        {
            result = await Task.Run(() => DiscoveryMapping.Present(capture()));
        }
        catch (Exception)
        {
            // Cancellation and read errors must allow retry without exposing local details.
            result = PreviewState.Failed;
        }

        if (!closed)
            PreviewView.Apply(result);
    }

    protected override void OnClosed(EventArgs e)
    {
        closed = true;
        PreviewView.RefreshRequested -= Refresh;
        base.OnClosed(e);
    }
}
