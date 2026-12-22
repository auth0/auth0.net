using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(FlowActionAuth0Action.FlowActionAuth0ActionSerializer))]
[Serializable]
public readonly record struct FlowActionAuth0Action : IStringEnum
{
    public static readonly FlowActionAuth0Action CreateUser = new(Values.CreateUser);

    public static readonly FlowActionAuth0Action GetUser = new(Values.GetUser);

    public static readonly FlowActionAuth0Action UpdateUser = new(Values.UpdateUser);

    public static readonly FlowActionAuth0Action SendRequest = new(Values.SendRequest);

    public static readonly FlowActionAuth0Action SendEmail = new(Values.SendEmail);

    public static readonly FlowActionAuth0Action SendSms = new(Values.SendSms);

    public static readonly FlowActionAuth0Action MakeCall = new(Values.MakeCall);

    public FlowActionAuth0Action(string value)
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
    public static FlowActionAuth0Action FromCustom(string value)
    {
        return new FlowActionAuth0Action(value);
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

    public static bool operator ==(FlowActionAuth0Action value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FlowActionAuth0Action value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FlowActionAuth0Action value) => value.Value;

    public static explicit operator FlowActionAuth0Action(string value) => new(value);

    internal class FlowActionAuth0ActionSerializer : JsonConverter<FlowActionAuth0Action>
    {
        public override FlowActionAuth0Action Read(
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
            return new FlowActionAuth0Action(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FlowActionAuth0Action value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FlowActionAuth0Action ReadAsPropertyName(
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
            return new FlowActionAuth0Action(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FlowActionAuth0Action value,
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
        public const string CreateUser = "CREATE_USER";

        public const string GetUser = "GET_USER";

        public const string UpdateUser = "UPDATE_USER";

        public const string SendRequest = "SEND_REQUEST";

        public const string SendEmail = "SEND_EMAIL";

        public const string SendSms = "SEND_SMS";

        public const string MakeCall = "MAKE_CALL";
    }
}
