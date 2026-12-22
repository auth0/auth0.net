// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

/// <summary>
/// The scope of the role.
/// </summary>
[JsonConverter(
    typeof(EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType.JsonConverter)
)]
[Serializable]
public class EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType
{
    private EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType(
        string type,
        object? value
    )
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
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum"/> value.
    /// </summary>
    public static EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType FromEventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum(
        Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum value
    ) => new("eventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum", value);

    /// <summary>
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum"/> value.
    /// </summary>
    public static EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType FromEventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum(
        Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum value
    ) => new("eventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum", value);

    /// <summary>
    /// Returns true if <see cref="Type"/> is "eventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum"
    /// </summary>
    public bool IsEventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum() =>
        Type == "eventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "eventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum"
    /// </summary>
    public bool IsEventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum() =>
        Type == "eventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum";

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum"/> if <see cref="Type"/> is 'eventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'eventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum'.</exception>
    public Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum AsEventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum() =>
        IsEventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum()
            ? (Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum)
                Value!
            : throw new ManagementException(
                "Union type is not 'eventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum"/> if <see cref="Type"/> is 'eventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'eventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum'.</exception>
    public Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum AsEventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum() =>
        IsEventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum()
            ? (Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum)
                Value!
            : throw new ManagementException(
                "Union type is not 'eventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum'"
            );

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum"/> and returns true if successful.
    /// </summary>
    public bool TryGetEventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum(
        out Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum? value
    )
    {
        if (Type == "eventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum")
        {
            value =
                (Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum)
                    Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum"/> and returns true if successful.
    /// </summary>
    public bool TryGetEventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum(
        out Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum? value
    )
    {
        if (Type == "eventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum")
        {
            value =
                (Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum)
                    Value!;
            return true;
        }
        value = null;
        return false;
    }

    public T Match<T>(
        Func<
            Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum,
            T
        > onEventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum,
        Func<
            Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum,
            T
        > onEventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum
    )
    {
        return Type switch
        {
            "eventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum" =>
                onEventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum(
                    AsEventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum()
                ),
            "eventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum" =>
                onEventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum(
                    AsEventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum()
                ),
            _ => throw new ManagementException($"Unknown union type: {Type}"),
        };
    }

    public void Visit(
        global::System.Action<Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum> onEventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum,
        global::System.Action<Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum> onEventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum
    )
    {
        switch (Type)
        {
            case "eventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum":
                onEventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum(
                    AsEventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum()
                );
                break;
            case "eventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum":
                onEventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum(
                    AsEventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum()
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
        if (obj is not EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType other)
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

    public static implicit operator EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType(
        Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum value
    ) => new("eventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum", value);

    public static implicit operator EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType(
        Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum value
    ) => new("eventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum", value);

    [Serializable]
    internal sealed class JsonConverter
        : JsonConverter<EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType>
    {
        public override EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType? Read(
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
                        "eventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum",
                        typeof(Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType0Enum)
                    ),
                    (
                        "eventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum",
                        typeof(Auth0.ManagementApi.EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType1Enum)
                    ),
                };

                foreach (var (key, type) in types)
                {
                    try
                    {
                        var value = document.Deserialize(type, options);
                        if (value != null)
                        {
                            EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType result =
                                new(key, value);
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
                $"Cannot deserialize JSON token {reader.TokenType} into EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType"
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType value,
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

        public override EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue = reader.GetString()!;
            EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType result = new(
                "string",
                stringValue
            );
            return result;
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EventStreamCloudEventOrgMemberRoleAssignedPreviousObjectRoleType value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value?.ToString() ?? "null");
        }
    }
}
