using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

/// <summary>
/// Configuration specific to an AWS CloudWatch destination.
/// </summary>
[Serializable]
public record CloudWatchMetricStreamConfiguration : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// AWS commercial region for the CloudWatch endpoint (e.g., "us-east-1"). GovCloud, China and ISO regions are not supported.
    /// </summary>
    [JsonPropertyName("region")]
    public required string Region { get; set; }

    /// <summary>
    /// CloudWatch API key (bearer token) for an IAM user with cloudwatch:PutMetricData and cloudwatch:CallWithBearerToken.
    /// </summary>
    [JsonPropertyName("api_key")]
    public required string ApiKey { get; set; }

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
