using System.Collections.Immutable;
using System.Text;
using ReOpen.Core.Discovery.Classification;

namespace ReOpen.Core.Snapshots;

internal static class SnapshotProjection
{
    internal const int MaxPathLength = 32767;

    // Path spelling, instance counts and input order are not application changes.
    internal static bool SameApplication(SnapshotEntry a, SnapshotEntry b) =>
        a.Identity == b.Identity && a.Decision == b.Decision && a.Reason == b.Reason;

    internal static ImmutableArray<SnapshotEntry> Select(IReadOnlyCollection<ApplicationCandidate> candidates)
    {
        var entries = new SortedDictionary<string, SnapshotEntry?>(StringComparer.Ordinal);
        foreach (var candidate in candidates)
        {
            // Excluded groups are separate roles, even when sharing the main executable.
            if (candidate.Role != VerifiedRole.Unknown || candidate.Identity is null) continue;

            var key = candidate.Identity.ToUpperInvariant();
            var entry = candidate.PathHint is { } path
                ? new SnapshotEntry(candidate.Identity, path, candidate.Decision, candidate.Reason)
                : null;
            // A grouped input should only have one main row per key. Keep ambiguity sticky.
            if (!entries.TryAdd(key, entry) || entry is null || !IsValid(entry) || candidate.InstanceCount <= 0)
                entries[key] = null;
        }
        return [.. entries.Values.OfType<SnapshotEntry>()];
    }

    internal static bool IsValid(SnapshotEntry entry)
    {
        var supported = entry.Decision switch
        {
            Decision.Eligible => entry.Reason == ClassificationReason.DirectEntry,
            Decision.Review => entry.Reason is ClassificationReason.UnverifiedEntry
                or ClassificationReason.Elevated or ClassificationReason.IncompleteEvidence,
            _ => false
        };
        if (!supported || string.IsNullOrEmpty(entry.Identity) || string.IsNullOrEmpty(entry.PathHint) ||
            entry.PathHint.Length > MaxPathLength) return false;

        for (var i = 0; i < entry.PathHint.Length;)
        {
            if (!Rune.TryGetRuneAt(entry.PathHint, i, out var rune)) return false;
            i += rune.Utf16SequenceLength;
        }

        // Reuse discovery's portable parser, including device names and component checks.
        // The synthetic observation validates only the key and normalized display spelling.
        var parsed = ApplicationClassifier.Classify([new(new(0, entry.PathHint, null))])[0];
        return parsed.Identity == entry.Identity && parsed.PathHint == entry.PathHint;
    }
}
