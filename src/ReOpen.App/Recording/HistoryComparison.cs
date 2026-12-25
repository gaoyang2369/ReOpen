using ReOpen.Core.Recovery;
using ReOpen.Core.Snapshots;
using ReOpen.Windows.Discovery;

namespace ReOpen.App.Recording;

internal enum ComparisonStatus { Running, Missing, Review, Unavailable }

internal sealed record ComparisonLine(string Label, string PathHint, ComparisonStatus Decision,
    string Reason, RecoveryRow Result);

internal sealed record HistoryComparison(string Key, long ViewVersion, string Summary,
    IReadOnlyList<ComparisonLine> Rows)
{
    internal static HistoryComparison Create(SnapshotGeneration saved, long version,
        RecordingSample sample, SampleSource source, CancellationToken token)
    {
        var entries = saved.Entries.ToDictionary(entry => entry.Identity, StringComparer.Ordinal);
        var rows = RecoveryComparison.Compare(saved, sample.Groups, sample.Quality, [], []);
        var targets = new List<TargetAssessment>();
        foreach (var row in rows)
        {
            token.ThrowIfCancellationRequested();
            if (row.Presence == Presence.Absent)
                targets.Add(source.Assess(row.Identity));
        }
        if (targets.Any(target => target.State != TargetState.Unknown))
            rows = RecoveryComparison.Compare(saved, sample.Groups, sample.Quality, [], targets);

        var lines = rows.Select(row =>
        {
            var entry = entries[row.Identity];
            var (decision, reason) = Describe(row, sample.Catalog);
            return new ComparisonLine(entry.Label, entry.PathHint, decision, reason, row);
        }).ToArray();

        int Count(ComparisonStatus status) => lines.Count(line => line.Decision == status);
        var catalog = sample.Catalog.Status switch
        {
            CaptureStatus.Complete => "",
            CaptureStatus.Partial => " · Partial shortcut catalog",
            _ => " · Shortcuts unavailable"
        };
        var absent = rows.Count(row => row.Presence == Presence.Absent);
        var summary = $"{Count(ComparisonStatus.Running)} running  ·  {Count(ComparisonStatus.Missing)} missing" +
            $"  ·  {Count(ComparisonStatus.Review)} review  ·  {Count(ComparisonStatus.Unavailable)} unavailable\n" +
            $"{sample.Quality} scan  ·  {sample.Time.ToLocalTime():yyyy-MM-dd HH:mm:ss zzz}  ·  {absent} absent{catalog}";
        return new(saved.Id.ToString("N"), version, summary, lines);
    }

    private static (ComparisonStatus, string) Describe(RecoveryRow row, SampleCatalog catalog)
    {
        if (row.Presence == Presence.Present)
            return (ComparisonStatus.Running, "Found in the current scan.");
        if (row.WouldReopen)
            return (ComparisonStatus.Missing, "Not running. Verified for simulation only.");
        if (row.Presence != Presence.Absent)
            return (ComparisonStatus.Review, row.Presence switch
            {
                Presence.IncompleteHistory => "The saved list is incomplete.",
                Presence.IncompleteCapture => "The current scan is incomplete.",
                Presence.FailedCapture => "The scan failed. Refresh to check again.",
                Presence.UnknownIdentity => "An unidentified process could be this app.",
                Presence.Ambiguous => "Current observations conflict for this app.",
                _ => "The saved identity could not be verified."
            });

        if (row.Target == TargetReason.Missing)
            return (ComparisonStatus.Unavailable, "Not running. The target file is missing.");

        var reason = row.Target switch
        {
            TargetReason.Excluded => "This app is excluded.",
            TargetReason.Stale => "Target evidence has expired.",
            TargetReason.MetadataChanged => "The target has changed.",
            TargetReason.Conflicting => "Target evidence conflicts.",
            TargetReason.SharedHost => "The target is a shared host.",
            TargetReason.Elevated => "The target requires elevated permissions.",
            TargetReason.IdentityMismatch => "The verified app differs from the saved app.",
            TargetReason.SimulationNotAllowed => "Simulation is not allowed.",
            _ when catalog.Resolve(row.Identity)?.HasDirectEntry == true =>
                "A shortcut alone cannot verify the app.",
            _ => "No independent target verification is available."
        };
        return (ComparisonStatus.Review, $"Not running. {reason}");
    }
}
