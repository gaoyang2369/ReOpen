using System.Text;
using System.Text.Json.Nodes;
using ReOpen.Core.Discovery.Classification;
using ReOpen.Core.Snapshots;
using static ReOpen.Core.Snapshots.SnapshotVerdict;

internal static class CodecChecks
{
    private const string Empty = """{"version":1,"complete":[],"protectedId":null,"partial":null}""";

    internal static void Run()
    {
        var cases = 0;
        var failures = new List<string>();
        void Expect(byte[] bytes, SnapshotVerdict expected = Corrupt, string? name = null)
        {
            cases++;
            var result = SnapshotCodec.Decode(bytes);
            var validation = SnapshotCodec.Validate(bytes);
            if (result.Verdict != expected || validation != expected || (result.History != null) != (expected == Valid))
                failures.Add($"Case {cases} {name} expected {expected}, Decode={result.Verdict}, " +
                    $"Validate={validation}, history={result.History != null}");
        }

        var initial = SnapshotHistory.Empty;
        Guid run = new(1, 0, 0, new byte[8]);
        Guid id = new(2, 0, 0, new byte[8]);
        SnapshotTransition Propose(ApplicationCandidate[] groups) =>
            initial.Propose(run, id, DateTimeOffset.UnixEpoch, CaptureQuality.Complete, SaveIntent.Manual, groups);
        ApplicationCandidate[] Groups(int count, string prefix = "Test") =>
            ApplicationClassifier.Classify(Enumerable.Range(1, count)
                .Select(i => new ProcessFacts(new(i, $@"D:\{prefix}\Tool{i}.exe", null)))).ToArray();

        var empty = SnapshotCodec.Encode(initial);
        if (Encoding.UTF8.GetString(empty) != Empty) throw new InvalidOperationException("T04 empty schema");
        Expect(empty, Valid);
        Expect([]);
        Expect([0xff, 0xfe]);
        Expect(empty[..^1]);
        Expect([.. empty, 0]);
        Expect("""{"complete":[],"version":2,"future":true}"""u8.ToArray(), Unsupported);
        Expect("""{"version":1,"version":2}"""u8.ToArray());
        Expect("""{"version":1,"vers\u0069on":1,"complete":[],"protectedId":null,"partial":null}"""u8.ToArray());
        Expect("""{"complete":[],"protectedId":null,"partial":null}"""u8.ToArray());
        Expect("""{"version":"1"}"""u8.ToArray());
        Expect("""{"version":1,"complete":[[[[[]]]]],"protectedId":null,"partial":null}"""u8.ToArray());

        Expect("""{"version":2}"""u8.ToArray(), Unsupported, "v2");
        Expect("""{"version":2147483648}"""u8.ToArray(), Unsupported, "Int32 overflow");
        Expect("""{"version":18446744073709551616}"""u8.ToArray(), Unsupported, "UInt64 overflow");
        foreach (var depth in new[] { 63, 64, SnapshotCodec.MaxBytes / 2 - 16 })
        {
            var data = new string('[', depth) + "0" + new string(']', depth);
            Expect(Encoding.UTF8.GetBytes($$"""{"version":2,"data":{{data}}}"""), Unsupported, $"first {depth}");
            Expect(Encoding.UTF8.GetBytes($$"""{"data":{{data}},"version":2}"""), Unsupported, $"last {depth}");
        }
        foreach (var token in new[] { "0", "-2", "2.0", "2e0", "null", "true" })
            Expect(Encoding.UTF8.GetBytes($$"""{"version":{{token}}}"""));
        Expect("""{"version":2147483648,"vers\u0069on":1}"""u8.ToArray());
        Expect("""{"version":2,"data":[0}"""u8.ToArray());
        Expect("""{"version":2}{}"""u8.ToArray());
        Expect("""{"data":{"version":2}}"""u8.ToArray());

        var bytes = SnapshotCodec.Encode(Propose(Groups(2)).History);
        Expect(bytes, Valid);
        var json = Encoding.UTF8.GetString(bytes);
        Expect(Encoding.UTF8.GetBytes(json.Replace("\"reason\":", "\"reason\":\"UnverifiedEntry\",\"reason\":")));
        var malformed = bytes.ToArray();
        malformed[json.IndexOf("Tool1", StringComparison.Ordinal)] = 0xff;
        Expect(malformed);
        Expect(Encoding.UTF8.GetBytes(json.Replace("Tool1", "\\uD800")));
        Expect(Encoding.UTF8.GetBytes(json.Replace("Tool1", new string('x', 200000))));
        Expect(Encoding.UTF8.GetBytes(json.Replace("\"id\":", "\"\\u0069d\":null,\"id\":")));

        void Mutate(Action<JsonObject, JsonObject, JsonObject> change)
        {
            var root = JsonNode.Parse(bytes)!.AsObject();
            var generation = root["complete"]![0]!.AsObject();
            var entry = generation["entries"]![0]!.AsObject();
            change(root, generation, entry);
            Expect(Encoding.UTF8.GetBytes(root.ToJsonString()));
        }

        Mutate((r, _, _) => r["token"] = "ignored");
        Mutate((r, _, _) => r["protectedId"] = id);
        Mutate((r, _, _) => r.Remove("partial"));
        Mutate((r, g, _) => r["partial"] = g.DeepClone());
        Mutate((r, g, _) => r["complete"]!.AsArray().Add(g.DeepClone()));
        Mutate((r, g, _) =>
        {
            g["quality"] = "Partial";
            g["entries"] = new JsonArray();
            r["partial"] = g.DeepClone();
            r["complete"] = new JsonArray();
        });
        Mutate((r, g, _) =>
        {
            r["partial"] = g.DeepClone();
            r["partial"]!["quality"] = "Partial";
        });
        Mutate((_, g, _) => g["runId"] = Guid.Empty);
        Mutate((_, g, _) => g["id"] = Guid.Empty);
        Mutate((_, g, _) => g["capturedUtc"] = "2026-01-01T01:00:00+01:00");
        Mutate((_, g, _) => g["quality"] = "Failed");
        Mutate((_, g, _) => g["omittedCount"] = -1);
        Mutate((_, g, _) => g["omittedCount"] = int.MaxValue);
        Mutate((_, g, _) => { g["entries"] = new JsonArray(); g["omittedCount"] = 1; });
        Mutate((_, g, _) => g["pid"] = 1);
        Mutate((_, g, e) => g["entries"]!.AsArray().Add(e.DeepClone()));
        Mutate((_, _, e) => e["identity"] = null);
        Mutate((_, _, e) => e["pathHint"] = @"D:\Other.exe");
        foreach (var path in new[] { @"..\Tool.exe", @"D:\NUL.exe", @"D:\..\Tool.exe",
            @"D:\Tool.exe --flag", @"\\server\dir\Tool.exe", @"D:\bad|name.exe" })
            Mutate((_, _, e) => { e["identity"] = path.ToUpperInvariant(); e["pathHint"] = path; });
        Mutate((_, _, e) => e["reason"] = "SharedHost");
        Mutate((_, _, e) => e["decision"] = "Eligible");
        Mutate((_, _, e) => e["decision"] = "review");
        Mutate((_, _, e) => e["decision"] = 0);
        Mutate((_, _, e) => e["reason"] = "0");
        Mutate((_, _, e) => e["reason"] = "UnknownReason");
        Mutate((_, _, e) => e.Remove("reason"));
        foreach (var key in new[] { "arguments", "label", "title", "parent", "shortcut", "instanceCount" })
            Mutate((_, _, e) => e[key] = "private");

        var maximum = Propose(Groups(1024));
        if (maximum.Skip != null || maximum.History.Latest?.Entries.Length != 1024 ||
            Propose(Groups(1025)).Skip != SkipReason.TooLarge ||
            Propose(Groups(1024, new string('x', 2100))).Skip != SkipReason.TooLarge)
            throw new InvalidOperationException("T04 proposal limits");
        Expect(SnapshotCodec.Encode(maximum.History), Valid);
        var full = maximum.History;
        var groups = Groups(1024);
        for (var i = 1; i <= 6; i++)
        {
            var proposal = full.Propose(new Guid(3, 0, 0, new byte[8]), new Guid(10 + i, 0, 0, new byte[8]), DateTimeOffset.UnixEpoch,
                i == 6 ? CaptureQuality.Partial : CaptureQuality.Complete, SaveIntent.Manual, groups);
            full = proposal.History;
        }
        if (full.Complete.Length != 6 || full.Partial?.Entries.Length != 1024)
            throw new InvalidOperationException("T04 full history");
        Expect(SnapshotCodec.Encode(full), Valid);
        Mutate((_, g, e) =>
        {
            var entries = g["entries"]!.AsArray();
            while (entries.Count < 1025) entries.Add(e.DeepClone());
        });
        // A non-escaped UTF-8 input may fit on disk yet exceed the limit on canonical output.
        var expanded = Encoding.UTF8.GetString(SnapshotCodec.Encode(maximum.History))
            .Replace("TEST", new string('界', 360)).Replace("Test", new string('界', 360));
        var compact = Encoding.UTF8.GetBytes(expanded);
        if (compact.Length >= SnapshotCodec.MaxBytes) throw new InvalidOperationException("T04 compact fixture");
        Expect(compact);
        var padded = new byte[SnapshotCodec.MaxBytes];
        padded.AsSpan().Fill((byte)' ');
        empty.CopyTo(padded, 0);
        Expect(padded, Valid);
        Expect([.. padded, (byte)' ']);
        if (failures.Count != 0)
            throw new InvalidOperationException($"T04 {failures.Count}/{cases} mismatches: " +
                string.Join(Environment.NewLine, failures));
        Console.WriteLine($"PASS T04 {cases} decode and validator cases, 1024-entry and 4 MiB limits.");
    }
}
