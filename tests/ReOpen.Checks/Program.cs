using ReOpen.Checks.Discovery;
using ReOpen.Core.Discovery;

// Exercise the contract with synthetic observations only.
IProcessSource source = new FixtureSource();
var observations = source.Capture();
if (observations.Count != 3 ||
    observations[0].ImagePath != observations[1].ImagePath ||
    observations[1].ParentProcessId != observations[0].ProcessId ||
    observations[2].ImagePath is not null)
{
    throw new InvalidOperationException("Discovery must represent related and inaccessible processes.");
}

Console.WriteLine("PASS Discovery contract accepts shared paths, parent IDs and an unknown path.");

ClassificationChecks.Run();

internal sealed class FixtureSource : IProcessSource
{
    public IReadOnlyList<ProcessObservation> Capture() =>
    [
        new(101, @"C:\Fixture\Tool.exe", null),
        new(102, @"C:\Fixture\Tool.exe", 101),
        new(103, null, null)
    ];
}
