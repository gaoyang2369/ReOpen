namespace ReOpen.Core.Discovery;

// A process can have no visible window and still be a useful application.
// An observation alone never grants permission to launch its executable.
public sealed record ProcessObservation(int ProcessId, string? ImagePath, int? ParentProcessId);

public interface IProcessSource
{
    IReadOnlyList<ProcessObservation> Capture();
}
