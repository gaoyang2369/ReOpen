using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;

[assembly: InternalsVisibleTo("ReOpen.SnapshotStore.Checks")]

namespace ReOpen.Windows.SnapshotStorage;

public enum SnapshotValidation { Corrupt, Valid, Unsupported }
public delegate SnapshotValidation SnapshotValidator(ReadOnlySpan<byte> bytes);

public enum SnapshotSource { None, Active, Backup }
public enum SnapshotStatus
{
    Missing, Loaded, Recovered, Committed, Cleared, Conflict,
    Corrupt, Unsupported, TooLarge, Unavailable
}

public sealed record SnapshotRead(
    SnapshotStatus Status, SnapshotSource Source = SnapshotSource.None,
    byte[]? Bytes = null, string? Revision = null);

internal enum SavePoint { BeforeFlush, AfterFlush, BeforePublish }

public sealed class SnapshotStore
{
    public const int MaxBytes = 4 * 1024 * 1024;

    private readonly SnapshotPaths paths;
    private readonly SnapshotValidator validate;
    private readonly Action<SavePoint>? checkpoint;

    public SnapshotStore(string root, SnapshotValidator validate) : this(root, validate, null) { }

    internal SnapshotStore(string root, SnapshotValidator validate, Action<SavePoint>? checkpoint)
    {
        paths = new SnapshotPaths(root);
        this.validate = validate ?? throw new ArgumentNullException(nameof(validate));
        this.checkpoint = checkpoint;
    }

    public SnapshotRead Read()
    {
        try
        {
            paths.CheckRoot();
            using var gate = SnapshotGate.Acquire(paths.Gate, writing: false);
            var result = Inspect(gate);
            // A first writer may have created the gate while we read an uninitialized root.
            if (gate == null && SnapshotPaths.CheckEntry(paths.Gate))
            {
                using var retry = SnapshotGate.Acquire(paths.Gate, writing: false);
                return Inspect(retry);
            }
            return result;
        }
        catch (Exception error) when (IsStorageFailure(error))
        {
            return new(SnapshotStatus.Unavailable);
        }
    }

    public SnapshotStatus Commit(ReadOnlySpan<byte> bytes, string expectedRevision)
    {
        if (bytes.Length > MaxBytes)
            return SnapshotStatus.TooLarge;

        return Update(bytes.ToArray(), expectedRevision);
    }

    /// <summary>The host must obtain confirmation for this exact revision.</summary>
    public SnapshotStatus Clear(string expectedRevision) => Update(null, expectedRevision);

    private SnapshotStatus Update(byte[]? candidate, string expectedRevision)
    {
        ArgumentException.ThrowIfNullOrEmpty(expectedRevision);
        try
        {
            paths.CheckRoot();
            Directory.CreateDirectory(paths.Root);
            paths.CheckRoot();
            using var gate = SnapshotGate.Acquire(paths.Gate, writing: true)!;
            var current = Inspect(gate);
            if (current.Revision == null)
                return current.Status;
            if (expectedRevision != current.Revision)
                return SnapshotStatus.Conflict;

            SnapshotPaths.CheckEntry(paths.Stage);
            if (candidate == null)
            {
                SnapshotGate.Advance(gate);
                File.Delete(paths.Stage);
                // Delete the selected copy last so a failed clear keeps usable history.
                if (current.Source == SnapshotSource.Backup)
                {
                    File.Delete(paths.Active);
                    File.Delete(paths.Backup);
                }
                else
                {
                    File.Delete(paths.Backup);
                    File.Delete(paths.Active);
                }
                return SnapshotStatus.Cleared;
            }

            if (current.Status == SnapshotStatus.Corrupt)
                return SnapshotStatus.Corrupt;

            return Publish(gate, candidate, current.Source);
        }
        catch (Exception error) when (IsStorageFailure(error))
        {
            return SnapshotStatus.Unavailable;
        }
    }

