using System.Buffers.Binary;
using System.Text;

namespace ReOpen.Windows.Entries;

// Read a conservative subset of MS-SHLLINK sections 2.1-2.5. Never ask the shell to resolve a link.
internal static class ShellLinkMetadata
{
    private static readonly Guid ShellLink = new("00021401-0000-0000-C000-000000000046");
    private static readonly Encoding Ansi = CodePagesEncodingProvider.Instance.GetEncoding(0)!;

    public static string? Read(Stream stream, string linkDirectory)
    {
        const int headerSize = 76;
        const uint idList = 1, linkInfo = 2, name = 4, relative = 8, working = 16, icon = 64, unicode = 128;
        const uint supported = idList | linkInfo | name | relative | working | icon | unicode;
        if (stream.Length is < headerSize or > 256 * 1024)
            throw new InvalidDataException();

        Span<byte> header = stackalloc byte[headerSize];
        stream.ReadExactly(header);
        if (Number(header, 0) != headerSize || new Guid(header[4..20]) != ShellLink)
            throw new InvalidDataException();

        // In particular, reject HasArguments before reading any StringData.
        uint flags = Number(header, 20);
        if ((flags & linkInfo) == 0 || (flags & ~supported) != 0)
            return null;

        using var reader = new BinaryReader(stream, Encoding.Unicode, leaveOpen: true);
        if ((flags & idList) != 0)
        {
            // Shell identifiers are opaque. Require a second agreeing filesystem hint.
            if ((flags & relative) == 0)
                return null;
            SkipIdList(reader);
        }

        var size = reader.ReadUInt32();
        if (size < 28 || size - 4 > stream.Length - stream.Position)
            throw new InvalidDataException();
        var info = new byte[size];
        stream.ReadExactly(info.AsSpan(4));
        var path = LocalPath(info);
        if (path is null)
            return null;

        foreach (uint field in new[] { name, relative, working, icon })
        {
            if ((flags & field) == 0)
                continue;
            bool wide = (flags & unicode) != 0;
            int length = reader.ReadUInt16() * (wide ? 2 : 1);
            if (field != relative)
            {
                stream.Position += length;
                continue;
            }

            // A second filesystem hint must agree with the absolute path. This operation is lexical.
            var hint = (wide ? Encoding.Unicode : Ansi).GetString(reader.ReadBytes(length));
            if (!AgreesWithTarget(hint, linkDirectory, path))
                return null;
        }

        // Allow tracking and property metadata, never an alternate target or installer descriptor.
        while (true)
        {
            uint block = reader.ReadUInt32();
            if (block == 0)
                return stream.Position == stream.Length ? path : null;
            if (block < 8 || block - 4 > stream.Length - stream.Position)
                throw new InvalidDataException();
            if (reader.ReadUInt32() is not (0xA0000003 or 0xA0000009))
                return null;
            stream.Position += block - 8;
        }
    }

    // Avoid GetFullPath on untrusted hints. Short-name expansion can access the filesystem.
    private static bool AgreesWithTarget(string hint, string directory, string target)
    {
        if (hint.Length == 0 || Path.IsPathRooted(hint))
            return false;
        var parts = new List<string>(directory.Split('\\'));
        foreach (var part in hint.Split('\\'))
        {
            if (part == ".")
                continue;
            if (part == "..")
            {
                if (parts.Count <= 1)
                    return false;
                parts.RemoveAt(parts.Count - 1);
            }
            else
            {
                if (part.Length == 0 || part.AsSpan().ContainsAny(Path.GetInvalidFileNameChars()))
                    return false;
                parts.Add(part);
            }
        }
        return string.Equals(string.Join('\\', parts), target, StringComparison.OrdinalIgnoreCase);
    }

    private static void SkipIdList(BinaryReader reader)
    {
        var stream = reader.BaseStream;
        int length = reader.ReadUInt16();
        long end = stream.Position + length;
        if (end > stream.Length)
            throw new InvalidDataException();
        while (stream.Position < end)
        {
            int size = reader.ReadUInt16();
            if (size == 0 && stream.Position == end)
                return;
            if (size < 2)
                break;
            stream.Position += size - 2;
        }
        throw new InvalidDataException();
    }

    private static string? LocalPath(ReadOnlySpan<byte> info)
    {
        uint header = Number(info, 4);
        if (header is not (28 or 36) || header > info.Length ||
            Number(info, 8) != 1 || Number(info, 20) != 0)
            return null; // Local volume only. No network-relative link information.

        int volume = Offset(info, 12, (int)header);
        int start = Offset(info, 16, volume + 17);
        if (Number(info, volume) != start - volume || Number(info, volume + 4) != 3)
            return null;

        int suffix = Offset(info, 24, start + 1);
        int wideStart = header == 36 ? Offset(info, 28, suffix + 1) : info.Length;
        var path = Text(info[start..suffix], Ansi) + Text(info[suffix..wideStart], Ansi);
        if (header == 36)
        {
            int wideSuffix = Offset(info, 32, wideStart + 2);
            var widePath = Text(info[wideStart..wideSuffix], Encoding.Unicode) +
                Text(info[wideSuffix..], Encoding.Unicode);
            if (!string.Equals(path, widePath, StringComparison.OrdinalIgnoreCase))
                return null;
            path = widePath;
        }
        return path;
    }

    private static string Text(ReadOnlySpan<byte> bytes, Encoding encoding)
    {
        var value = encoding.GetString(bytes);
        if (value.Length == 0 || value[^1] != '\0' || value.AsSpan(..^1).ContainsAny('\0', '\uFFFD'))
            throw new InvalidDataException();
        return value[..^1];
    }

    private static int Offset(ReadOnlySpan<byte> info, int field, int minimum)
    {
        uint value = Number(info, field);
        if (value < minimum || value >= info.Length)
            throw new InvalidDataException();
        return (int)value;
    }

    private static uint Number(ReadOnlySpan<byte> data, int offset) =>
        BinaryPrimitives.ReadUInt32LittleEndian(data[offset..]);
}
