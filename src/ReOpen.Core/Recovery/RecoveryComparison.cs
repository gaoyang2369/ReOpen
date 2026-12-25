using System.Collections.Immutable;
using ReOpen.Core.Discovery.Classification;
using ReOpen.Core.Snapshots;

namespace ReOpen.Core.Recovery;

public static class RecoveryComparison
{
    // Use the same comparison with a new sample and new assessments for a final recheck.
    public static ImmutableArray<RecoveryRow> Compare(
        SnapshotGeneration history,
        IEnumerable<ApplicationCandidate> current,
        CaptureQuality quality,
        IEnumerable<string> exclusions,
        IEnumerable<TargetAssessment> assessments)
    {
        var live = new LiveEvidence(current);
        var excluded = exclusions.Select(Key).ToHashSet(StringComparer.Ordinal);
        var targets = assessments.Select(Normalize).GroupBy(a => a.Identity, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => Assess(g.Key, g), StringComparer.Ordinal);

        var invalid = history.Id == Guid.Empty || history.RunId == Guid.Empty ||
            history.CapturedUtc.Offset != TimeSpan.Zero || history.OmittedCount < 0 ||
            history.Entries.Length > SnapshotHistory.MaxEntries ||
            history.OmittedCount > int.MaxValue - history.Entries.Length;

        return [.. history.Entries.GroupBy(e => Key(e.Identity), StringComparer.Ordinal)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(group =>
            {
                var key = group.Key;
                var presence = invalid || group.Count() != 1 || !SnapshotProjection.IsValid(group.First())
                    ? Presence.InvalidHistory
                    : live.Resolve(key, history.Quality, quality);
                var target = excluded.Contains(key) ? TargetReason.Excluded
                    : targets.GetValueOrDefault(key, TargetReason.Unverified);
                return new RecoveryRow(key, presence, target);
            })];
    }

    internal static string Key(string? value) => value?.Replace('/', '\\').ToUpperInvariant() ?? "";

    private static TargetAssessment Normalize(TargetAssessment assessment) => assessment with
    {
        Identity = Key(assessment.Identity),
        VerifiedApplicationIdentity = assessment.VerifiedApplicationIdentity is { } id ? Key(id) : null
    };

    private static TargetReason Assess(string key, IEnumerable<TargetAssessment> group)
    {
        var first = group.First();
        if (group.Any(a => a != first)) return TargetReason.Conflicting;
        return first.State switch
        {
            TargetState.Missing => TargetReason.Missing,
            TargetState.Stale => TargetReason.Stale,
            TargetState.MetadataChanged => TargetReason.MetadataChanged,
            TargetState.Conflicting => TargetReason.Conflicting,
            TargetState.Current when first.IsSharedHost == true => TargetReason.SharedHost,
            TargetState.Current when first.IsElevated == true => TargetReason.Elevated,
            TargetState.Current when first.VerifiedApplicationIdentity is null => TargetReason.Unverified,
            TargetState.Current when first.VerifiedApplicationIdentity != key => TargetReason.IdentityMismatch,
            TargetState.Current when first.IsSharedHost != false || first.IsElevated != false => TargetReason.Unverified,
            TargetState.Current when !first.AllowSimulation => TargetReason.SimulationNotAllowed,
            TargetState.Current => TargetReason.ConfirmedForSimulation,
            _ => TargetReason.Unverified
        };
    }
}
