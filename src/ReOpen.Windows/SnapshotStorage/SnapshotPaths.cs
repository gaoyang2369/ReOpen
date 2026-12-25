using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace ReOpen.Windows.SnapshotStorage;

// The host supplies a private local directory. No caller-supplied leaf names.
internal sealed class SnapshotPaths
{
    public SnapshotPaths(string root)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(root);
        root = root.Replace('/', '\\');
        if (!Path.IsPathFullyQualified(root) || root[1] != ':' || !char.IsAsciiLetter(root[0]) ||
            root[3..].Split('\\').Any(part => part.EndsWith('.') || part.EndsWith(' ') ||
                part.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0))
            throw new ArgumentException("Expected an absolute local directory without traversal.", nameof(root));

        Root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(root));
        if (Root.Length <= 3)
            throw new ArgumentException("A private subdirectory is required.", nameof(root));

        Active = Path.Combine(Root, "history.bin");
        Backup = Path.Combine(Root, "history.bak");
        Stage = Path.Combine(Root, "history.tmp");
        Gate = Path.Combine(Root, "history.lock");
    }

    public string Root { get; }
    public string Active { get; }
    public string Backup { get; }
    public string Stage { get; }
    public string Gate { get; }

    public void CheckRoot()
    {
        if (new DriveInfo(Root).DriveType != DriveType.Fixed)
            throw new IOException("Expected a fixed local drive.");

        // Check parents first, including when the final directory does not yet exist.
        var directories = new Stack<DirectoryInfo>();
        for (var current = new DirectoryInfo(Root); current != null; current = current.Parent)
            directories.Push(current);

        foreach (var directory in directories)
            if (!CheckEntry(directory.FullName, directory: true))
                break;
    }

    public static bool CheckEntry(string path, bool directory = false)
    {
        FileAttributes attributes;
        try
        {
            attributes = File.GetAttributes(path);
        }
        catch (FileNotFoundException) { return false; }
        catch (DirectoryNotFoundException) { return false; }

        if (attributes.HasFlag(FileAttributes.ReparsePoint) ||
            attributes.HasFlag(FileAttributes.Directory) != directory)
            throw new IOException("Unexpected storage entry.");
        return true;
    }

    // Reparse checks alone do not detect hard links. In particular the gate is updated in place.
    public static void RequireSingleLink(FileStream file)
    {
        const int fileStandardInfo = 1;
        if (!GetFileInformationByHandleEx(file.SafeFileHandle, fileStandardInfo,
                out var info, (uint)Marshal.SizeOf<StandardInfo>()) || info.NumberOfLinks != 1)
            throw new IOException("Cannot verify a private file.");
    }

    [StructLayout(LayoutKind.Explicit, Size = 24)]
    private struct StandardInfo
    {
        [FieldOffset(16)] public uint NumberOfLinks;
    }

    [DllImport("kernel32.dll", ExactSpelling = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetFileInformationByHandleEx(
        SafeFileHandle handle, int kind, out StandardInfo info, uint size);
}
