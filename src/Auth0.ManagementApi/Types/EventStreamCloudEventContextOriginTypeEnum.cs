using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(
    typeof(EventStreamCloudEventContextOriginTypeEnum.EventStreamCloudEventContextOriginTypeEnumSerializer)
)]
[Serializable]
public readonly record struct EventStreamCloudEventContextOriginTypeEnum : IStringEnum
{
    public static readonly EventStreamCloudEventContextOriginTypeEnum MyOrganizationApi = new(
        Values.MyOrganizationApi
    );

    public static readonly EventStreamCloudEventContextOriginTypeEnum AuthenticationApi = new(
        Values.AuthenticationApi
    );

    public static readonly EventStreamCloudEventContextOriginTypeEnum ManagementApi = new(
        Values.ManagementApi
    );

    public static readonly EventStreamCloudEventContextOriginTypeEnum MyAccountApi = new(
        Values.MyAccountApi
    );

    public static readonly EventStreamCloudEventContextOriginTypeEnum ScimApi = new(Values.ScimApi);

    public EventStreamCloudEventContextOriginTypeEnum(string value)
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
    public static EventStreamCloudEventContextOriginTypeEnum FromCustom(string value)
    {
        return new EventStreamCloudEventContextOriginTypeEnum(value);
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
        EventStreamCloudEventContextOriginTypeEnum value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        EventStreamCloudEventContextOriginTypeEnum value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(EventStreamCloudEventContextOriginTypeEnum value) =>
        value.Value;

    public static explicit operator EventStreamCloudEventContextOriginTypeEnum(string value) =>
        new(value);

    internal class EventStreamCloudEventContextOriginTypeEnumSerializer
        : JsonConverter<EventStreamCloudEventContextOriginTypeEnum>
    {
        public override EventStreamCloudEventContextOriginTypeEnum Read(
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
            return new EventStreamCloudEventContextOriginTypeEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            EventStreamCloudEventContextOriginTypeEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override EventStreamCloudEventContextOriginTypeEnum ReadAsPropertyName(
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
            return new EventStreamCloudEventContextOriginTypeEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EventStreamCloudEventContextOriginTypeEnum value,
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
        public const string MyOrganizationApi = "my-organization-api";

        public const string AuthenticationApi = "authentication-api";

        public const string ManagementApi = "management-api";

        public const string MyAccountApi = "my-account-api";

        public const string ScimApi = "scim-api";
    }
}
