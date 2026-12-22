using Auth0.ManagementApi.Core;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

/// <summary>
/// Options for the 'oidc' connection
/// </summary>
[Serializable]
public record ConnectionOptionsOidc : IJsonOnDeserialized, IJsonOnSerializing
{
    [JsonExtensionData]
    private readonly IDictionary<string, object?> _extensionData =
        new Dictionary<string, object?>();

    [Optional]
    [JsonPropertyName("attribute_map")]
    public ConnectionAttributeMapOidc? AttributeMap { get; set; }

    [Optional]
    [JsonPropertyName("discovery_url")]
    public string? DiscoveryUrl { get; set; }

    [Optional]
    [JsonPropertyName("require_userinfo_encrypted_response")]
    public bool? RequireUserinfoEncryptedResponse { get; set; }

    [Optional]
    [JsonPropertyName("require_userinfo_signed_response")]
    public bool? RequireUserinfoSignedResponse { get; set; }

    [Optional]
    [JsonPropertyName("type")]
    public ConnectionTypeEnumOidc? Type { get; set; }

    [Optional]
    [JsonPropertyName("userinfo_encrypted_response_alg")]
    public ConnectionUserinfoEncryptedResponseAlgEnum? UserinfoEncryptedResponseAlg { get; set; }

    [Optional]
    [JsonPropertyName("userinfo_encrypted_response_encs")]
    public IEnumerable<ConnectionUserinfoEncryptedResponseEncEnum>? UserinfoEncryptedResponseEncs { get; set; }

    [Optional]
    [JsonPropertyName("userinfo_signed_response_algs")]
    public IEnumerable<ConnectionUserinfoSignedResponseAlgEnum>? UserinfoSignedResponseAlgs { get; set; }

    [Optional]
    [JsonPropertyName("authorization_endpoint")]
    public string? AuthorizationEndpoint { get; set; }

    [JsonPropertyName("client_id")]
    public required string ClientId { get; set; }

    [Optional]
    [JsonPropertyName("client_secret")]
    public string? ClientSecret { get; set; }

    [Optional]
    [JsonPropertyName("connection_settings")]
    public ConnectionConnectionSettings? ConnectionSettings { get; set; }

    [Optional]
    [JsonPropertyName("domain_aliases")]
    public IEnumerable<string>? DomainAliases { get; set; }

    [Optional]
    [JsonPropertyName("dpop_signing_alg")]
    public ConnectionDpopSigningAlgEnum? DpopSigningAlg { get; set; }

    [Optional]
    [JsonPropertyName("enable_pushed_authorization_requests")]
    public bool? EnablePushedAuthorizationRequests { get; set; }

    [Optional]
    [JsonPropertyName("icon_url")]
    public string? IconUrl { get; set; }

    [Optional]
    [JsonPropertyName("id_token_encrypted_response_alg")]
    public ConnectionIdTokenEncryptedResponseAlgEnum? IdTokenEncryptedResponseAlg { get; set; }

    [Optional]
    [JsonPropertyName("id_token_encrypted_response_encs")]
    public IEnumerable<ConnectionIdTokenEncryptedResponseEncEnum>? IdTokenEncryptedResponseEncs { get; set; }

    [Optional]
    [JsonPropertyName("id_token_session_expiry_supported")]
    public bool? IdTokenSessionExpirySupported { get; set; }

    [Nullable, Optional]
    [JsonPropertyName("id_token_signed_response_algs")]
    public Optional<IEnumerable<ConnectionIdTokenSignedResponseAlgEnum>?> IdTokenSignedResponseAlgs { get; set; }

    [Optional]
    [JsonPropertyName("issuer")]
    public string? Issuer { get; set; }

    [Optional]
    [JsonPropertyName("jwks_uri")]
    public string? JwksUri { get; set; }

    [Optional]
    [JsonPropertyName("oidc_metadata")]
    public ConnectionOptionsOidcMetadata? OidcMetadata { get; set; }

    [Optional]
    [JsonPropertyName("pushed_authorization_request_endpoint")]
    public string? PushedAuthorizationRequestEndpoint { get; set; }

    [Optional]
    [JsonPropertyName("require_id_token_encrypted_response")]
    public bool? RequireIdTokenEncryptedResponse { get; set; }

    [Optional]
    [JsonPropertyName("scope")]
    public string? Scope { get; set; }

    [Optional]
    [JsonPropertyName("send_back_channel_nonce")]
    public bool? SendBackChannelNonce { get; set; }

    [Optional]
    [JsonPropertyName("set_user_root_attributes")]
    public ConnectionSetUserRootAttributesEnum? SetUserRootAttributes { get; set; }

    [Optional]
    [JsonPropertyName("tenant_domain")]
    public string? TenantDomain { get; set; }

    [Optional]
    [JsonPropertyName("token_endpoint")]
    public string? TokenEndpoint { get; set; }

    [Nullable, Optional]
    [JsonPropertyName("token_endpoint_auth_method")]
    public Optional<ConnectionTokenEndpointAuthMethodEnum?> TokenEndpointAuthMethod { get; set; }

    [Nullable, Optional]
    [JsonPropertyName("token_endpoint_auth_signing_alg")]
    public Optional<ConnectionTokenEndpointAuthSigningAlgEnum?> TokenEndpointAuthSigningAlg { get; set; }

    [Optional]
    [JsonPropertyName("token_endpoint_jwtca_aud_format")]
    public ConnectionTokenEndpointJwtcaAudFormatEnumOidc? TokenEndpointJwtcaAudFormat { get; set; }

    [Nullable, Optional]
    [JsonPropertyName("upstream_params")]
    public Optional<Dictionary<
        string,
        ConnectionUpstreamAdditionalProperties?
    >?> UpstreamParams { get; set; }

    [Optional]
    [JsonPropertyName("userinfo_endpoint")]
    public string? UserinfoEndpoint { get; set; }

    [Optional]
    [JsonPropertyName("useOauthSpecScope")]
    public bool? UseOauthSpecScope { get; set; }

    [Optional]
    [JsonPropertyName("non_persistent_attrs")]
    public IEnumerable<string>? NonPersistentAttrs { get; set; }

    [JsonIgnore]
    public AdditionalProperties AdditionalProperties { get; set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    void IJsonOnSerializing.OnSerializing() =>
        AdditionalProperties.CopyToExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
