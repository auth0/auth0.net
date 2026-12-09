using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[Serializable]
public record UpdateConnectionProfileResponseContent : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [Optional]
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [Optional]
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [Optional]
    [JsonPropertyName("organization")]
    public ConnectionProfileOrganization? Organization { get; set; }

    [Optional]
    [JsonPropertyName("connection_name_prefix_template")]
    public string? ConnectionNamePrefixTemplate { get; set; }

    [Optional]
    [JsonPropertyName("enabled_features")]
    public IEnumerable<EnabledFeaturesEnum>? EnabledFeatures { get; set; }

    [Optional]
    [JsonPropertyName("connection_config")]
    public ConnectionProfileConfig? ConnectionConfig { get; set; }

    [Optional]
    [JsonPropertyName("strategy_overrides")]
    public ConnectionProfileStrategyOverrides? StrategyOverrides { get; set; }

    [Optional]
    [JsonPropertyName("provisioning")]
    public ConnectionProfileProvisioning? Provisioning { get; set; }

    [Optional]
    [JsonPropertyName("domain_aliases_config")]
    public ConnectionProfileDomainAliasesConfig? DomainAliasesConfig { get; set; }

    [Optional]
    [JsonPropertyName("cross_app_access_resource_app")]
    public ConnectionProfileCrossAppAccessResourceApp? CrossAppAccessResourceApp { get; set; }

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
