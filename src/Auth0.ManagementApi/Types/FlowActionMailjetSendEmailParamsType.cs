using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(
    typeof(FlowActionMailjetSendEmailParamsType.FlowActionMailjetSendEmailParamsTypeSerializer)
)]
[Serializable]
public readonly record struct FlowActionMailjetSendEmailParamsType : IStringEnum
{
    public static readonly FlowActionMailjetSendEmailParamsType Html = new(Values.Html);

    public static readonly FlowActionMailjetSendEmailParamsType Template = new(Values.Template);

    public FlowActionMailjetSendEmailParamsType(string value)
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
    public static FlowActionMailjetSendEmailParamsType FromCustom(string value)
    {
        return new FlowActionMailjetSendEmailParamsType(value);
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

    public static bool operator ==(FlowActionMailjetSendEmailParamsType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FlowActionMailjetSendEmailParamsType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FlowActionMailjetSendEmailParamsType value) =>
        value.Value;

    public static explicit operator FlowActionMailjetSendEmailParamsType(string value) =>
        new(value);

    internal class FlowActionMailjetSendEmailParamsTypeSerializer
        : JsonConverter<FlowActionMailjetSendEmailParamsType>
    {
        public override FlowActionMailjetSendEmailParamsType Read(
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
            return new FlowActionMailjetSendEmailParamsType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FlowActionMailjetSendEmailParamsType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FlowActionMailjetSendEmailParamsType ReadAsPropertyName(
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
            return new FlowActionMailjetSendEmailParamsType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FlowActionMailjetSendEmailParamsType value,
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
        public const string Html = "HTML";

        public const string Template = "TEMPLATE";
    }
}
