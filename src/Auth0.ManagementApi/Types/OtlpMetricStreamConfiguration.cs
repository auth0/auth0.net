using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

/// <summary>
/// Configuration specific to an OTLP destination.
/// </summary>
[Serializable]
public record OtlpMetricStreamConfiguration : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// OTLP endpoint URL.
    /// </summary>
    [JsonPropertyName("endpoint")]
    public required string Endpoint { get; set; }

    /// <summary>
    /// OTLP API key. For AUTH_TYPE_BASIC, use "username:password" format.
    /// </summary>
    [JsonPropertyName("api_key")]
    public required string ApiKey { get; set; }

    [Optional]
    [JsonPropertyName("protocol")]
    public OtlpProtocolEnum? Protocol { get; set; }

    [Optional]
    [JsonPropertyName("auth_type")]
    public OtlpAuthTypeEnum? AuthType { get; set; }

    /// <summary>
    /// HTTP header name for authentication (only for auth_type=api_key). Examples: "api-key" (New Relic), "dd-api-key" (Datadog), "X-SF-Token" (Splunk).
    /// </summary>
    [Optional]
    [JsonPropertyName("auth_header_name")]
    public string? AuthHeaderName { get; set; }

    [Optional]
    [JsonPropertyName("provider")]
    public OtlpMetricStreamProviderEnum? Provider { get; set; }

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
