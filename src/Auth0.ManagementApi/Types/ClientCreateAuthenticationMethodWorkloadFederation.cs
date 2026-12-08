using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

/// <summary>
/// Defines the workload_federation client authentication method. If this property is defined, the client is enabled to use the Workload Federation authentication method. It can only be set when the client is created, and the authentication method cannot be changed afterwards. Its issuer_id and rules can be updated, provided that rules are not set without an issuer_id and all rule claims are mapped by the referenced issuer
/// </summary>
[Serializable]
public record ClientCreateAuthenticationMethodWorkloadFederation : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// The ID of the workload identity issuer this client trusts. Must reference an existing workload identity issuer in the tenant.
    /// </summary>
    [Optional]
    [JsonPropertyName("issuer_id")]
    public string? IssuerId { get; set; }

    [Optional]
    [JsonPropertyName("rules")]
    public IEnumerable<ClientCreateAuthenticationMethodWorkloadFederationRule>? Rules { get; set; }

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
