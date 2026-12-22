// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

/// <summary>
/// The scope of the role.
/// </summary>
[JsonConverter(typeof(EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType.JsonConverter))]
[Serializable]
public class EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType
{
    private EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType(string type, object? value)
    {
        Type = type;
        Value = value;
    }

    /// <summary>
    /// Type discriminator
    /// </summary>
    [JsonIgnore]
    public string Type { get; internal set; }

    /// <summary>
    /// Union value
    /// </summary>
    [JsonIgnore]
    public object? Value { get; internal set; }

    /// <summary>
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum"/> value.
    /// </summary>
    public static EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType FromEventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum(
        Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum value
    ) => new("eventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum", value);

    /// <summary>
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum"/> value.
    /// </summary>
    public static EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType FromEventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum(
        Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum value
    ) => new("eventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum", value);

    /// <summary>
    /// Returns true if <see cref="Type"/> is "eventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum"
    /// </summary>
    public bool IsEventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum() =>
        Type == "eventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "eventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum"
    /// </summary>
    public bool IsEventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum() =>
        Type == "eventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum";

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum"/> if <see cref="Type"/> is 'eventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'eventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum'.</exception>
    public Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum AsEventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum() =>
        IsEventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum()
            ? (Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum)
                Value!
            : throw new ManagementException(
                "Union type is not 'eventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum"/> if <see cref="Type"/> is 'eventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'eventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum'.</exception>
    public Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum AsEventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum() =>
        IsEventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum()
            ? (Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum)
                Value!
            : throw new ManagementException(
                "Union type is not 'eventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum'"
            );

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum"/> and returns true if successful.
    /// </summary>
    public bool TryGetEventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum(
        out Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum? value
    )
    {
        if (Type == "eventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum")
        {
            value =
                (Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum)
                    Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum"/> and returns true if successful.
    /// </summary>
    public bool TryGetEventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum(
        out Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum? value
    )
    {
        if (Type == "eventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum")
        {
            value =
                (Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum)
                    Value!;
            return true;
        }
        value = null;
        return false;
    }

    public T Match<T>(
        Func<
            Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum,
            T
        > onEventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum,
        Func<
            Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum,
            T
        > onEventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum
    )
    {
        return Type switch
        {
            "eventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum" =>
                onEventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum(
                    AsEventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum()
                ),
            "eventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum" =>
                onEventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum(
                    AsEventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum()
                ),
            _ => throw new ManagementException($"Unknown union type: {Type}"),
        };
    }

    public void Visit(
        global::System.Action<Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum> onEventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum,
        global::System.Action<Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum> onEventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum
    )
    {
        switch (Type)
        {
            case "eventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum":
                onEventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum(
                    AsEventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum()
                );
                break;
            case "eventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum":
                onEventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum(
                    AsEventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum()
                );
                break;
            default:
                throw new ManagementException($"Unknown union type: {Type}");
        }
    }

    public override int GetHashCode()
    {
        unchecked
        {
            var hashCode = Type.GetHashCode();
            if (Value != null)
            {
                hashCode = (hashCode * 397) ^ Value.GetHashCode();
            }
            return hashCode;
        }
    }

    public override bool Equals(object? obj)
    {
        if (obj is null)
            return false;
        if (ReferenceEquals(this, obj))
            return true;
        if (obj is not EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType other)
            return false;

        // Compare type discriminators
        if (Type != other.Type)
            return false;

        // Compare values using EqualityComparer for deep comparison
        return System.Collections.Generic.EqualityComparer<object?>.Default.Equals(
            Value,
            other.Value
        );
    }

    public override string ToString() => JsonUtils.Serialize(this);

    public static implicit operator EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType(
        Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum value
    ) => new("eventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum", value);

    public static implicit operator EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType(
        Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum value
    ) => new("eventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum", value);

    [Serializable]
    internal sealed class JsonConverter
        : JsonConverter<EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType>
    {
        public override EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType? Read(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                var document = JsonDocument.ParseValue(ref reader);

                var types = new (string Key, System.Type Type)[]
                {
                    (
                        "eventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum",
                        typeof(Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType0Enum)
                    ),
                    (
                        "eventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum",
                        typeof(Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType1Enum)
                    ),
                };

                foreach (var (key, type) in types)
                {
                    try
                    {
                        var value = document.Deserialize(type, options);
                        if (value != null)
                        {
                            EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType result = new(
                                key,
                                value
                            );
                            return result;
                        }
                    }
                    catch (JsonException)
                    {
                        // Try next type;
                    }
                }
            }

            throw new JsonException(
                $"Cannot deserialize JSON token {reader.TokenType} into EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType"
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType value,
            JsonSerializerOptions options
        )
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }

            value.Visit(
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options)
            );
        }

        public override EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue = reader.GetString()!;
            EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType result = new(
                "string",
                stringValue
            );
            return result;
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EventStreamCloudEventOrgMemberRoleAssignedObjectRoleType value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value?.ToString() ?? "null");
        }
    }
}
