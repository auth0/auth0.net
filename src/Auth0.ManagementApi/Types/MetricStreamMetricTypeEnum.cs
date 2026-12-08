using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(MetricStreamMetricTypeEnum.MetricStreamMetricTypeEnumSerializer))]
[Serializable]
public readonly record struct MetricStreamMetricTypeEnum : IStringEnum
{
    public static readonly MetricStreamMetricTypeEnum Auth0ApiRequestCount = new(
        Values.Auth0ApiRequestCount
    );

    public static readonly MetricStreamMetricTypeEnum MetricsBridgeApiRequest = new(
        Values.MetricsBridgeApiRequest
    );

    public MetricStreamMetricTypeEnum(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static MetricStreamMetricTypeEnum FromCustom(string value)
    {
        return new MetricStreamMetricTypeEnum(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(MetricStreamMetricTypeEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(MetricStreamMetricTypeEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(MetricStreamMetricTypeEnum value) => value.Value;

    public static explicit operator MetricStreamMetricTypeEnum(string value) => new(value);

    internal class MetricStreamMetricTypeEnumSerializer : JsonConverter<MetricStreamMetricTypeEnum>
    {
        public override MetricStreamMetricTypeEnum Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new MetricStreamMetricTypeEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            MetricStreamMetricTypeEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override MetricStreamMetricTypeEnum ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new MetricStreamMetricTypeEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            MetricStreamMetricTypeEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string Auth0ApiRequestCount = "auth0.api_request.count";

        public const string MetricsBridgeApiRequest = "metrics_bridge.api_request";
    }
}
