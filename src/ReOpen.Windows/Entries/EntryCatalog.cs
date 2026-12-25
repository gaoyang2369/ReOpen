using System.Collections.Frozen;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using ReOpen.Windows.Discovery;

[assembly: InternalsVisibleTo("ReOpen.Entry.Checks")]

namespace ReOpen.Windows.Entries;

public sealed record EntryDiagnostics(CaptureStatus Status, int Links, int Targets, int Rejected, int Failures);

/// <summary>Build once for each sample. A miss always means unknown, even after a complete scan.</summary>
public sealed class EntryCatalog
{
    private readonly FrozenSet<string> targets;
    public EntryDiagnostics Diagnostics { get; }

    private EntryCatalog(HashSet<string> paths, EntryDiagnostics diagnostics)
    {
        targets = paths.ToFrozenSet(StringComparer.OrdinalIgnoreCase);
        Diagnostics = diagnostics;
    }

    public ImageEvidence? Resolve(string imagePath) =>
        targets.Contains(imagePath) ? new(imagePath, HasDirectEntry: true) : null;

    public static EntryCatalog Build(IEnumerable<string> roots, CancellationToken cancellation = default) =>
        Build(roots, new LocalShortcutReader(), cancellation);

    internal static EntryCatalog Build(IEnumerable<string> roots, IShortcutReader reader,
        CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(roots);
        const int maxRoots = 32, maxItems = 16384, maxDepth = 16;
        var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        int links = 0, rejected = 0, failures = 0, completed = 0, items = 0, supplied = 0;

        cancellation.ThrowIfCancellationRequested();
        try
        {
            foreach (var root in roots)
            {
                cancellation.ThrowIfCancellationRequested();
                if (++supplied > maxRoots)
                {
                    failures++;
                    break;
                }
                Scan(Path.TrimEndingDirectorySeparator(root), 0);
                if (items > maxItems)
                    break;
            }
        }
        catch (Exception e) when (IsReadFailure(e))
        {
            failures++;
        }

        cancellation.ThrowIfCancellationRequested();
        var status = completed == 0 && paths.Count == 0 ? CaptureStatus.Failed :
            failures > 0 ? CaptureStatus.Partial : CaptureStatus.Complete;
        return new(paths, new(status, links, paths.Count, rejected, failures));

        void Scan(string directory, int depth)
        {
            try
            {
                if (depth > maxDepth || !IsAbsolutePath(directory) || !reader.IsLocal(directory, directory: true))
                {
                    failures++;
                    return;
                }

                foreach (var item in reader.Enumerate(directory))
                {
                    cancellation.ThrowIfCancellationRequested();
                    if (++items > maxItems)
                    {
                        failures++;
                        return;
                    }
                    if (item.IsDirectory)
                    {
                        Scan(item.Path, depth + 1);
                        if (items > maxItems)
                            return;
                    }
                    else if (item.Path.EndsWith(".lnk", StringComparison.OrdinalIgnoreCase))
                    {
                        links++;
                        Inspect(item.Path);
                    }
                }
                completed++;
            }
            catch (Exception e) when (IsReadFailure(e))
            {
                failures++;
            }
        }

        void Inspect(string link)
        {
            try
            {
                if (!IsAbsolutePath(link) || !reader.IsLocal(link, directory: false))
                {
                    failures++;
                    return;
                }
                var path = reader.ReadTarget(link);
                if (path is null || !IsAbsolutePath(path) ||
                    !path.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ||
                    !reader.IsLocal(path, directory: false))
                {
                    rejected++;
                    return;
                }
                paths.Add(path);
            }
            catch (Exception e) when (IsReadFailure(e))
            {
                failures++;
            }
        }
    }

    // Reject aliases and device names before any file access. Do not expand variables or dot segments.
    private static bool IsAbsolutePath(string path)
    {
        if (path.Length is <= 3 or > 32767 || !char.IsAsciiLetter(path[0]) || path[1..3] != @":\")
            return false;

        foreach (var part in path[3..].Split('\\'))
        {
            if (part.Length is 0 or > 255 || part[^1] is '.' or ' ' ||
                part.AsSpan().ContainsAny(Path.GetInvalidFileNameChars()))
                return false;
            var stem = part.Split('.', 2)[0].TrimEnd(' ').ToUpperInvariant();
            if (stem is "CON" or "PRN" or "AUX" or "NUL" or "CONIN$" or "CONOUT$" ||
                (stem.Length == 4 && stem[..3] is "COM" or "LPT" && "123456789¹²³".Contains(stem[3])))
                return false;
        }
        return true;
    }

    private static bool IsReadFailure(Exception error) => error is IOException or InvalidDataException
        or UnauthorizedAccessException or SecurityException or Win32Exception or COMException;
}
