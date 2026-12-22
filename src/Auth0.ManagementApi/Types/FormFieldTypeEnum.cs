using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(FormFieldTypeEnum.FormFieldTypeEnumSerializer))]
[Serializable]
public readonly record struct FormFieldTypeEnum : IStringEnum
{
    public static readonly FormFieldTypeEnum Boolean = new(Values.Boolean);

    public static readonly FormFieldTypeEnum Cards = new(Values.Cards);

    public static readonly FormFieldTypeEnum Choice = new(Values.Choice);

    public static readonly FormFieldTypeEnum Custom = new(Values.Custom);

    public static readonly FormFieldTypeEnum Date = new(Values.Date);

    public static readonly FormFieldTypeEnum Dropdown = new(Values.Dropdown);

    public static readonly FormFieldTypeEnum Email = new(Values.Email);

    public static readonly FormFieldTypeEnum File = new(Values.File);

    public static readonly FormFieldTypeEnum Legal = new(Values.Legal);

    public static readonly FormFieldTypeEnum Number = new(Values.Number);

    public static readonly FormFieldTypeEnum Password = new(Values.Password);

    public static readonly FormFieldTypeEnum Payment = new(Values.Payment);

    public static readonly FormFieldTypeEnum Social = new(Values.Social);

    public static readonly FormFieldTypeEnum Tel = new(Values.Tel);

    public static readonly FormFieldTypeEnum Text = new(Values.Text);

    public static readonly FormFieldTypeEnum Url = new(Values.Url);

    public FormFieldTypeEnum(string value)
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
    public static FormFieldTypeEnum FromCustom(string value)
    {
        return new FormFieldTypeEnum(value);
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

    public static bool operator ==(FormFieldTypeEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FormFieldTypeEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FormFieldTypeEnum value) => value.Value;

    public static explicit operator FormFieldTypeEnum(string value) => new(value);

    internal class FormFieldTypeEnumSerializer : JsonConverter<FormFieldTypeEnum>
    {
        public override FormFieldTypeEnum Read(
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
            return new FormFieldTypeEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FormFieldTypeEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FormFieldTypeEnum ReadAsPropertyName(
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
            return new FormFieldTypeEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FormFieldTypeEnum value,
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
        public const string Boolean = "BOOLEAN";

        public const string Cards = "CARDS";

        public const string Choice = "CHOICE";

        public const string Custom = "CUSTOM";

        public const string Date = "DATE";

        public const string Dropdown = "DROPDOWN";

        public const string Email = "EMAIL";

        public const string File = "FILE";

        public const string Legal = "LEGAL";

        public const string Number = "NUMBER";

        public const string Password = "PASSWORD";

        public const string Payment = "PAYMENT";

        public const string Social = "SOCIAL";

        public const string Tel = "TEL";

        public const string Text = "TEXT";

        public const string Url = "URL";
    }
}
