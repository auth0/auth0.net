using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[Serializable]
public record ClientCreateAuthenticationMethodWorkloadFederationRule : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The claim this rule checks. Must be a claim the referenced issuer maps.
    /// </summary>
    [JsonPropertyName("claim")]
    public required string Claim { get; set; }

    /// <summary>
    /// The value the claim must match. An exact value, or a prefix ending in `*`.
    /// </summary>
    [JsonPropertyName("pattern")]
    public required string Pattern { get; set; }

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
