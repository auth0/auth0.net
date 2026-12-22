// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

/// <summary>
/// The scope of the role.
/// </summary>
[JsonConverter(typeof(EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType.JsonConverter))]
[Serializable]
public class EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType
{
    private EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType(string type, object? value)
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
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum"/> value.
    /// </summary>
    public static EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType FromEventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum(
        Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum value
    ) => new("eventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum", value);

    /// <summary>
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum"/> value.
    /// </summary>
    public static EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType FromEventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum(
        Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum value
    ) => new("eventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum", value);

    /// <summary>
    /// Returns true if <see cref="Type"/> is "eventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum"
    /// </summary>
    public bool IsEventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum() =>
        Type == "eventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "eventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum"
    /// </summary>
    public bool IsEventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum() =>
        Type == "eventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum";

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum"/> if <see cref="Type"/> is 'eventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'eventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum'.</exception>
    public Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum AsEventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum() =>
        IsEventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum()
            ? (Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum)
                Value!
            : throw new ManagementException(
                "Union type is not 'eventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum"/> if <see cref="Type"/> is 'eventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'eventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum'.</exception>
    public Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum AsEventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum() =>
        IsEventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum()
            ? (Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum)
                Value!
            : throw new ManagementException(
                "Union type is not 'eventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum'"
            );

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum"/> and returns true if successful.
    /// </summary>
    public bool TryGetEventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum(
        out Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum? value
    )
    {
        if (Type == "eventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum")
        {
            value =
                (Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum)
                    Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum"/> and returns true if successful.
    /// </summary>
    public bool TryGetEventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum(
        out Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum? value
    )
    {
        if (Type == "eventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum")
        {
            value =
                (Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum)
                    Value!;
            return true;
        }
        value = null;
        return false;
    }

    public T Match<T>(
        Func<
            Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum,
            T
        > onEventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum,
        Func<
            Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum,
            T
        > onEventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum
    )
    {
        return Type switch
        {
            "eventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum" =>
                onEventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum(
                    AsEventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum()
                ),
            "eventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum" =>
                onEventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum(
                    AsEventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum()
                ),
            _ => throw new ManagementException($"Unknown union type: {Type}"),
        };
    }

    public void Visit(
        global::System.Action<Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum> onEventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum,
        global::System.Action<Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum> onEventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum
    )
    {
        switch (Type)
        {
            case "eventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum":
                onEventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum(
                    AsEventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum()
                );
                break;
            case "eventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum":
                onEventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum(
                    AsEventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum()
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
        if (obj is not EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType other)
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

    public static implicit operator EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType(
        Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum value
    ) => new("eventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum", value);

    public static implicit operator EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType(
        Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum value
    ) => new("eventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum", value);

    [Serializable]
    internal sealed class JsonConverter
        : JsonConverter<EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType>
    {
        public override EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType? Read(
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
                        "eventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum",
                        typeof(Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType0Enum)
                    ),
                    (
                        "eventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum",
                        typeof(Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType1Enum)
                    ),
                };

                foreach (var (key, type) in types)
                {
                    try
                    {
                        var value = document.Deserialize(type, options);
                        if (value != null)
                        {
                            EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType result = new(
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
                $"Cannot deserialize JSON token {reader.TokenType} into EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType"
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType value,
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

        public override EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue = reader.GetString()!;
            EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType result = new(
                "string",
                stringValue
            );
            return result;
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EventStreamCloudEventOrgMemberRoleDeletedObjectRoleType value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value?.ToString() ?? "null");
        }
    }
}
