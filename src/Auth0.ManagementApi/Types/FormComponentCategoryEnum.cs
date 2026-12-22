using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(FormComponentCategoryEnum.FormComponentCategoryEnumSerializer))]
[Serializable]
public readonly record struct FormComponentCategoryEnum : IStringEnum
{
    public static readonly FormComponentCategoryEnum Block = new(Values.Block);

    public static readonly FormComponentCategoryEnum Widget = new(Values.Widget);

    public static readonly FormComponentCategoryEnum Field = new(Values.Field);

    public FormComponentCategoryEnum(string value)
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
    public static FormComponentCategoryEnum FromCustom(string value)
    {
        return new FormComponentCategoryEnum(value);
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

    public static bool operator ==(FormComponentCategoryEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FormComponentCategoryEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FormComponentCategoryEnum value) => value.Value;

    public static explicit operator FormComponentCategoryEnum(string value) => new(value);

    internal class FormComponentCategoryEnumSerializer : JsonConverter<FormComponentCategoryEnum>
    {
        public override FormComponentCategoryEnum Read(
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
            return new FormComponentCategoryEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FormComponentCategoryEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FormComponentCategoryEnum ReadAsPropertyName(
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
            return new FormComponentCategoryEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FormComponentCategoryEnum value,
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
        public const string Block = "BLOCK";

        public const string Widget = "WIDGET";

        public const string Field = "FIELD";
    }
}
