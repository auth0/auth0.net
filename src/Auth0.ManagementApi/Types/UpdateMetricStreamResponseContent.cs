// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(UpdateMetricStreamResponseContent.JsonConverter))]
[Serializable]
public class UpdateMetricStreamResponseContent
{
    private UpdateMetricStreamResponseContent(string type, object? value)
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
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.DatadogMetricStream"/> value.
    /// </summary>
    public static UpdateMetricStreamResponseContent FromDatadogMetricStream(
        Auth0.ManagementApi.DatadogMetricStream value
    ) => new("datadogMetricStream", value);

    /// <summary>
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.OtlpMetricStream"/> value.
    /// </summary>
    public static UpdateMetricStreamResponseContent FromOtlpMetricStream(
        Auth0.ManagementApi.OtlpMetricStream value
    ) => new("otlpMetricStream", value);

    /// <summary>
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.CloudWatchMetricStream"/> value.
    /// </summary>
    public static UpdateMetricStreamResponseContent FromCloudWatchMetricStream(
        Auth0.ManagementApi.CloudWatchMetricStream value
    ) => new("cloudWatchMetricStream", value);

    /// <summary>
    /// Returns true if <see cref="Type"/> is "datadogMetricStream"
    /// </summary>
    public bool IsDatadogMetricStream() => Type == "datadogMetricStream";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "otlpMetricStream"
    /// </summary>
    public bool IsOtlpMetricStream() => Type == "otlpMetricStream";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "cloudWatchMetricStream"
    /// </summary>
    public bool IsCloudWatchMetricStream() => Type == "cloudWatchMetricStream";

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.DatadogMetricStream"/> if <see cref="Type"/> is 'datadogMetricStream', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'datadogMetricStream'.</exception>
    public Auth0.ManagementApi.DatadogMetricStream AsDatadogMetricStream() =>
        IsDatadogMetricStream()
            ? (Auth0.ManagementApi.DatadogMetricStream)Value!
            : throw new ManagementException("Union type is not 'datadogMetricStream'");

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.OtlpMetricStream"/> if <see cref="Type"/> is 'otlpMetricStream', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'otlpMetricStream'.</exception>
    public Auth0.ManagementApi.OtlpMetricStream AsOtlpMetricStream() =>
        IsOtlpMetricStream()
            ? (Auth0.ManagementApi.OtlpMetricStream)Value!
            : throw new ManagementException("Union type is not 'otlpMetricStream'");

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.CloudWatchMetricStream"/> if <see cref="Type"/> is 'cloudWatchMetricStream', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'cloudWatchMetricStream'.</exception>
    public Auth0.ManagementApi.CloudWatchMetricStream AsCloudWatchMetricStream() =>
        IsCloudWatchMetricStream()
            ? (Auth0.ManagementApi.CloudWatchMetricStream)Value!
            : throw new ManagementException("Union type is not 'cloudWatchMetricStream'");

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.DatadogMetricStream"/> and returns true if successful.
    /// </summary>
    public bool TryGetDatadogMetricStream(out Auth0.ManagementApi.DatadogMetricStream? value)
    {
        if (Type == "datadogMetricStream")
        {
            value = (Auth0.ManagementApi.DatadogMetricStream)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.OtlpMetricStream"/> and returns true if successful.
    /// </summary>
    public bool TryGetOtlpMetricStream(out Auth0.ManagementApi.OtlpMetricStream? value)
    {
        if (Type == "otlpMetricStream")
        {
            value = (Auth0.ManagementApi.OtlpMetricStream)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.CloudWatchMetricStream"/> and returns true if successful.
    /// </summary>
    public bool TryGetCloudWatchMetricStream(out Auth0.ManagementApi.CloudWatchMetricStream? value)
    {
        if (Type == "cloudWatchMetricStream")
        {
            value = (Auth0.ManagementApi.CloudWatchMetricStream)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public T Match<T>(
        Func<Auth0.ManagementApi.DatadogMetricStream, T> onDatadogMetricStream,
        Func<Auth0.ManagementApi.OtlpMetricStream, T> onOtlpMetricStream,
        Func<Auth0.ManagementApi.CloudWatchMetricStream, T> onCloudWatchMetricStream
    )
    {
        return Type switch
        {
            "datadogMetricStream" => onDatadogMetricStream(AsDatadogMetricStream()),
            "otlpMetricStream" => onOtlpMetricStream(AsOtlpMetricStream()),
            "cloudWatchMetricStream" => onCloudWatchMetricStream(AsCloudWatchMetricStream()),
            _ => throw new ManagementException($"Unknown union type: {Type}"),
        };
    }

    public void Visit(
        global::System.Action<Auth0.ManagementApi.DatadogMetricStream> onDatadogMetricStream,
        global::System.Action<Auth0.ManagementApi.OtlpMetricStream> onOtlpMetricStream,
        global::System.Action<Auth0.ManagementApi.CloudWatchMetricStream> onCloudWatchMetricStream
    )
    {
        switch (Type)
        {
            case "datadogMetricStream":
                onDatadogMetricStream(AsDatadogMetricStream());
                break;
            case "otlpMetricStream":
                onOtlpMetricStream(AsOtlpMetricStream());
                break;
            case "cloudWatchMetricStream":
                onCloudWatchMetricStream(AsCloudWatchMetricStream());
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
        if (obj is not UpdateMetricStreamResponseContent other)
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

    public static implicit operator UpdateMetricStreamResponseContent(
        Auth0.ManagementApi.DatadogMetricStream value
    ) => new("datadogMetricStream", value);

    public static implicit operator UpdateMetricStreamResponseContent(
        Auth0.ManagementApi.OtlpMetricStream value
    ) => new("otlpMetricStream", value);

    public static implicit operator UpdateMetricStreamResponseContent(
        Auth0.ManagementApi.CloudWatchMetricStream value
    ) => new("cloudWatchMetricStream", value);

    [Serializable]
    internal sealed class JsonConverter : JsonConverter<UpdateMetricStreamResponseContent>
    {
        public override UpdateMetricStreamResponseContent? Read(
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
                    ("datadogMetricStream", typeof(Auth0.ManagementApi.DatadogMetricStream)),
                    ("otlpMetricStream", typeof(Auth0.ManagementApi.OtlpMetricStream)),
                    ("cloudWatchMetricStream", typeof(Auth0.ManagementApi.CloudWatchMetricStream)),
                };

                foreach (var (key, type) in types)
                {
                    try
                    {
                        var value = document.Deserialize(type, options);
                        if (value != null)
                        {
                            UpdateMetricStreamResponseContent result = new(key, value);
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
                $"Cannot deserialize JSON token {reader.TokenType} into UpdateMetricStreamResponseContent"
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            UpdateMetricStreamResponseContent value,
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

        public override UpdateMetricStreamResponseContent ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue = reader.GetString()!;
            UpdateMetricStreamResponseContent result = new("string", stringValue);
            return result;
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            UpdateMetricStreamResponseContent value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value?.ToString() ?? "null");
        }
    }
}
