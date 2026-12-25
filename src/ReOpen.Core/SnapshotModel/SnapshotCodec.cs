using System.Collections.Immutable;
using System.Text.Json;
using ReOpen.Core.Discovery.Classification;

namespace ReOpen.Core.Snapshots;

public enum SnapshotVerdict { Valid, Corrupt, Unsupported }
public sealed record SnapshotRead(SnapshotVerdict Verdict, SnapshotHistory? History);

public static class SnapshotCodec
{
    public const int MaxBytes = 4 * 1024 * 1024;
    private const int Version = 1;
    private const int MaxComplete = SnapshotHistory.RetainedCount + 1;

    public static byte[] Encode(SnapshotHistory history)
    {
        using var output = new MemoryStream();
        if (!Write(history, output)) throw new InvalidDataException("Snapshot exceeds the byte limit.");
        return output.ToArray();
    }

    // Measure canonical output without materializing it. Escaping can expand an otherwise small input.
    internal static bool Fits(SnapshotHistory history) => Write(history, Stream.Null);

    private static bool Write(SnapshotHistory history, Stream output)
    {
        using var writer = new Utf8JsonWriter(output);
        writer.WriteStartObject();
        writer.WriteNumber("version", Version);
        writer.WriteStartArray("complete");
        foreach (var generation in history.Complete)
            if (!WriteGeneration(writer, generation)) return false;
        writer.WriteEndArray();
        if (history.ProtectedId is Guid pin) writer.WriteString("protectedId", pin);
        else writer.WriteNull("protectedId");
        writer.WritePropertyName("partial");
        if (history.Partial is null) writer.WriteNullValue();
        else if (!WriteGeneration(writer, history.Partial)) return false;
        writer.WriteEndObject();
        return writer.BytesCommitted + writer.BytesPending <= MaxBytes;
    }

    private static bool WriteGeneration(Utf8JsonWriter writer, SnapshotGeneration generation)
    {
        writer.WriteStartObject();
        writer.WriteString("id", generation.Id);
        writer.WriteString("runId", generation.RunId);
        writer.WriteString("capturedUtc", generation.CapturedUtc.UtcDateTime);
        writer.WriteString("quality", generation.Quality.ToString());
        writer.WriteNumber("omittedCount", generation.OmittedCount);
        writer.WriteStartArray("entries");
        foreach (var entry in generation.Entries)
        {
            writer.WriteStartObject();
            writer.WriteString("identity", entry.Identity);
            writer.WriteString("pathHint", entry.PathHint);
            writer.WriteString("decision", entry.Decision.ToString());
            writer.WriteString("reason", entry.Reason.ToString());
            writer.WriteEndObject();
            if (writer.BytesCommitted + writer.BytesPending > MaxBytes) return false;
            if (writer.BytesPending >= 16384) writer.Flush();
        }
        writer.WriteEndArray();
        writer.WriteEndObject();
        return true;
    }

    public static SnapshotVerdict Validate(ReadOnlyMemory<byte> bytes) => Decode(bytes).Verdict;

