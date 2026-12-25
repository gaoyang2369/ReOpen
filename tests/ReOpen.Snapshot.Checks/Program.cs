using ReOpen.Core.Discovery.Classification;
using ReOpen.Core.Snapshots;
using static ReOpen.Core.Snapshots.CaptureQuality;
using static ReOpen.Core.Snapshots.SaveIntent;

try
{
    CheckProjection();
    CheckRetention();
    CheckPartial();
    CodecChecks.Run();
    CheckRoundTrip();
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine($"FAIL {error.GetType().Name}: {error.Message}");
    return 1;
}

static void Check(bool condition, string name)
{
    if (!condition) throw new InvalidOperationException(name);
}

static Guid Id(int value) => new(value, 0, 0, new byte[8]);
static DateTimeOffset Clock(int minute) => DateTimeOffset.UnixEpoch.AddMinutes(minute);

static ApplicationCandidate[] Sample(int pid = 10, bool trusted = true)
{
    const string tray = @"C:\Fixture\托盘.exe";
    ProcessFacts[] facts =
    [
        new(new(pid, tray, null), HasVisibleWindow: false),
        new(new(pid + 1, tray.ToLowerInvariant(), pid), HasVisibleWindow: false),
        new(new(pid + 2, @"C:\A\Tool.exe", null)),
        new(new(pid + 3, @"C:\B\Tool.exe", null), trusted, IsSharedHost: false, IsElevated: false),
        new(new(pid + 4, tray, pid), Role: VerifiedRole.Helper),
        new(new(pid + 5, null, null))
    ];
    return ApplicationClassifier.Classify(pid == 10 ? facts : facts.Reverse()).ToArray();
}

static SnapshotGeneration Project(ApplicationCandidate[] groups) =>
    SnapshotHistory.Empty.Propose(Id(1), Id(10), Clock(0), Complete, Manual, groups).History.Latest
        ?? throw new InvalidOperationException("Expected a complete projection");

static void CheckProjection()
{
    var groups = Sample();
    Check(groups.Length == 5 && groups.Sum(g => g.InstanceCount) == 6, "T01 input");
    var saved = Project(groups);
    Check(saved.Entries.Length == 3 && saved.OmittedCount == 2, "T01 projection counts");
    Check(saved.Entries.Select(e => e.Label).SequenceEqual(["Tool.exe", "Tool.exe", "托盘.exe"]),
        "T01 derived labels");
    Check(saved.Entries.Select(e => e.Decision).SequenceEqual(
        [Decision.Review, Decision.Eligible, Decision.Review]), "T01 decisions");
    Check(saved.Entries.All(e => groups.Any(g => g.Identity == e.Identity &&
        g.Decision == e.Decision && g.Reason == e.Reason)), "T01 reasons");
    var shuffled = Sample(200).Reverse().Select(g => g with
        { Label = "private", PathHint = g.PathHint?.ToLowerInvariant() }).ToArray();
    var reordered = Project(shuffled);
    Check(reordered.Entries.Select(e => e.Identity).SequenceEqual(saved.Entries.Select(e => e.Identity))
        && reordered.Entries.All(e => e.Label != "private"), "T01 stable identity");
    Check(Project(Sample(trusted: false)).Entries.Count(e => e.Decision == Decision.Review) == 3,
        "T01 unverified tools");

    var main = groups.Single(g => g.Decision == Decision.Eligible);
    ApplicationCandidate[] suspicious =
    [
        main with { Decision = Decision.Review },
        main with { Identity = "bad" },
        main with { PathHint = @"C:\A\..\Tool.exe" },
        main with { Role = VerifiedRole.Updater },
        main with { Reason = ClassificationReason.SharedHost, Decision = Decision.Review },
        main with { Reason = ClassificationReason.ConflictingEvidence, Decision = Decision.Review }
    ];
    foreach (var row in suspicious)
        Check(SnapshotHistory.Empty.Propose(Id(1), Id(10), Clock(0), Complete, Manual, [row]).Skip
            == SkipReason.AllOmitted, "T01 unsupported group");
    Check(Project([.. groups, main]).Entries.Length == 2, "T01 duplicate main quarantined");
    Console.WriteLine("PASS T01 6 instances, 5 groups, 2 Review, 1 Eligible, 2 omitted. All 3 untrusted retained.");
}

