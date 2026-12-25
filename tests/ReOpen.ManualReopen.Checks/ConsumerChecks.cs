using ReOpen.Core.Discovery.Classification;
using ReOpen.Core.ManualReopen;
using ReOpen.Core.Snapshots;
using static Fixture;
using static ReOpen.Core.ManualReopen.ReopenStatus;

internal static partial class Program
{
    private static void FinalProof()
    {
        var failures = new List<string>();
        void DuringObservation(string name, Func<ApplicationProof, ApplicationProof?> update, ReopenStatus expected)
        {
            using var f = new Fixture();
            var path = f.Add("tray");
            f.Select(path);
            int scans = 0;
            f.Observe = () =>
            {
                // Only the independent record changes during the last preflight sample.
                if (++scans == 2)
                {
                    if (update(f.Proofs[path]) is { } proof) f.Proofs[path] = proof;
                    else f.Proofs.Remove(path);
                }
                return Empty;
            };

            var batch = f.Prepare(path);
            Check(batch.Items.Single().Status == Ready, "Final proof preview");
            var result = batch.ConfirmAndRun([path]).Single();
            Check(batch.ConfirmAndRun([path]).Single().Status == AlreadyUsed, "Replayed final proof");
            if (scans < 2 || result.Status != expected || f.Requests.Count != (expected == Changed ? 0 : 1))
                failures.Add($"{name} requests={f.Requests.Count} result={result.Status}");
        }

        DuringObservation("missing", _ => null, Changed);
        DuringObservation("elevated", p => p with { IsElevated = true }, Changed);
        DuringObservation("helper", p => p with { Role = ApplicationRole.Helper }, Changed);
        DuringObservation("digest", p => p with { Sha256 = new string('0', 64) }, Changed);
        DuringObservation("unchanged", p => p with { }, Unconfirmed);
        Check(failures.Count == 0, "Final proof regression: " + string.Join(", ", failures));

        static void DuringLookup(Action<Fixture, string, CancellationTokenSource> change, ReopenStatus first)
        {
            using var f = new Fixture();
            using var stop = new CancellationTokenSource();
            var a = f.Add("a");
            var b = f.Add("b");
            f.Select(a, b);
            int scans = 0;
            f.Observe = () =>
            {
                if (++scans == 2)
                {
                    f.OnLookup = () =>
                    {
                        f.OnLookup = null;
                        change(f, a, stop);
                    };
                }
                return Empty;
            };

            var batch = f.Prepare(a, b);
            var results = batch.ConfirmAndRun([a, b], stop.Token);
            bool stopped = first is Cancelled or Stale;
            Check(results.Select(i => i.Status).SequenceEqual([first, stopped ? first : Unconfirmed]) &&
                batch.ConfirmAndRun([a, b]).All(i => i.Status == AlreadyUsed) &&
                (stopped ? f.Requests.Count == 0 : f.Requests.Single().FileName == b),
                $"Final lookup isolation: {first}");
        }

        DuringLookup((f, a, _) => f.Proofs.Remove(a), Changed);
        DuringLookup((f, a, _) => f.Proofs[a] = f.Proofs[a] with { Role = ApplicationRole.Helper }, Changed);
        DuringLookup((_, _, _) => throw new IOException(), Failed);
        DuringLookup((_, _, stop) => stop.Cancel(), Cancelled);
        DuringLookup((f, _, _) => f.Service.Invalidate(), Stale);
        Console.WriteLine("PASS T03 final proof: four changes held, one unchanged request, five two-item controls.");
    }

