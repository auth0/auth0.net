// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

/// <summary>
/// The scope of the role.
/// </summary>
[JsonConverter(typeof(EventStreamCloudEventRoleCreatedObjectType.JsonConverter))]
[Serializable]
public class EventStreamCloudEventRoleCreatedObjectType
{
    private EventStreamCloudEventRoleCreatedObjectType(string type, object? value)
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
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType0Enum"/> value.
    /// </summary>
    public static EventStreamCloudEventRoleCreatedObjectType FromEventStreamCloudEventRoleCreatedObjectType0Enum(
        Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType0Enum value
    ) => new("eventStreamCloudEventRoleCreatedObjectType0Enum", value);

    /// <summary>
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType1Enum"/> value.
    /// </summary>
    public static EventStreamCloudEventRoleCreatedObjectType FromEventStreamCloudEventRoleCreatedObjectType1Enum(
        Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType1Enum value
    ) => new("eventStreamCloudEventRoleCreatedObjectType1Enum", value);

    /// <summary>
    /// Returns true if <see cref="Type"/> is "eventStreamCloudEventRoleCreatedObjectType0Enum"
    /// </summary>
    public bool IsEventStreamCloudEventRoleCreatedObjectType0Enum() =>
        Type == "eventStreamCloudEventRoleCreatedObjectType0Enum";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "eventStreamCloudEventRoleCreatedObjectType1Enum"
    /// </summary>
    public bool IsEventStreamCloudEventRoleCreatedObjectType1Enum() =>
        Type == "eventStreamCloudEventRoleCreatedObjectType1Enum";

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType0Enum"/> if <see cref="Type"/> is 'eventStreamCloudEventRoleCreatedObjectType0Enum', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'eventStreamCloudEventRoleCreatedObjectType0Enum'.</exception>
    public Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType0Enum AsEventStreamCloudEventRoleCreatedObjectType0Enum() =>
        IsEventStreamCloudEventRoleCreatedObjectType0Enum()
            ? (Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType0Enum)Value!
            : throw new ManagementException(
                "Union type is not 'eventStreamCloudEventRoleCreatedObjectType0Enum'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType1Enum"/> if <see cref="Type"/> is 'eventStreamCloudEventRoleCreatedObjectType1Enum', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'eventStreamCloudEventRoleCreatedObjectType1Enum'.</exception>
    public Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType1Enum AsEventStreamCloudEventRoleCreatedObjectType1Enum() =>
        IsEventStreamCloudEventRoleCreatedObjectType1Enum()
            ? (Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType1Enum)Value!
            : throw new ManagementException(
                "Union type is not 'eventStreamCloudEventRoleCreatedObjectType1Enum'"
            );

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType0Enum"/> and returns true if successful.
    /// </summary>
    public bool TryGetEventStreamCloudEventRoleCreatedObjectType0Enum(
        out Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType0Enum? value
    )
    {
        if (Type == "eventStreamCloudEventRoleCreatedObjectType0Enum")
        {
            value = (Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType0Enum)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType1Enum"/> and returns true if successful.
    /// </summary>
    public bool TryGetEventStreamCloudEventRoleCreatedObjectType1Enum(
        out Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType1Enum? value
    )
    {
        if (Type == "eventStreamCloudEventRoleCreatedObjectType1Enum")
        {
            value = (Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType1Enum)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public T Match<T>(
        Func<
            Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType0Enum,
            T
        > onEventStreamCloudEventRoleCreatedObjectType0Enum,
        Func<
            Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType1Enum,
            T
        > onEventStreamCloudEventRoleCreatedObjectType1Enum
    )
    {
        return Type switch
        {
            "eventStreamCloudEventRoleCreatedObjectType0Enum" =>
                onEventStreamCloudEventRoleCreatedObjectType0Enum(
                    AsEventStreamCloudEventRoleCreatedObjectType0Enum()
                ),
            "eventStreamCloudEventRoleCreatedObjectType1Enum" =>
                onEventStreamCloudEventRoleCreatedObjectType1Enum(
                    AsEventStreamCloudEventRoleCreatedObjectType1Enum()
                ),
            _ => throw new ManagementException($"Unknown union type: {Type}"),
        };
    }

    public void Visit(
        global::System.Action<Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType0Enum> onEventStreamCloudEventRoleCreatedObjectType0Enum,
        global::System.Action<Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType1Enum> onEventStreamCloudEventRoleCreatedObjectType1Enum
    )
    {
        switch (Type)
        {
            case "eventStreamCloudEventRoleCreatedObjectType0Enum":
                onEventStreamCloudEventRoleCreatedObjectType0Enum(
                    AsEventStreamCloudEventRoleCreatedObjectType0Enum()
                );
                break;
            case "eventStreamCloudEventRoleCreatedObjectType1Enum":
                onEventStreamCloudEventRoleCreatedObjectType1Enum(
                    AsEventStreamCloudEventRoleCreatedObjectType1Enum()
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
        if (obj is not EventStreamCloudEventRoleCreatedObjectType other)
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

    public static implicit operator EventStreamCloudEventRoleCreatedObjectType(
        Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType0Enum value
    ) => new("eventStreamCloudEventRoleCreatedObjectType0Enum", value);

    public static implicit operator EventStreamCloudEventRoleCreatedObjectType(
        Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType1Enum value
    ) => new("eventStreamCloudEventRoleCreatedObjectType1Enum", value);

    [Serializable]
    internal sealed class JsonConverter : JsonConverter<EventStreamCloudEventRoleCreatedObjectType>
    {
        public override EventStreamCloudEventRoleCreatedObjectType? Read(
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
                        "eventStreamCloudEventRoleCreatedObjectType0Enum",
                        typeof(Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType0Enum)
                    ),
                    (
                        "eventStreamCloudEventRoleCreatedObjectType1Enum",
                        typeof(Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectType1Enum)
                    ),
                };

                foreach (var (key, type) in types)
                {
                    try
                    {
                        var value = document.Deserialize(type, options);
                        if (value != null)
                        {
                            EventStreamCloudEventRoleCreatedObjectType result = new(key, value);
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
                $"Cannot deserialize JSON token {reader.TokenType} into EventStreamCloudEventRoleCreatedObjectType"
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            EventStreamCloudEventRoleCreatedObjectType value,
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

        public override EventStreamCloudEventRoleCreatedObjectType ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue = reader.GetString()!;
            EventStreamCloudEventRoleCreatedObjectType result = new("string", stringValue);
            return result;
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EventStreamCloudEventRoleCreatedObjectType value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value?.ToString() ?? "null");
        }
    }
}
