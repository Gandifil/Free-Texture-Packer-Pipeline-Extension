using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FreeTexturePackerPipeline;

internal class TruncateDoubleToIntConverter : JsonConverter<int>
{
    public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        // Handle numbers directly (e.g., 123.45)
        if (reader.TokenType == JsonTokenType.Number)
        {
            if (reader.TryGetInt32(out int intValue))
            {
                return intValue;
            }

            // Fallback if it contains a decimal point
            if (reader.TryGetDouble(out double doubleValue))
            {
                return (int)Math.Truncate(doubleValue);
            }
        }

        // Handle string-quoted numbers if NumberHandling is enabled (e.g., "123.45")
        if (reader.TokenType == JsonTokenType.String)
        {
            string? stringValue = reader.GetString();
            if (double.TryParse(stringValue, out double doubleValue))
            {
                return (int)Math.Truncate(doubleValue);
            }
        }

        throw new JsonException($"Unable to convert \"{reader.GetString()}\" to Int32.");
    }

    public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options)
    {
        writer.WriteNumberValue(value);
    }
}
