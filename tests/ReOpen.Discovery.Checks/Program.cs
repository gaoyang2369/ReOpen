using System.Windows.Threading;
using ReOpen.App;
using ReOpen.App.Preview;
using ReOpen.Core.Discovery.Classification;
using ReOpen.Windows.Discovery;
using static ReOpen.App.Preview.PreviewDecision;
using static ReOpen.Core.Discovery.Classification.ClassificationReason;

namespace ReOpen.Discovery.Checks;

internal static partial class Program
{
    private const string Tray = @"C:\Tools\Tray.exe";
    private const string North = @"C:\North\Tool.exe";
    private const string South = @"C:\South\Tool.exe";
    private const string Browser = @"C:\Web\Browser.exe";
    private const string Direct = "A direct application entry was verified.";
    private const string Unknown = "No direct application entry was verified.";
    private const string Maintenance = "This process installs or updates software.";

    private sealed record Expected(string? Identity, ClassificationReason Reason, PreviewRow Row);

    // Service tokens must be filtered before classification. Test the defensive Core role separately.
    private static readonly Expected[] Matrix =
    [
        new(null, MissingPath, new("Unknown application", null, Review, "The application path is unavailable.", 1)),
        new(null, SharedHost, new("Host.exe", @"C:\Tools\Host.exe", Review,
            "This shared host may run different applications.", 1)),
        new(@"C:\NORTH\TOOL.EXE", DirectEntry, new("Tool.exe", North, Eligible, Direct, 1)),
        new(@"C:\SOUTH\TOOL.EXE", UnverifiedEntry, new("Tool.exe", South, Review, Unknown, 1)),
        new(@"C:\TOOLS\TRAY.EXE", DirectEntry, new("Tray.exe", Tray, Eligible, Direct, 1)),
        new(@"C:\TOOLS\UPDATE.EXE", VerifiedInstaller, new("Update.exe", @"C:\Tools\Update.exe",
            Excluded, Maintenance, 1)),
        new(@"C:\WEB\BROWSER.EXE", DirectEntry, new("Browser.exe", Browser, Eligible, Direct, 2)),
        new(@"C:\WEB\HELPER.EXE", VerifiedHelper, new("Helper.exe", @"C:\Web\Helper.exe",
            Excluded, "This helper is managed by another application.", 1))
    ];

    private static FixtureReader ReferenceReader() => new(
        new(10, Path: Tray, Window: WindowState.Hidden),
        new(11, Path: North), new(12, Path: South),
        new(13, Path: Browser), new(14, Path: @"c:\web\browser.exe"),
        new(15, Path: @"C:\Web\Helper.exe", Parent: 13, Created: 30),
        new(16, Service: true), new(17, Path: @"C:\Tools\Update.exe"),
        new(18, Path: @"C:\Tools\Host.exe"), new(19, DenyPath: true));

    private static ImageEvidence? Resolve(string path) => path switch
    {
        South => null,
        @"C:\Tools\Host.exe" => new(path, true, IsSharedHost: true),
        @"C:\Web\Helper.exe" => new(path, true, IsHelper: true, IsSharedHost: false),
        @"C:\Tools\Update.exe" => new(path, true, IsInstallerOrUpdater: true, IsSharedHost: false),
        _ => new(path, true, IsSharedHost: false)
    };

    [STAThread]
    private static int Main()
    {
        SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext());
        try
        {
            CheckMatrix();
            CheckBoundaries();
            CheckIdentity();
            CheckReasons();
            CheckLayout();
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(error);
            return 1;
        }
    }

    private static void CheckMatrix()
    {
        var reader = ReferenceReader();
        var source = new WindowsProcessSource(reader, Resolve);
        ProcessCapture? sample = null;
        using var host = new PreviewHost(() => sample = source.CaptureDetailed());
        host.Expect("Refresh to see", 0);
        Check(reader.Samples == 0, "Unexpected startup scan.");
        host.Refresh("Incomplete results", 8);
        Check(reader.Samples == 1 && reader.Handles == 0 && sample?.Rows.Count == 9, "Unexpected reference input.");
        var groups = ApplicationClassifier.Classify(sample!.Rows.Select(DiscoveryMapping.ToFacts));
        Check(groups.Select(group => (group.Identity, group.Reason))
            .SequenceEqual(Matrix.Select(item => (item.Identity, item.Reason))), "Incorrect identities or reasons.");
        Check(host.Rows.SequenceEqual(Matrix.Select(item => item.Row)), "Incorrect reference rows.");
        host.Counts(3, 3, 2);
        for (int i = 0; i < Matrix.Length; i++)
            host.Select(i, Matrix[i].Row.Reason);

        Console.WriteLine("PASS T01 10 slots, 9 instances, 8 groups (3 eligible, 3 review, 2 excluded), 8 reasons.");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }
}