static SnapshotHistory Accept(SnapshotTransition proposal)
{
    Check(proposal.Skip is null, $"Unexpected skip {proposal.Skip}");
    return proposal.History;
}

static void Skipped(SnapshotHistory original, SnapshotTransition result, SkipReason expected)
{
    Check(result.Skip == expected && ReferenceEquals(original, result.History), $"Expected {expected}");
}

static ApplicationCandidate[] Tool(int number) =>
    ApplicationClassifier.Classify([new(new(1, $@"C:\Fixture\Tool{number}.exe", null))]).ToArray();

static SnapshotHistory Seed() =>
    Accept(SnapshotHistory.Empty.Propose(Id(1), Id(10), Clock(0), Complete, Manual, Sample()));

static void CheckRetention()
{
    var a = Seed();
    var b = Id(2);
    Skipped(a, a.Propose(b, Id(10), Clock(1), Complete, Manual, Sample()), SkipReason.InvalidInput);
    Skipped(a, a.Propose(b, Id(11), Clock(1).ToOffset(TimeSpan.FromHours(1)), Complete, Manual, Sample()),
        SkipReason.InvalidInput);
    Skipped(a, a.Propose(b, Id(11), Clock(1), Complete, Automatic, []), SkipReason.EmptyAutomatic);
    Skipped(a, a.Propose(b, Id(11), Clock(1), Complete, Shutdown, Sample()), SkipReason.Shutdown);
    Skipped(a, a.Propose(b, Id(11), Clock(1), Complete, Manual, []), SkipReason.ConfirmationRequired);
    Skipped(a, a.Propose(b, Id(11), Clock(1), Complete, Manual,
        Sample().Where(g => g.Identity is null).ToArray()), SkipReason.AllOmitted);
    Skipped(a, a.Propose(b, Id(11), Clock(1), Complete, ConfirmedEmpty, Sample()), SkipReason.InvalidInput);
    var empty = Accept(a.Propose(b, Id(11), Clock(1), Complete, ConfirmedEmpty, []));
    Check(empty.Latest is { Entries.IsEmpty: true, OmittedCount: 0 } && empty.ProtectedId == Id(10),
        "T02 confirmed empty");

    // A failed publish discards the proposal. Starting again observes only committed history.
    var discarded = Accept(a.Propose(b, Id(11), Clock(1), Complete, Automatic, Sample()));
    Check(discarded.ProtectedId == Id(10) && a.Complete.Length == 1 && a.ProtectedId is null,
        "T02 failed first write");
    var third = Accept(a.Propose(Id(3), Id(12), Clock(2), Complete, Automatic, Sample()));
    Check(third.ProtectedId == Id(10) && third.Complete.Length == 2, "T02 restart after failure");

    var history = a;
    for (var i = 1; i <= 6; i++)
    {
        var groups = Tool(i);
        history = Accept(history.Propose(b, Id(20 + i), Clock(-i), Complete, Automatic, groups));
        groups[0] = groups[0] with { PathHint = groups[0].PathHint!.ToLowerInvariant(), InstanceCount = 3 };
        Skipped(history, history.Propose(b, Id(40 + i), Clock(i), Complete, Automatic, groups),
            SkipReason.Unchanged);
        Check(history.ProtectedId == Id(10) && history.Complete[^1].Id == Id(10), "T02 stable pin");
    }
    Check(history.Complete.Select(g => g.Id).SequenceEqual(new[] { 26, 25, 24, 23, 22, 10 }.Select(Id)),
        "T02 commit order across clock rollback");
    Skipped(history, history.Propose(Id(3), Id(50), Clock(1), Complete, Shutdown, []), SkipReason.Shutdown);
    var isolated = Accept(history.Propose(Id(3), Id(49), Clock(1), Partial, Manual, Sample()));
    Check(isolated.Complete == history.Complete && isolated.ProtectedId == Id(10), "T03 no eviction at capacity");
    var rotated = Accept(history.Propose(Id(3), Id(50), Clock(1), Complete, Automatic, Tool(6)));
    Check(rotated.ProtectedId == Id(26) && rotated.Complete.Length == 5 &&
        rotated.Complete.All(g => g.Id != Id(10)), "T02 repin at next run");
    Console.WriteLine("PASS T02 6 distinct saves, 6 repeats skipped, 5 recent plus 1 pin. Empty and restart passed.");
}

