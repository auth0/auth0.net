using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

/// <summary>
/// Controls whether third-party clients can access organizations using this template.
/// </summary>
[Serializable]
public record OrganizationTemplateThirdPartyClientAccess : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("default_value")]
    public required OrganizationTemplateThirdPartyClientAccessDefaultValueEnum DefaultValue { get; set; }

    /// <summary>
    /// The allowed third-party client access values.
    /// </summary>
    [JsonPropertyName("allowed_values")]
    public IEnumerable<OrganizationTemplateThirdPartyClientAccessEnum> AllowedValues { get; set; } =
        new List<OrganizationTemplateThirdPartyClientAccessEnum>();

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
