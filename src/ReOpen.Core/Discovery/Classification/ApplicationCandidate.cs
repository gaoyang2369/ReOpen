namespace ReOpen.Core.Discovery.Classification;

// Null signals are unknown. Only the source can attest a direct user-facing entry or a role.
public sealed record ProcessFacts(
    ProcessObservation Observation,
    bool? HasDirectEntry = null,
    VerifiedRole Role = VerifiedRole.Unknown,
    bool? IsSharedHost = null,
    bool? IsElevated = null,
    bool? HasVisibleWindow = null,
    string? Publisher = null);

public enum VerifiedRole { Unknown, Helper, Service, Installer, Updater }

public enum Decision { Review, Eligible, Excluded }

public enum ClassificationReason
{
    UnverifiedEntry,
    DirectEntry,
    VerifiedHelper,
    VerifiedService,
    VerifiedInstaller,
    VerifiedUpdater,
    MissingPath,
    InvalidPath,
    SharedHost,
    Elevated,
    IncompleteEvidence,
    ConflictingEvidence
}

// Identity is a comparison key. PathHint is for local display only.
public sealed record ApplicationCandidate(
    string? Identity,
    string Label,
    string? PathHint,
    VerifiedRole Role,
    Decision Decision,
    ClassificationReason Reason,
    int InstanceCount);
