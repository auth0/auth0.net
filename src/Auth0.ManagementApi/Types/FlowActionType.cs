using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(FlowActionType.FlowActionTypeSerializer))]
[Serializable]
public readonly record struct FlowActionType : IStringEnum
{
    public static readonly FlowActionType Activecampaign = new(Values.Activecampaign);

    public static readonly FlowActionType Airtable = new(Values.Airtable);

    public static readonly FlowActionType Auth0 = new(Values.Auth0);

    public static readonly FlowActionType Bigquery = new(Values.Bigquery);

    public static readonly FlowActionType Clearbit = new(Values.Clearbit);

    public static readonly FlowActionType Email = new(Values.Email);

    public static readonly FlowActionType Flow = new(Values.Flow);

    public static readonly FlowActionType GoogleSheets = new(Values.GoogleSheets);

    public static readonly FlowActionType Http = new(Values.Http);

    public static readonly FlowActionType Hubspot = new(Values.Hubspot);

    public static readonly FlowActionType Json = new(Values.Json);

    public static readonly FlowActionType Jwt = new(Values.Jwt);

    public static readonly FlowActionType Mailchimp = new(Values.Mailchimp);

    public static readonly FlowActionType Mailjet = new(Values.Mailjet);

    public static readonly FlowActionType Otp = new(Values.Otp);

    public static readonly FlowActionType Pipedrive = new(Values.Pipedrive);

    public static readonly FlowActionType Salesforce = new(Values.Salesforce);

    public static readonly FlowActionType Sendgrid = new(Values.Sendgrid);

    public static readonly FlowActionType Slack = new(Values.Slack);

    public static readonly FlowActionType Stripe = new(Values.Stripe);

    public static readonly FlowActionType Telegram = new(Values.Telegram);

    public static readonly FlowActionType Twilio = new(Values.Twilio);

    public static readonly FlowActionType Whatsapp = new(Values.Whatsapp);

    public static readonly FlowActionType Xml = new(Values.Xml);

    public static readonly FlowActionType Zapier = new(Values.Zapier);

    public FlowActionType(string value)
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
    public static FlowActionType FromCustom(string value)
    {
        return new FlowActionType(value);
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

    public static bool operator ==(FlowActionType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FlowActionType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FlowActionType value) => value.Value;

    public static explicit operator FlowActionType(string value) => new(value);

    internal class FlowActionTypeSerializer : JsonConverter<FlowActionType>
    {
        public override FlowActionType Read(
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
            return new FlowActionType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FlowActionType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FlowActionType ReadAsPropertyName(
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
            return new FlowActionType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FlowActionType value,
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

        public const string Email = "EMAIL";

        public const string Flow = "FLOW";

        public const string GoogleSheets = "GOOGLE_SHEETS";

        public const string Http = "HTTP";

        public const string Hubspot = "HUBSPOT";

        public const string Json = "JSON";

        public const string Jwt = "JWT";

        public const string Mailchimp = "MAILCHIMP";

        public const string Mailjet = "MAILJET";

        public const string Otp = "OTP";

        public const string Pipedrive = "PIPEDRIVE";

        public const string Salesforce = "SALESFORCE";

        public const string Sendgrid = "SENDGRID";

        public const string Slack = "SLACK";

        public const string Stripe = "STRIPE";

        public const string Telegram = "TELEGRAM";

        public const string Twilio = "TWILIO";

        public const string Whatsapp = "WHATSAPP";

        public const string Xml = "XML";

        public const string Zapier = "ZAPIER";
    }
}
