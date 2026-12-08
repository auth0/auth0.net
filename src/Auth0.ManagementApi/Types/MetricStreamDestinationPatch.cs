// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(MetricStreamDestinationPatch.JsonConverter))]
[Serializable]
public class MetricStreamDestinationPatch
{
    private MetricStreamDestinationPatch(string type, object? value)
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
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.DatadogMetricStreamDestination"/> value.
    /// </summary>
    public static MetricStreamDestinationPatch FromDatadogMetricStreamDestination(
        Auth0.ManagementApi.DatadogMetricStreamDestination value
    ) => new("datadogMetricStreamDestination", value);

    /// <summary>
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.OtlpMetricStreamDestination"/> value.
    /// </summary>
    public static MetricStreamDestinationPatch FromOtlpMetricStreamDestination(
        Auth0.ManagementApi.OtlpMetricStreamDestination value
    ) => new("otlpMetricStreamDestination", value);

    /// <summary>
    /// Factory method to create a union from a <see cref="Auth0.ManagementApi.CloudWatchMetricStreamDestination"/> value.
    /// </summary>
    public static MetricStreamDestinationPatch FromCloudWatchMetricStreamDestination(
        Auth0.ManagementApi.CloudWatchMetricStreamDestination value
    ) => new("cloudWatchMetricStreamDestination", value);

    /// <summary>
    /// Returns true if <see cref="Type"/> is "datadogMetricStreamDestination"
    /// </summary>
    public bool IsDatadogMetricStreamDestination() => Type == "datadogMetricStreamDestination";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "otlpMetricStreamDestination"
    /// </summary>
    public bool IsOtlpMetricStreamDestination() => Type == "otlpMetricStreamDestination";

    /// <summary>
    /// Returns true if <see cref="Type"/> is "cloudWatchMetricStreamDestination"
    /// </summary>
    public bool IsCloudWatchMetricStreamDestination() =>
        Type == "cloudWatchMetricStreamDestination";

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.DatadogMetricStreamDestination"/> if <see cref="Type"/> is 'datadogMetricStreamDestination', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'datadogMetricStreamDestination'.</exception>
    public Auth0.ManagementApi.DatadogMetricStreamDestination AsDatadogMetricStreamDestination() =>
        IsDatadogMetricStreamDestination()
            ? (Auth0.ManagementApi.DatadogMetricStreamDestination)Value!
            : throw new ManagementException("Union type is not 'datadogMetricStreamDestination'");

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.OtlpMetricStreamDestination"/> if <see cref="Type"/> is 'otlpMetricStreamDestination', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'otlpMetricStreamDestination'.</exception>
    public Auth0.ManagementApi.OtlpMetricStreamDestination AsOtlpMetricStreamDestination() =>
        IsOtlpMetricStreamDestination()
            ? (Auth0.ManagementApi.OtlpMetricStreamDestination)Value!
            : throw new ManagementException("Union type is not 'otlpMetricStreamDestination'");

