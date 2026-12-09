using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

/// <summary>
/// A claim mapping in a request body. Unknown properties are ignored.
/// </summary>
[Serializable]
public record WorkloadIdentityIssuerRequestMapping : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The name of the claim in the token that the workload presents.
    /// </summary>
    [JsonPropertyName("source_claim")]
    public required string SourceClaim { get; set; }

    /// <summary>
    /// The name the claim takes in Auth0. The rules of a client refer to this name.
    /// </summary>
    [JsonPropertyName("target_claim")]
    public required string TargetClaim { get; set; }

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
