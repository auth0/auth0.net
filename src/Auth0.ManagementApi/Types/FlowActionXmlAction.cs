using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(FlowActionXmlAction.FlowActionXmlActionSerializer))]
[Serializable]
public readonly record struct FlowActionXmlAction : IStringEnum
{
    public static readonly FlowActionXmlAction ParseXml = new(Values.ParseXml);

    public static readonly FlowActionXmlAction SerializeXml = new(Values.SerializeXml);

    public FlowActionXmlAction(string value)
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
    public static FlowActionXmlAction FromCustom(string value)
    {
        return new FlowActionXmlAction(value);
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

    public static bool operator ==(FlowActionXmlAction value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FlowActionXmlAction value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FlowActionXmlAction value) => value.Value;

    public static explicit operator FlowActionXmlAction(string value) => new(value);

    internal class FlowActionXmlActionSerializer : JsonConverter<FlowActionXmlAction>
    {
        public override FlowActionXmlAction Read(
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
            return new FlowActionXmlAction(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FlowActionXmlAction value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FlowActionXmlAction ReadAsPropertyName(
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
            return new FlowActionXmlAction(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FlowActionXmlAction value,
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
        public const string ParseXml = "PARSE_XML";

        public const string SerializeXml = "SERIALIZE_XML";
    }
}
