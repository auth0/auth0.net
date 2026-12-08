using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[Serializable]
public record CreatePhoneTemplateResponseContent : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [Optional]
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [Optional]
    [JsonPropertyName("channel")]
    public string? Channel { get; set; }

    [Optional]
    [JsonPropertyName("customizable")]
    public bool? Customizable { get; set; }

    [Optional]
    [JsonPropertyName("tenant")]
    public string? Tenant { get; set; }

    [JsonPropertyName("content")]
    public required PhoneTemplateContent Content { get; set; }

    [JsonPropertyName("type")]
    public required PhoneTemplateNotificationTypeEnum Type { get; set; }

    /// <summary>
    /// Whether the template is enabled (false) or disabled (true).
    /// </summary>
    [JsonPropertyName("disabled")]
    public required bool Disabled { get; set; }

    /// <summary>
    /// The date and time the template was created, in ISO 8601 format. For a default template (one without an id), this is the time of the request.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTime CreatedAt { get; set; }

    /// <summary>
    /// The date and time the template was last updated, in ISO 8601 format. For a default template (one without an id), this is the time of the request.
    /// </summary>
    [JsonPropertyName("updated_at")]
    public required DateTime UpdatedAt { get; set; }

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
