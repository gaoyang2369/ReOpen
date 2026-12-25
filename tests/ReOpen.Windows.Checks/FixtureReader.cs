using System.ComponentModel;
using ReOpen.Windows.Discovery;

// Window state belongs only to the fixture. The reader has no window API.
internal enum WindowState { Visible, Hidden, NeverVisible }

internal sealed record Fixture(
    int Id,
    string? Owner = "current",
    int? Session = 7,
    int? TokenSession = null,
    bool Interactive = true,
    bool Service = false,
    bool? Elevated = false,
    int? Parent = null,
    long Created = 10,
    string Path = @"C:\Fixture\Tool.exe",
    WindowState Window = WindowState.NeverVisible,
    bool Vanished = false,
    bool DenyToken = false,
    bool DenyPath = false,
    bool Exited = false);

internal sealed class FixtureReader(params Fixture[] items) : IProcessReader
{
    public int SelfId => 1;
    public Fixture Caller { get; init; } = new(1);
    public bool FailSnapshot { get; set; }
    public int Samples { get; private set; }
    public int Handles { get; private set; }
    public List<int> Opened { get; } = [];
    public List<int> PathReads { get; } = [];

    public ProcessSnapshot Snapshot()
    {
        Samples++;
        if (FailSnapshot)
            throw new Win32Exception(5);
        return new(100, items.Select(item => new ProcessSlot(item.Id, item.Session, item.Parent)).ToArray());
    }

    public IProcessHandle Open(int id)
    {
        Opened.Add(id);
        var item = id == SelfId ? Caller : items.Single(item => item.Id == id);
        if (item.Vanished)
            throw new Win32Exception(87);
        Handles++;
        return new Handle(this, item);
    }

    private sealed class Handle(FixtureReader reader, Fixture item) : IProcessHandle
    {
        public TokenFacts ReadToken() => item.DenyToken
            ? throw new UnauthorizedAccessException()
            : new(item.Owner, item.TokenSession ?? item.Session ?? 0, item.Interactive, item.Service, item.Elevated);

        public long CreationTime => item.Created;
        public bool IsRunning => !item.Exited;

        public string? ReadImagePath()
        {
            reader.PathReads.Add(item.Id);
            return item.DenyPath ? throw new UnauthorizedAccessException() : item.Path;
        }

        public void Dispose() => reader.Handles--;
    }
}
