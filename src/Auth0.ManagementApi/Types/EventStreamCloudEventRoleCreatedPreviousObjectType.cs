// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

/// <summary>
/// The scope of the role.
/// </summary>
[JsonConverter(typeof(EventStreamCloudEventRoleCreatedPreviousObjectType.JsonConverter))]
[Serializable]
public class EventStreamCloudEventRoleCreatedPreviousObjectType
{
    private EventStreamCloudEventRoleCreatedPreviousObjectType(string type, object? value)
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
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType0Enum"/> value.
    /// </summary>
    public static EventStreamCloudEventRoleCreatedPreviousObjectType FromEventStreamCloudEventRoleCreatedPreviousObjectType0Enum(
        Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType0Enum value
    ) => new("eventStreamCloudEventRoleCreatedPreviousObjectType0Enum", value);

    /// <summary>
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType1Enum"/> value.
    /// </summary>
    public static EventStreamCloudEventRoleCreatedPreviousObjectType FromEventStreamCloudEventRoleCreatedPreviousObjectType1Enum(
        Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType1Enum value
    ) => new("eventStreamCloudEventRoleCreatedPreviousObjectType1Enum", value);

    /// <summary>
    /// Returns true if <see cref="Type"/> is "eventStreamCloudEventRoleCreatedPreviousObjectType0Enum"
    /// </summary>
    public bool IsEventStreamCloudEventRoleCreatedPreviousObjectType0Enum() =>
        Type == "eventStreamCloudEventRoleCreatedPreviousObjectType0Enum";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "eventStreamCloudEventRoleCreatedPreviousObjectType1Enum"
    /// </summary>
    public bool IsEventStreamCloudEventRoleCreatedPreviousObjectType1Enum() =>
        Type == "eventStreamCloudEventRoleCreatedPreviousObjectType1Enum";

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType0Enum"/> if <see cref="Type"/> is 'eventStreamCloudEventRoleCreatedPreviousObjectType0Enum', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'eventStreamCloudEventRoleCreatedPreviousObjectType0Enum'.</exception>
    public Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType0Enum AsEventStreamCloudEventRoleCreatedPreviousObjectType0Enum() =>
        IsEventStreamCloudEventRoleCreatedPreviousObjectType0Enum()
            ? (Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType0Enum)Value!
            : throw new ManagementException(
                "Union type is not 'eventStreamCloudEventRoleCreatedPreviousObjectType0Enum'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType1Enum"/> if <see cref="Type"/> is 'eventStreamCloudEventRoleCreatedPreviousObjectType1Enum', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'eventStreamCloudEventRoleCreatedPreviousObjectType1Enum'.</exception>
    public Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType1Enum AsEventStreamCloudEventRoleCreatedPreviousObjectType1Enum() =>
        IsEventStreamCloudEventRoleCreatedPreviousObjectType1Enum()
            ? (Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType1Enum)Value!
            : throw new ManagementException(
                "Union type is not 'eventStreamCloudEventRoleCreatedPreviousObjectType1Enum'"
            );

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType0Enum"/> and returns true if successful.
    /// </summary>
    public bool TryGetEventStreamCloudEventRoleCreatedPreviousObjectType0Enum(
        out Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType0Enum? value
    )
    {
        if (Type == "eventStreamCloudEventRoleCreatedPreviousObjectType0Enum")
        {
            value = (Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType0Enum)
                Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType1Enum"/> and returns true if successful.
    /// </summary>
    public bool TryGetEventStreamCloudEventRoleCreatedPreviousObjectType1Enum(
        out Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType1Enum? value
    )
    {
        if (Type == "eventStreamCloudEventRoleCreatedPreviousObjectType1Enum")
        {
            value = (Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType1Enum)
                Value!;
            return true;
        }
        value = null;
        return false;
    }

    public T Match<T>(
        Func<
            Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType0Enum,
            T
        > onEventStreamCloudEventRoleCreatedPreviousObjectType0Enum,
        Func<
            Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType1Enum,
            T
        > onEventStreamCloudEventRoleCreatedPreviousObjectType1Enum
    )
    {
        return Type switch
        {
            "eventStreamCloudEventRoleCreatedPreviousObjectType0Enum" =>
                onEventStreamCloudEventRoleCreatedPreviousObjectType0Enum(
                    AsEventStreamCloudEventRoleCreatedPreviousObjectType0Enum()
                ),
            "eventStreamCloudEventRoleCreatedPreviousObjectType1Enum" =>
                onEventStreamCloudEventRoleCreatedPreviousObjectType1Enum(
                    AsEventStreamCloudEventRoleCreatedPreviousObjectType1Enum()
                ),
            _ => throw new ManagementException($"Unknown union type: {Type}"),
        };
    }

    public void Visit(
        global::System.Action<Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType0Enum> onEventStreamCloudEventRoleCreatedPreviousObjectType0Enum,
        global::System.Action<Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType1Enum> onEventStreamCloudEventRoleCreatedPreviousObjectType1Enum
    )
    {
        switch (Type)
        {
            case "eventStreamCloudEventRoleCreatedPreviousObjectType0Enum":
                onEventStreamCloudEventRoleCreatedPreviousObjectType0Enum(
                    AsEventStreamCloudEventRoleCreatedPreviousObjectType0Enum()
                );
                break;
            case "eventStreamCloudEventRoleCreatedPreviousObjectType1Enum":
                onEventStreamCloudEventRoleCreatedPreviousObjectType1Enum(
                    AsEventStreamCloudEventRoleCreatedPreviousObjectType1Enum()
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
        if (obj is not EventStreamCloudEventRoleCreatedPreviousObjectType other)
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

    public static implicit operator EventStreamCloudEventRoleCreatedPreviousObjectType(
        Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType0Enum value
    ) => new("eventStreamCloudEventRoleCreatedPreviousObjectType0Enum", value);

    public static implicit operator EventStreamCloudEventRoleCreatedPreviousObjectType(
        Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType1Enum value
    ) => new("eventStreamCloudEventRoleCreatedPreviousObjectType1Enum", value);

    [Serializable]
    internal sealed class JsonConverter
        : JsonConverter<EventStreamCloudEventRoleCreatedPreviousObjectType>
    {
        public override EventStreamCloudEventRoleCreatedPreviousObjectType? Read(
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
                        "eventStreamCloudEventRoleCreatedPreviousObjectType0Enum",
                        typeof(Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType0Enum)
                    ),
                    (
                        "eventStreamCloudEventRoleCreatedPreviousObjectType1Enum",
                        typeof(Auth0.ManagementApi.EventStreamCloudEventRoleCreatedPreviousObjectType1Enum)
                    ),
                };

                foreach (var (key, type) in types)
                {
                    try
                    {
                        var value = document.Deserialize(type, options);
                        if (value != null)
                        {
                            EventStreamCloudEventRoleCreatedPreviousObjectType result = new(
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
                $"Cannot deserialize JSON token {reader.TokenType} into EventStreamCloudEventRoleCreatedPreviousObjectType"
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            EventStreamCloudEventRoleCreatedPreviousObjectType value,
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

        public override EventStreamCloudEventRoleCreatedPreviousObjectType ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue = reader.GetString()!;
            EventStreamCloudEventRoleCreatedPreviousObjectType result = new("string", stringValue);
            return result;
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EventStreamCloudEventRoleCreatedPreviousObjectType value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value?.ToString() ?? "null");
        }
    }
}
