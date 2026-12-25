namespace ReOpen.Core.Recovery;

// Current describes a fresh, matching target. It does not attest the application role.
public enum TargetState { Unknown, Current, Missing, Stale, MetadataChanged, Conflicting }

// The lookup key and the independently verified direct application must agree.
// Leave unproven facts null. Only synthetic callers supply the simulation opt-in.
public sealed record TargetAssessment(
    string Identity,
    TargetState State,
    string? VerifiedApplicationIdentity = null,
    bool? IsSharedHost = null,
    bool? IsElevated = null,
    bool AllowSimulation = false);

public enum Presence
{
    UnknownIdentity,
    Present,
    Absent,
    Ambiguous,
    InvalidHistory,
    IncompleteHistory,
    IncompleteCapture,
    FailedCapture
}

public enum TargetReason
{
    Unverified,
    Excluded,
    Missing,
    Stale,
    MetadataChanged,
    Conflicting,
    SharedHost,
    Elevated,
    IdentityMismatch,
    SimulationNotAllowed,
    ConfirmedForSimulation
}

public sealed record RecoveryRow(string Identity, Presence Presence, TargetReason Target)
{
    public bool WouldReopen => Presence == Presence.Absent && Target == TargetReason.ConfirmedForSimulation;
}
