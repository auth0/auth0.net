using Auth0.ManagementApi.Core;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

/// <summary>
/// The connection's options (depend on the connection strategy). To update these options, the `update:connections_options` scope must be present. To verify your changes, also include the `read:connections_options` scope. If this scope is not specified, you will not be able to review the updated object.
/// </summary>
[Serializable]
public record UpdateConnectionOptions : IJsonOnDeserialized, IJsonOnSerializing
{
    [JsonExtensionData]
    private readonly IDictionary<string, object?> _extensionData =
        new Dictionary<string, object?>();

    [Nullable, Optional]
    [JsonPropertyName("validation")]
    public Optional<ConnectionValidationOptions?> Validation { get; set; }

    /// <summary>
    /// An array of user fields that should not be stored in the Auth0 database (https://auth0.com/docs/security/data-security/denylist)
    /// </summary>
    [Nullable, Optional]
    [JsonPropertyName("non_persistent_attrs")]
    public Optional<IEnumerable<string>?> NonPersistentAttrs { get; set; }

    /// <summary>
    /// Order of precedence for attribute types. If the property is not specified, the default precedence of attributes will be used.
    /// </summary>
    [Optional]
    [JsonPropertyName("precedence")]
    public IEnumerable<ConnectionIdentifierPrecedenceEnum>? Precedence { get; set; }

    [Optional]
    [JsonPropertyName("attributes")]
    public ConnectionAttributes? Attributes { get; set; }

    /// <summary>
    /// Set to true to inject context into custom DB scripts (warning: cannot be disabled once enabled)
    /// </summary>
    [Optional]
    [JsonPropertyName("enable_script_context")]
    public bool? EnableScriptContext { get; set; }

    /// <summary>
    /// Set to true to use a legacy user store
    /// </summary>
    [Optional]
    [JsonPropertyName("enabledDatabaseCustomization")]
    public bool? EnabledDatabaseCustomization { get; set; }

    /// <summary>
    /// Enable this if you have a legacy user store and you want to gradually migrate those users to the Auth0 user store
    /// </summary>
    [Optional]
    [JsonPropertyName("import_mode")]
    public bool? ImportMode { get; set; }

    /// <summary>
    /// Stores encrypted string only configurations for connections
    /// </summary>
    [Nullable, Optional]
    [JsonPropertyName("configuration")]
    public Optional<Dictionary<string, string?>?> Configuration { get; set; }

    [Optional]
    [JsonPropertyName("customScripts")]
    public ConnectionCustomScripts? CustomScripts { get; set; }

    [Optional]
    [JsonPropertyName("otp_settings")]
    public ConnectionOtpSettings? OtpSettings { get; set; }

    [Nullable, Optional]
    [JsonPropertyName("authentication_methods")]
    public Optional<ConnectionAuthenticationMethods?> AuthenticationMethods { get; set; }

    [Nullable, Optional]
    [JsonPropertyName("passkey_options")]
    public Optional<ConnectionPasskeyOptions?> PasskeyOptions { get; set; }

    [Nullable, Optional]
    [JsonPropertyName("passwordPolicy")]
    public Optional<ConnectionPasswordPolicyEnum?> PasswordPolicy { get; set; }

    [Nullable, Optional]
    [JsonPropertyName("password_complexity_options")]
    public Optional<ConnectionPasswordComplexityOptions?> PasswordComplexityOptions { get; set; }

    [Nullable, Optional]
    [JsonPropertyName("password_history")]
    public Optional<ConnectionPasswordHistoryOptions?> PasswordHistory { get; set; }

    [Nullable, Optional]
    [JsonPropertyName("password_no_personal_info")]
    public Optional<ConnectionPasswordNoPersonalInfoOptions?> PasswordNoPersonalInfo { get; set; }

    [Nullable, Optional]
    [JsonPropertyName("password_dictionary")]
    public Optional<ConnectionPasswordDictionaryOptions?> PasswordDictionary { get; set; }

    [Optional]
    [JsonPropertyName("api_enable_users")]
    public bool? ApiEnableUsers { get; set; }

    [Optional]
    [JsonPropertyName("api_enable_groups")]
    public bool? ApiEnableGroups { get; set; }

    [Optional]
    [JsonPropertyName("basic_profile")]
    public bool? BasicProfile { get; set; }

    [Optional]
    [JsonPropertyName("ext_admin")]
    public bool? ExtAdmin { get; set; }

    [Optional]
    [JsonPropertyName("ext_is_suspended")]
    public bool? ExtIsSuspended { get; set; }

    [Optional]
    [JsonPropertyName("ext_agreed_terms")]
    public bool? ExtAgreedTerms { get; set; }

    [Optional]
    [JsonPropertyName("ext_groups")]
    public bool? ExtGroups { get; set; }

    [Optional]
    [JsonPropertyName("ext_assigned_plans")]
    public bool? ExtAssignedPlans { get; set; }

