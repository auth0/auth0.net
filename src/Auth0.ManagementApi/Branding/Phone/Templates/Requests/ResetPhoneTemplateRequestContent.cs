using Auth0.ManagementApi.Core;

namespace Auth0.ManagementApi.Branding.Phone;

[Serializable]
public record ResetPhoneTemplateRequestContent
{
    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
