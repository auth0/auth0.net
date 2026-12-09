using Auth0.ManagementApi.Core;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[Serializable]
public record UpdateMetricStreamRequestContent
{
    /// <summary>
    /// Name of the metric stream.
    /// </summary>
    [Optional]
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// List of metric types subscribed to in this stream.
    /// </summary>
    [Optional]
    [JsonPropertyName("subscriptions")]
    public IEnumerable<MetricTypes>? Subscriptions { get; set; }

    [Optional]
    [JsonPropertyName("status")]
    public MetricStreamStatusEnum? Status { get; set; }

    [Optional]
    [JsonPropertyName("destination")]
    public MetricStreamDestinationPatch? Destination { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
