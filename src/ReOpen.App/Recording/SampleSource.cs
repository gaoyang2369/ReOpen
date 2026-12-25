using System.IO;
using System.Security;
using ReOpen.Core.Recovery;
using ReOpen.Windows.Discovery;
using ReOpen.Windows.Entries;

namespace ReOpen.App.Recording;

internal sealed record SampleCatalog(CaptureStatus Status, Func<string, ImageEvidence?> Resolve)
{
    internal static readonly SampleCatalog Unavailable = new(CaptureStatus.Failed, _ => null);

    internal static SampleCatalog Local(CancellationToken token)
    {
        var catalog = EntryCatalog.Build([
            Environment.GetFolderPath(Environment.SpecialFolder.Programs, Environment.SpecialFolderOption.DoNotVerify),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms, Environment.SpecialFolderOption.DoNotVerify)
        ], token);
        return new(catalog.Diagnostics.Status, catalog.Resolve);
    }
}

// Build on the capture worker. One catalog serves both live image lookups and saved hints.
// There is no independent target verifier in the Windows adapter yet.
internal sealed class SampleSource(
    Func<CancellationToken, SampleCatalog> build,
    Func<Func<string, ImageEvidence?>, ProcessCapture> capture,
    Func<string, TargetAssessment>? assess = null)
{
    internal static SampleSource Local() =>
        new(SampleCatalog.Local, resolve => new WindowsProcessSource(resolve).CaptureDetailed());

    internal (SampleCatalog Catalog, ProcessCapture Capture) Read(CancellationToken token)
    {
        SampleCatalog catalog;
        try { catalog = build(token); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or SecurityException)
        {
            catalog = SampleCatalog.Unavailable;
        }
        token.ThrowIfCancellationRequested();
        return (catalog, capture(catalog.Resolve));
    }

    internal TargetAssessment Assess(string identity)
    {
        try
        {
            var result = assess?.Invoke(identity);
            if (result != null)
                return result.Identity == identity ? result : new(identity, TargetState.Conflicting);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or SecurityException)
        {
            // A read failure cannot establish a missing file.
        }
        return new(identity, TargetState.Unknown);
    }
}
