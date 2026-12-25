using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Principal;
using ReOpen.Core.Discovery;

[assembly: InternalsVisibleTo("ReOpen.Windows.Checks")]

namespace ReOpen.Windows.Discovery;

public enum CaptureStatus { Complete, Partial, Failed }

public sealed record ProcessCapture(CaptureStatus Status, IReadOnlyList<ObservedProcess> Rows);

public sealed record ObservedProcess(
    ProcessObservation Observation,
    bool? IsElevated,
    bool? HasDirectEntry,
    bool? IsHelper,
    bool? IsInstallerOrUpdater,
    bool? IsSharedHost);

// Only supply corroborated image metadata. Leave missing or disputed facts null.
public sealed record ImageEvidence(
    string TargetPath,
    bool? HasDirectEntry = null,
    bool? IsHelper = null,
    bool? IsInstallerOrUpdater = null,
    bool? IsSharedHost = null);

public sealed class WindowsProcessSource : IProcessSource
{
    private readonly IProcessReader reader;
    private readonly Func<string, ImageEvidence?>? resolveImage;

    public WindowsProcessSource() : this(new WindowsProcessReader()) { }

    /// <param name="resolveImage">
    /// Return null for missing evidence. Report malformed metadata with InvalidDataException.
    /// Read, COM and data failures make the sample partial. ArgumentException indicates a
    /// contract violation and propagates, as do cancellation and unexpected programming errors.
    /// </param>
    public WindowsProcessSource(Func<string, ImageEvidence?> resolveImage)
        : this(new WindowsProcessReader(), resolveImage) { }

    internal WindowsProcessSource(IProcessReader reader, Func<string, ImageEvidence?>? resolveImage = null)
    {
        this.reader = reader;
        this.resolveImage = resolveImage;
    }

    public IReadOnlyList<ProcessObservation> Capture() =>
        CaptureDetailed().Rows.Select(row => row.Observation).ToArray();

    public ProcessCapture CaptureDetailed()
    {
        try
        {
            using var self = reader.Open(reader.SelfId);
            var caller = self.ReadToken();
            if (!caller.IsInteractiveUser)
                return new(CaptureStatus.Failed, []);

            return Collect(caller, reader.Snapshot());
        }
        catch (Exception error) when (IsReadFailure(error))
        {
            return new(CaptureStatus.Failed, []);
        }
    }

    private ProcessCapture Collect(TokenFacts caller, ProcessSnapshot snapshot)
    {
        var rows = new List<ObservedProcess>();
        var started = new Dictionary<int, long>();
        var status = CaptureStatus.Complete;

        foreach (var slot in snapshot.Entries)
        {
            if (slot.Id == 0 || slot.Id == reader.SelfId || slot.SessionId == 0)
                continue;
            try
            {
                if (slot.SessionId is null)
                    status = CaptureStatus.Partial;
                else if (slot.SessionId == caller.SessionId)
                    ReadCandidate(slot);
            }
            catch (Exception error) when (IsReadFailure(error))
            {
                status = CaptureStatus.Partial;
            }
        }

        // Resolve only within the accepted sample. Equal timestamps cannot prove order.
        for (int i = 0; i < rows.Count; i++)
        {
            var observation = rows[i].Observation;
            if (observation.ParentProcessId is int parent &&
                (!started.TryGetValue(parent, out var time) || time >= started[observation.ProcessId]))
            {
                rows[i] = rows[i] with { Observation = observation with { ParentProcessId = null } };
            }
        }
        return new(status, rows.AsReadOnly());

        void ReadCandidate(ProcessSlot slot)
        {
            using var process = reader.Open(slot.Id);
            var token = process.ReadToken();
            if (string.IsNullOrWhiteSpace(token.UserSid))
            {
                status = CaptureStatus.Partial;
                return;
            }
            if (!token.IsInteractiveUser || token.UserSid != caller.UserSid || token.SessionId != caller.SessionId)
                return;

            // Do not attach a snapshot's parent to a new occupant of the same PID.
            var created = process.CreationTime;
            if (created >= snapshot.BeforeEnumeration)
            {
                status = CaptureStatus.Partial;
                return;
            }

            string? path;
            try
            {
                path = process.ReadImagePath();
            }
            catch (Exception error) when (IsReadFailure(error))
            {
                path = null;
            }

            ImageEvidence? evidence = null;
            if (path is not null && resolveImage is not null)
            {
                try
                {
                    evidence = resolveImage(path);
                }
                catch (Exception error) when (IsReadFailure(error) || error is COMException or InvalidDataException)
                {
                    status = CaptureStatus.Partial;
                }
            }

            if (!process.IsRunning)
            {
                status = CaptureStatus.Partial;
                return;
            }
            if (path is null || token.IsElevated is null)
                status = CaptureStatus.Partial;
            if (!string.Equals(path, evidence?.TargetPath, StringComparison.OrdinalIgnoreCase))
                evidence = null;

            started.Add(slot.Id, created);
            rows.Add(new(new(slot.Id, path, slot.ParentId), token.IsElevated, evidence?.HasDirectEntry,
                evidence?.IsHelper, evidence?.IsInstallerOrUpdater, evidence?.IsSharedHost));
        }
    }

    private static bool IsReadFailure(Exception error) =>
        error is Win32Exception or UnauthorizedAccessException or SecurityException or IOException;
}

internal sealed record TokenFacts(string? UserSid, int SessionId, bool Interactive, bool Service, bool? IsElevated)
{
    public bool IsInteractiveUser => !string.IsNullOrWhiteSpace(UserSid) && SessionId > 0 && Interactive && !Service;

    public static TokenFacts FromGroups(string? userSid, int sessionId, IEnumerable<SecurityIdentifier> groups,
        bool? elevated)
    {
        bool interactive = false;
        bool service = false;
        foreach (var group in groups)
        {
            interactive |= group.IsWellKnown(WellKnownSidType.InteractiveSid);
            // Also exclude service-specific SIDs, even if the token has an interactive group.
            service |= group.IsWellKnown(WellKnownSidType.ServiceSid) ||
                group.Value.StartsWith("S-1-5-80-", StringComparison.Ordinal);
        }
        return new(userSid, sessionId, interactive, service, elevated);
    }
}

internal sealed record ProcessSlot(int Id, int? SessionId, int? ParentId);
internal sealed record ProcessSnapshot(long BeforeEnumeration, IReadOnlyList<ProcessSlot> Entries);

internal interface IProcessReader
{
    int SelfId { get; }
    ProcessSnapshot Snapshot();
    IProcessHandle Open(int id);
}

internal interface IProcessHandle : IDisposable
{
    TokenFacts ReadToken();
    long CreationTime { get; }
    string? ReadImagePath();
    bool IsRunning { get; }
}
