using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(FormWidgetTypeEnum.FormWidgetTypeEnumSerializer))]
[Serializable]
public readonly record struct FormWidgetTypeEnum : IStringEnum
{
    public static readonly FormWidgetTypeEnum Auth0VerifiableCredentials = new(
        Values.Auth0VerifiableCredentials
    );

    public static readonly FormWidgetTypeEnum GmapsAddress = new(Values.GmapsAddress);

    public static readonly FormWidgetTypeEnum Recaptcha = new(Values.Recaptcha);

    public FormWidgetTypeEnum(string value)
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
    public static FormWidgetTypeEnum FromCustom(string value)
    {
        return new FormWidgetTypeEnum(value);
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

    public static bool operator ==(FormWidgetTypeEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FormWidgetTypeEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FormWidgetTypeEnum value) => value.Value;

    public static explicit operator FormWidgetTypeEnum(string value) => new(value);

    internal class FormWidgetTypeEnumSerializer : JsonConverter<FormWidgetTypeEnum>
    {
        public override FormWidgetTypeEnum Read(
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
            return new FormWidgetTypeEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FormWidgetTypeEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FormWidgetTypeEnum ReadAsPropertyName(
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
            return new FormWidgetTypeEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FormWidgetTypeEnum value,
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
        public const string Auth0VerifiableCredentials = "AUTH0_VERIFIABLE_CREDENTIALS";

        public const string GmapsAddress = "GMAPS_ADDRESS";

        public const string Recaptcha = "RECAPTCHA";
    }
}
