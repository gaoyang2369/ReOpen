using System.Collections.Immutable;
using ReOpen.Core.Discovery.Classification;

namespace ReOpen.Core.Snapshots;

public enum CaptureQuality { Failed, Partial, Complete }
public enum SaveIntent { Automatic, Manual, ConfirmedEmpty, Shutdown }
public enum SkipReason
{
    Shutdown, CaptureFailed, PartialRequiresManual, EmptyPartial, AllOmitted,
    EmptyAutomatic, ConfirmationRequired, Unchanged, InvalidInput, TooLarge
}

// Historical classification is descriptive only. Revalidate before any recovery decision.
public sealed record SnapshotEntry(
    string Identity, string PathHint, Decision Decision, ClassificationReason Reason)
{
    public string Label => PathHint[(PathHint.LastIndexOf('\\') + 1)..];
}

public sealed record SnapshotGeneration(
    Guid Id, Guid RunId, DateTimeOffset CapturedUtc, CaptureQuality Quality,
    int OmittedCount, ImmutableArray<SnapshotEntry> Entries);

public sealed record SnapshotTransition(SnapshotHistory History, SkipReason? Skip);

public sealed class SnapshotHistory
{
    public const int RetainedCount = 5;
    public const int MaxEntries = 1024;
    public static SnapshotHistory Empty { get; } = new([], null, null);

    internal SnapshotHistory(ImmutableArray<SnapshotGeneration> complete, Guid? protectedId,
        SnapshotGeneration? partial)
    {
        Complete = complete;
        ProtectedId = protectedId;
        Partial = partial;
    }

    // Commit order, newest first. A sixth element can only be the previous run's pin.
    public ImmutableArray<SnapshotGeneration> Complete { get; }
    public Guid? ProtectedId { get; }
    public SnapshotGeneration? Partial { get; }
    public SnapshotGeneration? Latest => Complete.FirstOrDefault();

    // Supply both IDs and time from the host. Adopt the proposal only after a successful commit.
    public SnapshotTransition Propose(Guid runId, Guid generationId, DateTimeOffset capturedUtc,
        CaptureQuality quality, SaveIntent intent, IReadOnlyCollection<ApplicationCandidate> candidates)
    {
        SnapshotTransition Skip(SkipReason reason) => new(this, reason);

        if (intent == SaveIntent.Shutdown) return Skip(SkipReason.Shutdown);
        if (quality == CaptureQuality.Failed) return Skip(SkipReason.CaptureFailed);
        if (quality == CaptureQuality.Partial && intent == SaveIntent.Automatic)
            return Skip(SkipReason.PartialRequiresManual);
        if (!Enum.IsDefined(quality) || !Enum.IsDefined(intent) || runId == Guid.Empty ||
            generationId == Guid.Empty || capturedUtc.Offset != TimeSpan.Zero ||
            Complete.Any(g => g.Id == generationId) || Partial?.Id == generationId)
            return Skip(SkipReason.InvalidInput);

        if (candidates.Count == 0)
        {
            if (quality == CaptureQuality.Partial) return Skip(SkipReason.EmptyPartial);
            if (intent == SaveIntent.Automatic) return Skip(SkipReason.EmptyAutomatic);
            if (intent != SaveIntent.ConfirmedEmpty) return Skip(SkipReason.ConfirmationRequired);
        }
        else if (intent == SaveIntent.ConfirmedEmpty)
        {
            return Skip(SkipReason.InvalidInput);
        }

        if (candidates.Any(c => c.Role == VerifiedRole.Unknown && c.Identity != null &&
            c.PathHint?.Length > SnapshotProjection.MaxPathLength)) return Skip(SkipReason.TooLarge);

        var entries = SnapshotProjection.Select(candidates);
        if (entries.Length > MaxEntries) return Skip(SkipReason.TooLarge);
        if (entries.IsEmpty && candidates.Count != 0) return Skip(SkipReason.AllOmitted);

        var generation = new SnapshotGeneration(generationId, runId, capturedUtc, quality,
            candidates.Count - entries.Length, entries);
        if (intent == SaveIntent.Automatic && Latest is { } last && last.RunId == runId &&
            last.OmittedCount == generation.OmittedCount &&
            last.Entries.Length == entries.Length &&
            last.Entries.Zip(entries, SnapshotProjection.SameApplication).All(equal => equal))
            return Skip(SkipReason.Unchanged);

        // The partial slot never rotates or evicts a complete record, even when all six are occupied.
        var next = quality == CaptureQuality.Partial
            ? new SnapshotHistory(Complete, ProtectedId, generation)
            : Rotate(generation);
        return SnapshotCodec.Fits(next) ? new(next, null) : Skip(SkipReason.TooLarge);
    }

    private SnapshotHistory Rotate(SnapshotGeneration generation)
    {
        var pin = Latest?.RunId == generation.RunId ? ProtectedId : Latest?.Id;
        var retained = Complete.Where((g, index) => index < RetainedCount - 1 || g.Id == pin);
        return new([generation, .. retained], pin, null);
    }
}
