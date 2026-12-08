using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(
    typeof(EventStreamCloudEventUserRoleAssignedTypeEnum.EventStreamCloudEventUserRoleAssignedTypeEnumSerializer)
)]
[Serializable]
public readonly record struct EventStreamCloudEventUserRoleAssignedTypeEnum : IStringEnum
{
    public static readonly EventStreamCloudEventUserRoleAssignedTypeEnum UserRoleAssigned = new(
        Values.UserRoleAssigned
    );

    public EventStreamCloudEventUserRoleAssignedTypeEnum(string value)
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
    public static EventStreamCloudEventUserRoleAssignedTypeEnum FromCustom(string value)
    {
        return new EventStreamCloudEventUserRoleAssignedTypeEnum(value);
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
        EventStreamCloudEventUserRoleAssignedTypeEnum value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        EventStreamCloudEventUserRoleAssignedTypeEnum value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(EventStreamCloudEventUserRoleAssignedTypeEnum value) =>
        value.Value;

    public static explicit operator EventStreamCloudEventUserRoleAssignedTypeEnum(string value) =>
        new(value);

    internal class EventStreamCloudEventUserRoleAssignedTypeEnumSerializer
        : JsonConverter<EventStreamCloudEventUserRoleAssignedTypeEnum>
    {
        public override EventStreamCloudEventUserRoleAssignedTypeEnum Read(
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
            return new EventStreamCloudEventUserRoleAssignedTypeEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            EventStreamCloudEventUserRoleAssignedTypeEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override EventStreamCloudEventUserRoleAssignedTypeEnum ReadAsPropertyName(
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
            return new EventStreamCloudEventUserRoleAssignedTypeEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EventStreamCloudEventUserRoleAssignedTypeEnum value,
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
        public const string UserRoleAssigned = "user.role.assigned";
    }
}