    private static void Races()
    {
        FinalProof();
        using var f = new Fixture();
        var a = f.Add("a");
        var b = f.Add("b");
        var generation = f.Select(a);
        var batch = f.Prepare(a);
        f.Selected = generation with { Id = Guid.NewGuid() };
        Check(batch.ConfirmAndRun([a]).Single().Status == Stale, "Snapshot replaced");
        f.Selected = generation;
        batch = f.Prepare(a);
        f.Service.Invalidate();
        Check(batch.ConfirmAndRun([a]).Single().Status == Stale, "Selection invalidated");
        batch = f.Prepare(a);
        f.Prepare(a);
        Check(batch.ConfirmAndRun([a]).Single().Status == Stale, "Preview replaced");
        batch = f.Prepare(a);
        f.OnLookup = () => f.Selected = null;
        Check(batch.ConfirmAndRun([a]).Single().Status == Stale, "Changed during inspection");
        f.OnLookup = null;
        f.Selected = generation;

        foreach (var (sample, expected) in new[]
        {
            (Empty with { Applications = [App(a)] }, Present),
            (Empty with { Quality = CaptureQuality.Partial }, Uncertain),
            (Empty with { Exclusions = [a] }, Excluded)
        })
        {
            batch = f.Prepare(a);
            f.Observe = () => sample;
            Check(batch.ConfirmAndRun([a]).Single().Status == expected, "Stale observation");
            f.Observe = () => Empty;
        }
        batch = f.Prepare(a);
        f.OnLookup = () => f.Observe = () => Empty with { Applications = [App(a)] };
        Check(batch.ConfirmAndRun([a]).Single().Status == Present, "Reappeared during inspection");
        f.OnLookup = null;
        f.Observe = () => Empty;
        using var selectionLifetime = new CancellationTokenSource();
        batch = f.Service.Prepare(generation, [Choose(a)], selectionLifetime.Token);
        f.OnLookup = selectionLifetime.Cancel;
        Check(batch.ConfirmAndRun([a]).Single().Status == Cancelled, "Preview cancelled during execution");
        f.OnLookup = null;
        batch = f.Prepare(a);
        var proof = f.Proofs[a];
        f.Proofs[a] = proof with { IsElevated = true };
        Check(batch.ConfirmAndRun([a]).Single().Status == Changed, "Revoked proof");
        f.Proofs[a] = proof;
        using var cancel = new CancellationTokenSource();
        batch = f.Prepare(a);
        f.OnLookup = cancel.Cancel;
        Check(batch.ConfirmAndRun([a], cancel.Token).Single().Status == Cancelled, "Late cancellation");
        f.OnLookup = null;
        Check(batch.ConfirmAndRun([a]).Single().Status == AlreadyUsed, "Cancelled consent reused");
        Check(f.Prepare(a).ConfirmAndRun([a], cancel.Token).Single().Status == Cancelled, "Early cancellation");
        var conflict = f.Service.Prepare(generation, [Choose(a), new(Key(a), b)]);
        Check(conflict.ConfirmAndRun([a]).Single().Status == UnsafeTarget, "Conflicting choices");
        Check(f.Requests.Count == 0, "Stale dispatch");

        batch = f.Prepare(a, a);
        var statuses = new ReopenStatus[32];
        Parallel.For(0, statuses.Length, i =>
            statuses[i] = batch.ConfirmAndRun([a, Key(a), a]).Single().Status);
        Check(statuses.Count(s => s == AlreadyUsed) == 31 && statuses.Count(s => s == Unconfirmed) == 1 &&
            f.Requests.Count == 1, "Racing confirmations");

        f.Select(a, b);
        f.Dispatch = path => path == a ? throw new IOException() : true;
        batch = f.Prepare(a, b);
        Check(batch.ConfirmAndRun([a, b]).Select(i => i.Status).SequenceEqual([Failed, Unconfirmed]),
            "Dispatch failure interrupted sequence");
        Check(batch.ConfirmAndRun([a, b]).All(i => i.Status == AlreadyUsed) &&
            f.Requests.Select(r => r.FileName).SequenceEqual([a, a, b]), "Retry after failure");

        using var stop = new CancellationTokenSource();
        f.Dispatch = _ => { stop.Cancel(); return true; };
        Check(f.Prepare(a, b).ConfirmAndRun([a, b], stop.Token).Select(i => i.Status)
            .SequenceEqual([Unconfirmed, Cancelled]) && f.Requests.Count == 4, "Cancel between items");

        f.Dispatch = _ => { f.Observe = () => Empty with { Applications = [App(b)] }; return true; };
        Check(f.Prepare(a, b).ConfirmAndRun([a, b]).Select(i => i.Status)
            .SequenceEqual([Unconfirmed, Present]) && f.Requests.Count == 5, "Reappearance between items");
        f.Observe = () => Empty;
        batch = f.Prepare(a, b);
        f.OnLookup = () => { f.OnLookup = null; throw new IOException(); };
        f.Dispatch = _ => { f.Observe = () => throw new IOException(); return true; };
        Check(batch.ConfirmAndRun([a, b]).Select(i => i.Status).SequenceEqual([Failed, Unconfirmed]) &&
            f.Requests.Count == 6 && f.Requests.Last().FileName == b, "Inspection or post-scan failure");
        Console.WriteLine("PASS T03 preflight races, cancellation, 32 confirmations, failure isolation and no retry.");
    }

    // Composition example for 017. Each selection comes from the current file picker.
    private static void Consumer()
    {
        using var f = new Fixture();
        var tray = f.Add("a-tray");
        var first = f.Add("b-portable");
        var second = f.Add("c-portable");
        var helper = App(first) with { Role = VerifiedRole.Helper, Decision = Decision.Excluded,
            Reason = ClassificationReason.VerifiedHelper };
        var trayGroup = App(tray) with { InstanceCount = 2 };
        var unknown = ApplicationClassifier.Classify([new(new(2, null, null))]).Single();
        var saved = SnapshotHistory.Empty.Propose(Guid.NewGuid(), Guid.NewGuid(), DateTimeOffset.UnixEpoch,
            CaptureQuality.Complete, SaveIntent.Manual, [trayGroup, App(first), App(second, true), helper, unknown]);
        var generation = f.Selected = saved.History.Latest!;
        Check(generation.Entries.Length == 3 && generation.OmittedCount == 2 &&
            generation.Entries.Count(e => e.Decision == Decision.Review) == 2, "Fixture projection");

        var sample = Empty with { Applications = [App(first)] };
        f.Observe = () => sample;
        f.Dispatch = path =>
        {
            if (path == tray) sample = sample with { Applications = [App(first), App(tray)] };
            return path != second;
        };
        ManualReopenService service = f.Service;
        var preview = service.Prepare(generation, [Choose(tray), Choose(first), Choose(second)]);
        Check(preview.GenerationId == generation.Id &&
            preview.Items.Where(i => i.Status == Ready).Select(i => i.Target!.ResolvedPath)
                .SequenceEqual([tray, second]) && f.Requests.Count == 0, "Approval display");
        var approved = preview.Items.Where(i => i.Status == Ready).Select(i => i.Identity);
        var results = preview.ConfirmAndRun(approved);
        Check(results.Select(i => i.Status).SequenceEqual([Observed, Present, Failed]) &&
            f.Requests.Select(r => r.FileName).SequenceEqual([tray, second]), "Per-identity results");

        f.Dispatch = _ => true;
        var next = service.Prepare(generation, [Choose(second)]);
        Check(next.ConfirmAndRun([Key(second)]).Select(i => i.Status)
            .SequenceEqual([Present, Present, Unconfirmed]) && f.Requests.Count == 3, "Unconfirmed receipt");
        Console.WriteLine("PASS T04 six instances, five groups, three saved, two omitted. Observed, present, failed and unconfirmed.");
    }
}
