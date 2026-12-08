using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(
    typeof(OrganizationTemplateThirdPartyClientAccessEnum.OrganizationTemplateThirdPartyClientAccessEnumSerializer)
)]
[Serializable]
public readonly record struct OrganizationTemplateThirdPartyClientAccessEnum : IStringEnum
{
    public static readonly OrganizationTemplateThirdPartyClientAccessEnum Allow = new(Values.Allow);

    public static readonly OrganizationTemplateThirdPartyClientAccessEnum Block = new(Values.Block);

    public OrganizationTemplateThirdPartyClientAccessEnum(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static OrganizationTemplateThirdPartyClientAccessEnum FromCustom(string value)
    {
        return new OrganizationTemplateThirdPartyClientAccessEnum(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(
        OrganizationTemplateThirdPartyClientAccessEnum value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        OrganizationTemplateThirdPartyClientAccessEnum value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(OrganizationTemplateThirdPartyClientAccessEnum value) =>
        value.Value;

    public static explicit operator OrganizationTemplateThirdPartyClientAccessEnum(string value) =>
        new(value);

    internal class OrganizationTemplateThirdPartyClientAccessEnumSerializer
        : JsonConverter<OrganizationTemplateThirdPartyClientAccessEnum>
    {
        public override OrganizationTemplateThirdPartyClientAccessEnum Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new OrganizationTemplateThirdPartyClientAccessEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            OrganizationTemplateThirdPartyClientAccessEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override OrganizationTemplateThirdPartyClientAccessEnum ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new OrganizationTemplateThirdPartyClientAccessEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            OrganizationTemplateThirdPartyClientAccessEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string Allow = "allow";

        public const string Block = "block";
    }
}
