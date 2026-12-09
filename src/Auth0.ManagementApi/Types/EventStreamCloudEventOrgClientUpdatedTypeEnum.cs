using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(
    typeof(EventStreamCloudEventOrgClientUpdatedTypeEnum.EventStreamCloudEventOrgClientUpdatedTypeEnumSerializer)
)]
[Serializable]
public readonly record struct EventStreamCloudEventOrgClientUpdatedTypeEnum : IStringEnum
{
    public static readonly EventStreamCloudEventOrgClientUpdatedTypeEnum OrganizationClientUpdated =
        new(Values.OrganizationClientUpdated);

    public EventStreamCloudEventOrgClientUpdatedTypeEnum(string value)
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
    public static EventStreamCloudEventOrgClientUpdatedTypeEnum FromCustom(string value)
    {
        return new EventStreamCloudEventOrgClientUpdatedTypeEnum(value);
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
        EventStreamCloudEventOrgClientUpdatedTypeEnum value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        EventStreamCloudEventOrgClientUpdatedTypeEnum value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(EventStreamCloudEventOrgClientUpdatedTypeEnum value) =>
        value.Value;

    public static explicit operator EventStreamCloudEventOrgClientUpdatedTypeEnum(string value) =>
        new(value);

    internal class EventStreamCloudEventOrgClientUpdatedTypeEnumSerializer
        : JsonConverter<EventStreamCloudEventOrgClientUpdatedTypeEnum>
    {
        public override EventStreamCloudEventOrgClientUpdatedTypeEnum Read(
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
            return new EventStreamCloudEventOrgClientUpdatedTypeEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            EventStreamCloudEventOrgClientUpdatedTypeEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override EventStreamCloudEventOrgClientUpdatedTypeEnum ReadAsPropertyName(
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
            return new EventStreamCloudEventOrgClientUpdatedTypeEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EventStreamCloudEventOrgClientUpdatedTypeEnum value,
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
        public const string OrganizationClientUpdated = "organization.client.updated";
    }
}
