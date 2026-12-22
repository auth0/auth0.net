using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(FlowActionTwilioAction.FlowActionTwilioActionSerializer))]
[Serializable]
public readonly record struct FlowActionTwilioAction : IStringEnum
{
    public static readonly FlowActionTwilioAction MakeCall = new(Values.MakeCall);

    public static readonly FlowActionTwilioAction SendSms = new(Values.SendSms);

    public FlowActionTwilioAction(string value)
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
    public static FlowActionTwilioAction FromCustom(string value)
    {
        return new FlowActionTwilioAction(value);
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

    public static bool operator ==(FlowActionTwilioAction value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FlowActionTwilioAction value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FlowActionTwilioAction value) => value.Value;

    public static explicit operator FlowActionTwilioAction(string value) => new(value);

    internal class FlowActionTwilioActionSerializer : JsonConverter<FlowActionTwilioAction>
    {
        public override FlowActionTwilioAction Read(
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
            return new FlowActionTwilioAction(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FlowActionTwilioAction value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FlowActionTwilioAction ReadAsPropertyName(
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
            return new FlowActionTwilioAction(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FlowActionTwilioAction value,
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
        public const string MakeCall = "MAKE_CALL";

        public const string SendSms = "SEND_SMS";
    }
}
