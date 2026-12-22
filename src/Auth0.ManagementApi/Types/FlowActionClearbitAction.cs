using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(FlowActionClearbitAction.FlowActionClearbitActionSerializer))]
[Serializable]
public readonly record struct FlowActionClearbitAction : IStringEnum
{
    public static readonly FlowActionClearbitAction FindPerson = new(Values.FindPerson);

    public static readonly FlowActionClearbitAction FindCompany = new(Values.FindCompany);

    public FlowActionClearbitAction(string value)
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
    public static FlowActionClearbitAction FromCustom(string value)
    {
        return new FlowActionClearbitAction(value);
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

    public static bool operator ==(FlowActionClearbitAction value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FlowActionClearbitAction value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FlowActionClearbitAction value) => value.Value;

    public static explicit operator FlowActionClearbitAction(string value) => new(value);

    internal class FlowActionClearbitActionSerializer : JsonConverter<FlowActionClearbitAction>
    {
        public override FlowActionClearbitAction Read(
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
            return new FlowActionClearbitAction(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FlowActionClearbitAction value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FlowActionClearbitAction ReadAsPropertyName(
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
            return new FlowActionClearbitAction(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FlowActionClearbitAction value,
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
        public const string FindPerson = "FIND_PERSON";

        public const string FindCompany = "FIND_COMPANY";
    }
}
