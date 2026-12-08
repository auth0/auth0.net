// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

/// <summary>
/// The scope of the role.
/// </summary>
[JsonConverter(typeof(EventStreamCloudEventRoleDeletedObjectType.JsonConverter))]
[Serializable]
public class EventStreamCloudEventRoleDeletedObjectType
{
    private EventStreamCloudEventRoleDeletedObjectType(string type, object? value)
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
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType0Enum"/> value.
    /// </summary>
    public static EventStreamCloudEventRoleDeletedObjectType FromEventStreamCloudEventRoleDeletedObjectType0Enum(
        Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType0Enum value
    ) => new("eventStreamCloudEventRoleDeletedObjectType0Enum", value);

    /// <summary>
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType1Enum"/> value.
    /// </summary>
    public static EventStreamCloudEventRoleDeletedObjectType FromEventStreamCloudEventRoleDeletedObjectType1Enum(
        Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType1Enum value
    ) => new("eventStreamCloudEventRoleDeletedObjectType1Enum", value);

    /// <summary>
    /// Returns true if <see cref="Type"/> is "eventStreamCloudEventRoleDeletedObjectType0Enum"
    /// </summary>
    public bool IsEventStreamCloudEventRoleDeletedObjectType0Enum() =>
        Type == "eventStreamCloudEventRoleDeletedObjectType0Enum";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "eventStreamCloudEventRoleDeletedObjectType1Enum"
    /// </summary>
    public bool IsEventStreamCloudEventRoleDeletedObjectType1Enum() =>
        Type == "eventStreamCloudEventRoleDeletedObjectType1Enum";

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType0Enum"/> if <see cref="Type"/> is 'eventStreamCloudEventRoleDeletedObjectType0Enum', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'eventStreamCloudEventRoleDeletedObjectType0Enum'.</exception>
    public Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType0Enum AsEventStreamCloudEventRoleDeletedObjectType0Enum() =>
        IsEventStreamCloudEventRoleDeletedObjectType0Enum()
            ? (Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType0Enum)Value!
            : throw new ManagementException(
                "Union type is not 'eventStreamCloudEventRoleDeletedObjectType0Enum'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType1Enum"/> if <see cref="Type"/> is 'eventStreamCloudEventRoleDeletedObjectType1Enum', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'eventStreamCloudEventRoleDeletedObjectType1Enum'.</exception>
    public Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType1Enum AsEventStreamCloudEventRoleDeletedObjectType1Enum() =>
        IsEventStreamCloudEventRoleDeletedObjectType1Enum()
            ? (Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType1Enum)Value!
            : throw new ManagementException(
                "Union type is not 'eventStreamCloudEventRoleDeletedObjectType1Enum'"
            );

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType0Enum"/> and returns true if successful.
    /// </summary>
    public bool TryGetEventStreamCloudEventRoleDeletedObjectType0Enum(
        out Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType0Enum? value
    )
    {
        if (Type == "eventStreamCloudEventRoleDeletedObjectType0Enum")
        {
            value = (Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType0Enum)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType1Enum"/> and returns true if successful.
    /// </summary>
    public bool TryGetEventStreamCloudEventRoleDeletedObjectType1Enum(
        out Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType1Enum? value
    )
    {
        if (Type == "eventStreamCloudEventRoleDeletedObjectType1Enum")
        {
            value = (Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType1Enum)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public T Match<T>(
        Func<
            Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType0Enum,
            T
        > onEventStreamCloudEventRoleDeletedObjectType0Enum,
        Func<
            Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType1Enum,
            T
        > onEventStreamCloudEventRoleDeletedObjectType1Enum
    )
    {
        return Type switch
        {
            "eventStreamCloudEventRoleDeletedObjectType0Enum" =>
                onEventStreamCloudEventRoleDeletedObjectType0Enum(
                    AsEventStreamCloudEventRoleDeletedObjectType0Enum()
                ),
            "eventStreamCloudEventRoleDeletedObjectType1Enum" =>
                onEventStreamCloudEventRoleDeletedObjectType1Enum(
                    AsEventStreamCloudEventRoleDeletedObjectType1Enum()
                ),
            _ => throw new ManagementException($"Unknown union type: {Type}"),
        };
    }

    public void Visit(
        global::System.Action<Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType0Enum> onEventStreamCloudEventRoleDeletedObjectType0Enum,
        global::System.Action<Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType1Enum> onEventStreamCloudEventRoleDeletedObjectType1Enum
    )
    {
        switch (Type)
        {
            case "eventStreamCloudEventRoleDeletedObjectType0Enum":
                onEventStreamCloudEventRoleDeletedObjectType0Enum(
                    AsEventStreamCloudEventRoleDeletedObjectType0Enum()
                );
                break;
            case "eventStreamCloudEventRoleDeletedObjectType1Enum":
                onEventStreamCloudEventRoleDeletedObjectType1Enum(
                    AsEventStreamCloudEventRoleDeletedObjectType1Enum()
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
        if (obj is not EventStreamCloudEventRoleDeletedObjectType other)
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

    public static implicit operator EventStreamCloudEventRoleDeletedObjectType(
        Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType0Enum value
    ) => new("eventStreamCloudEventRoleDeletedObjectType0Enum", value);

    public static implicit operator EventStreamCloudEventRoleDeletedObjectType(
        Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType1Enum value
    ) => new("eventStreamCloudEventRoleDeletedObjectType1Enum", value);

    [Serializable]
    internal sealed class JsonConverter : JsonConverter<EventStreamCloudEventRoleDeletedObjectType>
    {
        public override EventStreamCloudEventRoleDeletedObjectType? Read(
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
                        "eventStreamCloudEventRoleDeletedObjectType0Enum",
                        typeof(Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType0Enum)
                    ),
                    (
                        "eventStreamCloudEventRoleDeletedObjectType1Enum",
                        typeof(Auth0.ManagementApi.EventStreamCloudEventRoleDeletedObjectType1Enum)
                    ),
                };

                foreach (var (key, type) in types)
                {
                    try
                    {
                        var value = document.Deserialize(type, options);
                        if (value != null)
                        {
                            EventStreamCloudEventRoleDeletedObjectType result = new(key, value);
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
                $"Cannot deserialize JSON token {reader.TokenType} into EventStreamCloudEventRoleDeletedObjectType"
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            EventStreamCloudEventRoleDeletedObjectType value,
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

        public override EventStreamCloudEventRoleDeletedObjectType ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue = reader.GetString()!;
            EventStreamCloudEventRoleDeletedObjectType result = new("string", stringValue);
            return result;
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EventStreamCloudEventRoleDeletedObjectType value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value?.ToString() ?? "null");
        }
    }
}
