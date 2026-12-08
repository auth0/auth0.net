using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(
    typeof(EventStreamCloudEventRoleUpdatedObjectType1Enum.EventStreamCloudEventRoleUpdatedObjectType1EnumSerializer)
)]
[Serializable]
public readonly record struct EventStreamCloudEventRoleUpdatedObjectType1Enum : IStringEnum
{
    public static readonly EventStreamCloudEventRoleUpdatedObjectType1Enum Organization = new(
        Values.Organization
    );

    public EventStreamCloudEventRoleUpdatedObjectType1Enum(string value)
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
    public static EventStreamCloudEventRoleUpdatedObjectType1Enum FromCustom(string value)
    {
        return new EventStreamCloudEventRoleUpdatedObjectType1Enum(value);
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
        EventStreamCloudEventRoleUpdatedObjectType1Enum value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        EventStreamCloudEventRoleUpdatedObjectType1Enum value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(EventStreamCloudEventRoleUpdatedObjectType1Enum value) =>
        value.Value;

    public static explicit operator EventStreamCloudEventRoleUpdatedObjectType1Enum(string value) =>
        new(value);

    internal class EventStreamCloudEventRoleUpdatedObjectType1EnumSerializer
        : JsonConverter<EventStreamCloudEventRoleUpdatedObjectType1Enum>
    {
        public override EventStreamCloudEventRoleUpdatedObjectType1Enum Read(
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
            return new EventStreamCloudEventRoleUpdatedObjectType1Enum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            EventStreamCloudEventRoleUpdatedObjectType1Enum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override EventStreamCloudEventRoleUpdatedObjectType1Enum ReadAsPropertyName(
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
            return new EventStreamCloudEventRoleUpdatedObjectType1Enum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EventStreamCloudEventRoleUpdatedObjectType1Enum value,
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
