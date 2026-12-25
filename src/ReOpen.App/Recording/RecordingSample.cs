using ReOpen.App.Preview;
using ReOpen.Core.Discovery.Classification;
using ReOpen.Core.Snapshots;
using ReOpen.Windows.Discovery;

namespace ReOpen.App.Recording;

// Keep the same observation, timestamp and generation ID through empty-list consent.
internal sealed record RecordingSample(PreviewState Preview, SnapshotTransition? Proposal,
    Guid Id, DateTimeOffset Time, IReadOnlyList<ApplicationCandidate> Groups,
    CaptureQuality Quality, SampleCatalog Catalog)
{
    internal static RecordingSample Collect(SampleSource source, TimeProvider clock,
        Guid runId, SnapshotHistory history, SaveIntent? intent, CancellationToken token)
    {
        var (catalog, result) = source.Read(token);
        var time = clock.GetUtcNow();
        token.ThrowIfCancellationRequested();
        var groups = DiscoveryMapping.Group(result);
        var quality = result.Status switch
        {
            CaptureStatus.Complete => CaptureQuality.Complete,
            CaptureStatus.Partial => CaptureQuality.Partial,
            _ => CaptureQuality.Failed
        };
        var id = Guid.NewGuid();
        var proposal = intent is { } save ? history.Propose(runId, id, time, quality, save, groups) : null;
        return new(DiscoveryMapping.Present(result.Status, groups), proposal, id, time, groups, quality, catalog);
    }
}
