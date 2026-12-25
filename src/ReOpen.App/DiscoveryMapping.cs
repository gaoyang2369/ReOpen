using ReOpen.App.Preview;
using ReOpen.Core.Discovery.Classification;
using ReOpen.Windows.Discovery;

namespace ReOpen.App;

internal static class DiscoveryMapping
{
    internal static IReadOnlyList<ApplicationCandidate> Group(ProcessCapture sample) =>
        sample.Status is CaptureStatus.Complete or CaptureStatus.Partial
            ? ApplicationClassifier.Classify(sample.Rows.Select(ToFacts))
            : [];

    internal static PreviewState Present(ProcessCapture sample) => Present(sample.Status, Group(sample));

    internal static PreviewState Present(CaptureStatus status, IReadOnlyList<ApplicationCandidate> groups) =>
        status switch
        {
            CaptureStatus.Complete => PreviewState.Complete(groups.Select(ToRow)),
            CaptureStatus.Partial => PreviewState.Partial(groups.Select(ToRow)),
            _ => PreviewState.Failed
        };

    internal static ProcessFacts ToFacts(ObservedProcess process)
    {
        // Windows filters service tokens and supplies one combined maintenance flag.
        // Use one exclusion bucket for both subtypes and keep the display text neutral.
        var role = process switch
        {
            { IsHelper: true } => VerifiedRole.Helper,
            { IsInstallerOrUpdater: true } => VerifiedRole.Installer,
            _ => VerifiedRole.Unknown
        };
        return new(process.Observation, process.HasDirectEntry, role, process.IsSharedHost, process.IsElevated);
    }

    internal static PreviewRow ToRow(ApplicationCandidate candidate)
    {
        var decision = candidate.Decision switch
        {
            Decision.Eligible => PreviewDecision.Eligible,
            Decision.Review => PreviewDecision.Review,
            Decision.Excluded => PreviewDecision.Excluded,
            _ => throw new ArgumentOutOfRangeException(nameof(candidate))
        };
        return new(candidate.Label, candidate.PathHint, decision, Describe(candidate.Reason), candidate.InstanceCount);
    }

    internal static string Describe(ClassificationReason reason) =>
        reason switch
        {
            ClassificationReason.DirectEntry => "A direct application entry was verified.",
            ClassificationReason.UnverifiedEntry => "No direct application entry was verified.",
            ClassificationReason.VerifiedHelper => "This helper is managed by another application.",
            ClassificationReason.VerifiedService => "This process runs as a service.",
            ClassificationReason.VerifiedInstaller or ClassificationReason.VerifiedUpdater =>
                "This process installs or updates software.",
            ClassificationReason.MissingPath => "The application path is unavailable.",
            ClassificationReason.InvalidPath => "The path is not a supported local executable path.",
            ClassificationReason.SharedHost => "This shared host may run different applications.",
            ClassificationReason.Elevated => "This application is running with elevated permissions.",
            ClassificationReason.IncompleteEvidence => "Host status or elevation could not be verified.",
            ClassificationReason.ConflictingEvidence => "Instances of this application have conflicting evidence.",
            _ => throw new ArgumentOutOfRangeException(nameof(reason))
        };
}
