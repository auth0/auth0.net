using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(FlowActionStripeAction.FlowActionStripeActionSerializer))]
[Serializable]
public readonly record struct FlowActionStripeAction : IStringEnum
{
    public static readonly FlowActionStripeAction AddTaxId = new(Values.AddTaxId);

    public static readonly FlowActionStripeAction CreateCustomer = new(Values.CreateCustomer);

    public static readonly FlowActionStripeAction CreatePortalSession = new(
        Values.CreatePortalSession
    );

    public static readonly FlowActionStripeAction DeleteTaxId = new(Values.DeleteTaxId);

    public static readonly FlowActionStripeAction FindCustomers = new(Values.FindCustomers);

    public static readonly FlowActionStripeAction GetCustomer = new(Values.GetCustomer);

    public static readonly FlowActionStripeAction UpdateCustomer = new(Values.UpdateCustomer);

    public FlowActionStripeAction(string value)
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
    public static FlowActionStripeAction FromCustom(string value)
    {
        return new FlowActionStripeAction(value);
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

    public static bool operator ==(FlowActionStripeAction value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FlowActionStripeAction value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FlowActionStripeAction value) => value.Value;

    public static explicit operator FlowActionStripeAction(string value) => new(value);

    internal class FlowActionStripeActionSerializer : JsonConverter<FlowActionStripeAction>
    {
        public override FlowActionStripeAction Read(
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
            return new FlowActionStripeAction(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FlowActionStripeAction value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FlowActionStripeAction ReadAsPropertyName(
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
            return new FlowActionStripeAction(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FlowActionStripeAction value,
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
        public const string AddTaxId = "ADD_TAX_ID";

        public const string CreateCustomer = "CREATE_CUSTOMER";

        public const string CreatePortalSession = "CREATE_PORTAL_SESSION";

        public const string DeleteTaxId = "DELETE_TAX_ID";

        public const string FindCustomers = "FIND_CUSTOMERS";

        public const string GetCustomer = "GET_CUSTOMER";

        public const string UpdateCustomer = "UPDATE_CUSTOMER";
    }
}
