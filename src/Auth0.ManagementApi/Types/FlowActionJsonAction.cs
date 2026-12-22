using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(FlowActionJsonAction.FlowActionJsonActionSerializer))]
[Serializable]
public readonly record struct FlowActionJsonAction : IStringEnum
{
    public static readonly FlowActionJsonAction CreateJson = new(Values.CreateJson);

    public static readonly FlowActionJsonAction ParseJson = new(Values.ParseJson);

    public static readonly FlowActionJsonAction SerializeJson = new(Values.SerializeJson);

    public FlowActionJsonAction(string value)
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
    public static FlowActionJsonAction FromCustom(string value)
    {
        return new FlowActionJsonAction(value);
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

    public static bool operator ==(FlowActionJsonAction value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FlowActionJsonAction value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FlowActionJsonAction value) => value.Value;

    public static explicit operator FlowActionJsonAction(string value) => new(value);

    internal class FlowActionJsonActionSerializer : JsonConverter<FlowActionJsonAction>
    {
        public override FlowActionJsonAction Read(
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
            return new FlowActionJsonAction(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FlowActionJsonAction value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FlowActionJsonAction ReadAsPropertyName(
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
            return new FlowActionJsonAction(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FlowActionJsonAction value,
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
        public const string CreateJson = "CREATE_JSON";

        public const string ParseJson = "PARSE_JSON";

        public const string SerializeJson = "SERIALIZE_JSON";
    }
}
