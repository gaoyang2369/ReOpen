using static ReOpen.Core.Discovery.Classification.ClassificationReason;

namespace ReOpen.Core.Discovery.Classification;

public static class ApplicationClassifier
{
    public static IReadOnlyList<ApplicationCandidate> Classify(IEnumerable<ProcessFacts> sample)
    {
        var rows = new List<ApplicationCandidate>();
        var groups = new Dictionary<(string Identity, VerifiedRole Role), ApplicationCandidate>();
        foreach (var facts in sample)
        {
            var row = ClassifyInstance(facts);
            if (row.Identity is null)
            {
                // Neither a missing path nor a shared host identifies the underlying app.
                rows.Add(row);
                continue;
            }

            // One binary can act as both the main application and a verified helper.
            var key = (row.Identity, row.Role);
            groups[key] = groups.TryGetValue(key, out var previous) ? Merge(previous, row) : row;
        }

        return rows.Concat(groups.Values)
            .OrderBy(row => row.Identity, StringComparer.Ordinal)
            .ThenBy(row => row.Role)
            .ThenBy(row => row.Reason)
            .ThenBy(row => row.PathHint, StringComparer.Ordinal)
            .ToArray();
    }

    private static ApplicationCandidate Merge(ApplicationCandidate group, ApplicationCandidate next)
    {
        // Keep a deterministic spelling for display even if the sample order changes.
        var display = string.CompareOrdinal(group.PathHint, next.PathHint) <= 0 ? group : next;
        var conflict = group.Reason != next.Reason;
        return display with
        {
            InstanceCount = group.InstanceCount + 1,
            Decision = conflict ? Decision.Review : group.Decision,
            Reason = conflict ? ConflictingEvidence : group.Reason
        };
    }

    private static ApplicationCandidate ClassifyInstance(ProcessFacts facts)
    {
        var image = facts.Observation.ImagePath;
        var path = LocalExecutablePath(image);
        var identity = facts.IsSharedHost == true ? null : path?.ToUpperInvariant();
        var label = path is null ? "Unknown application" : path[(path.LastIndexOf('\\') + 1)..];

        // A positive entry cannot override an excluded role. Visibility, publisher and
        // temporary process relationships provide no proof of a direct application.
        var (decision, reason) = facts.Role switch
        {
            VerifiedRole.Helper => (Decision.Excluded, VerifiedHelper),
            VerifiedRole.Service => (Decision.Excluded, VerifiedService),
            VerifiedRole.Installer => (Decision.Excluded, VerifiedInstaller),
            VerifiedRole.Updater => (Decision.Excluded, VerifiedUpdater),
            _ when facts.IsSharedHost == true => (Decision.Review, SharedHost),
            _ when string.IsNullOrWhiteSpace(image) => (Decision.Review, MissingPath),
            _ when path is null => (Decision.Review, InvalidPath),
            _ when facts.IsElevated == true => (Decision.Review, Elevated),
            _ when facts.HasDirectEntry != true => (Decision.Review, UnverifiedEntry),
            VerifiedRole.Unknown when facts.IsSharedHost == false && facts.IsElevated == false =>
                (Decision.Eligible, DirectEntry),
            _ => (Decision.Review, IncompleteEvidence)
        };

        return new ApplicationCandidate(identity, label, path, facts.Role, decision, reason, 1);
    }

    // A device name stays reserved before the first extension, even in a directory.
    private static bool IsReservedDeviceName(ReadOnlySpan<char> component)
    {
        var dot = component.IndexOf('.');
        var stem = dot < 0 ? component : component[..dot];
        const StringComparison comparison = StringComparison.OrdinalIgnoreCase;

        if (stem.Length == 3)
        {
            return stem.Equals("CON", comparison) || stem.Equals("PRN", comparison) ||
                   stem.Equals("AUX", comparison) || stem.Equals("NUL", comparison);
        }

        return stem.Length == 4 && stem[3] is (>= '1' and <= '9') or '¹' or '²' or '³' &&
               (stem[..3].Equals("COM", comparison) || stem[..3].Equals("LPT", comparison));
    }

    // Parse the same drive-qualified subset on every OS without resolving against
    // the host filesystem, its working directory or its path separator rules.
    private static string? LocalExecutablePath(string? image)
    {
        if (image is null || image.Length < 4 || !char.IsAsciiLetter(image[0]) ||
            image[1] != ':' || image[2] is not ('\\' or '/') ||
            !image.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var path = image.Replace('/', '\\');
        foreach (var part in path[3..].Split('\\'))
        {
            if (part.Length == 0 || part[^1] is '.' or ' ' || part.Any(char.IsControl) ||
                part.AsSpan().ContainsAny("<>:\"|?*") || IsReservedDeviceName(part))
            {
                return null;
            }
        }

        return path;
    }
}
