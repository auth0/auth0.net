using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(FlowActionHubspotAction.FlowActionHubspotActionSerializer))]
[Serializable]
public readonly record struct FlowActionHubspotAction : IStringEnum
{
    public static readonly FlowActionHubspotAction EnrollContact = new(Values.EnrollContact);

    public static readonly FlowActionHubspotAction GetContact = new(Values.GetContact);

    public static readonly FlowActionHubspotAction UpsertContact = new(Values.UpsertContact);

    public FlowActionHubspotAction(string value)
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
    public static FlowActionHubspotAction FromCustom(string value)
    {
        return new FlowActionHubspotAction(value);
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

    public static bool operator ==(FlowActionHubspotAction value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FlowActionHubspotAction value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FlowActionHubspotAction value) => value.Value;

    public static explicit operator FlowActionHubspotAction(string value) => new(value);

    internal class FlowActionHubspotActionSerializer : JsonConverter<FlowActionHubspotAction>
    {
        public override FlowActionHubspotAction Read(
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
            return new FlowActionHubspotAction(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FlowActionHubspotAction value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FlowActionHubspotAction ReadAsPropertyName(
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
            return new FlowActionHubspotAction(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FlowActionHubspotAction value,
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
        public const string EnrollContact = "ENROLL_CONTACT";

        public const string GetContact = "GET_CONTACT";

        public const string UpsertContact = "UPSERT_CONTACT";
    }
}