    [Optional]
    [JsonPropertyName("ext_profile")]
    public bool? ExtProfile { get; set; }

    [Optional]
    [JsonPropertyName("disable_self_service_change_password")]
    public bool? DisableSelfServiceChangePassword { get; set; }

    [Nullable, Optional]
    [JsonPropertyName("upstream_params")]
    public Optional<Dictionary<
        string,
        ConnectionUpstreamAdditionalProperties?
    >?> UpstreamParams { get; set; }

    [Optional]
    [JsonPropertyName("set_user_root_attributes")]
    public ConnectionSetUserRootAttributesEnum? SetUserRootAttributes { get; set; }

    [Nullable, Optional]
    [JsonPropertyName("gateway_authentication")]
    public Optional<ConnectionGatewayAuthentication?> GatewayAuthentication { get; set; }

    [Optional]
    [JsonPropertyName("password_options")]
    public ConnectionPasswordOptions? PasswordOptions { get; set; }

    [Optional]
    [JsonPropertyName("assertion_decryption_settings")]
    public ConnectionAssertionDecryptionSettings? AssertionDecryptionSettings { get; set; }

    [Nullable, Optional]
    [JsonPropertyName("id_token_signed_response_algs")]
    public Optional<IEnumerable<ConnectionIdTokenSignedResponseAlgEnum>?> IdTokenSignedResponseAlgs { get; set; }

    [Optional]
    [JsonPropertyName("dpop_signing_alg")]
    public ConnectionDpopSigningAlgEnum? DpopSigningAlg { get; set; }

    [Optional]
    [JsonPropertyName("id_token_encrypted_response_alg")]
    public ConnectionIdTokenEncryptedResponseAlgEnum? IdTokenEncryptedResponseAlg { get; set; }

    [Optional]
    [JsonPropertyName("id_token_encrypted_response_encs")]
    public IEnumerable<ConnectionIdTokenEncryptedResponseEncEnum>? IdTokenEncryptedResponseEncs { get; set; }

    [Optional]
    [JsonPropertyName("require_id_token_encrypted_response")]
    public bool? RequireIdTokenEncryptedResponse { get; set; }

    [Optional]
    [JsonPropertyName("require_userinfo_encrypted_response")]
    public bool? RequireUserinfoEncryptedResponse { get; set; }

    [Optional]
    [JsonPropertyName("require_userinfo_signed_response")]
    public bool? RequireUserinfoSignedResponse { get; set; }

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
    [JsonPropertyName("enable_pushed_authorization_requests")]
    public bool? EnablePushedAuthorizationRequests { get; set; }

    [Optional]
    [JsonPropertyName("pushed_authorization_request_endpoint")]
    public string? PushedAuthorizationRequestEndpoint { get; set; }

    [Nullable, Optional]
    [JsonPropertyName("token_endpoint_auth_method")]
    public Optional<ConnectionTokenEndpointAuthMethodEnum?> TokenEndpointAuthMethod { get; set; }

    [Nullable, Optional]
    [JsonPropertyName("token_endpoint_auth_signing_alg")]
    public Optional<ConnectionTokenEndpointAuthSigningAlgEnum?> TokenEndpointAuthSigningAlg { get; set; }

    [Optional]
    [JsonPropertyName("token_endpoint_jwtca_aud_format")]
    public ConnectionTokenEndpointJwtcaAudFormatEnumOidc? TokenEndpointJwtcaAudFormat { get; set; }

    [Optional]
    [JsonPropertyName("id_token_session_expiry_supported")]
    public bool? IdTokenSessionExpirySupported { get; set; }

    [Optional]
    [JsonPropertyName("useOauthSpecScope")]
    public bool? UseOauthSpecScope { get; set; }

    /// <summary>
    /// The client ID registered with the identity provider
    /// </summary>
    [Nullable, Optional]
    [JsonPropertyName("client_id")]
    public Optional<string?> ClientId { get; set; }

    /// <summary>
    /// Additional Google client IDs accepted as the `aud` (audience) of Google ID tokens, used by Google native login and Google Streamlined Linking.
    /// </summary>
    [Nullable, Optional]
    [JsonPropertyName("allowed_audiences")]
    public Optional<IEnumerable<string>?> AllowedAudiences { get; set; }

    [Nullable, Optional]
    [JsonPropertyName("discovery_url")]
    public Optional<string?> DiscoveryUrl { get; set; }

    [Nullable, Optional]
    [JsonPropertyName("oidc_metadata")]
    public Optional<ConnectionsOidcMetadata?> OidcMetadata { get; set; }

    [Optional]
    [JsonPropertyName("thumbprints")]
    public IEnumerable<string>? Thumbprints { get; set; }

    [Optional]
    [JsonPropertyName("thumbprints_sha384")]
    public IEnumerable<string>? ThumbprintsSha384 { get; set; }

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
