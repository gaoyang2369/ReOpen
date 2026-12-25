using System.Runtime.InteropServices;

namespace ReOpen.Windows.Entries;

internal interface IShortcutReader
{
    bool IsLocal(string path, bool directory);
    IEnumerable<(string Path, bool IsDirectory)> Enumerate(string directory);
    string? ReadTarget(string link);
}

internal sealed class LocalShortcutReader : IShortcutReader
{
    // Inspect the DOS mapping before touching a drive. A drive letter can also denote a network share.
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern uint QueryDosDevice(string name, [Out] char[] target, uint length);

    public bool IsLocal(string path, bool directory)
    {
        const string volume = @"\Device\HarddiskVolume";
        var buffer = new char[1024];
        if (QueryDosDevice(path[..2], buffer, (uint)buffer.Length) == 0)
            return false;
        var mapping = buffer.AsSpan(0, Array.IndexOf(buffer, '\0'));
        if (!mapping.StartsWith(volume, StringComparison.OrdinalIgnoreCase) ||
            mapping.Length == volume.Length || mapping[volume.Length..].ContainsAnyExceptInRange('0', '9'))
            return false;

        // Check ancestors too. A seemingly local folder may be a junction or a cloud placeholder.
        for (int start = 3; ; )
        {
            int end = path.IndexOf('\\', start);
            var flags = File.GetAttributes(end < 0 ? path : path[..end]);
            if ((flags & (FileAttributes.ReparsePoint | FileAttributes.Offline)) != 0)
                return false;
            if (end < 0)
                return flags.HasFlag(FileAttributes.Directory) == directory;
            if (!flags.HasFlag(FileAttributes.Directory))
                return false;
            start = end + 1;
        }
    }

    public IEnumerable<(string Path, bool IsDirectory)> Enumerate(string directory) =>
        new DirectoryInfo(directory).EnumerateFileSystemInfos()
            .Select(item => (item.FullName, item.Attributes.HasFlag(FileAttributes.Directory)));

    public string? ReadTarget(string link)
    {
        using var stream = new FileStream(link, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 1);
        return ShellLinkMetadata.Read(stream, Path.GetDirectoryName(link)!);
    }
}
