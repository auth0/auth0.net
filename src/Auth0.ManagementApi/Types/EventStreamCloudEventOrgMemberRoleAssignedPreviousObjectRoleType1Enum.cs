using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(
    typeof(EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1EnumSerializer)
)]
[Serializable]
public readonly record struct EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum
    : IStringEnum
{
    public static readonly EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum Organization =
        new(Values.Organization);

    public EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum(string value)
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
    public static EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum FromCustom(
        string value
    )
    {
        return new EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum(value);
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
        EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(
        EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum value
    ) => value.Value;

    public static explicit operator EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum(
        string value
    ) => new(value);

    internal class EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1EnumSerializer
        : JsonConverter<EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum>
    {
        public override EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum Read(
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
            return new EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum(
                stringValue
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum ReadAsPropertyName(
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
            return new EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum(
                stringValue
            );
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum value,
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
