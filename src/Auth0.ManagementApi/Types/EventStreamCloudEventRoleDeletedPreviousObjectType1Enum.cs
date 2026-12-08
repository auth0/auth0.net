using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(
    typeof(EventStreamCloudEventRoleDeletedPreviousObjectType1Enum.EventStreamCloudEventRoleDeletedPreviousObjectType1EnumSerializer)
)]
[Serializable]
public readonly record struct EventStreamCloudEventRoleDeletedPreviousObjectType1Enum : IStringEnum
{
    public static readonly EventStreamCloudEventRoleDeletedPreviousObjectType1Enum Organization =
        new(Values.Organization);

    public EventStreamCloudEventRoleDeletedPreviousObjectType1Enum(string value)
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
    public static EventStreamCloudEventRoleDeletedPreviousObjectType1Enum FromCustom(string value)
    {
        return new EventStreamCloudEventRoleDeletedPreviousObjectType1Enum(value);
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
        EventStreamCloudEventRoleDeletedPreviousObjectType1Enum value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        EventStreamCloudEventRoleDeletedPreviousObjectType1Enum value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        EventStreamCloudEventRoleDeletedPreviousObjectType1Enum value
    ) => value.Value;

    public static explicit operator EventStreamCloudEventRoleDeletedPreviousObjectType1Enum(
        string value
    ) => new(value);

    internal class EventStreamCloudEventRoleDeletedPreviousObjectType1EnumSerializer
        : JsonConverter<EventStreamCloudEventRoleDeletedPreviousObjectType1Enum>
    {
        public override EventStreamCloudEventRoleDeletedPreviousObjectType1Enum Read(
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
            return new EventStreamCloudEventRoleDeletedPreviousObjectType1Enum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            EventStreamCloudEventRoleDeletedPreviousObjectType1Enum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override EventStreamCloudEventRoleDeletedPreviousObjectType1Enum ReadAsPropertyName(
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
            return new EventStreamCloudEventRoleDeletedPreviousObjectType1Enum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EventStreamCloudEventRoleDeletedPreviousObjectType1Enum value,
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
        public const string Organization = "organization";
    }
}
