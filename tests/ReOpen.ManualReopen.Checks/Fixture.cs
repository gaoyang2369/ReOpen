using System.Diagnostics;
using System.Security.Cryptography;
using ReOpen.Core.Discovery.Classification;
using ReOpen.Core.ManualReopen;
using ReOpen.Core.Snapshots;
using ReOpen.Windows.ManualReopen;

internal sealed class Fixture : IDisposable
{
    public string Root { get; } = Directory.CreateTempSubdirectory("reopen-check-").FullName;
    public Dictionary<string, ApplicationProof> Proofs { get; } = new();
    public List<ProcessStartInfo> Requests { get; } = [];
    public SnapshotGeneration? Selected { get; set; }
    public Func<CurrentSample> Observe { get; set; } = () => Empty;
    public Func<string, bool> Dispatch { get; set; } = _ => true;
    public Action? OnLookup { get; set; }
    public ManualReopenService Service { get; }

    public static CurrentSample Empty => new(CaptureQuality.Complete, [], []);
    public static string Key(string path) => path.ToUpperInvariant();
    public static FileChoice Choose(string path) => new(Key(path), path);

    public Fixture()
    {
        Service = WindowsManualReopen.Create(() => Selected, _ => Observe(), path =>
        {
            OnLookup?.Invoke();
            return Proofs.GetValueOrDefault(path);
        }, info =>
        {
            Requests.Add(info);
            return Dispatch(info.FileName);
        });
    }

    public static ApplicationCandidate App(string path, bool verified = false) =>
        ApplicationClassifier.Classify([new(new(1, path, null), HasDirectEntry: verified,
            IsSharedHost: false, IsElevated: false, HasVisibleWindow: false)]).Single();

    public SnapshotGeneration Select(params string[] paths) => Selected = new(
        Guid.NewGuid(), Guid.NewGuid(), DateTimeOffset.UnixEpoch, CaptureQuality.Complete, 0,
        [.. paths.Select(path => new SnapshotEntry(Key(path), path, Decision.Review,
            ClassificationReason.UnverifiedEntry))]);

    public ReopenBatch Prepare(params string[] paths) => Service.Prepare(Selected!, paths.Select(Choose));

    public string Add(string folder, byte[]? data = null)
    {
        var path = Path.Combine(Directory.CreateDirectory(Path.Combine(Root, folder)).FullName, "Tool.exe");
        var bytes = data ?? Image();
        File.WriteAllBytes(path, bytes);
        Proofs[path] = new(Key(path), Convert.ToHexString(SHA256.HashData(bytes)),
            ApplicationRole.DirectApplication, false, false);
        return path;
    }

    // Inert PE header fixture with an empty section body. Never submit it to the OS loader.
    public static byte[] Image(bool dll = false, bool gui = true)
    {
        var bytes = new byte[1024];
        using var writer = new BinaryWriter(new MemoryStream(bytes));
        void At(int offset, int value)
        {
            writer.BaseStream.Position = offset;
            writer.Write(value);
        }

        At(0, 0x5A4D);
        At(0x3c, 0x80);
        At(0x80, 0x4550);
        At(0x84, 0x00018664); // One AMD64 section.
        At(0x94, dll ? 0x200200F0 : 0x000200F0);
        At(0x98, 0x20B);
        At(0xA8, 0x1000);
        At(0xD0, 0x2000);
        At(0xD4, 512);
        At(0xDC, gui ? 2 : 3);
        At(0x190, 512);
        At(0x194, 0x1000);
        At(0x198, 512);
        At(0x19C, 512);
        At(0x1AC, 0x60000020);
        return bytes;
    }

    public void Dispose() => Directory.Delete(Root, recursive: true);
}
