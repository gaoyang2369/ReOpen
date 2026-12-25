using ReOpen.Core.Discovery;
using ReOpen.Core.Discovery.Classification;
using static ReOpen.Core.Discovery.Classification.ClassificationReason;
using static ReOpen.Core.Discovery.Classification.Decision;

namespace ReOpen.Checks.Discovery;

internal static class ClassificationChecks
{
    private const string Tray = @"C:\Tools\Tray.exe";
    private const string Browser = @"C:\Suite\Browser.exe";
    private const string Host = @"C:\Shared\Host.exe";
    private const string Publisher = "Fixture Vendor";

    private static ProcessFacts Direct(int pid, string? path) =>
        new(new ProcessObservation(pid, path, null), HasDirectEntry: true, IsSharedHost: false,
            IsElevated: false, HasVisibleWindow: true, Publisher: Publisher);

    // Independent expectations for a single synthetic sample. No filename implies a role.
    private static readonly ProcessFacts[] Sample =
    [
        Direct(1, Tray) with { HasVisibleWindow = false },
        Direct(2, @"D:\One\Kit.exe"),
        Direct(3, @"D:\Two\Kit.exe"),
        Direct(4, Browser),
        Direct(5, "c:/suite/browser.EXE"),
        Direct(6, Browser) with { Role = VerifiedRole.Helper },
        Direct(7, @"C:\Suite\Child.exe") with { Role = VerifiedRole.Helper },
        Direct(8, @"C:\System\Task.exe") with { Role = VerifiedRole.Service },
        Direct(9, @"C:\Suite\Patch.exe") with { Role = VerifiedRole.Updater },
        Direct(10, @"C:\Suite\Setup.exe") with { Role = VerifiedRole.Installer },
        Direct(11, Host) with { IsSharedHost = true },
        Direct(12, Host) with { IsSharedHost = true, HasDirectEntry = null },
        Direct(13, null),
        new(new ProcessObservation(14, null, 4)),
        Direct(15, @"Tools\Kit.exe"),
        Direct(16, @"C:\Tools\Admin.exe") with { IsElevated = true },
        new(new ProcessObservation(17, @"C:\Tools\Other.exe", 4), Publisher: Publisher)
    ];

    private static readonly ApplicationCandidate[] Expected =
    [
        new(@"C:\TOOLS\TRAY.EXE", "Tray.exe", Tray, VerifiedRole.Unknown, Eligible, DirectEntry, 1),
        new(@"D:\ONE\KIT.EXE", "Kit.exe", @"D:\One\Kit.exe", VerifiedRole.Unknown, Eligible, DirectEntry, 1),
        new(@"D:\TWO\KIT.EXE", "Kit.exe", @"D:\Two\Kit.exe", VerifiedRole.Unknown, Eligible, DirectEntry, 1),
        new(@"C:\SUITE\BROWSER.EXE", "Browser.exe", Browser, VerifiedRole.Unknown, Eligible, DirectEntry, 2),
        new(@"C:\SUITE\BROWSER.EXE", "Browser.exe", Browser, VerifiedRole.Helper, Excluded, VerifiedHelper, 1),
        new(@"C:\SUITE\CHILD.EXE", "Child.exe", @"C:\Suite\Child.exe", VerifiedRole.Helper, Excluded, VerifiedHelper, 1),
        new(@"C:\SYSTEM\TASK.EXE", "Task.exe", @"C:\System\Task.exe", VerifiedRole.Service, Excluded, VerifiedService, 1),
        new(@"C:\SUITE\PATCH.EXE", "Patch.exe", @"C:\Suite\Patch.exe", VerifiedRole.Updater, Excluded, VerifiedUpdater, 1),
        new(@"C:\SUITE\SETUP.EXE", "Setup.exe", @"C:\Suite\Setup.exe", VerifiedRole.Installer, Excluded, VerifiedInstaller, 1),
        new(null, "Host.exe", Host, VerifiedRole.Unknown, Review, SharedHost, 1),
        new(null, "Host.exe", Host, VerifiedRole.Unknown, Review, SharedHost, 1),
        new(null, "Unknown application", null, VerifiedRole.Unknown, Review, MissingPath, 1),
        new(null, "Unknown application", null, VerifiedRole.Unknown, Review, MissingPath, 1),
        new(null, "Unknown application", null, VerifiedRole.Unknown, Review, InvalidPath, 1),
        new(@"C:\TOOLS\ADMIN.EXE", "Admin.exe", @"C:\Tools\Admin.exe", VerifiedRole.Unknown, Review, Elevated, 1),
        new(@"C:\TOOLS\OTHER.EXE", "Other.exe", @"C:\Tools\Other.exe", VerifiedRole.Unknown, Review, UnverifiedEntry, 1)
    ];

    public static void Run()
    {
        var actual = ApplicationClassifier.Classify(Sample);
        Require(actual.Count == 16 && actual.Sum(row => row.InstanceCount) == 17, "Rows or instances");
        Require(actual.Count(row => row.Decision == Eligible) == 4 &&
                actual.Count(row => row.Decision == Review) == 7 &&
                actual.Count(row => row.Decision == Excluded) == 5, "Decision counts");

        var remaining = actual.ToList();
        foreach (var expected in Expected)
        {
            Require(remaining.Remove(expected), $"Missing exact candidate {expected}");
        }
        Require(remaining.Count == 0, "Unexpected candidates");
        Console.WriteLine("PASS Classification matrix: 17 instances, 16 rows (4 eligible, 7 review, 5 excluded).");

        Require(ApplicationClassifier.Classify([]).Count == 0, "Empty sample");
        Require(actual.SequenceEqual(ApplicationClassifier.Classify(Sample.Reverse())), "Reverse order");
        var shuffled = Sample.ToArray();
        new Random(42).Shuffle(shuffled);
        Require(actual.SequenceEqual(ApplicationClassifier.Classify(shuffled)), "Shuffled order");
        CheckSignals();
        CheckDeviceNames();
        Console.WriteLine("PASS Classification ordering, identity, role precedence and independent signals.");
    }