    private SnapshotStatus Publish(FileStream gate, byte[] bytes, SnapshotSource source)
    {
        File.Delete(paths.Stage);
        try
        {
            using (var stage = new FileStream(paths.Stage, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None))
            {
                stage.Write(bytes);
                checkpoint?.Invoke(SavePoint.BeforeFlush);
                stage.Flush(flushToDisk: true);
                checkpoint?.Invoke(SavePoint.AfterFlush);
                stage.Position = 0;
                var staged = new byte[bytes.Length];
                stage.ReadExactly(staged);
                if (stage.Length != bytes.Length || !staged.AsSpan().SequenceEqual(bytes))
                    return SnapshotStatus.Unavailable;

                var status = Classify(staged);
                if (status != SnapshotStatus.Loaded)
                    return status;
            }

            checkpoint?.Invoke(SavePoint.BeforePublish);
            SnapshotGate.Advance(gate);
            if (source == SnapshotSource.Active)
                File.Replace(paths.Stage, paths.Active, paths.Backup);
            else
                // Never rotate a corrupt primary over the only verified backup.
                File.Move(paths.Stage, paths.Active, overwrite: true);

            return SnapshotStatus.Committed;
        }
        finally
        {
            File.Delete(paths.Stage);
        }
    }

    private SnapshotRead Inspect(FileStream? gate)
    {
        var stamp = SnapshotGate.ReadStamp(gate);
        var active = ReadFile(paths.Active);
        if (active.Status is SnapshotStatus.Unsupported or SnapshotStatus.TooLarge)
            return active;

        var backup = ReadFile(paths.Backup);
        if (backup.Status is SnapshotStatus.Unsupported or SnapshotStatus.TooLarge)
            return backup;

        // Bind the token to both files, including malformed bytes.
        // Direct loss or corruption must invalidate an earlier confirmation.
        var revision = Revision(stamp, active.Bytes, backup.Bytes);
        if (active.Status == SnapshotStatus.Loaded)
            return new(SnapshotStatus.Loaded, SnapshotSource.Active, active.Bytes, revision);
        if (backup.Status == SnapshotStatus.Loaded)
            return new(SnapshotStatus.Recovered, SnapshotSource.Backup, backup.Bytes, revision);
        if (active.Status == SnapshotStatus.Corrupt || backup.Status == SnapshotStatus.Corrupt)
            return new(SnapshotStatus.Corrupt, Revision: revision);
        return new(SnapshotStatus.Missing, Revision: revision);
    }

    private SnapshotRead ReadFile(string path)
    {
        if (!SnapshotPaths.CheckEntry(path))
            return new(SnapshotStatus.Missing);

        using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        SnapshotPaths.RequireSingleLink(file);
        if (file.Length > MaxBytes)
            return new(SnapshotStatus.TooLarge);

        var bytes = new byte[(int)file.Length];
        file.ReadExactly(bytes);
        var status = Classify(bytes);
        return status == SnapshotStatus.Unsupported ? new(status) : new(status, Bytes: bytes);
    }

    private SnapshotStatus Classify(byte[] bytes) => validate(bytes) switch
    {
        SnapshotValidation.Valid => SnapshotStatus.Loaded,
        SnapshotValidation.Corrupt => SnapshotStatus.Corrupt,
        SnapshotValidation.Unsupported => SnapshotStatus.Unsupported,
        _ => throw new IOException("Unknown validator verdict.")
    };

    private string Revision(Guid stamp, byte[]? active, byte[]? backup)
    {
        static string Hash(byte[]? bytes) => bytes == null ? "-" : Convert.ToHexString(SHA256.HashData(bytes));

        var key = $"{paths.Root.ToUpperInvariant()}|{stamp:N}|{Hash(active)}|{Hash(backup)}";
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(key)));
    }

    private static bool IsStorageFailure(Exception error) =>
        error is IOException or UnauthorizedAccessException or System.Security.SecurityException;
}
