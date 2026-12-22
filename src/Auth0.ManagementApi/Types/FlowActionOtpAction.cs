using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(FlowActionOtpAction.FlowActionOtpActionSerializer))]
[Serializable]
public readonly record struct FlowActionOtpAction : IStringEnum
{
    public static readonly FlowActionOtpAction GenerateCode = new(Values.GenerateCode);

    public static readonly FlowActionOtpAction VerifyCode = new(Values.VerifyCode);

    public FlowActionOtpAction(string value)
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
    public static FlowActionOtpAction FromCustom(string value)
    {
        return new FlowActionOtpAction(value);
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

    public static bool operator ==(FlowActionOtpAction value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FlowActionOtpAction value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FlowActionOtpAction value) => value.Value;

    public static explicit operator FlowActionOtpAction(string value) => new(value);

    internal class FlowActionOtpActionSerializer : JsonConverter<FlowActionOtpAction>
    {
        public override FlowActionOtpAction Read(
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
            return new FlowActionOtpAction(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FlowActionOtpAction value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FlowActionOtpAction ReadAsPropertyName(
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
            return new FlowActionOtpAction(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FlowActionOtpAction value,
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
        public const string GenerateCode = "GENERATE_CODE";

        public const string VerifyCode = "VERIFY_CODE";
    }
}
