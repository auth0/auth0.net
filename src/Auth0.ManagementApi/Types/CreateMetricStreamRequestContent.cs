// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(CreateMetricStreamRequestContent.JsonConverter))]
[Serializable]
public class CreateMetricStreamRequestContent
{
    private CreateMetricStreamRequestContent(string type, object? value)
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
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.CreateMetricStreamDatadogRequestContent"/> value.
    /// </summary>
    public static CreateMetricStreamRequestContent FromCreateMetricStreamDatadogRequestContent(
        Auth0.ManagementApi.CreateMetricStreamDatadogRequestContent value
    ) => new("createMetricStreamDatadogRequestContent", value);

    /// <summary>
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.CreateMetricStreamOtlpRequestContent"/> value.
    /// </summary>
    public static CreateMetricStreamRequestContent FromCreateMetricStreamOtlpRequestContent(
        Auth0.ManagementApi.CreateMetricStreamOtlpRequestContent value
    ) => new("createMetricStreamOtlpRequestContent", value);

    /// <summary>
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.CreateMetricStreamCloudWatchRequestContent"/> value.
    /// </summary>
    public static CreateMetricStreamRequestContent FromCreateMetricStreamCloudWatchRequestContent(
        Auth0.ManagementApi.CreateMetricStreamCloudWatchRequestContent value
    ) => new("createMetricStreamCloudWatchRequestContent", value);