static void CheckPartial()
{
    var a = Seed();
    var b = Id(2);
    Skipped(a, a.Propose(b, Id(11), Clock(1), Failed, Manual, Sample()), SkipReason.CaptureFailed);
    Skipped(a, a.Propose(b, Id(11), Clock(1), Partial, Manual, []), SkipReason.EmptyPartial);
    for (var i = 0; i < 2; i++)
        Skipped(a, a.Propose(b, Id(11), Clock(i), Partial, Automatic, Sample()),
            SkipReason.PartialRequiresManual);
    Skipped(a, a.Propose(b, Id(11), Clock(1), Partial, Manual,
        Sample().Where(g => g.Decision == Decision.Excluded).ToArray()), SkipReason.AllOmitted);

    var first = Accept(SnapshotHistory.Empty.Propose(b, Id(11), Clock(1), Partial, Manual, Sample()));
    Check(first.Latest is null && first.Complete.IsEmpty && first.Partial?.Quality == Partial,
        "T03 no incomplete default");
    var partial = Accept(a.Propose(b, Id(11), Clock(1), Partial, Manual, Sample()));
    var second = Accept(partial.Propose(b, Id(12), Clock(2), Partial, Manual, Tool(1)));
    Check(second.Complete == a.Complete && second.Latest == a.Latest && second.Partial?.Id == Id(12)
        && partial.Partial?.Id == Id(11), "T03 isolated slot");
    Skipped(second, second.Propose(b, Id(13), Clock(3), Failed, Automatic, []), SkipReason.CaptureFailed);
    var later = Sample().Where(g => g.Decision == Decision.Review && g.Identity != null).ToArray();
    var complete = Accept(second.Propose(b, Id(13), Clock(3), Complete, Automatic, later));
    Check(complete.Latest is { Quality: Complete, Entries.Length: 2 } && complete.Partial is null &&
        complete.ProtectedId == a.Latest!.Id && complete.Complete.Length == 2, "T03 complete replacement");
    // Run C publishes only a partial. After another restart D still sees B as the latest complete run.
    var partialOnly = Accept(complete.Propose(Id(3), Id(14), Clock(4), Partial, Manual, Tool(2)));
    var reopened = SnapshotCodec.Decode(SnapshotCodec.Encode(partialOnly)).History
        ?? throw new InvalidOperationException("T03 partial-only restart");
    Check(reopened.ProtectedId == Id(10) && reopened.Latest?.Id == Id(13) &&
        reopened.Partial?.Id == Id(14), "T03 partial-only run preserves A and B");
    Skipped(reopened, reopened.Propose(Id(4), Id(15), Clock(5), Complete, Automatic, []),
        SkipReason.EmptyAutomatic);
    var next = Accept(reopened.Propose(Id(4), Id(16), Clock(6), Complete, Automatic, Tool(3)));
    Check(next.ProtectedId == Id(13) && next.Partial is null && next.Latest?.Id == Id(16),
        "T03 protect B after partial-only C");
    Console.WriteLine("PASS T03 1 isolated slot, 2 complete generations, pin switched only after partial-only restart.");
}

static void CheckRoundTrip()
{
    var history = Seed();
    for (var i = 1; i <= 6; i++)
        history = Accept(history.Propose(Id(2), Id(10 + i), Clock(-i), Complete, Automatic, Tool(i)));
    history = Accept(history.Propose(Id(2), Id(20), Clock(8), Partial, Manual, Sample()));
    var bytes = SnapshotCodec.Encode(history);
    var decoded = SnapshotCodec.Decode(bytes);
    Check(decoded.Verdict == SnapshotVerdict.Valid && decoded.History is { } saved &&
        saved.Complete.Length == 6 && saved.ProtectedId == Id(10) && saved.Partial?.Entries.Length == 3 &&
        saved.Partial.Entries[^1].Label == "托盘.exe" &&
        saved.Partial.Entries.Count(e => e.Decision == Decision.Review) == 2 &&
        SnapshotCodec.Encode(saved).SequenceEqual(bytes), "T04 full retention round trip");

    var empty = Accept(history.Propose(Id(3), Id(22), Clock(9), Complete, ConfirmedEmpty, []));
    Check(SnapshotCodec.Decode(SnapshotCodec.Encode(empty)).History?.Latest?.Entries.IsEmpty == true,
        "T04 saved empty round trip");
    Console.WriteLine($"PASS T04 {bytes.Length} canonical bytes, 6 complete plus 1 partial, Unicode and saved empty.");
}
