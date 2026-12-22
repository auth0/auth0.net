using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(FlowActionJwtAction.FlowActionJwtActionSerializer))]
[Serializable]
public readonly record struct FlowActionJwtAction : IStringEnum
{
    public static readonly FlowActionJwtAction DecodeJwt = new(Values.DecodeJwt);

    public static readonly FlowActionJwtAction SignJwt = new(Values.SignJwt);

    public static readonly FlowActionJwtAction VerifyJwt = new(Values.VerifyJwt);

    public FlowActionJwtAction(string value)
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
    public static FlowActionJwtAction FromCustom(string value)
    {
        return new FlowActionJwtAction(value);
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

    public static bool operator ==(FlowActionJwtAction value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FlowActionJwtAction value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FlowActionJwtAction value) => value.Value;

    public static explicit operator FlowActionJwtAction(string value) => new(value);

    internal class FlowActionJwtActionSerializer : JsonConverter<FlowActionJwtAction>
    {
        public override FlowActionJwtAction Read(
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
            return new FlowActionJwtAction(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FlowActionJwtAction value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FlowActionJwtAction ReadAsPropertyName(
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
            return new FlowActionJwtAction(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FlowActionJwtAction value,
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
        public const string DecodeJwt = "DECODE_JWT";

        public const string SignJwt = "SIGN_JWT";

        public const string VerifyJwt = "VERIFY_JWT";
    }
}
