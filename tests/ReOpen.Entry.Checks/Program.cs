using System.Runtime.InteropServices;
using ReOpen.Core.Discovery.Classification;
using ReOpen.Windows.Discovery;
using ReOpen.Windows.Entries;

internal static class Program
{
    private const string Root = @"C:\Menu";
    private const string Tray = @"C:\Tools\Tray.exe";
    private const string First = @"C:\Portable\Tool.exe";
    private const string Second = @"D:\Portable\Tool.exe";

    [STAThread]
    private static int Main()
    {
        try
        {
            CheckInputs();
            CheckMatches();
            CheckClassification();
            CheckLifecycle();
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine($"FAIL {error.GetType().Name}");
            return 1;
        }
    }

    private static void Require(bool condition, string check)
    {
        if (!condition)
        {
            Console.Error.WriteLine($"Failed assertion: {check}");
            throw new InvalidOperationException();
        }
    }

    private static void CheckInputs()
    {
        var reader = new FixtureReader
        {
            Entries =
            {
                ["Denied.lnk"] = () => throw new UnauthorizedAccessException(),
                ["Broken.lnk"] = () => throw new InvalidDataException(),
                ["Healthy.lnk"] = () => Tray,
                ["Ignore.url"] = () => throw new InvalidOperationException()
            }
        };
        var catalog = EntryCatalog.Build([@"\\server\share", "relative", @"C:\Missing", Root], reader);
        Require(catalog.Diagnostics == new EntryDiagnostics(CaptureStatus.Partial, 3, 1, 0, 5)
            && catalog.Resolve(Tray)?.HasDirectEntry == true && catalog.Resolve(First) is null
            && reader.Scans == 1 && reader.Reads == 3, "T01 bounded scan and failure isolation");
        Require(EntryCatalog.Build([]).Diagnostics.Status == CaptureStatus.Failed, "T01 absent provider");

        var bounded = new FixtureReader();
        var capped = EntryCatalog.Build(Enumerable.Repeat(Root, 33), bounded);
        Require(capped.Diagnostics is { Status: CaptureStatus.Partial, Failures: 1 } && bounded.Scans == 32,
            "T01 root limit");
        CheckLocalLinks();
        Console.WriteLine("PASS T01 injected: 3 links, 5 failures, 1 target. Local: 4 links, 1 target, unchanged.");
    }

