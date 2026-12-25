using System.Collections.Immutable;
using ReOpen.Core.Discovery.Classification;
using ReOpen.Core.Snapshots;

namespace ReOpen.Core.ManualReopen;

public sealed record CurrentSample(
    CaptureQuality Quality, ImmutableArray<ApplicationCandidate> Applications,
    ImmutableArray<string> Exclusions);

public sealed record FileChoice(string Identity, string SelectedPath);

public enum ApplicationRole { Unknown, DirectApplication, Helper, Service, Installer, Updater }

// Independent evidence for an exact image. Never derive this from the user's selection.
public sealed record ApplicationProof(
    string Identity, string Sha256, ApplicationRole Role, bool? IsSharedHost, bool? IsElevated);

public sealed record CheckedFile(string ResolvedPath, string Sha256, string Revision, ApplicationProof? Proof);

// Keep the inspected file open through the request. Only the service owns this lease.
public interface IReopenTarget : IDisposable
{
    CheckedFile File { get; }

    // Query the independent source again for this open file, never the inspection snapshot.
    ApplicationProof? ReadCurrentProof();
    bool RequestStart(CancellationToken cancellation);
}

public enum ReopenStatus
{
    NotSelected, Excluded, Present, Uncertain, UnsafeTarget, Ready,
    Stale, Changed, Cancelled, AlreadyUsed, Failed, Unconfirmed, Observed
}

public sealed record ReopenItem(string Identity, ReopenStatus Status, CheckedFile? Target = null);

public sealed class ReopenBatch
{
    private Func<IEnumerable<string>, CancellationToken, ImmutableArray<ReopenItem>>? run;

    internal ReopenBatch(Guid generationId, ImmutableArray<ReopenItem> items,
        Func<IEnumerable<string>, CancellationToken, ImmutableArray<ReopenItem>> run)
    {
        GenerationId = generationId;
        Items = items;
        this.run = run;
    }

    public Guid GenerationId { get; }
    public ImmutableArray<ReopenItem> Items { get; }

    // Consume even an empty, cancelled or failed confirmation. Never retry a previous attempt.
    public ImmutableArray<ReopenItem> ConfirmAndRun(
        IEnumerable<string> confirmedIdentities, CancellationToken cancellation = default)
    {
        var execute = Interlocked.Exchange(ref run, null);
        return execute is null
            ? [.. Items.Select(item => item with { Status = ReopenStatus.AlreadyUsed })]
            : execute(confirmedIdentities, cancellation);
    }
}
