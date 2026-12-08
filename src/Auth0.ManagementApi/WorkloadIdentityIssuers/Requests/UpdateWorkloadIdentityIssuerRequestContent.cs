using Auth0.ManagementApi.Core;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[Serializable]
public record UpdateWorkloadIdentityIssuerRequestContent
{
    [Nullable, Optional]
    [JsonPropertyName("display_name")]
    public Optional<string?> DisplayName { get; set; }

    [Optional]
    [JsonPropertyName("issuer")]
    public string? Issuer { get; set; }

    [Optional]
    [JsonPropertyName("jwks_uri")]
    public string? JwksUri { get; set; }

    [Nullable, Optional]
    [JsonPropertyName("mappings")]
    public Optional<IEnumerable<WorkloadIdentityIssuerRequestMapping>?> Mappings { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