    private static void CheckDeviceNames()
    {
        var invalid = new ApplicationCandidate(null, "Unknown application", null,
            VerifiedRole.Unknown, Review, InvalidPath, 1);

        void Check(string path, ApplicationCandidate expected)
        {
            var input = Direct(30, path) with { Role = expected.Role };
            var actual = ApplicationClassifier.Classify([input]).Single();
            Require(actual == expected, $"Device-name check for {path}: expected {expected}, got {actual}");
        }

        string[] reserved =
        [
            @"C:\Synthetic\NUL.exe", @"C:\Synthetic\aux.EXE", @"C:\Synthetic\COM1.exe",
            @"C:\Synthetic\CON.txt.exe", @"C:\Synthetic\prn.exe",
            @"C:\AUX\Desk.exe", @"C:\COM1\Desk.exe", @"C:\LPT¹\Desk.exe"
        ];
        foreach (var path in reserved)
        {
            Check(path, invalid);
        }

        foreach (var digit in "123456789¹²³")
        {
            Check($@"C:\Synthetic\cOm{digit}.data\Desk.exe", invalid);
            Check($@"C:\Synthetic\LpT{digit}.exe", invalid);
        }

        foreach (var leaf in new[] { "CONSOLE.exe", "auxiliary.exe", "COM10.exe", "NULL.exe" })
        {
            var path = $@"C:\Synthetic\{leaf}";
            Check(path, new(path.ToUpperInvariant(), leaf, path, VerifiedRole.Unknown, Eligible, DirectEntry, 1));
        }

        foreach (var (role, reason) in new[]
        {
            (VerifiedRole.Helper, VerifiedHelper), (VerifiedRole.Service, VerifiedService),
            (VerifiedRole.Installer, VerifiedInstaller), (VerifiedRole.Updater, VerifiedUpdater)
        })
        {
            Check(@"C:\AUX\Desk.exe", invalid with { Role = role, Decision = Excluded, Reason = reason });
        }

        Console.WriteLine("PASS Reserved components, numbered devices, near-matches and verified exclusions.");
    }

    private static void CheckSignals()
    {
        var direct = Direct(20, Tray);
        var expected = new ApplicationCandidate(@"C:\TOOLS\TRAY.EXE", "Tray.exe", Tray,
            VerifiedRole.Unknown, Eligible, DirectEntry, 1);

        void Check(ProcessFacts input, ApplicationCandidate candidate) =>
            Require(ApplicationClassifier.Classify([input]).Single() == candidate, $"Expected {candidate}");

        Check(direct, expected);
        Check(direct with { HasVisibleWindow = false }, expected);
        Check(direct with { HasVisibleWindow = null }, expected);
        Check(direct with { Publisher = null }, expected);
        Check(direct with { HasDirectEntry = false }, expected with { Decision = Review, Reason = UnverifiedEntry });
        Check(direct with { HasDirectEntry = null }, expected with { Decision = Review, Reason = UnverifiedEntry });
        Check(direct with { IsElevated = true }, expected with { Decision = Review, Reason = Elevated });
        Check(direct with { IsElevated = null }, expected with { Decision = Review, Reason = IncompleteEvidence });
        Check(direct with { IsSharedHost = null }, expected with { Decision = Review, Reason = IncompleteEvidence });
        Check(direct with { IsSharedHost = true }, expected with { Identity = null, Decision = Review, Reason = SharedHost });
        Check(direct with { Role = VerifiedRole.Helper, IsElevated = true },
            expected with { Role = VerifiedRole.Helper, Decision = Excluded, Reason = VerifiedHelper });
        Check(Direct(21, null) with { Role = VerifiedRole.Service },
            new(null, "Unknown application", null, VerifiedRole.Service, Excluded, VerifiedService, 1));

        foreach (var path in new[] { @"C:Tool.exe", @"\Tool.exe", @"C:\..\Tool.exe", @"C:\Dir\",
                     @"C:\Tools\Tool.exe:stream", @"C:\Tools\Tool.exe --flag", @"\\server\share\Tool.exe" })
        {
            Check(Direct(22, path), new(null, "Unknown application", null, VerifiedRole.Unknown, Review, InvalidPath, 1));
        }

        var other = Direct(23, @"c:\tools\TRAY.exe");
        Require(ApplicationClassifier.Classify([direct, other]).Single() == expected with { InstanceCount = 2 },
            "Path case and PID");
        var mixed = new[] { direct, other with { IsElevated = true } };
        var conflict = expected with { Decision = Review, Reason = ConflictingEvidence, InstanceCount = 2 };
        Require(ApplicationClassifier.Classify(mixed).Single() == conflict &&
                ApplicationClassifier.Classify(mixed.Reverse()).Single() == conflict, "Mixed evidence");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}
