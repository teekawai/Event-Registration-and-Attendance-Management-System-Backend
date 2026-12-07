using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SEvent.Common.Json;

/// <summary>
/// Ngày giờ theo api-contract.md mục 1.3: nhận chuỗi ISO 8601 bắt buộc có offset, đổi về UTC;
/// trả chuỗi UTC dạng <c>2026-12-20T01:30:00+00:00</c> (A5).
/// </summary>
public sealed class UtcDateTimeOffsetConverter : JsonConverter<DateTimeOffset>
{
    private const string OutputFormat = "yyyy-MM-dd'T'HH:mm:ss.FFFFFFFzzz";

    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var text = reader.GetString();
        if (text is null
            || !DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var parsed)
            || parsed.Kind == DateTimeKind.Unspecified
            || !DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var value))
        {
            throw new JsonException("Thời gian phải theo ISO 8601 và có offset, ví dụ 2026-12-20T08:30:00+07:00.");
        }

        return value.ToUniversalTime();
    }

    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        writer.WriteStringValue(value.ToUniversalTime().ToString(OutputFormat, CultureInfo.InvariantCulture));
    }
}
