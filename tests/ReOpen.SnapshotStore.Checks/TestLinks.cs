using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

// Directory junctions exercise reparse rejection without requiring symbolic link privileges.
internal static class TestLinks
{
    [DllImport("kernel32.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
    public static extern bool CreateHardLinkW(string path, string target, IntPtr security);

    public static void CreateJunction(string path, string target)
    {
        Directory.CreateDirectory(path);
        const uint genericWrite = 0x40000000;
        const uint openExisting = 3;
        const uint openReparseDirectory = 0x02200000;
        using var handle = CreateFileW(path, genericWrite, 0, IntPtr.Zero,
            openExisting, openReparseDirectory, IntPtr.Zero);

        // REPARSE_DATA_BUFFER for IO_REPARSE_TAG_MOUNT_POINT. Both names include a terminator.
        var substitute = Encoding.Unicode.GetBytes(@"\??\" + target);
        var display = Encoding.Unicode.GetBytes(target);
        using var buffer = new MemoryStream();
        using var writer = new BinaryWriter(buffer);
        writer.Write(0xA0000003u);
        writer.Write(checked((ushort)(12 + substitute.Length + display.Length)));
        writer.Write((ushort)0);
        writer.Write((ushort)0);
        writer.Write((ushort)substitute.Length);
        writer.Write((ushort)(substitute.Length + 2));
        writer.Write((ushort)display.Length);
        writer.Write(substitute);
        writer.Write((ushort)0);
        writer.Write(display);
        writer.Write((ushort)0);

        const uint setReparsePoint = 0x000900A4;
        if (handle.IsInvalid || !DeviceIoControl(handle, setReparsePoint, buffer.ToArray(),
                (uint)buffer.Length, IntPtr.Zero, 0, out _, IntPtr.Zero))
            throw new IOException("Could not create the test junction.");
    }

    [DllImport("kernel32.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
    private static extern SafeFileHandle CreateFileW(string path, uint access, uint share,
        IntPtr security, uint disposition, uint flags, IntPtr template);

    [DllImport("kernel32.dll", ExactSpelling = true)]
    private static extern bool DeviceIoControl(SafeFileHandle handle, uint code, byte[] input,
        uint size, IntPtr output, uint capacity, out uint returned, IntPtr overlapped);
}
