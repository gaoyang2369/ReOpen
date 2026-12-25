using System.Diagnostics;

namespace ReOpen.Windows.SnapshotStorage;

internal static class SnapshotGate
{
    // Writers never remove the gate. Its random stamp distinguishes identical commits
    // and even missing -> saved -> cleared from the original missing revision.
    public static FileStream? Acquire(string path, bool writing)
    {
        var elapsed = Stopwatch.StartNew();
        while (true)
        {
            if (!SnapshotPaths.CheckEntry(path) && !writing)
                return null;

            try
            {
                return writing
                    ? new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None)
                    : new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            }
            catch (IOException error) when ((error.HResult & 0xffff) == 32 &&
                                             elapsed.Elapsed < TimeSpan.FromSeconds(5))
            {
                Thread.Sleep(10);
            }
        }
    }

    public static Guid ReadStamp(FileStream? gate)
    {
        if (gate == null)
            return Guid.Empty;

        SnapshotPaths.RequireSingleLink(gate);
        if (gate.Length == 0)
            return Guid.Empty;
        if (gate.Length > 16)
            throw new IOException("Invalid revision stamp.");

        Span<byte> bytes = stackalloc byte[16];
        // A short first stamp after interruption still invalidates the old token.
        bytes.Clear();
        gate.ReadExactly(bytes[..(int)gate.Length]);
        return new Guid(bytes);
    }

    public static void Advance(FileStream gate)
    {
        gate.Position = 0;
        gate.Write(Guid.NewGuid().ToByteArray());
        gate.Flush(flushToDisk: true);
    }
}
