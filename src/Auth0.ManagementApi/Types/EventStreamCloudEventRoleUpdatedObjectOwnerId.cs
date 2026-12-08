// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

/// <summary>
/// The owner of the role: the organization ID for org-scoped roles, or `auth0` for
/// Auth0-managed system roles. Not present for other tenant-scoped roles.
/// </summary>
[JsonConverter(typeof(EventStreamCloudEventRoleUpdatedObjectOwnerId.JsonConverter))]
[Serializable]
public class EventStreamCloudEventRoleUpdatedObjectOwnerId
{
    private EventStreamCloudEventRoleUpdatedObjectOwnerId(string type, object? value)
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
    /// Factory method to create a union from a <see cref="string"/> value.
    /// </summary>
    public static EventStreamCloudEventRoleUpdatedObjectOwnerId FromString(string value) =>
        new("string", value);

    /// <summary>
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectOwnerId1Enum"/> value.
    /// </summary>
    public static EventStreamCloudEventRoleUpdatedObjectOwnerId FromEventStreamCloudEventRoleUpdatedObjectOwnerId1Enum(
        Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectOwnerId1Enum value
    ) => new("eventStreamCloudEventRoleUpdatedObjectOwnerId1Enum", value);

    /// <summary>
    /// Returns true if <see cref="Type"/> is "string"
    /// </summary>
    public bool IsString() => Type == "string";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "eventStreamCloudEventRoleUpdatedObjectOwnerId1Enum"
    /// </summary>
    public bool IsEventStreamCloudEventRoleUpdatedObjectOwnerId1Enum() =>
        Type == "eventStreamCloudEventRoleUpdatedObjectOwnerId1Enum";

    /// <summary>
    /// Returns the value as a <see cref="string"/> if <see cref="Type"/> is 'string', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'string'.</exception>
    public string AsString() =>
        IsString() ? (string)Value! : throw new ManagementException("Union type is not 'string'");

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectOwnerId1Enum"/> if <see cref="Type"/> is 'eventStreamCloudEventRoleUpdatedObjectOwnerId1Enum', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'eventStreamCloudEventRoleUpdatedObjectOwnerId1Enum'.</exception>
    public Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectOwnerId1Enum AsEventStreamCloudEventRoleUpdatedObjectOwnerId1Enum() =>
        IsEventStreamCloudEventRoleUpdatedObjectOwnerId1Enum()
            ? (Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectOwnerId1Enum)Value!
            : throw new ManagementException(
                "Union type is not 'eventStreamCloudEventRoleUpdatedObjectOwnerId1Enum'"
            );

    /// <summary>
    /// Attempts to cast the value to a <see cref="string"/> and returns true if successful.
    /// </summary>
    public bool TryGetString(out string? value)
    {
        if (Type == "string")
        {
            value = (string)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectOwnerId1Enum"/> and returns true if successful.
    /// </summary>
    public bool TryGetEventStreamCloudEventRoleUpdatedObjectOwnerId1Enum(
        out Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectOwnerId1Enum? value
    )
    {
        if (Type == "eventStreamCloudEventRoleUpdatedObjectOwnerId1Enum")
        {
            value = (Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectOwnerId1Enum)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public T Match<T>(
        Func<string, T> onString,
        Func<
            Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectOwnerId1Enum,
            T
        > onEventStreamCloudEventRoleUpdatedObjectOwnerId1Enum
    )
    {
        return Type switch
        {
            "string" => onString(AsString()),
            "eventStreamCloudEventRoleUpdatedObjectOwnerId1Enum" =>
                onEventStreamCloudEventRoleUpdatedObjectOwnerId1Enum(
                    AsEventStreamCloudEventRoleUpdatedObjectOwnerId1Enum()
                ),
            _ => throw new ManagementException($"Unknown union type: {Type}"),
        };
    }

    public void Visit(
        global::System.Action<string> onString,
        global::System.Action<Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectOwnerId1Enum> onEventStreamCloudEventRoleUpdatedObjectOwnerId1Enum
    )
    {
        switch (Type)
        {
            case "string":
                onString(AsString());
                break;
            case "eventStreamCloudEventRoleUpdatedObjectOwnerId1Enum":
                onEventStreamCloudEventRoleUpdatedObjectOwnerId1Enum(
                    AsEventStreamCloudEventRoleUpdatedObjectOwnerId1Enum()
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
        if (obj is not EventStreamCloudEventRoleUpdatedObjectOwnerId other)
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

    public static implicit operator EventStreamCloudEventRoleUpdatedObjectOwnerId(string value) =>
        new("string", value);

    public static implicit operator EventStreamCloudEventRoleUpdatedObjectOwnerId(
        Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectOwnerId1Enum value
    ) => new("eventStreamCloudEventRoleUpdatedObjectOwnerId1Enum", value);

    [Serializable]
    internal sealed class JsonConverter
        : JsonConverter<EventStreamCloudEventRoleUpdatedObjectOwnerId>
    {
        public override EventStreamCloudEventRoleUpdatedObjectOwnerId? Read(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            if (reader.TokenType == JsonTokenType.String)
            {
                var stringValue = reader.GetString()!;

                EventStreamCloudEventRoleUpdatedObjectOwnerId stringResult = new(
                    "string",
                    stringValue
                );
                return stringResult;
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                var document = JsonDocument.ParseValue(ref reader);

                var types = new (string Key, System.Type Type)[]
                {
                    (
                        "eventStreamCloudEventRoleUpdatedObjectOwnerId1Enum",
                        typeof(Auth0.ManagementApi.EventStreamCloudEventRoleUpdatedObjectOwnerId1Enum)
                    ),
                };

                foreach (var (key, type) in types)
                {
                    try
                    {
                        var value = document.Deserialize(type, options);
                        if (value != null)
                        {
                            EventStreamCloudEventRoleUpdatedObjectOwnerId result = new(key, value);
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
                $"Cannot deserialize JSON token {reader.TokenType} into EventStreamCloudEventRoleUpdatedObjectOwnerId"
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            EventStreamCloudEventRoleUpdatedObjectOwnerId value,
            JsonSerializerOptions options
        )
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }

            value.Visit(
                str => writer.WriteStringValue(str),
                obj => JsonSerializer.Serialize(writer, obj, options)
            );
        }

        public override EventStreamCloudEventRoleUpdatedObjectOwnerId ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue = reader.GetString()!;
            EventStreamCloudEventRoleUpdatedObjectOwnerId result = new("string", stringValue);
            return result;
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EventStreamCloudEventRoleUpdatedObjectOwnerId value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value?.ToString() ?? "null");
        }
    }
}
