using System.IO;
using ReOpen.Core.Snapshots;
using ReOpen.Windows.SnapshotStorage;
using StoreRead = ReOpen.Windows.SnapshotStorage.SnapshotRead;

namespace ReOpen.App.Recording;

internal interface IHistoryFiles
{
    StoreRead Read();
    SnapshotStatus Commit(byte[] bytes, string revision);
    SnapshotStatus Clear(string revision);
}

internal sealed class HistoryFiles(string? root = null) : IHistoryFiles
{
    // Resolve the profile and construct the store only on the storage worker.
    private SnapshotStore Open() => new(root ?? Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ReOpen"), Validate);

    internal static SnapshotValidation Validate(ReadOnlySpan<byte> bytes) =>
        SnapshotCodec.Validate(bytes.ToArray()) switch
        {
            SnapshotVerdict.Valid => SnapshotValidation.Valid,
            SnapshotVerdict.Corrupt => SnapshotValidation.Corrupt,
            SnapshotVerdict.Unsupported => SnapshotValidation.Unsupported,
            _ => throw new InvalidDataException()
        };

    public StoreRead Read() => Open().Read();
    public SnapshotStatus Commit(byte[] bytes, string revision) => Open().Commit(bytes, revision);
    public SnapshotStatus Clear(string revision) => Open().Clear(revision);
}
