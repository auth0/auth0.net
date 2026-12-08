using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(OtlpAuthTypeEnum.OtlpAuthTypeEnumSerializer))]
[Serializable]
public readonly record struct OtlpAuthTypeEnum : IStringEnum
{
    public static readonly OtlpAuthTypeEnum Bearer = new(Values.Bearer);

    public static readonly OtlpAuthTypeEnum ApiKey = new(Values.ApiKey);

    public static readonly OtlpAuthTypeEnum Basic = new(Values.Basic);

    public OtlpAuthTypeEnum(string value)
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
    public static OtlpAuthTypeEnum FromCustom(string value)
    {
        return new OtlpAuthTypeEnum(value);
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

    public static bool operator ==(OtlpAuthTypeEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(OtlpAuthTypeEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(OtlpAuthTypeEnum value) => value.Value;

    public static explicit operator OtlpAuthTypeEnum(string value) => new(value);

    internal class OtlpAuthTypeEnumSerializer : JsonConverter<OtlpAuthTypeEnum>
    {
        public override OtlpAuthTypeEnum Read(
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
            return new OtlpAuthTypeEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            OtlpAuthTypeEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override OtlpAuthTypeEnum ReadAsPropertyName(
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
            return new OtlpAuthTypeEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            OtlpAuthTypeEnum value,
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
        public const string Bearer = "bearer";

        public const string ApiKey = "api_key";

        public const string Basic = "basic";
    }
}
