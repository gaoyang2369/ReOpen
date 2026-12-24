namespace ReOpen.App.Preview;

public enum PreviewDecision { Eligible, Review, Excluded }

public sealed record PreviewRow(
    string Label, string? PathHint, PreviewDecision Decision, string Reason, int InstanceCount)
{
    public string DisplayPath => string.IsNullOrWhiteSpace(PathHint) ? "Path unavailable" : PathHint;
}

public sealed class PreviewState
{
    public static PreviewState Idle { get; } = new("Refresh to see running applications.", []);
    public static PreviewState Loading { get; } = new("Checking running applications…", []);
    public static PreviewState Failed { get; } = new("Could not check running applications. Try refreshing.", []);

    public static PreviewState Complete(IEnumerable<PreviewRow> rows) =>
        new("Select an application to see why it is listed.", rows, complete: true);

    public static PreviewState Partial(IEnumerable<PreviewRow> rows) =>
        new("Incomplete results. Some applications could not be checked.", rows);

    public string Message { get; }
    public IReadOnlyList<PreviewRow> Rows { get; }
    public int EligibleCount { get; }
    public int ReviewCount { get; }
    public int ExcludedCount { get; }

    private PreviewState(string message, IEnumerable<PreviewRow> rows, bool complete = false)
    {
        // Freeze the grouped rows so counts and selection refer to the same sample.
        Rows = Array.AsReadOnly(rows.ToArray());
        Message = complete && Rows.Count == 0 ? "No running applications found." : message;
        EligibleCount = Rows.Count(row => row.Decision == PreviewDecision.Eligible);
        ReviewCount = Rows.Count(row => row.Decision == PreviewDecision.Review);
        ExcludedCount = Rows.Count(row => row.Decision == PreviewDecision.Excluded);
    }
}
