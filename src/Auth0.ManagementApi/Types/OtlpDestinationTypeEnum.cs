using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(OtlpDestinationTypeEnum.OtlpDestinationTypeEnumSerializer))]
[Serializable]
public readonly record struct OtlpDestinationTypeEnum : IStringEnum
{
    public static readonly OtlpDestinationTypeEnum Otlp = new(Values.Otlp);

    public OtlpDestinationTypeEnum(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static OtlpDestinationTypeEnum FromCustom(string value)
    {
        return new OtlpDestinationTypeEnum(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(OtlpDestinationTypeEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(OtlpDestinationTypeEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(OtlpDestinationTypeEnum value) => value.Value;

    public static explicit operator OtlpDestinationTypeEnum(string value) => new(value);

    internal class OtlpDestinationTypeEnumSerializer : JsonConverter<OtlpDestinationTypeEnum>
    {
        public override OtlpDestinationTypeEnum Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new OtlpDestinationTypeEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            OtlpDestinationTypeEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override OtlpDestinationTypeEnum ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new OtlpDestinationTypeEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            OtlpDestinationTypeEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string Otlp = "otlp";
    }
}
