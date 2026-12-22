using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(FlowActionSalesforceAction.FlowActionSalesforceActionSerializer))]
[Serializable]
public readonly record struct FlowActionSalesforceAction : IStringEnum
{
    public static readonly FlowActionSalesforceAction CreateLead = new(Values.CreateLead);

    public static readonly FlowActionSalesforceAction GetLead = new(Values.GetLead);

    public static readonly FlowActionSalesforceAction SearchLeads = new(Values.SearchLeads);

    public static readonly FlowActionSalesforceAction UpdateLead = new(Values.UpdateLead);

    public FlowActionSalesforceAction(string value)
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
    public static FlowActionSalesforceAction FromCustom(string value)
    {
        return new FlowActionSalesforceAction(value);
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

    public static bool operator ==(FlowActionSalesforceAction value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FlowActionSalesforceAction value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FlowActionSalesforceAction value) => value.Value;

    public static explicit operator FlowActionSalesforceAction(string value) => new(value);

    internal class FlowActionSalesforceActionSerializer : JsonConverter<FlowActionSalesforceAction>
    {
        public override FlowActionSalesforceAction Read(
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
            return new FlowActionSalesforceAction(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FlowActionSalesforceAction value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FlowActionSalesforceAction ReadAsPropertyName(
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
            return new FlowActionSalesforceAction(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FlowActionSalesforceAction value,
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
        public const string CreateLead = "CREATE_LEAD";

        public const string GetLead = "GET_LEAD";

        public const string SearchLeads = "SEARCH_LEADS";

        public const string UpdateLead = "UPDATE_LEAD";
    }
}
