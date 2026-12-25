using ReOpen.Core.Discovery.Classification;
using ReOpen.Core.Snapshots;
using static ReOpen.Core.Recovery.RecoveryComparison;

namespace ReOpen.Core.Recovery;

internal sealed class LiveEvidence
{
    private readonly Dictionary<string, ClassificationReason> present = new(StringComparer.Ordinal);
    private readonly HashSet<string> ambiguous = new(StringComparer.Ordinal);
    private readonly bool unidentified;

    internal LiveEvidence(IEnumerable<ApplicationCandidate> current)
    {
        foreach (var row in current)
        {
            var key = Key(row.Identity);
            var path = Key(row.PathHint);
            if (key.Length > 0 && key == path && row.InstanceCount > 0)
            {
                // A verified helper has its own role even when it shares an executable.
                if (row is { Role: VerifiedRole.Helper, Decision: Decision.Excluded,
                    Reason: ClassificationReason.VerifiedHelper } && IsUsableKey(key)) continue;

                if (row.Role == VerifiedRole.Unknown && SnapshotProjection.IsValid(
                    new SnapshotEntry(key, row.PathHint!, row.Decision, row.Reason)))
                {
                    if (!present.TryAdd(key, row.Reason) && present[key] != row.Reason)
                        ambiguous.Add(key);
                    continue;
                }
            }

            // Neither side of a contradictory path/key pair can safely be called absent.
            ambiguous.Add(key);
            ambiguous.Add(path);
            // Without even one usable key, the observation could be any missing app.
            if (!IsUsableKey(key) && !IsUsableKey(path)) unidentified = true;
        }
    }

    // Validate only the key through the same portable path rules used by history.
    private static bool IsUsableKey(string key) => SnapshotProjection.IsValid(
        new SnapshotEntry(key, key, Decision.Review, ClassificationReason.UnverifiedEntry));

    internal Presence Resolve(string key, CaptureQuality history, CaptureQuality current)
    {
        if (ambiguous.Contains(key)) return Presence.Ambiguous;
        if (present.ContainsKey(key)) return Presence.Present;
        if (history != CaptureQuality.Complete) return Presence.IncompleteHistory;
        if (current == CaptureQuality.Failed) return Presence.FailedCapture;
        if (current != CaptureQuality.Complete) return Presence.IncompleteCapture;
        return unidentified ? Presence.UnknownIdentity : Presence.Absent;
    }
}
