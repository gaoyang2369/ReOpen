using System.Collections.Immutable;
using ReOpen.Core.Discovery.Classification;
using ReOpen.Core.Recovery;
using ReOpen.Core.Snapshots;
using static ReOpen.Core.ManualReopen.ReopenStatus;
using static ReOpen.Core.Recovery.RecoveryComparison;

namespace ReOpen.Core.ManualReopen;

public sealed class ManualReopenService(
    Func<SnapshotGeneration?> selected,
    Func<CancellationToken, CurrentSample> observe,
    Func<string, CancellationToken, IReopenTarget?> inspect)
{
    private volatile object? active;

    // Invalidate on any change to the selection, including switching away and back.
    public void Invalidate() => Interlocked.Exchange(ref active, null);

    public ReopenBatch Prepare(SnapshotGeneration generation, IEnumerable<FileChoice> choices,
        CancellationToken cancellation = default)
    {
        var revision = new object();
        Interlocked.Exchange(ref active, revision);
        var paths = choices.ToLookup(choice => Key(choice.Identity), choice => choice.SelectedPath);
        var rows = CompareCurrent(generation, cancellation);
        var items = rows.Select(Preview).ToImmutableArray();
        return new(generation.Id, items, Execute);

        bool IsCurrent() => ReferenceEquals(selected(), generation) && ReferenceEquals(active, revision);

        ReopenItem Preview(RecoveryRow row)
        {
            var key = row.Identity;
            try
            {
                if (cancellation.IsCancellationRequested) return new(key, Cancelled);
                if (!IsCurrent()) return new(key, Stale);
                if (Hold(row) is { } reason) return new(key, reason);
                var candidates = paths[key].Distinct(StringComparer.Ordinal).Take(2).ToArray();
                if (candidates.Length == 0) return new(key, NotSelected);
                if (candidates.Length != 1 || !Matches(key, candidates[0])) return new(key, UnsafeTarget);

                using var target = inspect(candidates[0], cancellation);
                if (cancellation.IsCancellationRequested) return new(key, Cancelled);
                if (!IsCurrent()) return new(key, Stale);
                var file = target?.File;
                return Supported(key, file)
                    ? new(key, Ready, file)
                    : new(key, UnsafeTarget);
            }
            catch (Exception)
            {
                return new(key, cancellation.IsCancellationRequested ? Cancelled : Failed);
            }
        }

        ImmutableArray<ReopenItem> Execute(IEnumerable<string> confirmed, CancellationToken token)
        {
            using var lifetime = CancellationTokenSource.CreateLinkedTokenSource(cancellation, token);
            var approvals = confirmed.Select(Key).ToHashSet(StringComparer.Ordinal);
            return [.. items.Select(item => item.Status != Ready ? item : item with
            {
                Status = approvals.Contains(item.Identity) ? Attempt(item, lifetime.Token) : NotSelected
            })];
        }

        ReopenStatus Attempt(ReopenItem item, CancellationToken token)
        {
            bool requested = false;
            try
            {
                if (token.IsCancellationRequested) return Cancelled;
                if (!IsCurrent()) return Stale;
                using (var target = inspect(item.Target!.ResolvedPath, token))
                {
                    if (token.IsCancellationRequested) return Cancelled;
                    if (target is null || target.File != item.Target) return Changed;
                    // Hashing may be slow. Take the last sample while the image is still open.
                    var row = CompareCurrent(generation, token).Single(r => r.Identity == item.Identity);
                    if (!IsCurrent()) return Stale;
                    if (token.IsCancellationRequested) return Cancelled;
                    if (Hold(row) is { } reason) return reason;
                    // The open handle protects the image, but the proof can change during observation.
                    var proof = target.ReadCurrentProof();
                    if (!IsCurrent()) return Stale;
                    if (token.IsCancellationRequested) return Cancelled;
                    if (proof is null || proof != item.Target.Proof) return Changed;
                    requested = target.RequestStart(token);
                }

                // A request alone says nothing about whether the application is running.
                if (!requested) return Failed;
                if (token.IsCancellationRequested) return Unconfirmed;
                return CompareCurrent(generation, token).Any(r =>
                    r.Identity == item.Identity && r.Presence == Presence.Present)
                    ? Observed : Unconfirmed;
            }
            catch (Exception)
            {
                if (requested) return Unconfirmed;
                return token.IsCancellationRequested ? Cancelled : Failed;
            }
        }
    }

    private ImmutableArray<RecoveryRow> CompareCurrent(SnapshotGeneration generation, CancellationToken token)
    {
        try
        {
            token.ThrowIfCancellationRequested();
            var sample = observe(token);
            return Compare(generation, sample.Applications, sample.Quality, sample.Exclusions, []);
        }
        catch (Exception)
        {
            return Compare(generation, [], CaptureQuality.Failed, [], []);
        }
    }

    private static ReopenStatus? Hold(RecoveryRow row) =>
        row.Target == TargetReason.Excluded ? Excluded : row.Presence switch
        {
            Presence.Absent => null,
            Presence.Present => Present,
            _ => Uncertain
        };

    private static bool Matches(string key, string path) => SnapshotProjection.IsValid(
        new SnapshotEntry(key, path, Decision.Review, ClassificationReason.UnverifiedEntry));

    private static bool Supported(string key, CheckedFile? file) =>
        file?.Proof is { Role: ApplicationRole.DirectApplication, IsSharedHost: false, IsElevated: false } proof &&
        Matches(key, file.ResolvedPath) && Key(proof.Identity) == key &&
        !string.IsNullOrWhiteSpace(file.Revision) && file.Sha256 is { Length: 64 } digest &&
        digest.All(char.IsAsciiHexDigit) && string.Equals(digest, proof.Sha256, StringComparison.OrdinalIgnoreCase);
}
