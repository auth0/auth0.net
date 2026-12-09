using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(
    typeof(EventStreamCloudEventOrgClientAddedTypeEnum.EventStreamCloudEventOrgClientAddedTypeEnumSerializer)
)]
[Serializable]
public readonly record struct EventStreamCloudEventOrgClientAddedTypeEnum : IStringEnum
{
    public static readonly EventStreamCloudEventOrgClientAddedTypeEnum OrganizationClientAdded =
        new(Values.OrganizationClientAdded);

    public EventStreamCloudEventOrgClientAddedTypeEnum(string value)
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
    public static EventStreamCloudEventOrgClientAddedTypeEnum FromCustom(string value)
    {
        return new EventStreamCloudEventOrgClientAddedTypeEnum(value);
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

    public static bool operator ==(
        EventStreamCloudEventOrgClientAddedTypeEnum value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        EventStreamCloudEventOrgClientAddedTypeEnum value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(EventStreamCloudEventOrgClientAddedTypeEnum value) =>
        value.Value;

    public static explicit operator EventStreamCloudEventOrgClientAddedTypeEnum(string value) =>
        new(value);

    internal class EventStreamCloudEventOrgClientAddedTypeEnumSerializer
        : JsonConverter<EventStreamCloudEventOrgClientAddedTypeEnum>
    {
        public override EventStreamCloudEventOrgClientAddedTypeEnum Read(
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
            return new EventStreamCloudEventOrgClientAddedTypeEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            EventStreamCloudEventOrgClientAddedTypeEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override EventStreamCloudEventOrgClientAddedTypeEnum ReadAsPropertyName(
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
            return new EventStreamCloudEventOrgClientAddedTypeEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EventStreamCloudEventOrgClientAddedTypeEnum value,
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
        public const string OrganizationClientAdded = "organization.client.added";
    }
}