    private static void CheckLocalLinks()
    {
        // Keep disposable files under the build output even when invoked outside the repository.
        var directory = Directory.CreateDirectory(Path.Join(AppContext.BaseDirectory, Guid.NewGuid().ToString("N")));
        var root = directory.FullName;
        var nested = directory.CreateSubdirectory("Group").FullName;
        var target = Path.Join(nested, "Empty.exe");
        var other = Path.Join(nested, "Other.exe");
        var good = Path.Join(nested, "Renamed.lnk");
        var arguments = Path.Join(nested, "WithArguments.lnk");
        var conflict = Path.Join(nested, "Conflict.lnk");
        var malformed = Path.Join(nested, "Broken.lnk");
        try
        {
            File.WriteAllBytes(target, []);
            File.WriteAllBytes(other, []);
            SaveLink(good, target);
            SaveLink(arguments, other, withArguments: true);
            File.WriteAllBytes(malformed, [1, 2, 3]);

            // Disagree with the local target in the stored relative path, preserving the field length.
            byte[] bytes = File.ReadAllBytes(good);
            CheckMetadata(bytes, nested);
            using (var input = File.OpenRead(arguments))
                Require(ShellLinkMetadata.Read(input, nested) is null && input.Position == 76,
                    "T01 arguments rejected at header");
            int offset = bytes.AsSpan().LastIndexOf(System.Text.Encoding.Unicode.GetBytes("Empty.exe"));
            Require(offset >= 0, "T01 relative fixture");
            System.Text.Encoding.Unicode.GetBytes("Other.exe").CopyTo(bytes, offset);
            File.WriteAllBytes(conflict, bytes);
            string[] links = [good, arguments, conflict, malformed];
            static string Fingerprint(string path)
            {
                using var input = File.OpenRead(path);
                return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(input));
            }
            var before = links.Select(path => (Fingerprint(path), File.GetLastWriteTimeUtc(path))).ToArray();
            var sample = EntryCatalog.Build([Path.Join(root, "Missing"), root]);
            Require(sample.Diagnostics == new EntryDiagnostics(CaptureStatus.Partial, 4, 1, 2, 2)
                && sample.Resolve(target)?.HasDirectEntry == true && sample.Resolve(other) is null,
                "T01 real shortcut diagnostics");
            Require(links.Select((path, i) => Fingerprint(path) == before[i].Item1 &&
                File.GetLastWriteTimeUtc(path) == before[i].Item2).All(same => same), "T01 read-only");
            File.Delete(target);
            Require(EntryCatalog.Build([root]).Resolve(target) is null, "T01 stale local path");
        }
        finally
        {
            foreach (string file in new[] { good, arguments, conflict, malformed, target, other })
                File.Delete(file);
            Directory.Delete(nested);
            directory.Delete();
        }
    }

    private static void CheckMetadata(byte[] original, string directory)
    {
        // Every strict prefix must fail closed, including partial offsets, strings and extra blocks.
        for (int length = 0; length < original.Length; length++)
        {
            using var prefix = new MemoryStream(original, 0, length, writable: false);
            try { Require(ShellLinkMetadata.Read(prefix, directory) is null, "T01 truncated link"); }
            catch (Exception error) when (error is InvalidDataException or EndOfStreamException) { }
        }

        int info = 76;
        if ((original[20] & 1) != 0)
            info += 2 + BitConverter.ToUInt16(original, info);
        byte[] altered = original.ToArray();
        altered[info + 8] = 3; // Also advertises a network location.
        using var network = new MemoryStream(altered);
        Require(ShellLinkMetadata.Read(network, directory) is null, "T01 network metadata");

        altered = original.ToArray();
        altered.AsSpan(info + 16, 4).Fill(0xff);
        using var overflow = new MemoryStream(altered);
        try
        {
            ShellLinkMetadata.Read(overflow, directory);
            Require(false, "T01 oversized path offset");
        }
        catch (InvalidDataException) { }
    }

    private static void SaveLink(string path, string target, bool withArguments = false)
    {
        dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell", true)!)!;
        try
        {
            dynamic link = shell.CreateShortcut(path);
            try
            {
                link.TargetPath = target;
                if (withArguments)
                    link.Arguments = "--synthetic";
                link.Save();
            }
            finally { Marshal.FinalReleaseComObject(link); }
        }
        finally { Marshal.FinalReleaseComObject(shell); }
    }

    private static void CheckMatches()
    {
        var reader = new FixtureReader
        {
            Entries =
            {
                ["New name.lnk"] = () => First,
                ["Duplicate.LNK"] = () => First.ToLowerInvariant(),
                ["Tray.lnk"] = () => @"C:\Missing.exe",
                ["Unusable.lnk"] = () => null,
                ["Document.lnk"] = () => @"C:\Tools\Note.txt",
                ["Remote.lnk"] = () => @"\\server\share\Tool.exe",
                ["Mapped.lnk"] = () => @"Z:\Tools\Tool.exe",
                ["Device.lnk"] = () => @"C:\CON.exe",
                ["Alias.lnk"] = () => @"C:\Tools\..\Tool.exe",
                ["Stream.lnk"] = () => @"C:\Tools\Tool.exe:other.exe"
            }
        };
        var catalog = EntryCatalog.Build([Root], reader);
        Func<string, ImageEvidence?> resolve = catalog.Resolve;
        var match = resolve(First.ToUpperInvariant());
        Require(match == new ImageEvidence(First.ToUpperInvariant(), HasDirectEntry: true)
            && resolve(Second) is null && resolve(Tray) is null && resolve("New name") is null
            && resolve(@"C:\Missing.exe") is null && resolve("Tool.exe") is null
            && catalog.Diagnostics == new EntryDiagnostics(CaptureStatus.Complete, 10, 1, 8, 0),
            "T02 exact path only");
        Console.WriteLine("PASS T02 10 links, 2 equivalent entries, 1 target, 8 rejected.");
    }

    private static void CheckClassification()
    {
        var catalog = EntryCatalog.Build([Root], new FixtureReader
        {
            Entries = { ["Hidden.lnk"] = () => Tray, ["Portable.lnk"] = () => Second }
        });
        ProcessFacts Facts(int id, string? path, bool? host = null, bool? elevated = false,
            bool visible = false, VerifiedRole role = VerifiedRole.Unknown) =>
            new(new(id, path, null), path is null ? null : catalog.Resolve(path)?.HasDirectEntry,
                role, host, elevated, visible);

        var rows = ApplicationClassifier.Classify([
            Facts(1, Tray), Facts(2, Tray.ToLowerInvariant()), Facts(3, First, false),
            Facts(4, Second, false), Facts(5, Tray, false, role: VerifiedRole.Helper), Facts(6, null)
        ]);
        Require(rows.Count == 5 && rows.Sum(row => row.InstanceCount) == 6 &&
            rows.Count(row => row is { Decision: Decision.Review, Identity: not null }) == 2 &&
            rows.Single(row => row.InstanceCount == 2).Reason == ClassificationReason.IncompleteEvidence &&
            rows.Single(row => row.Decision == Decision.Eligible).PathHint == Second &&
            rows.Single(row => row.Decision == Decision.Excluded).Reason == ClassificationReason.VerifiedHelper &&
            rows.Single(row => row.Identity is null).Reason == ClassificationReason.MissingPath, "T03 common fixture");

        void Review(ClassificationReason reason, params ProcessFacts[] facts)
        {
            var row = ApplicationClassifier.Classify(facts).Single();
            Require(row.Decision == Decision.Review && row.Reason == reason, "T03 independent facts");
        }

        Review(ClassificationReason.IncompleteEvidence, Facts(1, Tray, visible: true));
        Review(ClassificationReason.IncompleteEvidence, Facts(1, Tray, false, null));
        Review(ClassificationReason.Elevated, Facts(1, Tray, false, true));
        Review(ClassificationReason.SharedHost, Facts(1, Tray, true));
        Review(ClassificationReason.UnverifiedEntry, Facts(1, First, false));
        Review(ClassificationReason.ConflictingEvidence, Facts(1, Tray, false), Facts(2, Tray, false, true));
        Console.WriteLine("PASS T03 6 instances, 5 groups, 1 eligible, 3 review, 1 excluded. 6 review probes.");
    }

    private static void CheckLifecycle()
    {
        var reader = new FixtureReader { Entries = { ["One.lnk"] = () => Tray } };
        var first = EntryCatalog.Build([Root], reader);
        reader.Entries.Clear();
        var second = EntryCatalog.Build([Root], reader);
        int hits = 0, stale = 0;
        for (int i = 0; i < 100; i++)
        {
            string path = i % 2 == 0 ? Tray : Second;
            if (first.Resolve(path) is not null)
                hits++;
            if (second.Resolve(path) is not null)
                stale++;
        }
        Require(hits == 50 && stale == 0 && reader.Scans == 2 && reader.Reads == 1
            && second.Diagnostics.Status == CaptureStatus.Complete, "T04 immutable sample counts");

        var source = new ProcessReader();
        var capture = new WindowsProcessSource(source, first.Resolve);
        Require(capture.CaptureDetailed().Rows.Single().HasDirectEntry == true, "T04 source match");
        source.Path = Second;
        Require(capture.CaptureDetailed().Rows.Single().HasDirectEntry is null, "T04 reused id");

        foreach (var fault in new Exception[] { new IOException(), new COMException(), new InvalidDataException() })
        {
            var failed = EntryCatalog.Build([Root], new FixtureReader { Failure = fault });
            Require(failed.Diagnostics == new EntryDiagnostics(CaptureStatus.Failed, 0, 0, 0, 1)
                && failed.Resolve(Tray) is null, "T04 unavailable provider");
            var partial = new WindowsProcessSource(source, _ => throw fault).CaptureDetailed();
            Require(partial is { Status: CaptureStatus.Partial, Rows: [{ HasDirectEntry: null }] },
                "T04 resolver read failure");
        }

        foreach (var fault in new Exception[] { new OperationCanceledException(), new ArgumentException(),
            new InvalidOperationException() })
        {
            Propagates(() => EntryCatalog.Build([Root], new FixtureReader { Failure = fault }), fault);
            Propagates(() => new WindowsProcessSource(source, _ => throw fault).CaptureDetailed(), fault);
        }

        using var stop = new CancellationTokenSource();
        reader.Entries.Add("Cancel.lnk", () => { stop.Cancel(); return Tray; });
        try
        {
            EntryCatalog.Build([Root], reader, stop.Token);
            Require(false, "T04 cancellation");
        }
        catch (OperationCanceledException error) when (error.CancellationToken == stop.Token) { }
        Console.WriteLine("PASS T04 2 scans, 100 queries each, 50 then 0 hits, 3 recoverable and 3 propagated faults, cancellation.");
    }

    private static void Propagates(Action action, Exception expected)
    {
        try { action(); }
        catch (Exception actual) when (ReferenceEquals(actual, expected)) { return; }
        Require(false, "T04 exception propagation");
    }

    private sealed class FixtureReader : IShortcutReader
    {
        public Dictionary<string, Func<string?>> Entries { get; } = [];
        public Exception? Failure { get; init; }
        public int Scans { get; private set; }
        public int Reads { get; private set; }

        public bool IsLocal(string path, bool directory) => directory ? path == Root :
            !path.StartsWith("Z:") && path != @"C:\Missing.exe";

        public IEnumerable<(string Path, bool IsDirectory)> Enumerate(string directory)
        {
            Scans++;
            if (Failure is not null)
                throw Failure;
            return Entries.Keys.Select(name => (Path.Join(directory, name), false));
        }

        public string? ReadTarget(string link)
        {
            Reads++;
            return Entries[Path.GetFileName(link)]();
        }
    }

    private sealed class ProcessReader : IProcessReader, IProcessHandle
    {
        public string Path { get; set; } = Tray;
        public int SelfId => 1;
        public ProcessSnapshot Snapshot() => new(10, [new(2, 1, null)]);
        public IProcessHandle Open(int id) => this;
        public TokenFacts ReadToken() => new("fixture", 1, true, false, false);
        public long CreationTime => 1;
        public string ReadImagePath() => Path;
        public bool IsRunning => true;
        public void Dispose() { }
    }
}
