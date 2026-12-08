using Auth0.ManagementApi.Core;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[Serializable]
public record CreateWorkloadIdentityIssuerRequestContent
{
    [Optional]
    [JsonPropertyName("display_name")]
    public string? DisplayName { get; set; }

    [JsonPropertyName("issuer")]
    public required string Issuer { get; set; }

    [JsonPropertyName("jwks_uri")]
    public required string JwksUri { get; set; }

    [Optional]
    [JsonPropertyName("mappings")]
    public IEnumerable<WorkloadIdentityIssuerRequestMapping>? Mappings { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
