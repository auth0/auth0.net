// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

/// <summary>
/// The scope of the role.
/// </summary>
[JsonConverter(typeof(EventStreamCloudEventRoleDeletedPreviousObjectType.JsonConverter))]
[Serializable]
public class EventStreamCloudEventRoleDeletedPreviousObjectType
{
    private EventStreamCloudEventRoleDeletedPreviousObjectType(string type, object? value)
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
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType0Enum"/> value.
    /// </summary>
    public static EventStreamCloudEventRoleDeletedPreviousObjectType FromEventStreamCloudEventRoleDeletedPreviousObjectType0Enum(
        Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType0Enum value
    ) => new("eventStreamCloudEventRoleDeletedPreviousObjectType0Enum", value);

    /// <summary>
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType1Enum"/> value.
    /// </summary>
    public static EventStreamCloudEventRoleDeletedPreviousObjectType FromEventStreamCloudEventRoleDeletedPreviousObjectType1Enum(
        Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType1Enum value
    ) => new("eventStreamCloudEventRoleDeletedPreviousObjectType1Enum", value);

    /// <summary>
    /// Returns true if <see cref="Type"/> is "eventStreamCloudEventRoleDeletedPreviousObjectType0Enum"
    /// </summary>
    public bool IsEventStreamCloudEventRoleDeletedPreviousObjectType0Enum() =>
        Type == "eventStreamCloudEventRoleDeletedPreviousObjectType0Enum";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "eventStreamCloudEventRoleDeletedPreviousObjectType1Enum"
    /// </summary>
    public bool IsEventStreamCloudEventRoleDeletedPreviousObjectType1Enum() =>
        Type == "eventStreamCloudEventRoleDeletedPreviousObjectType1Enum";

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType0Enum"/> if <see cref="Type"/> is 'eventStreamCloudEventRoleDeletedPreviousObjectType0Enum', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'eventStreamCloudEventRoleDeletedPreviousObjectType0Enum'.</exception>
    public Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType0Enum AsEventStreamCloudEventRoleDeletedPreviousObjectType0Enum() =>
        IsEventStreamCloudEventRoleDeletedPreviousObjectType0Enum()
            ? (Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType0Enum)Value!
            : throw new ManagementException(
                "Union type is not 'eventStreamCloudEventRoleDeletedPreviousObjectType0Enum'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType1Enum"/> if <see cref="Type"/> is 'eventStreamCloudEventRoleDeletedPreviousObjectType1Enum', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'eventStreamCloudEventRoleDeletedPreviousObjectType1Enum'.</exception>
    public Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType1Enum AsEventStreamCloudEventRoleDeletedPreviousObjectType1Enum() =>
        IsEventStreamCloudEventRoleDeletedPreviousObjectType1Enum()
            ? (Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType1Enum)Value!
            : throw new ManagementException(
                "Union type is not 'eventStreamCloudEventRoleDeletedPreviousObjectType1Enum'"
            );

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType0Enum"/> and returns true if successful.
    /// </summary>
    public bool TryGetEventStreamCloudEventRoleDeletedPreviousObjectType0Enum(
        out Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType0Enum? value
    )
    {
        if (Type == "eventStreamCloudEventRoleDeletedPreviousObjectType0Enum")
        {
            value = (Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType0Enum)
                Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType1Enum"/> and returns true if successful.
    /// </summary>
    public bool TryGetEventStreamCloudEventRoleDeletedPreviousObjectType1Enum(
        out Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType1Enum? value
    )
    {
        if (Type == "eventStreamCloudEventRoleDeletedPreviousObjectType1Enum")
        {
            value = (Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType1Enum)
                Value!;
            return true;
        }
        value = null;
        return false;
    }

    public T Match<T>(
        Func<
            Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType0Enum,
            T
        > onEventStreamCloudEventRoleDeletedPreviousObjectType0Enum,
        Func<
            Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType1Enum,
            T
        > onEventStreamCloudEventRoleDeletedPreviousObjectType1Enum
    )
    {
        return Type switch
        {
            "eventStreamCloudEventRoleDeletedPreviousObjectType0Enum" =>
                onEventStreamCloudEventRoleDeletedPreviousObjectType0Enum(
                    AsEventStreamCloudEventRoleDeletedPreviousObjectType0Enum()
                ),
            "eventStreamCloudEventRoleDeletedPreviousObjectType1Enum" =>
                onEventStreamCloudEventRoleDeletedPreviousObjectType1Enum(
                    AsEventStreamCloudEventRoleDeletedPreviousObjectType1Enum()
                ),
            _ => throw new ManagementException($"Unknown union type: {Type}"),
        };
    }

    public void Visit(
        global::System.Action<Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType0Enum> onEventStreamCloudEventRoleDeletedPreviousObjectType0Enum,
        global::System.Action<Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType1Enum> onEventStreamCloudEventRoleDeletedPreviousObjectType1Enum
    )
    {
        switch (Type)
        {
            case "eventStreamCloudEventRoleDeletedPreviousObjectType0Enum":
                onEventStreamCloudEventRoleDeletedPreviousObjectType0Enum(
                    AsEventStreamCloudEventRoleDeletedPreviousObjectType0Enum()
                );
                break;
            case "eventStreamCloudEventRoleDeletedPreviousObjectType1Enum":
                onEventStreamCloudEventRoleDeletedPreviousObjectType1Enum(
                    AsEventStreamCloudEventRoleDeletedPreviousObjectType1Enum()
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
        if (obj is not EventStreamCloudEventRoleDeletedPreviousObjectType other)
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

    public static implicit operator EventStreamCloudEventRoleDeletedPreviousObjectType(
        Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType0Enum value
    ) => new("eventStreamCloudEventRoleDeletedPreviousObjectType0Enum", value);

    public static implicit operator EventStreamCloudEventRoleDeletedPreviousObjectType(
        Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType1Enum value
    ) => new("eventStreamCloudEventRoleDeletedPreviousObjectType1Enum", value);

    [Serializable]
    internal sealed class JsonConverter
        : JsonConverter<EventStreamCloudEventRoleDeletedPreviousObjectType>
    {
        public override EventStreamCloudEventRoleDeletedPreviousObjectType? Read(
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
                        "eventStreamCloudEventRoleDeletedPreviousObjectType0Enum",
                        typeof(Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType0Enum)
                    ),
                    (
                        "eventStreamCloudEventRoleDeletedPreviousObjectType1Enum",
                        typeof(Auth0.ManagementApi.EventStreamCloudEventRoleDeletedPreviousObjectType1Enum)
                    ),
                };

                foreach (var (key, type) in types)
                {
                    try
                    {
                        var value = document.Deserialize(type, options);
                        if (value != null)
                        {
                            EventStreamCloudEventRoleDeletedPreviousObjectType result = new(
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
                $"Cannot deserialize JSON token {reader.TokenType} into EventStreamCloudEventRoleDeletedPreviousObjectType"
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            EventStreamCloudEventRoleDeletedPreviousObjectType value,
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

        public override EventStreamCloudEventRoleDeletedPreviousObjectType ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue = reader.GetString()!;
            EventStreamCloudEventRoleDeletedPreviousObjectType result = new("string", stringValue);
            return result;
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EventStreamCloudEventRoleDeletedPreviousObjectType value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value?.ToString() ?? "null");
        }
    }
}
