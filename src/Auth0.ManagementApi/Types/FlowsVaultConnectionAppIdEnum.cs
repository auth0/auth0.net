using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(FlowsVaultConnectionAppIdEnum.FlowsVaultConnectionAppIdEnumSerializer))]
[Serializable]
public readonly record struct FlowsVaultConnectionAppIdEnum : IStringEnum
{
    public static readonly FlowsVaultConnectionAppIdEnum Activecampaign = new(
        Values.Activecampaign
    );

    public static readonly FlowsVaultConnectionAppIdEnum Airtable = new(Values.Airtable);

    public static readonly FlowsVaultConnectionAppIdEnum Auth0 = new(Values.Auth0);

    public static readonly FlowsVaultConnectionAppIdEnum Bigquery = new(Values.Bigquery);

    public static readonly FlowsVaultConnectionAppIdEnum Clearbit = new(Values.Clearbit);

    public static readonly FlowsVaultConnectionAppIdEnum Docusign = new(Values.Docusign);

    public static readonly FlowsVaultConnectionAppIdEnum GoogleSheets = new(Values.GoogleSheets);

    public static readonly FlowsVaultConnectionAppIdEnum Http = new(Values.Http);

    public static readonly FlowsVaultConnectionAppIdEnum Hubspot = new(Values.Hubspot);

    public static readonly FlowsVaultConnectionAppIdEnum Jwt = new(Values.Jwt);

    public static readonly FlowsVaultConnectionAppIdEnum Mailchimp = new(Values.Mailchimp);

    public static readonly FlowsVaultConnectionAppIdEnum Mailjet = new(Values.Mailjet);

    public static readonly FlowsVaultConnectionAppIdEnum Pipedrive = new(Values.Pipedrive);

    public static readonly FlowsVaultConnectionAppIdEnum Salesforce = new(Values.Salesforce);

    public static readonly FlowsVaultConnectionAppIdEnum Sendgrid = new(Values.Sendgrid);

    public static readonly FlowsVaultConnectionAppIdEnum Slack = new(Values.Slack);

    public static readonly FlowsVaultConnectionAppIdEnum Stripe = new(Values.Stripe);

    public static readonly FlowsVaultConnectionAppIdEnum Telegram = new(Values.Telegram);

    public static readonly FlowsVaultConnectionAppIdEnum Twilio = new(Values.Twilio);

    public static readonly FlowsVaultConnectionAppIdEnum Whatsapp = new(Values.Whatsapp);

    public static readonly FlowsVaultConnectionAppIdEnum Zapier = new(Values.Zapier);

    public FlowsVaultConnectionAppIdEnum(string value)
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
    public static FlowsVaultConnectionAppIdEnum FromCustom(string value)
    {
        return new FlowsVaultConnectionAppIdEnum(value);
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

    public static bool operator ==(FlowsVaultConnectionAppIdEnum value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FlowsVaultConnectionAppIdEnum value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FlowsVaultConnectionAppIdEnum value) => value.Value;

    public static explicit operator FlowsVaultConnectionAppIdEnum(string value) => new(value);

    internal class FlowsVaultConnectionAppIdEnumSerializer
        : JsonConverter<FlowsVaultConnectionAppIdEnum>
    {
        public override FlowsVaultConnectionAppIdEnum Read(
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
            return new FlowsVaultConnectionAppIdEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FlowsVaultConnectionAppIdEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FlowsVaultConnectionAppIdEnum ReadAsPropertyName(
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
            return new FlowsVaultConnectionAppIdEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FlowsVaultConnectionAppIdEnum value,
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
        public const string Activecampaign = "ACTIVECAMPAIGN";

        public const string Airtable = "AIRTABLE";

        public const string Auth0 = "AUTH0";

        public const string Bigquery = "BIGQUERY";

        public const string Clearbit = "CLEARBIT";

        public const string Docusign = "DOCUSIGN";

        public const string GoogleSheets = "GOOGLE_SHEETS";

        public const string Http = "HTTP";

        public const string Hubspot = "HUBSPOT";

        public const string Jwt = "JWT";

        public const string Mailchimp = "MAILCHIMP";

        public const string Mailjet = "MAILJET";

        public const string Pipedrive = "PIPEDRIVE";

        public const string Salesforce = "SALESFORCE";

        public const string Sendgrid = "SENDGRID";

        public const string Slack = "SLACK";

        public const string Stripe = "STRIPE";

        public const string Telegram = "TELEGRAM";

        public const string Twilio = "TWILIO";

        public const string Whatsapp = "WHATSAPP";

        public const string Zapier = "ZAPIER";
    }
}
