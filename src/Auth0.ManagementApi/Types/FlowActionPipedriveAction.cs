using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(FlowActionPipedriveAction.FlowActionPipedriveActionSerializer))]
[Serializable]
public readonly record struct FlowActionPipedriveAction : IStringEnum
{
    public static readonly FlowActionPipedriveAction AddDeal = new(Values.AddDeal);

    public static readonly FlowActionPipedriveAction AddOrganization = new(Values.AddOrganization);

    public static readonly FlowActionPipedriveAction AddPerson = new(Values.AddPerson);

    public FlowActionPipedriveAction(string value)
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
    public static FlowActionPipedriveAction FromCustom(string value)
    {
        return new FlowActionPipedriveAction(value);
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

    public static bool operator ==(FlowActionPipedriveAction value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FlowActionPipedriveAction value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FlowActionPipedriveAction value) => value.Value;

    public static explicit operator FlowActionPipedriveAction(string value) => new(value);

    internal class FlowActionPipedriveActionSerializer : JsonConverter<FlowActionPipedriveAction>
    {
        public override FlowActionPipedriveAction Read(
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
            return new FlowActionPipedriveAction(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FlowActionPipedriveAction value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FlowActionPipedriveAction ReadAsPropertyName(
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
            return new FlowActionPipedriveAction(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FlowActionPipedriveAction value,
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
        public const string AddDeal = "ADD_DEAL";

        public const string AddOrganization = "ADD_ORGANIZATION";

        public const string AddPerson = "ADD_PERSON";
    }
}
