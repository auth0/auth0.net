using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

/// <summary>
/// The event content as it was prior to the change described by this event, when applicable.
/// </summary>
[Serializable]
public record EventStreamCloudEventOrgClientUpdatedPreviousObject : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("organization")]
    public required EventStreamCloudEventOrgClientUpdatedPreviousObjectOrganization Organization { get; set; }

    [JsonPropertyName("client")]
    public required EventStreamCloudEventOrgClientUpdatedPreviousObjectClient Client { get; set; }

    /// <summary>
    /// When true, this client is used for member access to the organization.
    /// </summary>
    [Optional]
    [JsonPropertyName("use_for_member_access")]
    public bool? UseForMemberAccess { get; set; }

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
