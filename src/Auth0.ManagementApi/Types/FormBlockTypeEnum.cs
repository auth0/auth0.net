using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(FormBlockTypeEnum.FormBlockTypeEnumSerializer))]
[Serializable]
public readonly record struct FormBlockTypeEnum : IStringEnum
{
    public static readonly FormBlockTypeEnum Divider = new(Values.Divider);

    public static readonly FormBlockTypeEnum Html = new(Values.Html);

    public static readonly FormBlockTypeEnum Image = new(Values.Image);

    public static readonly FormBlockTypeEnum JumpButton = new(Values.JumpButton);

    public static readonly FormBlockTypeEnum ResendButton = new(Values.ResendButton);

    public static readonly FormBlockTypeEnum NextButton = new(Values.NextButton);

    public static readonly FormBlockTypeEnum PreviousButton = new(Values.PreviousButton);

    public static readonly FormBlockTypeEnum RichText = new(Values.RichText);

    public FormBlockTypeEnum(string value)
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
    public static FormBlockTypeEnum FromCustom(string value)
    {
        return new FormBlockTypeEnum(value);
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

    public static bool operator ==(FormBlockTypeEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FormBlockTypeEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FormBlockTypeEnum value) => value.Value;

    public static explicit operator FormBlockTypeEnum(string value) => new(value);

    internal class FormBlockTypeEnumSerializer : JsonConverter<FormBlockTypeEnum>
    {
        public override FormBlockTypeEnum Read(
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
            return new FormBlockTypeEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FormBlockTypeEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FormBlockTypeEnum ReadAsPropertyName(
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
            return new FormBlockTypeEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FormBlockTypeEnum value,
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
        public const string Divider = "DIVIDER";

        public const string Html = "HTML";

        public const string Image = "IMAGE";

        public const string JumpButton = "JUMP_BUTTON";

        public const string ResendButton = "RESEND_BUTTON";

        public const string NextButton = "NEXT_BUTTON";

        public const string PreviousButton = "PREVIOUS_BUTTON";

        public const string RichText = "RICH_TEXT";
    }
}