    public static SnapshotRead Decode(ReadOnlyMemory<byte> bytes)
    {
        var corrupt = new SnapshotRead(SnapshotVerdict.Corrupt, null);
        if (bytes.IsEmpty || bytes.Length > MaxBytes) return corrupt;

        try
        {
            var version = ReadVersion(bytes.Span);
            if (version != Version) return new(SnapshotVerdict.Unsupported, null);

            CheckBounds(bytes.Span);
            using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions
                { AllowDuplicateProperties = false, MaxDepth = 5 });
            var root = document.RootElement;
            Require(root.GetPropertyCount() == 4);
            var ids = new HashSet<Guid>();
            var complete = root.GetProperty("complete").EnumerateArray()
                .Select(g => ReadGeneration(g, CaptureQuality.Complete, ids)).ToImmutableArray();
            var reference = root.GetProperty("protectedId");
            Guid? pin = reference.ValueKind == JsonValueKind.Null ? null : reference.GetGuid();
            var incomplete = root.GetProperty("partial");
            var partial = incomplete.ValueKind == JsonValueKind.Null
                ? null : ReadGeneration(incomplete, CaptureQuality.Partial, ids);

            // The first different run is the only possible previous complete generation.
            var latest = complete.FirstOrDefault();
            var previous = complete.FirstOrDefault(g => g.RunId != latest?.RunId);
            Require(pin == previous?.Id && (complete.Length < MaxComplete || complete[^1].Id == pin));
            var history = new SnapshotHistory(complete, pin, partial);
            return Fits(history) ? new(SnapshotVerdict.Valid, history) : corrupt;
        }
        catch (Exception error) when (error is JsonException or InvalidOperationException
            or KeyNotFoundException or FormatException)
        {
            return corrupt;
        }
    }

    // Inspect only the envelope discriminator before applying any v1-specific constraints.
    private static int? ReadVersion(ReadOnlySpan<byte> bytes)
    {
        // Every open container needs a closing byte. The envelope is already capped at 4 MiB.
        var reader = new Utf8JsonReader(bytes, new JsonReaderOptions { MaxDepth = bytes.Length / 2 + 1 });
        Require(reader.Read() && reader.TokenType == JsonTokenType.StartObject);
        var found = false;
        int? version = null;
        while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
        {
            var isVersion = reader.ValueTextEquals("version"u8);
            Require(reader.Read());
            if (isVersion)
            {
                Require(!found && reader.TokenType == JsonTokenType.Number);
                found = true;
                var digits = reader.ValueSpan;
                Require(digits[0] != (byte)'0' && !digits.ContainsAnyExceptInRange((byte)'0', (byte)'9'));
                // A positive integer outside the supported range is still a version.
                version = reader.TryGetInt32(out var number) ? number : null;
            }
            reader.Skip();
        }
        Require(reader.TokenType == JsonTokenType.EndObject && !reader.Read() && found);
        return version;
    }

    // Bound containers before allocating a DOM, even for a small payload full of tiny tokens.
    private static void CheckBounds(ReadOnlySpan<byte> bytes)
    {
        var reader = new Utf8JsonReader(bytes, new JsonReaderOptions { MaxDepth = 5 });
        Span<int> children = stackalloc int[5];
        // Allow the envelope, 15 structural/metadata tokens per generation and ten per entry.
        var remaining = 12 + (MaxComplete + 1) * (15 + 10 * SnapshotHistory.MaxEntries);
        while (reader.Read())
        {
            Require(--remaining >= 0);
            // A UTF-16 code unit requires at most six bytes as an escaped JSON character.
            Require(reader.ValueSpan.Length <= 6 * SnapshotProjection.MaxPathLength);
            var depth = reader.CurrentDepth;
            if (reader.TokenType is JsonTokenType.EndObject or JsonTokenType.EndArray) continue;
            if (depth > 0 && reader.TokenType != JsonTokenType.PropertyName)
                Require(--children[depth - 1] >= 0);
            if (reader.TokenType == JsonTokenType.StartArray)
                children[depth] = depth == 1 ? MaxComplete : SnapshotHistory.MaxEntries;
            if (reader.TokenType == JsonTokenType.StartObject)
                children[depth] = 6;
        }
    }

    private static SnapshotGeneration ReadGeneration(JsonElement item, CaptureQuality quality, HashSet<Guid> ids)
    {
        Require(item.GetPropertyCount() == 6);
        var id = item.GetProperty("id").GetGuid();
        var runId = item.GetProperty("runId").GetGuid();
        var time = item.GetProperty("capturedUtc");
        var captured = time.GetDateTimeOffset();
        var omitted = item.GetProperty("omittedCount").GetInt32();
        Require(id != Guid.Empty && ids.Add(id) && runId != Guid.Empty && omitted >= 0 &&
            time.GetString()!.EndsWith('Z') && item.GetProperty("quality").ValueEquals(quality.ToString()));

        var entries = item.GetProperty("entries");
        var count = entries.GetArrayLength();
        Require(count <= SnapshotHistory.MaxEntries && omitted <= int.MaxValue - count &&
            (count != 0 || (quality == CaptureQuality.Complete && omitted == 0)));
        var builder = ImmutableArray.CreateBuilder<SnapshotEntry>(count);
        foreach (var row in entries.EnumerateArray())
        {
            Require(row.GetPropertyCount() == 4);
            var entry = new SnapshotEntry(row.GetProperty("identity").GetString()!,
                row.GetProperty("pathHint").GetString()!, ReadName<Decision>(row, "decision"),
                ReadName<ClassificationReason>(row, "reason"));
            Require(SnapshotProjection.IsValid(entry) &&
                (builder.Count == 0 || string.CompareOrdinal(builder[^1].Identity, entry.Identity) < 0));
            builder.Add(entry);
        }
        return new(id, runId, captured, quality, omitted, builder.MoveToImmutable());
    }

    private static T ReadName<T>(JsonElement row, string field) where T : struct, Enum
    {
        var text = row.GetProperty(field).GetString();
        Require(Enum.TryParse<T>(text, out var value) && Enum.GetName(value) == text);
        return value;
    }

    private static void Require(bool valid)
    {
        if (!valid) throw new JsonException();
    }
}
