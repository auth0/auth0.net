using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(
    typeof(EventStreamCloudEventRoleCreatedObjectType1Enum.EventStreamCloudEventRoleCreatedObjectType1EnumSerializer)
)]
[Serializable]
public readonly record struct EventStreamCloudEventRoleCreatedObjectType1Enum : IStringEnum
{
    public static readonly EventStreamCloudEventRoleCreatedObjectType1Enum Organization = new(
        Values.Organization
    );

    public EventStreamCloudEventRoleCreatedObjectType1Enum(string value)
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
    public static EventStreamCloudEventRoleCreatedObjectType1Enum FromCustom(string value)
    {
        return new EventStreamCloudEventRoleCreatedObjectType1Enum(value);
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
        EventStreamCloudEventRoleCreatedObjectType1Enum value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        EventStreamCloudEventRoleCreatedObjectType1Enum value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(EventStreamCloudEventRoleCreatedObjectType1Enum value) =>
        value.Value;

    public static explicit operator EventStreamCloudEventRoleCreatedObjectType1Enum(string value) =>
        new(value);

    internal class EventStreamCloudEventRoleCreatedObjectType1EnumSerializer
        : JsonConverter<EventStreamCloudEventRoleCreatedObjectType1Enum>
    {
        public override EventStreamCloudEventRoleCreatedObjectType1Enum Read(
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
            return new EventStreamCloudEventRoleCreatedObjectType1Enum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            EventStreamCloudEventRoleCreatedObjectType1Enum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override EventStreamCloudEventRoleCreatedObjectType1Enum ReadAsPropertyName(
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
            return new EventStreamCloudEventRoleCreatedObjectType1Enum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EventStreamCloudEventRoleCreatedObjectType1Enum value,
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