    /// <summary>
    /// Returns the value as a <see cref="Auth0.ManagementApi.CloudWatchMetricStreamDestination"/> if <see cref="Type"/> is 'cloudWatchMetricStreamDestination', otherwise throws an exception.
    /// </summary>
    /// <exception cref="ManagementException">Thrown when <see cref="Type"/> is not 'cloudWatchMetricStreamDestination'.</exception>
    public Auth0.ManagementApi.CloudWatchMetricStreamDestination AsCloudWatchMetricStreamDestination() =>
        IsCloudWatchMetricStreamDestination()
            ? (Auth0.ManagementApi.CloudWatchMetricStreamDestination)Value!
            : throw new ManagementException(
                "Union type is not 'cloudWatchMetricStreamDestination'"
            );

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.DatadogMetricStreamDestination"/> and returns true if successful.
    /// </summary>
    public bool TryGetDatadogMetricStreamDestination(
        out Auth0.ManagementApi.DatadogMetricStreamDestination? value
    )
    {
        if (Type == "datadogMetricStreamDestination")
        {
            value = (Auth0.ManagementApi.DatadogMetricStreamDestination)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.OtlpMetricStreamDestination"/> and returns true if successful.
    /// </summary>
    public bool TryGetOtlpMetricStreamDestination(
        out Auth0.ManagementApi.OtlpMetricStreamDestination? value
    )
    {
        if (Type == "otlpMetricStreamDestination")
        {
            value = (Auth0.ManagementApi.OtlpMetricStreamDestination)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="Auth0.ManagementApi.CloudWatchMetricStreamDestination"/> and returns true if successful.
    /// </summary>
    public bool TryGetCloudWatchMetricStreamDestination(
        out Auth0.ManagementApi.CloudWatchMetricStreamDestination? value
    )
    {
        if (Type == "cloudWatchMetricStreamDestination")
        {
            value = (Auth0.ManagementApi.CloudWatchMetricStreamDestination)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public T Match<T>(
        Func<
            Auth0.ManagementApi.DatadogMetricStreamDestination,
            T
        > onDatadogMetricStreamDestination,
        Func<Auth0.ManagementApi.OtlpMetricStreamDestination, T> onOtlpMetricStreamDestination,
        Func<
            Auth0.ManagementApi.CloudWatchMetricStreamDestination,
            T
        > onCloudWatchMetricStreamDestination
    )
    {
        return Type switch
        {
            "datadogMetricStreamDestination" => onDatadogMetricStreamDestination(
                AsDatadogMetricStreamDestination()
            ),
            "otlpMetricStreamDestination" => onOtlpMetricStreamDestination(
                AsOtlpMetricStreamDestination()
            ),
            "cloudWatchMetricStreamDestination" => onCloudWatchMetricStreamDestination(
                AsCloudWatchMetricStreamDestination()
            ),
            _ => throw new ManagementException($"Unknown union type: {Type}"),
        };
    }

    public void Visit(
        global::System.Action<Auth0.ManagementApi.DatadogMetricStreamDestination> onDatadogMetricStreamDestination,
        global::System.Action<Auth0.ManagementApi.OtlpMetricStreamDestination> onOtlpMetricStreamDestination,
        global::System.Action<Auth0.ManagementApi.CloudWatchMetricStreamDestination> onCloudWatchMetricStreamDestination
    )
    {
        switch (Type)
        {
            case "datadogMetricStreamDestination":
                onDatadogMetricStreamDestination(AsDatadogMetricStreamDestination());
                break;
            case "otlpMetricStreamDestination":
                onOtlpMetricStreamDestination(AsOtlpMetricStreamDestination());
                break;
            case "cloudWatchMetricStreamDestination":
                onCloudWatchMetricStreamDestination(AsCloudWatchMetricStreamDestination());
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
        if (obj is not MetricStreamDestinationPatch other)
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

    public static implicit operator MetricStreamDestinationPatch(
        Auth0.ManagementApi.DatadogMetricStreamDestination value
    ) => new("datadogMetricStreamDestination", value);

    public static implicit operator MetricStreamDestinationPatch(
        Auth0.ManagementApi.OtlpMetricStreamDestination value
    ) => new("otlpMetricStreamDestination", value);

    public static implicit operator MetricStreamDestinationPatch(
        Auth0.ManagementApi.CloudWatchMetricStreamDestination value
    ) => new("cloudWatchMetricStreamDestination", value);

    [Serializable]
    internal sealed class JsonConverter : JsonConverter<MetricStreamDestinationPatch>
    {
        public override MetricStreamDestinationPatch? Read(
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
                        "datadogMetricStreamDestination",
                        typeof(Auth0.ManagementApi.DatadogMetricStreamDestination)
                    ),
                    (
                        "otlpMetricStreamDestination",
                        typeof(Auth0.ManagementApi.OtlpMetricStreamDestination)
                    ),
                    (
                        "cloudWatchMetricStreamDestination",
                        typeof(Auth0.ManagementApi.CloudWatchMetricStreamDestination)
                    ),
                };

                foreach (var (key, type) in types)
                {
                    try
                    {
                        var value = document.Deserialize(type, options);
                        if (value != null)
                        {
                            MetricStreamDestinationPatch result = new(key, value);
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
                $"Cannot deserialize JSON token {reader.TokenType} into MetricStreamDestinationPatch"
            );
        }

        public override void Write(
            Utf8JsonWriter writer,
            MetricStreamDestinationPatch value,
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

        public override MetricStreamDestinationPatch ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue = reader.GetString()!;
            MetricStreamDestinationPatch result = new("string", stringValue);
            return result;
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            MetricStreamDestinationPatch value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value?.ToString() ?? "null");
        }
    }
}
