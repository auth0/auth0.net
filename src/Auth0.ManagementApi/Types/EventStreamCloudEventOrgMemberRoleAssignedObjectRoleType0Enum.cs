using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(
    typeof(EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0EnumSerializer)
)]
[Serializable]
public readonly record struct EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum
    : IStringEnum
{
    public static readonly EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum Tenant =
        new(Values.Tenant);

    public EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum(string value)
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
    public static EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum FromCustom(
        string value
    )
    {
        return new EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum(value);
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
        EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum value
    ) => value.Value;

    public static explicit operator EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum(
        string value
    ) => new(value);

    internal class EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0EnumSerializer
        : JsonConverter<EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum>
    {
        public override EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum Read(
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
            return new EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum ReadAsPropertyName(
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
            return new EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum value,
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
        public const string Tenant = "tenant";
    }
}
