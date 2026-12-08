using System.Text.Json;
using System.Text.Json.Serialization;

namespace LiPi.Logging;

/// <summary>
/// Extension methods for <see cref="DateTime"/> to ensure consistent UTC round-trip formatting
/// (e.g., <c>2026-05-17T10:20:46.5590024Z</c>) across all log entries.
/// </summary>
public static class DateTimeExtensions
{
    private const string _roundTripFormat = "O";

    /// <summary>
    /// Converts a <see cref="DateTime"/> to its UTC round-trip string representation
    /// with full 7-digit fractional-second precision (e.g., <c>2026-05-17T10:20:46.5590024Z</c>).
    /// </summary>
    public static string ToUtcRoundTrip(this DateTime dateTime) =>
        dateTime.ToUniversalTime().ToString(_roundTripFormat, System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>
    /// Converts a nullable <see cref="DateTime"/> to its UTC round-trip string representation,
    /// or returns <c>null</c> when the value is not set.
    /// </summary>
    public static string? ToUtcRoundTrip(this DateTime? dateTime) =>
        dateTime?.ToUtcRoundTrip();
}

/// <summary>
/// JSON converter that serializes <see cref="DateTime"/> values in UTC round-trip format (<c>"O"</c>)
/// to guarantee consistent 7-digit fractional-second precision in log output.
/// </summary>
public sealed class UtcRoundTripDateTimeConverter : JsonConverter<DateTime>
{
    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        DateTime.Parse(reader.GetString()!, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.RoundtripKind);

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.ToUtcRoundTrip());
}
