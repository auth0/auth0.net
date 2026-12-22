using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(typeof(FlowActionFlowAction.FlowActionFlowActionSerializer))]
[Serializable]
public readonly record struct FlowActionFlowAction : IStringEnum
{
    public static readonly FlowActionFlowAction BooleanCondition = new(Values.BooleanCondition);

    public static readonly FlowActionFlowAction DelayFlow = new(Values.DelayFlow);

    public static readonly FlowActionFlowAction DoNothing = new(Values.DoNothing);

    public static readonly FlowActionFlowAction ErrorMessage = new(Values.ErrorMessage);

    public static readonly FlowActionFlowAction MapValue = new(Values.MapValue);

    public static readonly FlowActionFlowAction ReturnJson = new(Values.ReturnJson);

    public static readonly FlowActionFlowAction StoreVars = new(Values.StoreVars);

    public FlowActionFlowAction(string value)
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
    public static FlowActionFlowAction FromCustom(string value)
    {
        return new FlowActionFlowAction(value);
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

    public static bool operator ==(FlowActionFlowAction value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(FlowActionFlowAction value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(FlowActionFlowAction value) => value.Value;

    public static explicit operator FlowActionFlowAction(string value) => new(value);

    internal class FlowActionFlowActionSerializer : JsonConverter<FlowActionFlowAction>
    {
        public override FlowActionFlowAction Read(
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
            return new FlowActionFlowAction(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            FlowActionFlowAction value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override FlowActionFlowAction ReadAsPropertyName(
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
            return new FlowActionFlowAction(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            FlowActionFlowAction value,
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
        public const string BooleanCondition = "BOOLEAN_CONDITION";

        public const string DelayFlow = "DELAY_FLOW";

        public const string DoNothing = "DO_NOTHING";

        public const string ErrorMessage = "ERROR_MESSAGE";

        public const string MapValue = "MAP_VALUE";

        public const string ReturnJson = "RETURN_JSON";

        public const string StoreVars = "STORE_VARS";
    }
}
