using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(EventStreamDeliveryEventTypeEnum.EventStreamDeliveryEventTypeEnumSerializer))]
[Serializable]
public readonly record struct EventStreamDeliveryEventTypeEnum : IStringEnum
{
    public static readonly EventStreamDeliveryEventTypeEnum ConnectionCreated = new(
        Values.ConnectionCreated
    );

    public static readonly EventStreamDeliveryEventTypeEnum ConnectionDeleted = new(
        Values.ConnectionDeleted
    );

    public static readonly EventStreamDeliveryEventTypeEnum ConnectionUpdated = new(
        Values.ConnectionUpdated
    );

    public static readonly EventStreamDeliveryEventTypeEnum GroupCreated = new(Values.GroupCreated);

    public static readonly EventStreamDeliveryEventTypeEnum GroupDeleted = new(Values.GroupDeleted);

    public static readonly EventStreamDeliveryEventTypeEnum GroupMemberAdded = new(
        Values.GroupMemberAdded
    );

    public static readonly EventStreamDeliveryEventTypeEnum GroupMemberDeleted = new(
        Values.GroupMemberDeleted
    );

    public static readonly EventStreamDeliveryEventTypeEnum GroupRoleAssigned = new(
        Values.GroupRoleAssigned
    );

    public static readonly EventStreamDeliveryEventTypeEnum GroupRoleDeleted = new(
        Values.GroupRoleDeleted
    );

    public static readonly EventStreamDeliveryEventTypeEnum GroupUpdated = new(Values.GroupUpdated);

    public static readonly EventStreamDeliveryEventTypeEnum OrganizationClientAdded = new(
        Values.OrganizationClientAdded
    );

    public static readonly EventStreamDeliveryEventTypeEnum OrganizationClientRemoved = new(
        Values.OrganizationClientRemoved
    );

    public static readonly EventStreamDeliveryEventTypeEnum OrganizationClientUpdated = new(
        Values.OrganizationClientUpdated
    );

    public static readonly EventStreamDeliveryEventTypeEnum OrganizationConnectionAdded = new(
        Values.OrganizationConnectionAdded
    );

    public static readonly EventStreamDeliveryEventTypeEnum OrganizationConnectionRemoved = new(
        Values.OrganizationConnectionRemoved
    );

    public static readonly EventStreamDeliveryEventTypeEnum OrganizationConnectionUpdated = new(
        Values.OrganizationConnectionUpdated
    );

    public static readonly EventStreamDeliveryEventTypeEnum OrganizationCreated = new(
        Values.OrganizationCreated
    );

    public static readonly EventStreamDeliveryEventTypeEnum OrganizationDeleted = new(
        Values.OrganizationDeleted
    );

    public static readonly EventStreamDeliveryEventTypeEnum OrganizationGroupRoleAssigned = new(
        Values.OrganizationGroupRoleAssigned
    );

    public static readonly EventStreamDeliveryEventTypeEnum OrganizationGroupRoleDeleted = new(
        Values.OrganizationGroupRoleDeleted
    );

    public static readonly EventStreamDeliveryEventTypeEnum OrganizationMemberAdded = new(
        Values.OrganizationMemberAdded
    );

    public static readonly EventStreamDeliveryEventTypeEnum OrganizationMemberDeleted = new(
        Values.OrganizationMemberDeleted
    );

    public static readonly EventStreamDeliveryEventTypeEnum OrganizationMemberRoleAssigned = new(
        Values.OrganizationMemberRoleAssigned
    );

    public static readonly EventStreamDeliveryEventTypeEnum OrganizationMemberRoleDeleted = new(
        Values.OrganizationMemberRoleDeleted
    );

    public static readonly EventStreamDeliveryEventTypeEnum OrganizationUpdated = new(
        Values.OrganizationUpdated
    );

    public static readonly EventStreamDeliveryEventTypeEnum RoleCreated = new(Values.RoleCreated);

    public static readonly EventStreamDeliveryEventTypeEnum RoleDeleted = new(Values.RoleDeleted);

    public static readonly EventStreamDeliveryEventTypeEnum RoleUpdated = new(Values.RoleUpdated);

    public static readonly EventStreamDeliveryEventTypeEnum UserCreated = new(Values.UserCreated);

    public static readonly EventStreamDeliveryEventTypeEnum UserDeleted = new(Values.UserDeleted);

    public static readonly EventStreamDeliveryEventTypeEnum UserRoleAssigned = new(
        Values.UserRoleAssigned
    );

    public static readonly EventStreamDeliveryEventTypeEnum UserRoleDeleted = new(
        Values.UserRoleDeleted
    );

    public static readonly EventStreamDeliveryEventTypeEnum UserUpdated = new(Values.UserUpdated);

    public EventStreamDeliveryEventTypeEnum(string value)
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
    public static EventStreamDeliveryEventTypeEnum FromCustom(string value)
    {
        return new EventStreamDeliveryEventTypeEnum(value);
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

    public static bool operator ==(EventStreamDeliveryEventTypeEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(EventStreamDeliveryEventTypeEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(EventStreamDeliveryEventTypeEnum value) => value.Value;

    public static explicit operator EventStreamDeliveryEventTypeEnum(string value) => new(value);

    internal class EventStreamDeliveryEventTypeEnumSerializer
        : JsonConverter<EventStreamDeliveryEventTypeEnum>
    {
        public override EventStreamDeliveryEventTypeEnum Read(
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
            return new EventStreamDeliveryEventTypeEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            EventStreamDeliveryEventTypeEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override EventStreamDeliveryEventTypeEnum ReadAsPropertyName(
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
            return new EventStreamDeliveryEventTypeEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EventStreamDeliveryEventTypeEnum value,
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
        public const string ConnectionCreated = "connection.created";

        public const string ConnectionDeleted = "connection.deleted";

        public const string ConnectionUpdated = "connection.updated";

        public const string GroupCreated = "group.created";

        public const string GroupDeleted = "group.deleted";

        public const string GroupMemberAdded = "group.member.added";

        public const string GroupMemberDeleted = "group.member.deleted";

        public const string GroupRoleAssigned = "group.role.assigned";

        public const string GroupRoleDeleted = "group.role.deleted";

        public const string GroupUpdated = "group.updated";

        public const string OrganizationClientAdded = "organization.client.added";

        public const string OrganizationClientRemoved = "organization.client.removed";

        public const string OrganizationClientUpdated = "organization.client.updated";

        public const string OrganizationConnectionAdded = "organization.connection.added";

        public const string OrganizationConnectionRemoved = "organization.connection.removed";

        public const string OrganizationConnectionUpdated = "organization.connection.updated";

        public const string OrganizationCreated = "organization.created";

        public const string OrganizationDeleted = "organization.deleted";

        public const string OrganizationGroupRoleAssigned = "organization.group.role.assigned";

        public const string OrganizationGroupRoleDeleted = "organization.group.role.deleted";

        public const string OrganizationMemberAdded = "organization.member.added";

        public const string OrganizationMemberDeleted = "organization.member.deleted";

        public const string OrganizationMemberRoleAssigned = "organization.member.role.assigned";

        public const string OrganizationMemberRoleDeleted = "organization.member.role.deleted";

        public const string OrganizationUpdated = "organization.updated";

        public const string RoleCreated = "role.created";

        public const string RoleDeleted = "role.deleted";

        public const string RoleUpdated = "role.updated";

        public const string UserCreated = "user.created";

        public const string UserDeleted = "user.deleted";

        public const string UserRoleAssigned = "user.role.assigned";

        public const string UserRoleDeleted = "user.role.deleted";

        public const string UserUpdated = "user.updated";
    }
}
