using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(FlowActionActivecampaignAction.FlowActionActivecampaignActionSerializer))]
[Serializable]
public readonly record struct FlowActionActivecampaignAction : IStringEnum
{
    public static readonly FlowActionActivecampaignAction ListContacts = new(Values.ListContacts);

    public static readonly FlowActionActivecampaignAction UpsertContact = new(Values.UpsertContact);

    public FlowActionActivecampaignAction(string value)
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
    public static FlowActionActivecampaignAction FromCustom(string value)
    {
        return new FlowActionActivecampaignAction(value);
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

    public static bool operator ==(FlowActionActivecampaignAction value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FlowActionActivecampaignAction value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FlowActionActivecampaignAction value) => value.Value;

    public static explicit operator FlowActionActivecampaignAction(string value) => new(value);

    internal class FlowActionActivecampaignActionSerializer
        : JsonConverter<FlowActionActivecampaignAction>
    {
        public override FlowActionActivecampaignAction Read(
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
            return new FlowActionActivecampaignAction(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FlowActionActivecampaignAction value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FlowActionActivecampaignAction ReadAsPropertyName(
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
            return new FlowActionActivecampaignAction(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FlowActionActivecampaignAction value,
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
        public const string ListContacts = "LIST_CONTACTS";

        public const string UpsertContact = "UPSERT_CONTACT";
    }
}
