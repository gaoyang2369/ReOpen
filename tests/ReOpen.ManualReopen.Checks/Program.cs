using ReOpen.Core.Discovery.Classification;
using ReOpen.Core.ManualReopen;
using ReOpen.Core.Recovery;
using ReOpen.Core.Snapshots;
using static Fixture;
using static ReOpen.Core.ManualReopen.ReopenStatus;

internal static partial class Program
{
    private static void Main()
    {
        Evidence();
        Boundary();
        Races();
        Consumer();
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private static void Evidence()
    {
        using var f = new Fixture();
        var path = f.Add("tray");
        var key = Key(path);
        var generation = f.Select(path);
        var live = App(path);

        void Expect(CurrentSample sample, ReopenStatus expected)
        {
            f.Observe = () => sample;
            var batch = f.Prepare(path);
            Check(batch.ConfirmAndRun([key]).Single().Status == expected, $"Expected {expected}");
        }

        Expect(Empty with { Applications = [live] }, Present);
        Expect(Empty with { Exclusions = [path.ToLowerInvariant().Replace('\\', '/')] }, Excluded);
        Expect(Empty with { Applications = [live, App(path, true)] }, Uncertain);
        Expect(Empty with { Applications = [live with { Identity = null, PathHint = null }] }, Uncertain);
        Expect(Empty with { Quality = CaptureQuality.Partial }, Uncertain);
        Expect(Empty with { Quality = CaptureQuality.Failed }, Uncertain);
        f.Selected = generation with { Quality = CaptureQuality.Partial };
        Expect(Empty, Uncertain);
        f.Selected = generation with { Entries = [generation.Entries[0], generation.Entries[0]] };
        Expect(Empty, Uncertain);
        f.Selected = generation;
        f.Observe = () => throw new IOException();
        Check(f.Prepare(path).ConfirmAndRun([key]).Single().Status == Uncertain, "Capture threw");
        f.Observe = () => Empty;
        var simulated = RecoveryComparison.Compare(generation, [], CaptureQuality.Complete, [],
            [new(key, TargetState.Current, key, false, false, true)]).Single();
        Check(simulated.WouldReopen && f.Prepare().ConfirmAndRun([key]).Single().Status == NotSelected,
            "Simulation or history supplied a target");
        Check(f.Prepare(path).ConfirmAndRun([]).Single().Status == NotSelected, "Missing confirmation");

        var proof = f.Proofs[path];
        ApplicationProof?[] denied =
        [
            null, proof with { IsSharedHost = null }, proof with { IsElevated = null },
            proof with { IsSharedHost = true }, proof with { IsElevated = true },
            proof with { Identity = key + ".exe" }, proof with { Sha256 = new string('0', 64) },
            .. Enum.GetValues<ApplicationRole>().Where(role => role != ApplicationRole.DirectApplication)
                .Select(role => proof with { Role = role })
        ];
        foreach (var value in denied)
        {
            if (value is null) f.Proofs.Remove(path);
            else f.Proofs[path] = value;
            Expect(Empty, UnsafeTarget);
        }
        Check(f.Requests.Count == 0, "Unproven launch");
        f.Proofs[path] = proof;
        Expect(Empty, Unconfirmed);
        Check(f.Requests.Count == 1, "Expected one request");
        Console.WriteLine($"PASS T01 presence, exclusions, invalid history, consent, {denied.Length} denied proofs, one request.");
    }

    private static void Boundary()
    {
        using var f = new Fixture();
        var path = f.Add("valid space");
        var other = f.Add("other");
        void Reject(string input, string? selected = null)
        {
            var generation = f.Select(input);
            var batch = f.Service.Prepare(generation, [new(Key(input), selected ?? input)]);
            Check(batch.ConfirmAndRun([input]).Single().Status is UnsafeTarget or Uncertain or Failed,
                "Accepted unsafe input");
        }

        Reject(path, other);
        Reject(path, path + ".lnk");
        Reject(path, path + " --hidden");
        Reject(path, path + ":data.exe");
        Reject(@"\\server\share\Tool.exe");
        Reject(@"C:\..\Tool.exe");
        Reject(@"C:\Tools\run.cmd");
        Reject(f.Add("script", "echo example"u8.ToArray()));
        Reject(f.Add("dll", Image(dll: true)));
        Reject(f.Add("console", Image(gui: false)));
        Reject(Path.Combine(f.Root, "missing.exe"));

        var junction = Path.Combine(f.Root, "redirected");
        TestLinks.CreateJunction(junction, Path.GetDirectoryName(other)!);
        try
        {
            var redirected = Path.Combine(junction, "Tool.exe");
            f.Proofs[redirected] = f.Proofs[other] with { Identity = Key(redirected) };
            Reject(redirected);
        }
        finally { Directory.Delete(junction); }
        Check(TestLinks.CreateHardLinkW(Path.Combine(f.Root, "alias.exe"), other, IntPtr.Zero), "Link failed");
        Reject(other);

        f.Select(path);
        var batch = f.Prepare(path);
        Check(batch.Items.Single().Status == Ready, "Missing revision baseline");
        var timestamp = File.GetLastWriteTimeUtc(path);
        var bytes = Image();
        bytes[^1] = 1;
        File.WriteAllBytes(path, bytes);
        File.SetLastWriteTimeUtc(path, timestamp);
        Check(batch.ConfirmAndRun([path]).Single().Status == Changed, "Changed bytes with old timestamp");
        File.WriteAllBytes(path, Image());
        batch = f.Prepare(path);
        File.SetLastWriteTimeUtc(path, timestamp.AddMinutes(1));
        Check(batch.ConfirmAndRun([path]).Single().Status == Changed, "Changed metadata");
        Check(f.Requests.Count == 0, "Unsafe request");
        Check(f.Prepare(path).ConfirmAndRun([path]).Single().Status == Unconfirmed, "Direct request");
        var info = f.Requests.Single();
        Check(info.FileName == path && info.WorkingDirectory == Path.GetDirectoryName(path) &&
            !info.UseShellExecute && info.Arguments.Length == 0 && info.ArgumentList.Count == 0 &&
            info.Verb.Length == 0 && string.IsNullOrEmpty(info.UserName), "Unexpected start options");
        Console.WriteLine("PASS T02 local GUI image only, redirects, links, changes and request options.");
    }
}
