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
[JsonConverter(typeof(EventStreamCloudEventRoleCreatedObjectOwnerId.JsonConverter))]
[Serializable]
public class EventStreamCloudEventRoleCreatedObjectOwnerId
{
    private EventStreamCloudEventRoleCreatedObjectOwnerId(string type, object? value)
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
    public static EventStreamCloudEventRoleCreatedObjectOwnerId FromString(string value) =>
        new("string", value);

    /// <summary>
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectOwnerId1Enum"/> value.
    /// </summary>
    public static EventStreamCloudEventRoleCreatedObjectOwnerId FromEventStreamCloudEventRoleCreatedObjectOwnerId1Enum(
        Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectOwnerId1Enum value
    ) => new("eventStreamCloudEventRoleCreatedObjectOwnerId1Enum", value);

    /// <summary>
    /// Returns true if <see cref="Type"/> is "string"
    /// </summary>
    public bool IsString() => Type == "string";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "eventStreamCloudEventRoleCreatedObjectOwnerId1Enum"
    /// </summary>
    public bool IsEventStreamCloudEventRoleCreatedObjectOwnerId1Enum() =>
        Type == "eventStreamCloudEventRoleCreatedObjectOwnerId1Enum";

    /// <summary>
    /// Returns the value as a <see cref="string"/> if <see cref="Type"/> is 'string', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'string'.</exception>
    public string AsString() =>
        IsString() ? (string)Value! : throw new ManagementException("Union type is not 'string'");

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectOwnerId1Enum"/> if <see cref="Type"/> is 'eventStreamCloudEventRoleCreatedObjectOwnerId1Enum', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'eventStreamCloudEventRoleCreatedObjectOwnerId1Enum'.</exception>
    public Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectOwnerId1Enum AsEventStreamCloudEventRoleCreatedObjectOwnerId1Enum() =>
        IsEventStreamCloudEventRoleCreatedObjectOwnerId1Enum()
            ? (Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectOwnerId1Enum)Value!
            : throw new ManagementException(
                "Union type is not 'eventStreamCloudEventRoleCreatedObjectOwnerId1Enum'"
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
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectOwnerId1Enum"/> and returns true if successful.
    /// </summary>
    public bool TryGetEventStreamCloudEventRoleCreatedObjectOwnerId1Enum(
        out Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectOwnerId1Enum? value
    )
    {
        if (Type == "eventStreamCloudEventRoleCreatedObjectOwnerId1Enum")
        {
            value = (Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectOwnerId1Enum)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public T Match<T>(
        Func<string, T> onString,
        Func<
            Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectOwnerId1Enum,
            T
        > onEventStreamCloudEventRoleCreatedObjectOwnerId1Enum
    )
    {
        return Type switch
        {
            "string" => onString(AsString()),
            "eventStreamCloudEventRoleCreatedObjectOwnerId1Enum" =>
                onEventStreamCloudEventRoleCreatedObjectOwnerId1Enum(
                    AsEventStreamCloudEventRoleCreatedObjectOwnerId1Enum()
                ),
            _ => throw new ManagementException($"Unknown union type: {Type}"),
        };
    }

    public void Visit(
        global::System.Action<string> onString,
        global::System.Action<Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectOwnerId1Enum> onEventStreamCloudEventRoleCreatedObjectOwnerId1Enum
    )
    {
        switch (Type)
        {
            case "string":
                onString(AsString());
                break;
            case "eventStreamCloudEventRoleCreatedObjectOwnerId1Enum":
                onEventStreamCloudEventRoleCreatedObjectOwnerId1Enum(
                    AsEventStreamCloudEventRoleCreatedObjectOwnerId1Enum()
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
        if (obj is not EventStreamCloudEventRoleCreatedObjectOwnerId other)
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

    public static implicit operator EventStreamCloudEventRoleCreatedObjectOwnerId(string value) =>
        new("string", value);

    public static implicit operator EventStreamCloudEventRoleCreatedObjectOwnerId(
        Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectOwnerId1Enum value
    ) => new("eventStreamCloudEventRoleCreatedObjectOwnerId1Enum", value);

    [Serializable]
    internal sealed class JsonConverter
        : JsonConverter<EventStreamCloudEventRoleCreatedObjectOwnerId>
    {
        public override EventStreamCloudEventRoleCreatedObjectOwnerId? Read(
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

                EventStreamCloudEventRoleCreatedObjectOwnerId stringResult = new(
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
                        "eventStreamCloudEventRoleCreatedObjectOwnerId1Enum",
                        typeof(Auth0.ManagementApi.EventStreamCloudEventRoleCreatedObjectOwnerId1Enum)
                    ),
                };

                foreach (var (key, type) in types)
                {
                    try
                    {
                        var value = document.Deserialize(type, options);
                        if (value != null)
                        {
                            EventStreamCloudEventRoleCreatedObjectOwnerId result = new(key, value);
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
                $"Cannot deserialize JSON token {reader.TokenType} into EventStreamCloudEventRoleCreatedObjectOwnerId"
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            EventStreamCloudEventRoleCreatedObjectOwnerId value,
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

        public override EventStreamCloudEventRoleCreatedObjectOwnerId ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue = reader.GetString()!;
            EventStreamCloudEventRoleCreatedObjectOwnerId result = new("string", stringValue);
            return result;
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            EventStreamCloudEventRoleCreatedObjectOwnerId value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value?.ToString() ?? "null");
        }
    }
}
