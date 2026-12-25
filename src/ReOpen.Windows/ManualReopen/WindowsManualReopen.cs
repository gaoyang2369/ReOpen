using System.Diagnostics;
using System.Reflection.PortableExecutable;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Principal;
using Microsoft.Win32.SafeHandles;
using ReOpen.Core.ManualReopen;
using ReOpen.Core.Snapshots;
using ReOpen.Windows.Entries;

namespace ReOpen.Windows.ManualReopen;

public static class WindowsManualReopen
{
    // The trusted lookup supplies independently reviewed image facts, never a shortcut or a path verdict.
    public static ManualReopenService Create(
        Func<SnapshotGeneration?> selected,
        Func<CancellationToken, CurrentSample> observe,
        Func<string, ApplicationProof?> lookup,
        Func<ProcessStartInfo, bool>? request = null) =>
        new(selected, observe, (path, token) => Inspect(path, lookup, request ?? Start, token));

    private static bool Start(ProcessStartInfo info)
    {
        using var identity = WindowsIdentity.GetCurrent();
        if (new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator)) return false;
        using var process = Process.Start(info);
        return process is not null;
    }

    private static IReopenTarget? Inspect(string path, Func<string, ApplicationProof?> lookup,
        Func<ProcessStartInfo, bool> request, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        // Core already requires a canonical drive-qualified .exe. Reuse the local volume and
        // ancestor checks only. Never read or resolve shell links.
        if (!Local(path)) return null;
        var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        try
        {
            var revision = Revision(stream.SafeFileHandle, path);
            if (revision is not null && IsGuiImage(stream))
            {
                stream.Position = 0;
                var hash = Convert.ToHexString(SHA256.HashData(stream));
                token.ThrowIfCancellationRequested();
                var file = new CheckedFile(path, hash, revision, lookup(path));
                return new Lease(stream, file, lookup, request);
            }
        }
        catch (BadImageFormatException) { }
        catch
        {
            stream.Dispose();
            throw;
        }
        stream.Dispose();
        return null;
    }

    private static bool Local(string path) =>
        new LocalShortcutReader().IsLocal(path, directory: false) &&
        new DriveInfo(path).DriveType == DriveType.Fixed;

    // Structural filter only. Even a GUI image needs an independent direct-application proof.
    private static bool IsGuiImage(FileStream stream)
    {
        using var reader = new PEReader(stream, PEStreamOptions.LeaveOpen);
        var headers = reader.PEHeaders;
        var flags = headers.CoffHeader.Characteristics;
        if ((flags & (Characteristics.Dll | Characteristics.ExecutableImage | Characteristics.System))
            != Characteristics.ExecutableImage ||
            headers.PEHeader is not { Subsystem: Subsystem.WindowsGui, AddressOfEntryPoint: > 0 } pe)
            return false;

        return headers.SectionHeaders.Any(section =>
        {
            long offset = (long)pe.AddressOfEntryPoint - section.VirtualAddress;
            return section.SectionCharacteristics.HasFlag(SectionCharacteristics.MemExecute) &&
                offset >= 0 && offset < section.VirtualSize && offset < section.SizeOfRawData &&
                section.PointerToRawData >= pe.SizeOfHeaders &&
                (long)section.PointerToRawData + section.SizeOfRawData <= stream.Length;
        });
    }

    private sealed class Lease(FileStream stream, CheckedFile file, Func<string, ApplicationProof?> lookup,
        Func<ProcessStartInfo, bool> request) : IReopenTarget
    {
        public CheckedFile File => file;

        public ApplicationProof? ReadCurrentProof() => lookup(file.ResolvedPath);

        public bool RequestStart(CancellationToken cancellation)
        {
            var path = file.ResolvedPath;
            if (!Local(path) || Revision(stream.SafeFileHandle, path) != file.Revision) return false;
            var info = new ProcessStartInfo(path)
            {
                UseShellExecute = false,
                WorkingDirectory = Path.GetDirectoryName(path)!
            };
            cancellation.ThrowIfCancellationRequested();
            return request(info);
        }

        public void Dispose() => stream.Dispose();
    }

    private static string? Revision(SafeFileHandle handle, string path)
    {
        var buffer = new char[path.Length + 5];
        uint count = GetFinalPathNameByHandle(handle, buffer, (uint)buffer.Length, 0);
        if (count == 0 || count >= buffer.Length || new string(buffer, 0, (int)count) != @"\\?\" + path ||
            !GetFileInformationByHandle(handle, out var info) || info.Links != 1)
            return null;

        return $"{info.Volume:X8}-{info.IndexHigh:X8}{info.IndexLow:X8}-{info.LastWrite:X16}";
    }

    [StructLayout(LayoutKind.Explicit, Size = 52)]
    private struct FileInfoByHandle
    {
        [FieldOffset(20)] public long LastWrite;
        [FieldOffset(28)] public uint Volume;
        [FieldOffset(40)] public uint Links;
        [FieldOffset(44)] public uint IndexHigh;
        [FieldOffset(48)] public uint IndexLow;
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern uint GetFinalPathNameByHandle(
        SafeFileHandle file, [Out] char[] path, uint length, uint flags);

    [DllImport("kernel32.dll", ExactSpelling = true)]
    private static extern bool GetFileInformationByHandle(SafeFileHandle file, out FileInfoByHandle info);
}