    /// <summary>
    /// Returns true if <see cref="Type"/> is "createMetricStreamDatadogRequestContent"
    /// </summary>
    public bool IsCreateMetricStreamDatadogRequestContent() =>
        Type == "createMetricStreamDatadogRequestContent";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "createMetricStreamOtlpRequestContent"
    /// </summary>
    public bool IsCreateMetricStreamOtlpRequestContent() =>
        Type == "createMetricStreamOtlpRequestContent";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "createMetricStreamCloudWatchRequestContent"
    /// </summary>
    public bool IsCreateMetricStreamCloudWatchRequestContent() =>
        Type == "createMetricStreamCloudWatchRequestContent";

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.CreateMetricStreamDatadogRequestContent"/> if <see cref="Type"/> is 'createMetricStreamDatadogRequestContent', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'createMetricStreamDatadogRequestContent'.</exception>
    public Auth0.ManagementApi.CreateMetricStreamDatadogRequestContent AsCreateMetricStreamDatadogRequestContent() =>
        IsCreateMetricStreamDatadogRequestContent()
            ? (Auth0.ManagementApi.CreateMetricStreamDatadogRequestContent)Value!
            : throw new ManagementException(
                "Union type is not 'createMetricStreamDatadogRequestContent'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.CreateMetricStreamOtlpRequestContent"/> if <see cref="Type"/> is 'createMetricStreamOtlpRequestContent', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'createMetricStreamOtlpRequestContent'.</exception>
    public Auth0.ManagementApi.CreateMetricStreamOtlpRequestContent AsCreateMetricStreamOtlpRequestContent() =>
        IsCreateMetricStreamOtlpRequestContent()
            ? (Auth0.ManagementApi.CreateMetricStreamOtlpRequestContent)Value!
            : throw new ManagementException(
                "Union type is not 'createMetricStreamOtlpRequestContent'"
            );

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.CreateMetricStreamCloudWatchRequestContent"/> if <see cref="Type"/> is 'createMetricStreamCloudWatchRequestContent', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'createMetricStreamCloudWatchRequestContent'.</exception>
    public Auth0.ManagementApi.CreateMetricStreamCloudWatchRequestContent AsCreateMetricStreamCloudWatchRequestContent() =>
        IsCreateMetricStreamCloudWatchRequestContent()
            ? (Auth0.ManagementApi.CreateMetricStreamCloudWatchRequestContent)Value!
            : throw new ManagementException(
                "Union type is not 'createMetricStreamCloudWatchRequestContent'"
            );

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.CreateMetricStreamDatadogRequestContent"/> and returns true if successful.
    /// </summary>
    public bool TryGetCreateMetricStreamDatadogRequestContent(
        out Auth0.ManagementApi.CreateMetricStreamDatadogRequestContent? value
    )
    {
        if (Type == "createMetricStreamDatadogRequestContent")
        {
            value = (Auth0.ManagementApi.CreateMetricStreamDatadogRequestContent)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.CreateMetricStreamOtlpRequestContent"/> and returns true if successful.
    /// </summary>
    public bool TryGetCreateMetricStreamOtlpRequestContent(
        out Auth0.ManagementApi.CreateMetricStreamOtlpRequestContent? value
    )
    {
        if (Type == "createMetricStreamOtlpRequestContent")
        {
            value = (Auth0.ManagementApi.CreateMetricStreamOtlpRequestContent)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.CreateMetricStreamCloudWatchRequestContent"/> and returns true if successful.
    /// </summary>
    public bool TryGetCreateMetricStreamCloudWatchRequestContent(
        out Auth0.ManagementApi.CreateMetricStreamCloudWatchRequestContent? value
    )
    {
        if (Type == "createMetricStreamCloudWatchRequestContent")
        {
            value = (Auth0.ManagementApi.CreateMetricStreamCloudWatchRequestContent)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public T Match<T>(
        Func<
            Auth0.ManagementApi.CreateMetricStreamDatadogRequestContent,
            T
        > onCreateMetricStreamDatadogRequestContent,
        Func<
            Auth0.ManagementApi.CreateMetricStreamOtlpRequestContent,
            T
        > onCreateMetricStreamOtlpRequestContent,
        Func<
            Auth0.ManagementApi.CreateMetricStreamCloudWatchRequestContent,
            T
        > onCreateMetricStreamCloudWatchRequestContent
    )
    {
        return Type switch
        {
            "createMetricStreamDatadogRequestContent" => onCreateMetricStreamDatadogRequestContent(
                AsCreateMetricStreamDatadogRequestContent()
            ),
            "createMetricStreamOtlpRequestContent" => onCreateMetricStreamOtlpRequestContent(
                AsCreateMetricStreamOtlpRequestContent()
            ),
            "createMetricStreamCloudWatchRequestContent" =>
                onCreateMetricStreamCloudWatchRequestContent(
                    AsCreateMetricStreamCloudWatchRequestContent()
                ),
            _ => throw new ManagementException($"Unknown union type: {Type}"),
        };
    }

    public void Visit(
        global::System.Action<Auth0.ManagementApi.CreateMetricStreamDatadogRequestContent> onCreateMetricStreamDatadogRequestContent,
        global::System.Action<Auth0.ManagementApi.CreateMetricStreamOtlpRequestContent> onCreateMetricStreamOtlpRequestContent,
        global::System.Action<Auth0.ManagementApi.CreateMetricStreamCloudWatchRequestContent> onCreateMetricStreamCloudWatchRequestContent
    )
    {
        switch (Type)
        {
            case "createMetricStreamDatadogRequestContent":
                onCreateMetricStreamDatadogRequestContent(
                    AsCreateMetricStreamDatadogRequestContent()
                );
                break;
            case "createMetricStreamOtlpRequestContent":
                onCreateMetricStreamOtlpRequestContent(AsCreateMetricStreamOtlpRequestContent());
                break;
            case "createMetricStreamCloudWatchRequestContent":
                onCreateMetricStreamCloudWatchRequestContent(
                    AsCreateMetricStreamCloudWatchRequestContent()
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
        if (obj is not CreateMetricStreamRequestContent other)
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

    public static implicit operator CreateMetricStreamRequestContent(
        Auth0.ManagementApi.CreateMetricStreamDatadogRequestContent value
    ) => new("createMetricStreamDatadogRequestContent", value);

    public static implicit operator CreateMetricStreamRequestContent(
        Auth0.ManagementApi.CreateMetricStreamOtlpRequestContent value
    ) => new("createMetricStreamOtlpRequestContent", value);

    public static implicit operator CreateMetricStreamRequestContent(
        Auth0.ManagementApi.CreateMetricStreamCloudWatchRequestContent value
    ) => new("createMetricStreamCloudWatchRequestContent", value);

    [Serializable]
    internal sealed class JsonConverter : JsonConverter<CreateMetricStreamRequestContent>
    {
        public override CreateMetricStreamRequestContent? Read(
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
                        "createMetricStreamDatadogRequestContent",
                        typeof(Auth0.ManagementApi.CreateMetricStreamDatadogRequestContent)
                    ),
                    (
                        "createMetricStreamOtlpRequestContent",
                        typeof(Auth0.ManagementApi.CreateMetricStreamOtlpRequestContent)
                    ),
                    (
                        "createMetricStreamCloudWatchRequestContent",
                        typeof(Auth0.ManagementApi.CreateMetricStreamCloudWatchRequestContent)
                    ),
                };

                foreach (var (key, type) in types)
                {
                    try
                    {
                        var value = document.Deserialize(type, options);
                        if (value != null)
                        {
                            CreateMetricStreamRequestContent result = new(key, value);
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
                $"Cannot deserialize JSON token {reader.TokenType} into CreateMetricStreamRequestContent"
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            CreateMetricStreamRequestContent value,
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
                obj => JsonSerializer.Serialize(writer, obj, options),
                obj => JsonSerializer.Serialize(writer, obj, options)
            );
        }

        public override CreateMetricStreamRequestContent ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue = reader.GetString()!;
            CreateMetricStreamRequestContent result = new("string", stringValue);
            return result;
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            CreateMetricStreamRequestContent value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value?.ToString() ?? "null");
        }
    }
}
