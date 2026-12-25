namespace ReOpen.App.History;

public enum HistoryStatus { Loading, NeverSaved, Saved, Unsupported, Error }
public enum HistorySource { Primary, Backup }
public enum GenerationKind { Current, Protected, Older, Incomplete }
public enum HistoryDecision { Review, Eligible }

public sealed record HistoryRow(string Label, string PathHint, HistoryDecision Decision, string Reason);

public sealed class HistoryGeneration
{
    public HistoryGeneration(string key, string label, DateTimeOffset capturedAt, GenerationKind kind,
        IEnumerable<HistoryRow> rows, int omitted = 0, string? comparison = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentOutOfRangeException.ThrowIfNegative(omitted);
        if (!Enum.IsDefined(kind))
            throw new ArgumentOutOfRangeException(nameof(kind));
        Key = key;
        Kind = kind;
        Rows = Array.AsReadOnly(rows.ToArray());
        Comparison = comparison;
        Title = $"{kind}  ·  {capturedAt.ToLocalTime():yyyy-MM-dd HH:mm:ss zzz} local  ·  {label}";
        var quality = kind == GenerationKind.Incomplete ? "Incomplete" : "Complete";
        Summary = $"{quality}  ·  {Rows.Count} saved  ·  {omitted} omitted";
    }

    public string Key { get; }
    public GenerationKind Kind { get; }
    public string Title { get; }
    public string Summary { get; }
    public IReadOnlyList<HistoryRow> Rows { get; }
    public string? Comparison { get; }
}

// The host supplies a complete presentation snapshot and a short, user-safe notice.
public sealed class HistoryState
{
    public HistoryState(HistoryStatus status, IEnumerable<HistoryGeneration>? generations = null,
        bool recording = false, HistorySource source = HistorySource.Primary, string? notice = null)
    {
        if (!Enum.IsDefined(status))
            throw new ArgumentOutOfRangeException(nameof(status));
        if (!Enum.IsDefined(source))
            throw new ArgumentOutOfRangeException(nameof(source));
        Generations = Array.AsReadOnly(generations?.ToArray() ?? []);
        if (Generations.Select(item => item.Key).Distinct(StringComparer.Ordinal).Count() != Generations.Count)
            throw new ArgumentException("Generation keys must be unique.", nameof(generations));
        if (status == HistoryStatus.Saved && Generations.Count == 0)
            throw new ArgumentException("A saved list needs a generation, even when empty.", nameof(generations));
        if (Generations.Count > 0 && status is not (HistoryStatus.Saved or HistoryStatus.Error))
            throw new ArgumentException("Only saved or last known history can contain lists.", nameof(generations));

        Status = status;
        Recording = recording;
        Source = source;
        Notice = notice;
    }

    public HistoryStatus Status { get; }
    public IReadOnlyList<HistoryGeneration> Generations { get; }
    public bool Recording { get; }
    public HistorySource Source { get; }
    public string? Notice { get; }
}
