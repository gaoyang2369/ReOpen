using ReOpen.Windows.SnapshotStorage;
using static ReOpen.Windows.SnapshotStorage.SnapshotStatus;

internal static class Program
{
    private static readonly byte[] Empty = [1, 0];
    private static readonly byte[] A = [1, 1];
    private static readonly byte[] B = [1, 2];
    private static readonly byte[] Bad = [0];
    private static readonly byte[] Future = [2, 0];

    private static SnapshotValidation Validate(ReadOnlySpan<byte> bytes) => bytes switch
    {
        [1, _, ..] => SnapshotValidation.Valid,
        [2, ..] => SnapshotValidation.Unsupported,
        _ => SnapshotValidation.Corrupt
    };

    private static int Main()
    {
        var root = Path.Combine(AppContext.BaseDirectory, Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            BoundAndIsolate(root);
            PublishSafely(root);
            Recover(root);
            ContendAndClear(root);
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine($"FAIL {error.GetType().Name} in {error.TargetSite?.Name}");
            if (error is CheckFailure)
                Console.Error.WriteLine(error.Message);
            return 1;
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static void BoundAndIsolate(string root)
    {
        var first = Path.Combine(root, "first");
        var second = Path.Combine(root, "second");
        var store = Open(first);
        var other = Open(second);
        var absent = Read(store, Missing);
        var separate = Read(other, Missing);
        Check(!Directory.Exists(first) && !Directory.Exists(second), "Read created a directory");
        Expect(Committed, store.Commit(Empty, absent));
        var revision = Read(Open(first), Loaded, Empty);
        Read(other, Missing);
        Expect(Conflict, other.Commit(A, absent));
        Expect(Committed, other.Commit(B, separate));

        var limit = new byte[4 * 1024 * 1024];
        limit[0] = 1;
        var large = new byte[limit.Length + 1];
        Expect(TooLarge, store.Commit(large, revision));
        Expect(Corrupt, store.Commit(Bad, revision));
        Expect(Unsupported, store.Commit(Future, revision));
        Read(store, Loaded, Empty);
        Expect(Committed, store.Commit(limit, revision));
        Read(store, Loaded, limit);
        File.WriteAllBytes(Active(first), large);
        Blocked(store, TooLarge, revision);
        Read(other, Loaded, B);

        foreach (var invalid in new[] { "relative", Path.Combine(first, "..", "second"), first + ":stream" })
        {
            try { Open(invalid); }
            catch (ArgumentException) { continue; }
            throw new CheckFailure("Accepted unsafe root");
        }

        var junction = Path.Combine(root, "junction");
        TestLinks.CreateJunction(junction, second);
        try
        {
            Blocked(Open(junction), Unavailable, separate);
            Blocked(Open(Path.Combine(junction, "nested")), Unavailable, absent);
            Check(!Directory.Exists(Path.Combine(second, "nested")), "Traversed a junction");
        }
        finally
        {
            Directory.Delete(junction);
        }

        var linked = Path.Combine(root, "linked");
        Directory.CreateDirectory(linked);
        var sentinel = Path.Combine(root, "sentinel");
        File.WriteAllBytes(sentinel, A);
        foreach (var name in new[] { "history.lock", "history.bin", "history.bak" })
        {
            var path = Path.Combine(linked, name);
            Check(TestLinks.CreateHardLinkW(path, sentinel, IntPtr.Zero), "Cannot create hard link");
            Blocked(Open(linked), Unavailable, absent);
            File.Delete(path);
            Check(File.ReadAllBytes(sentinel).SequenceEqual(A), "Modified linked file");
        }
        Read(other, Loaded, B);
        Console.WriteLine("PASS T01 two roots, empty, 4 MiB boundary, 3 invalid roots, 2 junction paths, 3 hard links.");
    }

    private static void PublishSafely(string root)
    {
        var path = Path.Combine(root, "publish");
        var store = Open(path);
        foreach (var initial in new[] { true, false })
        {
            if (!initial)
                Save(store, A);
            foreach (var point in Enum.GetValues<SavePoint>())
            {
                var revision = Read(store, initial ? Missing : Loaded, initial ? null : A);
                var reached = false;
                var faulty = new SnapshotStore(path, Validate, stage =>
                {
                    if (point != stage)
                        return;
                    reached = true;
                    throw new IOException();
                });
                Expect(Unavailable, faulty.Commit(B, revision));
                Check(reached && !File.Exists(Stage(path)), "Missing failure or leaked stage");
                Read(Open(path), initial ? Missing : Loaded, initial ? null : A);
                File.WriteAllBytes(Stage(path), B);
                Read(Open(path), initial ? Missing : Loaded, initial ? null : A);
            }
        }

        // A sharing violation at the actual replacement, after all staging checks.
        var before = Read(store, Loaded, A);
        using (File.Open(Active(path), FileMode.Open, FileAccess.Read, FileShare.Read))
            Expect(Unavailable, store.Commit(B, before));
        Read(Open(path), Loaded, A);
        Save(store, B);
        Read(Open(path), Loaded, B);
        Console.WriteLine("PASS T02 6 injected interruptions, 6 ignored orphans, blocked replacement and retry.");
    }

    private static void Recover(string root)
    {
        var path = Path.Combine(root, "recover");
        var store = Open(path);
        Save(store, A);
        Save(store, B);
        var original = Read(store, Loaded, B);
        File.WriteAllBytes(Active(path), Bad);
        var recovered = Read(Open(path), Recovered, A);
        Expect(Conflict, store.Clear(original));
        Check(File.ReadAllBytes(Active(path)).SequenceEqual(Bad), "Silent repair");
        using (File.Open(Active(path), FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            Expect(Unavailable, store.Clear(recovered));
            recovered = Read(Open(path), Recovered, A);
            Expect(Unavailable, store.Commit(B, recovered));
        }
        recovered = Read(Open(path), Recovered, A);
        var faulty = new SnapshotStore(path, Validate, point =>
        {
            if (point == SavePoint.BeforePublish)
                throw new UnauthorizedAccessException();
        });
        Expect(Unavailable, faulty.Commit(B, recovered));
        recovered = Read(Open(path), Recovered, A);
        Expect(Committed, store.Commit(B, recovered));
        var repaired = Read(Open(path), Loaded, B);
        Check(File.ReadAllBytes(Backup(path)).SequenceEqual(A), "Lost A on repair");

        foreach (var file in new[] { Active(path), Backup(path) })
        {
            using (File.Open(file, FileMode.Open, FileAccess.Read, FileShare.None))
                Blocked(Open(path), Unavailable, repaired);
            var prior = File.ReadAllBytes(file);
            File.WriteAllBytes(file, Future);
            Blocked(Open(path), Unsupported, repaired);
            Check(File.ReadAllBytes(file).SequenceEqual(Future), "Overwrote future history");
            File.WriteAllBytes(file, prior);
        }

        File.Delete(Active(path));
        var lost = Read(Open(path), Recovered, A);
        Expect(Committed, store.Commit(B, lost));
        File.WriteAllBytes(Active(path), Bad);
        File.WriteAllBytes(Backup(path), Bad);
        var corrupt = Read(Open(path), Corrupt);
        Expect(Corrupt, store.Commit(A, corrupt));
        Expect(Cleared, store.Clear(corrupt));
        Read(Open(path), Missing);
        Console.WriteLine("PASS T03 fallback on corruption and loss, blocked clear, 2 failed repairs and successful repair, 2 locks, 2 future versions, double corruption.");
    }

    private static void ContendAndClear(string root)
    {
        var path = Path.Combine(root, "race");
        var store = Open(path);
        var empty = Read(store, Missing);
        const int rounds = 20;
        for (var i = 0; i < rounds; i++)
        {
            var revision = Token(Open(path).Read());
            using var start = new Barrier(2);
            Task<SnapshotStatus> Race(byte[] bytes) => Task.Run(() =>
            {
                var writer = Open(path);
                Check(start.SignalAndWait(TimeSpan.FromSeconds(10)), "Race barrier timeout");
                return writer.Commit(bytes, revision);
            });
            var left = Race(A);
            var right = Race(B);
            Task.WaitAll(left, right);
            Check((left.Result, right.Result) is (Committed, Conflict) or (Conflict, Committed),
                "Expected one winner and one conflict");
            Read(Open(path), Loaded, left.Result == Committed ? A : B);
            Expect(Conflict, store.Clear(revision));
        }

        Save(store, A);
        Save(store, A);
        var identical = Read(Open(path), Loaded, A);
        Expect(Committed, store.Commit(A, identical));
        Expect(Conflict, Open(path).Commit(B, identical));

        var stale = Token(store.Read());
        var sentinel = Path.Combine(path, "history.tmp.keep");
        File.WriteAllBytes(sentinel, B);
        File.WriteAllBytes(Stage(path), A);
        Check(File.Exists(Backup(path)), "Backup absent before clear");
        Expect(Cleared, Open(path).Clear(stale));
        Check(!File.Exists(Active(path)) && !File.Exists(Backup(path)) && !File.Exists(Stage(path)),
            "History survived clear");
        Check(File.ReadAllBytes(sentinel).SequenceEqual(B), "Sentinel changed");
        Expect(Conflict, store.Commit(A, stale));
        Expect(Conflict, store.Commit(B, empty));
        var fresh = Read(Open(path), Missing);
        Expect(Cleared, Open(path).Clear(fresh));
        Expect(Conflict, store.Commit(A, fresh));
        Save(Open(path), A);
        Read(Open(path), Loaded, A);
        using var gate = File.Open(Path.Combine(path, "history.lock"), FileMode.Open, FileAccess.ReadWrite, FileShare.None);
        Console.WriteLine($"PASS T04 {rounds} winners, {rounds} conflicts, identical commit and 3 post-clear stale saves rejected, sentinel intact, gate released.");
    }

    private static SnapshotStore Open(string path) => new(path, Validate);
    private static string Active(string path) => Path.Combine(path, "history.bin");
    private static string Backup(string path) => Path.Combine(path, "history.bak");
    private static string Stage(string path) => Path.Combine(path, "history.tmp");

    private static void Save(SnapshotStore store, byte[] bytes) =>
        Expect(Committed, store.Commit(bytes, Token(store.Read())));

    private static string Token(SnapshotRead read) =>
        read.Revision ?? throw new CheckFailure($"No revision for {read.Status}");

    private static string Read(SnapshotStore store, SnapshotStatus expected, byte[]? bytes = null)
    {
        var read = store.Read();
        Expect(expected, read.Status);
        var source = expected switch
        {
            Loaded => SnapshotSource.Active,
            Recovered => SnapshotSource.Backup,
            _ => SnapshotSource.None
        };
        Check(read.Source == source, "Unexpected origin");
        Check(bytes == null ? read.Bytes == null : read.Bytes != null && bytes.SequenceEqual(read.Bytes),
            "Unexpected payload");
        return Token(read);
    }

    private static void Blocked(SnapshotStore store, SnapshotStatus status, string revision)
    {
        var read = store.Read();
        Expect(status, read.Status);
        Check(read.Source == SnapshotSource.None && read.Bytes == null && read.Revision == null, "Unsafe read");
        Expect(status, store.Commit(A, revision));
        Expect(status, store.Clear(revision));
    }

    private static void Expect(SnapshotStatus expected, SnapshotStatus actual) =>
        Check(expected == actual, $"Expected {expected}, got {actual}");

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new CheckFailure(message);
    }

    private sealed class CheckFailure(string message) : Exception(message);
}
