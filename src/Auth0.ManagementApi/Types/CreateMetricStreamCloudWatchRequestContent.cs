using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[Serializable]
public record CreateMetricStreamCloudWatchRequestContent : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Name of the metric stream.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// List of metric types subscribed to in this stream.
    /// </summary>
    [JsonPropertyName("subscriptions")]
    public IEnumerable<MetricTypes> Subscriptions { get; set; } = new List<MetricTypes>();

    [Optional]
    [JsonPropertyName("status")]
    public MetricStreamStatusEnum? Status { get; set; }

    [JsonPropertyName("destination")]
    public required CloudWatchMetricStreamDestination Destination { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
