// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

/// <summary>
/// The scope of the role.
/// </summary>
[JsonConverter(typeof(EventStreamCloudEventRoleUpdatedPreviousObjectType.JsonConverter))]
[Serializable]
public class EventStreamCloudEventRoleUpdatedPreviousObjectType
{
    private EventStreamCloudEventRoleUpdatedPreviousObjectType(string type, object? value)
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
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType0Enum"/> value.
    /// </summary>
    public static EventStreamCloudEventRoleUpdatedPreviousObjectType FromEventStreamCloudEventRoleUpdatedPreviousObjectType0Enum(
        Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType0Enum value
    ) => new("eventStreamCloudEventRoleUpdatedPreviousObjectType0Enum", value);

    /// <summary>
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType1Enum"/> value.
    /// </summary>
    public static EventStreamCloudEventRoleUpdatedPreviousObjectType FromEventStreamCloudEventRoleUpdatedPreviousObjectType1Enum(
        Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType1Enum value
    ) => new("eventStreamCloudEventRoleUpdatedPreviousObjectType1Enum", value);

    /// <summary>
    /// Returns true if <see cref="Type"/> is "eventStreamCloudEventRoleUpdatedPreviousObjectType0Enum"
    /// </summary>
    public bool IsEventStreamCloudEventRoleUpdatedPreviousObjectType0Enum() =>
        Type == "eventStreamCloudEventRoleUpdatedPreviousObjectType0Enum";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "eventStreamCloudEventRoleUpdatedPreviousObjectType1Enum"
    /// </summary>
    public bool IsEventStreamCloudEventRoleUpdatedPreviousObjectType1Enum() =>
        Type == "eventStreamCloudEventRoleUpdatedPreviousObjectType1Enum";

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType0Enum"/> if <see cref="Type"/> is 'eventStreamCloudEventRoleUpdatedPreviousObjectType0Enum', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'eventStreamCloudEventRoleUpdatedPreviousObjectType0Enum'.</exception>
    public Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType0Enum AsEventStreamCloudEventRoleUpdatedPreviousObjectType0Enum() =>
        IsEventStreamCloudEventRoleUpdatedPreviousObjectType0Enum()
            ? (Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType0Enum)Value!
            : throw new ManagementException(
                "Union type is not 'eventStreamCloudEventRoleUpdatedPreviousObjectType0Enum'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType1Enum"/> if <see cref="Type"/> is 'eventStreamCloudEventRoleUpdatedPreviousObjectType1Enum', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'eventStreamCloudEventRoleUpdatedPreviousObjectType1Enum'.</exception>
    public Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType1Enum AsEventStreamCloudEventRoleUpdatedPreviousObjectType1Enum() =>
        IsEventStreamCloudEventRoleUpdatedPreviousObjectType1Enum()
            ? (Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType1Enum)Value!
            : throw new ManagementException(
                "Union type is not 'eventStreamCloudEventRoleUpdatedPreviousObjectType1Enum'"
            );

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType0Enum"/> and returns true if successful.
    /// </summary>
    public bool TryGetEventStreamCloudEventRoleUpdatedPreviousObjectType0Enum(
        out Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType0Enum? value
    )
    {
        if (Type == "eventStreamCloudEventRoleUpdatedPreviousObjectType0Enum")
        {
            value = (Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType0Enum)
                Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType1Enum"/> and returns true if successful.
    /// </summary>
    public bool TryGetEventStreamCloudEventRoleUpdatedPreviousObjectType1Enum(
        out Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType1Enum? value
    )
    {
        if (Type == "eventStreamCloudEventRoleUpdatedPreviousObjectType1Enum")
        {
            value = (Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType1Enum)
                Value!;
            return true;
        }
        value = null;
        return false;
    }

    public T Match<T>(
        Func<
            Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType0Enum,
            T
        > onEventStreamCloudEventRoleUpdatedPreviousObjectType0Enum,
        Func<
            Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType1Enum,
            T
        > onEventStreamCloudEventRoleUpdatedPreviousObjectType1Enum
    )
    {
        return Type switch
        {
            "eventStreamCloudEventRoleUpdatedPreviousObjectType0Enum" =>
                onEventStreamCloudEventRoleUpdatedPreviousObjectType0Enum(
                    AsEventStreamCloudEventRoleUpdatedPreviousObjectType0Enum()
                ),
            "eventStreamCloudEventRoleUpdatedPreviousObjectType1Enum" =>
                onEventStreamCloudEventRoleUpdatedPreviousObjectType1Enum(
                    AsEventStreamCloudEventRoleUpdatedPreviousObjectType1Enum()
                ),
            _ => throw new ManagementException($"Unknown union type: {Type}"),
        };
    }

    public void Visit(
        global::System.Action<Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType0Enum> onEventStreamCloudEventRoleUpdatedPreviousObjectType0Enum,
        global::System.Action<Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType1Enum> onEventStreamCloudEventRoleUpdatedPreviousObjectType1Enum
    )
    {
        switch (Type)
        {
            case "eventStreamCloudEventRoleUpdatedPreviousObjectType0Enum":
                onEventStreamCloudEventRoleUpdatedPreviousObjectType0Enum(
                    AsEventStreamCloudEventRoleUpdatedPreviousObjectType0Enum()
                );
                break;
            case "eventStreamCloudEventRoleUpdatedPreviousObjectType1Enum":
                onEventStreamCloudEventRoleUpdatedPreviousObjectType1Enum(
                    AsEventStreamCloudEventRoleUpdatedPreviousObjectType1Enum()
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
        if (obj is not EventStreamCloudEventRoleUpdatedPreviousObjectType other)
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

    public static implicit operator EventStreamCloudEventRoleUpdatedPreviousObjectType(
        Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType0Enum value
    ) => new("eventStreamCloudEventRoleUpdatedPreviousObjectType0Enum", value);

    public static implicit operator EventStreamCloudEventRoleUpdatedPreviousObjectType(
        Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType1Enum value
    ) => new("eventStreamCloudEventRoleUpdatedPreviousObjectType1Enum", value);

    [Serializable]
    internal sealed class JsonConverter
        : JsonConverter<EventStreamCloudEventRoleUpdatedPreviousObjectType>
    {
        public override EventStreamCloudEventRoleUpdatedPreviousObjectType? Read(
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
                        "eventStreamCloudEventRoleUpdatedPreviousObjectType0Enum",
                        typeof(Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType0Enum)
                    ),
                    (
                        "eventStreamCloudEventRoleUpdatedPreviousObjectType1Enum",
                        typeof(Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedPreviousObjectType1Enum)
                    ),
                };

                foreach (var (key, type) in types)
                {
                    try
                    {
                        var value = document.Deserialize(type, options);
                        if (value != null)
                        {
                            EventStreamCloudEventRoleUpdatedPreviousObjectType result = new(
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
                $"Cannot deserialize JSON token {reader.TokenType} into EventStreamCloudEventRoleUpdatedPreviousObjectType"
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            EventStreamCloudEventRoleUpdatedPreviousObjectType value,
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

        public override EventStreamCloudEventRoleUpdatedPreviousObjectType ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue = reader.GetString()!;
            EventStreamCloudEventRoleUpdatedPreviousObjectType result = new("string", stringValue);
            return result;
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EventStreamCloudEventRoleUpdatedPreviousObjectType value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value?.ToString() ?? "null");
        }
    }
}
