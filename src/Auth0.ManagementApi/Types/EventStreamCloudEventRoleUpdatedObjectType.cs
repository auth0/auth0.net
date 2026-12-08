// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

/// <summary>
/// The scope of the role.
/// </summary>
[JsonConverter(typeof(EventStreamCloudEventRoleUpdatedObjectType.JsonConverter))]
[Serializable]
public class EventStreamCloudEventRoleUpdatedObjectType
{
    private EventStreamCloudEventRoleUpdatedObjectType(string type, object? value)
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
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType0Enum"/> value.
    /// </summary>
    public static EventStreamCloudEventRoleUpdatedObjectType FromEventStreamCloudEventRoleUpdatedObjectType0Enum(
        Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType0Enum value
    ) => new("eventStreamCloudEventRoleUpdatedObjectType0Enum", value);

    /// <summary>
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType1Enum"/> value.
    /// </summary>
    public static EventStreamCloudEventRoleUpdatedObjectType FromEventStreamCloudEventRoleUpdatedObjectType1Enum(
        Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType1Enum value
    ) => new("eventStreamCloudEventRoleUpdatedObjectType1Enum", value);

    /// <summary>
    /// Returns true if <see cref="Type"/> is "eventStreamCloudEventRoleUpdatedObjectType0Enum"
    /// </summary>
    public bool IsEventStreamCloudEventRoleUpdatedObjectType0Enum() =>
        Type == "eventStreamCloudEventRoleUpdatedObjectType0Enum";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "eventStreamCloudEventRoleUpdatedObjectType1Enum"
    /// </summary>
    public bool IsEventStreamCloudEventRoleUpdatedObjectType1Enum() =>
        Type == "eventStreamCloudEventRoleUpdatedObjectType1Enum";

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType0Enum"/> if <see cref="Type"/> is 'eventStreamCloudEventRoleUpdatedObjectType0Enum', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'eventStreamCloudEventRoleUpdatedObjectType0Enum'.</exception>
    public Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType0Enum AsEventStreamCloudEventRoleUpdatedObjectType0Enum() =>
        IsEventStreamCloudEventRoleUpdatedObjectType0Enum()
            ? (Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType0Enum)Value!
            : throw new ManagementException(
                "Union type is not 'eventStreamCloudEventRoleUpdatedObjectType0Enum'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType1Enum"/> if <see cref="Type"/> is 'eventStreamCloudEventRoleUpdatedObjectType1Enum', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'eventStreamCloudEventRoleUpdatedObjectType1Enum'.</exception>
    public Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType1Enum AsEventStreamCloudEventRoleUpdatedObjectType1Enum() =>
        IsEventStreamCloudEventRoleUpdatedObjectType1Enum()
            ? (Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType1Enum)Value!
            : throw new ManagementException(
                "Union type is not 'eventStreamCloudEventRoleUpdatedObjectType1Enum'"
            );

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType0Enum"/> and returns true if successful.
    /// </summary>
    public bool TryGetEventStreamCloudEventRoleUpdatedObjectType0Enum(
        out Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType0Enum? value
    )
    {
        if (Type == "eventStreamCloudEventRoleUpdatedObjectType0Enum")
        {
            value = (Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType0Enum)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType1Enum"/> and returns true if successful.
    /// </summary>
    public bool TryGetEventStreamCloudEventRoleUpdatedObjectType1Enum(
        out Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType1Enum? value
    )
    {
        if (Type == "eventStreamCloudEventRoleUpdatedObjectType1Enum")
        {
            value = (Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType1Enum)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public T Match<T>(
        Func<
            Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType0Enum,
            T
        > onEventStreamCloudEventRoleUpdatedObjectType0Enum,
        Func<
            Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType1Enum,
            T
        > onEventStreamCloudEventRoleUpdatedObjectType1Enum
    )
    {
        return Type switch
        {
            "eventStreamCloudEventRoleUpdatedObjectType0Enum" =>
                onEventStreamCloudEventRoleUpdatedObjectType0Enum(
                    AsEventStreamCloudEventRoleUpdatedObjectType0Enum()
                ),
            "eventStreamCloudEventRoleUpdatedObjectType1Enum" =>
                onEventStreamCloudEventRoleUpdatedObjectType1Enum(
                    AsEventStreamCloudEventRoleUpdatedObjectType1Enum()
                ),
            _ => throw new ManagementException($"Unknown union type: {Type}"),
        };
    }

    public void Visit(
        global::System.Action<Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType0Enum> onEventStreamCloudEventRoleUpdatedObjectType0Enum,
        global::System.Action<Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType1Enum> onEventStreamCloudEventRoleUpdatedObjectType1Enum
    )
    {
        switch (Type)
        {
            case "eventStreamCloudEventRoleUpdatedObjectType0Enum":
                onEventStreamCloudEventRoleUpdatedObjectType0Enum(
                    AsEventStreamCloudEventRoleUpdatedObjectType0Enum()
                );
                break;
            case "eventStreamCloudEventRoleUpdatedObjectType1Enum":
                onEventStreamCloudEventRoleUpdatedObjectType1Enum(
                    AsEventStreamCloudEventRoleUpdatedObjectType1Enum()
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
        if (obj is not EventStreamCloudEventRoleUpdatedObjectType other)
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

    public static implicit operator EventStreamCloudEventRoleUpdatedObjectType(
        Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType0Enum value
    ) => new("eventStreamCloudEventRoleUpdatedObjectType0Enum", value);

    public static implicit operator EventStreamCloudEventRoleUpdatedObjectType(
        Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType1Enum value
    ) => new("eventStreamCloudEventRoleUpdatedObjectType1Enum", value);

    [Serializable]
    internal sealed class JsonConverter : JsonConverter<EventStreamCloudEventRoleUpdatedObjectType>
    {
        public override EventStreamCloudEventRoleUpdatedObjectType? Read(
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
                        "eventStreamCloudEventRoleUpdatedObjectType0Enum",
                        typeof(Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType0Enum)
                    ),
                    (
                        "eventStreamCloudEventRoleUpdatedObjectType1Enum",
                        typeof(Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectType1Enum)
                    ),
                };

                foreach (var (key, type) in types)
                {
                    try
                    {
                        var value = document.Deserialize(type, options);
                        if (value != null)
                        {
                            EventStreamCloudEventRoleUpdatedObjectType result = new(key, value);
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
                $"Cannot deserialize JSON token {reader.TokenType} into EventStreamCloudEventRoleUpdatedObjectType"
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            EventStreamCloudEventRoleUpdatedObjectType value,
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

        public override EventStreamCloudEventRoleUpdatedObjectType ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue = reader.GetString()!;
            EventStreamCloudEventRoleUpdatedObjectType result = new("string", stringValue);
            return result;
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EventStreamCloudEventRoleUpdatedObjectType value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value?.ToString() ?? "null");
        }
    }
}
