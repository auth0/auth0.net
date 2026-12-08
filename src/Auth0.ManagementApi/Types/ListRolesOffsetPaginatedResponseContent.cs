using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[Serializable]
public record ListRolesOffsetPaginatedResponseContent : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("start")]
    public required double Start { get; set; }

    [JsonPropertyName("limit")]
    public required double Limit { get; set; }

    [JsonPropertyName("total")]
    public required double Total { get; set; }

    /// <summary>
    /// True if counting stopped before reaching the true size of the result set, in which case `total` is a lower bound (the true size is `total` or greater). When false, `total` is the full count. This field may be omitted.
    /// </summary>
    [Optional]
    [JsonPropertyName("total_is_capped")]
    public bool? TotalIsCapped { get; set; }

    [Optional]
    [JsonPropertyName("roles")]
    public IEnumerable<Role>? Roles { get; set; }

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
