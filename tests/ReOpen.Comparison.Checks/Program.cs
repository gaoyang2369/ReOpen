using ReOpen.Core.Discovery.Classification;
using ReOpen.Core.Recovery;
using ReOpen.Core.Snapshots;
using static ReOpen.Core.Recovery.Presence;
using static ReOpen.Core.Recovery.TargetReason;
using static ReOpen.Core.Snapshots.CaptureQuality;

internal static class Program
{
    private const string A = @"C:\A\TOOL.EXE";
    private const string B = @"C:\B\TOOL.EXE";
    private const string Tray = @"C:\TRAY\HIDDEN.EXE";

    private static int Main()
    {
        try
        {
            CheckIdentities();
            CheckTargets();
            CheckRecheck();
            CheckOrder();
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine($"FAIL {error.GetType().Name}: {error.Message}");
            return 1;
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private static ApplicationCandidate[] Sample() => [.. ApplicationClassifier.Classify([
        new(new(1, Tray, null), HasVisibleWindow: false),
        new(new(2, Tray.ToLowerInvariant(), 1), HasVisibleWindow: false),
        new(new(3, A, null)),
        new(new(4, B, null), HasDirectEntry: true, IsSharedHost: false, IsElevated: false),
        new(new(5, Tray, 1), Role: VerifiedRole.Helper),
        new(new(6, null, null))
    ])];

    private static ApplicationCandidate Group(string? path, VerifiedRole role = VerifiedRole.Unknown) =>
        ApplicationClassifier.Classify([new(new(100, path, null), Role: role)]).Single();

    private static SnapshotHistory Save(ApplicationCandidate[] groups, CaptureQuality quality = Complete) =>
        SnapshotHistory.Empty.Propose(new Guid(1, 0, 0, new byte[8]), new Guid(2, 0, 0, new byte[8]),
            DateTimeOffset.UnixEpoch, quality, SaveIntent.Manual, groups).History;

    private static TargetAssessment Proof(string key) =>
        new(key, TargetState.Current, key, IsSharedHost: false, IsElevated: false, AllowSimulation: true);

    private static void CheckIdentities()
    {
        var groups = Sample();
        var saved = Save(groups).Latest!;
        Check(groups.Length == 5 && groups.Sum(g => g.InstanceCount) == 6 &&
            saved.OmittedCount == 2 && saved.Entries.Select(e => e.Decision)
                .SequenceEqual([Decision.Review, Decision.Eligible, Decision.Review]), "T01 shared fixture");

        var tray = Group(Tray.ToLowerInvariant());
        var helper = Group(Tray, VerifiedRole.Helper);
        var portable = Group(A.ToLowerInvariant());
        var moved = Group(@"D:\B\Tool.exe");
        var later = RecoveryComparison.Compare(saved, [tray, helper, portable, moved], Complete, [], []);
        Check(later.SequenceEqual([
            new RecoveryRow(A, Present, Unverified),
            new RecoveryRow(B, Absent, Unverified),
            new RecoveryRow(Tray, Present, Unverified)
        ]), "T01 ordered presence after PID, case, count and drive changes");

        var duplicate = RecoveryComparison.Compare(saved, [helper, helper, portable, portable], Complete,
            [], [Proof(Tray), Proof(Tray), new(B, TargetState.Missing)]);
        Check(duplicate.SequenceEqual([
            new RecoveryRow(A, Present, Unverified),
            new RecoveryRow(B, Absent, Missing),
            new RecoveryRow(Tray, Absent, ConfirmedForSimulation)
        ]) && duplicate.Count(r => r.WouldReopen) == 1, "T01 helper alone and retired target");

        foreach (var unclear in new[]
        {
            helper with { Role = VerifiedRole.Unknown },
            tray with { InstanceCount = 0 },
            tray with { Reason = ClassificationReason.ConflictingEvidence },
            Group(Tray, VerifiedRole.Service),
            tray with { Identity = null },
            tray with { PathHint = null }
        })
        {
            var row = RecoveryComparison.Compare(saved, [unclear], Complete, [], [Proof(Tray)]).Last();
            Check(row.Presence == Ambiguous && !row.WouldReopen, "T01 ambiguous role or path");
        }

        var conflict = RecoveryComparison.Compare(saved,
            [portable, portable with { Decision = Decision.Eligible, Reason = ClassificationReason.DirectEntry }],
            Complete, [], [Proof(A)]).First();
        Check(conflict.Presence == Ambiguous && !conflict.WouldReopen, "T01 inconsistent duplicate mains");
        var mismatch = RecoveryComparison.Compare(saved, [portable with { Identity = B }], Complete,
            [], [Proof(A), Proof(B)]);
        Check(mismatch.Take(2).All(r => r.Presence == Ambiguous && !r.WouldReopen),
            "T01 quarantine both sides of mismatch");
        Console.WriteLine("PASS T01 6 instances, 5 groups, 3 saved, 2 omitted. Later 2 present, 1 absent. Helper held apart.");
    }

    private static void CheckTargets()
    {
        var saved = Save(Sample()).Latest!;
        var proof = Proof(B);
        (TargetAssessment[] Facts, TargetReason Expected)[] cases =
        [
            ([], Unverified),
            ([Proof(A)], Unverified),
            ([new(B, TargetState.Current)], Unverified),
            ([proof with { State = TargetState.Unknown }], Unverified),
            ([proof with { State = TargetState.Stale }], Stale),
            ([proof with { State = TargetState.Missing }], Missing),
            ([proof with { State = TargetState.MetadataChanged }], MetadataChanged),
            ([proof with { State = TargetState.Conflicting }], Conflicting),
            ([proof with { IsSharedHost = true }], SharedHost),
            ([proof with { IsElevated = true }], Elevated),
            ([proof with { VerifiedApplicationIdentity = null }], Unverified),
            ([proof with { VerifiedApplicationIdentity = A }], IdentityMismatch),
            ([proof with { VerifiedApplicationIdentity = "TOOL.EXE" }], IdentityMismatch),
            ([proof with { IsSharedHost = null }], Unverified),
            ([proof with { IsElevated = null }], Unverified),
            ([proof with { AllowSimulation = false }], SimulationNotAllowed),
            ([proof, new(B.ToLowerInvariant(), TargetState.Missing)], Conflicting)
        ];
        foreach (var (facts, expected) in cases)
        {
            var row = RecoveryComparison.Compare(saved, [], Complete, [], facts)[1];
            Check(row == new RecoveryRow(B, Absent, expected) && !row.WouldReopen, $"T02 expected {expected}");
            var denied = RecoveryComparison.Compare(saved, [], Complete, [B.ToLowerInvariant()], facts)[1];
            Check(denied.Target == Excluded && !denied.WouldReopen, "T02 exclusion precedence");
        }

        var excluded = RecoveryComparison.Compare(saved, [Group(A)], Complete, [A, B], [Proof(A), proof]);
        Check(excluded[0] == new RecoveryRow(A, Present, Excluded) &&
            excluded[1] == new RecoveryRow(B, Absent, Excluded) && !excluded.Any(r => r.WouldReopen),
            "T02 exclusion independent of presence and proof");

        var invalid = RecoveryComparison.Compare(saved with { Id = Guid.Empty }, [], Complete, [], [proof]);
        Check(invalid.All(r => r.Presence == InvalidHistory && !r.WouldReopen), "T02 invalid generation");

        var eligible = saved.Entries[1];
        foreach (var entries in new SnapshotEntry[][]
        {
            [eligible with { PathHint = A }],
            [eligible with { Reason = ClassificationReason.VerifiedHelper }],
            [eligible with { Decision = Decision.Review }],
            [eligible, eligible]
        })
        {
            var tampered = saved with { Entries = [.. entries] };
            var row = RecoveryComparison.Compare(tampered, [], Complete, [], [proof]).Single();
            Check(row.Presence == InvalidHistory && !row.WouldReopen, "T02 invalid historical evidence");
        }
        Console.WriteLine($"PASS T02 {cases.Length} holds repeated with exclusions, 1 invalid generation and 4 invalid entry sets, 0 proposals.");
    }

    // One explicit simulation. A fresh comparison is required for each original proposal.
    private static List<string> Deliver(IEnumerable<RecoveryRow> proposed, Func<IEnumerable<RecoveryRow>> refresh)
    {
        var receipts = new List<string>();
        foreach (var row in proposed.Where(r => r.WouldReopen))
        {
            if (refresh().Any(next => next.Identity == row.Identity && next.WouldReopen))
                receipts.Add(row.Identity);
        }
        return receipts;
    }

    private static void CheckRecheck()
    {
        var saved = Save(Sample()).Latest!;
        var partial = Save(Sample(), Partial).Partial!;
        TargetAssessment[] proof = [Proof(A), Proof(B), Proof(Tray)];
        ApplicationCandidate[] later = [Group(A), Group(Tray)];

        foreach (var (history, quality, reason) in new[]
        {
            (saved, Partial, IncompleteCapture),
            (saved, Failed, FailedCapture),
            (partial, Complete, IncompleteHistory),
            (saved with { Quality = Failed }, Complete, IncompleteHistory)
        })
        {
            var held = RecoveryComparison.Compare(history, later, quality, [], proof);
            Check(held.Select(r => r.Presence).SequenceEqual([Present, reason, Present]) &&
                !held.Any(r => r.WouldReopen), $"T03 preserve positives for {reason}");
        }

        var unknown = RecoveryComparison.Compare(saved, [.. later, Group(null)], Complete, [], proof);
        Check(unknown[1].Presence == UnknownIdentity && !unknown.Any(r => r.WouldReopen),
            "T03 unidentified observation");
        var malformed = Group(null) with { Identity = "unresolved" };
        var unbound = RecoveryComparison.Compare(saved, [.. later, malformed], Complete, [], proof);
        Check(unbound.Select(r => r.Presence).SequenceEqual([Present, UnknownIdentity, Present]) &&
            !unbound.Any(r => r.WouldReopen), "T03 unbound malformed identity");
        var plan = RecoveryComparison.Compare(saved, later, Complete, [], proof);
        Check(plan.Single(r => r.WouldReopen).Identity == B, "T03 proven absence");
        Check(Deliver(plan, () => RecoveryComparison.Compare(saved, later, Complete, [], proof))
            .SequenceEqual([B]), "T03 confirmed receipt");
        Check(Deliver(plan, () => RecoveryComparison.Compare(saved, [Group(B)], Complete, [], proof))
            .Count == 0, "T03 appearance cancels and new proposals are ignored");
        Check(Deliver(plan, () => RecoveryComparison.Compare(saved, later, Partial, [], proof))
            .Count == 0, "T03 degraded sample cancels");
        Check(Deliver(plan, () => RecoveryComparison.Compare(saved, later, Complete, [B], proof))
            .Count == 0, "T03 new exclusion cancels");
        Check(Deliver(plan, () => RecoveryComparison.Compare(saved, later, Complete, [], []))
            .Count == 0, "T03 lost proof cancels");
        Console.WriteLine("PASS T03 4 incomplete cases and 2 unknown identities held. 1 receipt, 0 after each of 4 changes.");
    }

    private static void CheckOrder()
    {
        const string other = @"C:\C\TOOL.EXE";
        const string conflict = @"C:\D\TOOL.EXE";
        const string denied = @"C:\E\TOOL.EXE";
        var history = Save([.. Sample(), Group(other), Group(conflict), Group(denied)]);
        var before = SnapshotCodec.Encode(history);
        ApplicationCandidate[] current =
        [
            Group(B), Group(B.ToLowerInvariant()), Group(Tray, VerifiedRole.Helper),
            Group(Tray, VerifiedRole.Helper), Group(@"D:\A\TOOL.EXE")
        ];
        TargetAssessment[] targets =
        [
            Proof(A), Proof(B), Proof(A.ToLowerInvariant()), Proof(other), Proof(denied),
            Proof(conflict), new(conflict, TargetState.Stale), new(Tray, TargetState.Missing)
        ];
        string[] exclusions = [denied, denied.ToLowerInvariant(), @"D:\X\TOOL.EXE"];
        RecoveryRow[] expected =
        [
            new(A, Absent, ConfirmedForSimulation),
            new(B, Present, ConfirmedForSimulation),
            new(other, Absent, ConfirmedForSimulation),
            new(conflict, Absent, Conflicting),
            new(denied, Absent, Excluded),
            new(Tray, Absent, Missing)
        ];

        var random = new Random(10);
        const int permutations = 128;
        for (int i = 0; i < permutations; i++)
        {
            random.Shuffle(current);
            random.Shuffle(targets);
            random.Shuffle(exclusions);
            var selected = history.Latest!;
            var entries = selected.Entries.ToArray();
            random.Shuffle(entries);
            selected = selected with { Entries = [.. entries] };
            IEnumerable<RecoveryRow> Compare() =>
                RecoveryComparison.Compare(selected, current, Complete, exclusions, targets);

            for (int run = 0; run < 2; run++)
            {
                var rows = Compare();
                Check(rows.SequenceEqual(expected), "T04 exact order and reasons");
                int refreshes = 0;
                var received = Deliver(rows, () =>
                {
                    refreshes++;
                    return Compare();
                });
                Check(refreshes == 2 && received.SequenceEqual([A, other]), "T04 exact receipts without retries");
            }
        }
        Check(before.SequenceEqual(SnapshotCodec.Encode(history)), "T04 immutable history");
        Console.WriteLine($"PASS T04 {permutations} permutations x 2 runs, 6 ordered rows, 2 receipts per run. History unchanged.");
    }
}
