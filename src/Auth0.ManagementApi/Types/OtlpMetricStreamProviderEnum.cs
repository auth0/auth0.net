using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(OtlpMetricStreamProviderEnum.OtlpMetricStreamProviderEnumSerializer))]
[Serializable]
public readonly record struct OtlpMetricStreamProviderEnum : IStringEnum
{
    public static readonly OtlpMetricStreamProviderEnum GrafanaCloud = new(Values.GrafanaCloud);

    public static readonly OtlpMetricStreamProviderEnum NewRelic = new(Values.NewRelic);

    public static readonly OtlpMetricStreamProviderEnum Splunk = new(Values.Splunk);

    public static readonly OtlpMetricStreamProviderEnum PrometheusOtlp = new(Values.PrometheusOtlp);

    public static readonly OtlpMetricStreamProviderEnum Custom = new(Values.Custom);

    public OtlpMetricStreamProviderEnum(string value)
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
    public static OtlpMetricStreamProviderEnum FromCustom(string value)
    {
        return new OtlpMetricStreamProviderEnum(value);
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

    public static bool operator ==(OtlpMetricStreamProviderEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(OtlpMetricStreamProviderEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(OtlpMetricStreamProviderEnum value) => value.Value;

    public static explicit operator OtlpMetricStreamProviderEnum(string value) => new(value);

    internal class OtlpMetricStreamProviderEnumSerializer
        : JsonConverter<OtlpMetricStreamProviderEnum>
    {
        public override OtlpMetricStreamProviderEnum Read(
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
            return new OtlpMetricStreamProviderEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            OtlpMetricStreamProviderEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override OtlpMetricStreamProviderEnum ReadAsPropertyName(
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
            return new OtlpMetricStreamProviderEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            OtlpMetricStreamProviderEnum value,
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
        public const string GrafanaCloud = "grafana_cloud";

        public const string NewRelic = "new_relic";

        public const string Splunk = "splunk";

        public const string PrometheusOtlp = "prometheus_otlp";

        public const string Custom = "custom";
    }
}
