using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(FormNodeTypeEnum.FormNodeTypeEnumSerializer))]
[Serializable]
public readonly record struct FormNodeTypeEnum : IStringEnum
{
    public static readonly FormNodeTypeEnum Flow = new(Values.Flow);

    public static readonly FormNodeTypeEnum Router = new(Values.Router);

    public static readonly FormNodeTypeEnum Step = new(Values.Step);

    public FormNodeTypeEnum(string value)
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
    public static FormNodeTypeEnum FromCustom(string value)
    {
        return new FormNodeTypeEnum(value);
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

    public static bool operator ==(FormNodeTypeEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FormNodeTypeEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FormNodeTypeEnum value) => value.Value;

    public static explicit operator FormNodeTypeEnum(string value) => new(value);

    internal class FormNodeTypeEnumSerializer : JsonConverter<FormNodeTypeEnum>
    {
        public override FormNodeTypeEnum Read(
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
            return new FormNodeTypeEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FormNodeTypeEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FormNodeTypeEnum ReadAsPropertyName(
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
            return new FormNodeTypeEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FormNodeTypeEnum value,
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
        public const string Flow = "FLOW";

        public const string Router = "ROUTER";

        public const string Step = "STEP";
    }
}
