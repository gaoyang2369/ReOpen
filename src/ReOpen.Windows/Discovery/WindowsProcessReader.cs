using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Principal;
using Microsoft.Win32.SafeHandles;
using static ReOpen.Windows.Discovery.NativeMethods;

namespace ReOpen.Windows.Discovery;

internal sealed class WindowsProcessReader : IProcessReader
{
    public int SelfId => Environment.ProcessId;

    public ProcessSnapshot Snapshot()
    {
        const int snapshotProcesses = 0x2;
        const int noMoreFiles = 18;
        var before = DateTime.UtcNow.ToFileTimeUtc();
        using var snapshot = CreateToolhelp32Snapshot(snapshotProcesses, 0);
        if (snapshot.IsInvalid)
            throw new Win32Exception();

        var entries = new List<ProcessSlot>();
        var entry = new ProcessEntry { Size = Marshal.SizeOf<ProcessEntry>() };
        bool found = Process32FirstW(snapshot, ref entry);
        while (found)
        {
            // A cheap prefilter only. Verify the session again on the opened process token.
            int? session = ProcessIdToSessionId(entry.Id, out var value) ? value : null;
            entries.Add(new(entry.Id, session, entry.ParentId));
            found = Process32NextW(snapshot, ref entry);
        }
        int error = Marshal.GetLastPInvokeError();
        if (error != noMoreFiles)
            throw new Win32Exception(error);

        return new(before, entries);
    }

    public IProcessHandle Open(int id)
    {
        const int queryLimitedInformation = 0x1000;
        const int synchronize = 0x100000;
        var handle = OpenProcess(queryLimitedInformation | synchronize, false, id);
        if (!handle.IsInvalid)
            return new ProcessHandle(handle);

        int error = Marshal.GetLastPInvokeError();
        handle.Dispose();
        throw new Win32Exception(error);
    }

    private sealed class ProcessHandle(SafeProcessHandle handle) : IProcessHandle
    {
        public TokenFacts ReadToken()
        {
            const int tokenQuery = 0x8;
            if (!OpenProcessToken(handle, tokenQuery, out var token))
                throw new Win32Exception();

            using (token)
            using (var identity = new WindowsIdentity(token.DangerousGetHandle()))
            {
                var groups = identity.Groups ?? throw new SecurityException();
                if (!GetTokenInformation(token, TokenInfo.SessionId, out int session, sizeof(int), out _))
                    throw new Win32Exception();
                bool? elevated = GetTokenInformation(token, TokenInfo.Elevation, out int flag, sizeof(int), out _)
                    ? flag != 0 : null;
                return TokenFacts.FromGroups(identity.User?.Value, session, groups.Cast<SecurityIdentifier>(), elevated);
            }
        }

        public long CreationTime => GetProcessTimes(handle, out var created, out _, out _, out _)
            ? created : throw new Win32Exception();

        public string? ReadImagePath()
        {
            int length = 32768;
            var buffer = new char[length];
            return QueryFullProcessImageNameW(handle, 0, buffer, ref length) && length > 0
                ? new string(buffer, 0, length) : null;
        }

        public bool IsRunning
        {
            get
            {
                const int waitTimeout = 258;
                return WaitForSingleObject(handle, 0) == waitTimeout;
            }
        }

        public void Dispose() => handle.Dispose();
    }
}

internal static class NativeMethods
{
    internal enum TokenInfo { SessionId = 12, Elevation = 20 }

    // PROCESSENTRY32W. The fixed filename buffer is unused.
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    internal struct ProcessEntry
    {
        public int Size, Usage, Id;
        public nuint DefaultHeap;
        public int ModuleId, Threads, ParentId, Priority, Flags;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
        public string FileName;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    internal static extern SafeFileHandle CreateToolhelp32Snapshot(int flags, int processId);

    [DllImport("kernel32.dll", SetLastError = true, ExactSpelling = true)]
    internal static extern bool Process32FirstW(SafeFileHandle snapshot, ref ProcessEntry entry);

    [DllImport("kernel32.dll", SetLastError = true, ExactSpelling = true)]
    internal static extern bool Process32NextW(SafeFileHandle snapshot, ref ProcessEntry entry);

    [DllImport("kernel32.dll")]
    internal static extern bool ProcessIdToSessionId(int id, out int sessionId);

    [DllImport("kernel32.dll", SetLastError = true)]
    internal static extern SafeProcessHandle OpenProcess(int access, bool inherit, int id);

    [DllImport("advapi32.dll", SetLastError = true)]
    internal static extern bool OpenProcessToken(SafeProcessHandle process, int access, out SafeAccessTokenHandle token);

    [DllImport("advapi32.dll", SetLastError = true)]
    internal static extern bool GetTokenInformation(SafeAccessTokenHandle token, TokenInfo info, out int value,
        int size, out int returned);

    [DllImport("kernel32.dll", SetLastError = true)]
    internal static extern bool GetProcessTimes(SafeProcessHandle process, out long created, out long exited,
        out long kernel, out long user);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    internal static extern bool QueryFullProcessImageNameW(SafeProcessHandle process, int flags,
        [Out] char[] buffer, ref int length);

    [DllImport("kernel32.dll")]
    internal static extern int WaitForSingleObject(SafeProcessHandle process, int milliseconds);
}
