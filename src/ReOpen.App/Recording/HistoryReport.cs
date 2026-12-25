using ReOpen.App.History;
using ReOpen.Core.Discovery.Classification;
using ReOpen.Core.Snapshots;
using ReOpen.Windows.SnapshotStorage;

namespace ReOpen.App.Recording;

// Keep the displayed lists and the conditional write token from the same read.
internal sealed record HistoryReport(SnapshotStatus Status, string? Revision, SnapshotHistory History)
{
    internal static HistoryReport Read(IHistoryFiles files)
    {
        var read = files.Read();
        var history = read.Status is SnapshotStatus.Loaded or SnapshotStatus.Recovered
            ? SnapshotCodec.Decode(read.Bytes!).History ?? throw new InvalidOperationException()
            : SnapshotHistory.Empty;
        return new(read.Status, read.Revision, history);
    }

    internal bool Writable => !string.IsNullOrWhiteSpace(Revision) &&
        Status is SnapshotStatus.Missing or SnapshotStatus.Loaded or SnapshotStatus.Recovered;

    internal bool CanClearEmpty => Writable && Status is (SnapshotStatus.Loaded or SnapshotStatus.Recovered)
        && History.Latest is null && History.Partial is null;

    internal bool CanDiscard => Status == SnapshotStatus.Corrupt && !string.IsNullOrWhiteSpace(Revision);

    internal HistoryState Present(bool recording, string? notice)
    {
        var lists = Generations().ToArray();
        var source = Status == SnapshotStatus.Recovered ? HistorySource.Backup : HistorySource.Primary;
        var state = Status switch
        {
            SnapshotStatus.Unsupported => HistoryStatus.Unsupported,
            _ when !Writable => HistoryStatus.Error,
            _ when lists.Length == 0 => HistoryStatus.NeverSaved,
            _ => HistoryStatus.Saved
        };
        var detail = Status switch
        {
            SnapshotStatus.Corrupt => "History is damaged. No readable copy remains.",
            SnapshotStatus.TooLarge => "History exceeds the size limit.",
            SnapshotStatus.Unavailable => "Cannot access local history.",
            SnapshotStatus.Recovered => "Recovered from backup. Use Save now to replace the primary.",
            SnapshotStatus.Loaded when lists.Length == 0 => "Loaded an empty history file.",
            _ => ""
        };
        return new(state, lists, recording, source, $"{detail} {notice}".Trim());
    }

    private IEnumerable<HistoryGeneration> Generations()
    {
        foreach (var generation in History.Complete)
        {
            var kind = generation.Id == History.ProtectedId ? GenerationKind.Protected :
                generation == History.Latest ? GenerationKind.Current : GenerationKind.Older;
            yield return Map(generation, kind);
        }
        if (History.Partial is { } partial)
            yield return Map(partial, GenerationKind.Incomplete);
    }

    private static HistoryGeneration Map(SnapshotGeneration item, GenerationKind kind) =>
        new(item.Id.ToString("N"), $"{item.Entries.Length} saved", item.CapturedUtc, kind,
            item.Entries.Select(entry => new HistoryRow(entry.Label, entry.PathHint,
                entry.Decision == Decision.Eligible ? HistoryDecision.Eligible : HistoryDecision.Review,
                DiscoveryMapping.Describe(entry.Reason))), item.OmittedCount);

    internal static string Explain(SkipReason reason) => reason switch
    {
        SkipReason.CaptureFailed => "Capture failed. Nothing saved.",
        SkipReason.PartialRequiresManual => "Incomplete capture skipped. Use Save now for a fresh sample.",
        SkipReason.EmptyPartial => "Empty incomplete capture skipped.",
        SkipReason.AllOmitted => "No usable identities. Nothing saved.",
        SkipReason.EmptyAutomatic => "Empty capture skipped.",
        SkipReason.ConfirmationRequired => "Empty list not saved.",
        SkipReason.Unchanged => "No changes since the last complete save.",
        SkipReason.TooLarge => "Snapshot exceeds the size limit. Nothing saved.",
        _ => "Snapshot skipped."
    };
}
