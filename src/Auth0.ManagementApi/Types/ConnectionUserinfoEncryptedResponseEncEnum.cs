using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(
    typeof(ConnectionUserinfoEncryptedResponseEncEnum.ConnectionUserinfoEncryptedResponseEncEnumSerializer)
)]
[Serializable]
public readonly record struct ConnectionUserinfoEncryptedResponseEncEnum : IStringEnum
{
    public static readonly ConnectionUserinfoEncryptedResponseEncEnum A128CbcHs256 = new(
        Values.A128CbcHs256
    );

    public static readonly ConnectionUserinfoEncryptedResponseEncEnum A192CbcHs384 = new(
        Values.A192CbcHs384
    );

    public static readonly ConnectionUserinfoEncryptedResponseEncEnum A256CbcHs512 = new(
        Values.A256CbcHs512
    );

    public static readonly ConnectionUserinfoEncryptedResponseEncEnum A128Gcm = new(Values.A128Gcm);

    public static readonly ConnectionUserinfoEncryptedResponseEncEnum A192Gcm = new(Values.A192Gcm);

    public static readonly ConnectionUserinfoEncryptedResponseEncEnum A256Gcm = new(Values.A256Gcm);

    public ConnectionUserinfoEncryptedResponseEncEnum(string value)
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
    public static ConnectionUserinfoEncryptedResponseEncEnum FromCustom(string value)
    {
        return new ConnectionUserinfoEncryptedResponseEncEnum(value);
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
        ConnectionUserinfoEncryptedResponseEncEnum value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        ConnectionUserinfoEncryptedResponseEncEnum value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(ConnectionUserinfoEncryptedResponseEncEnum value) =>
        value.Value;

    public static explicit operator ConnectionUserinfoEncryptedResponseEncEnum(string value) =>
        new(value);

    internal class ConnectionUserinfoEncryptedResponseEncEnumSerializer
        : JsonConverter<ConnectionUserinfoEncryptedResponseEncEnum>
    {
        public override ConnectionUserinfoEncryptedResponseEncEnum Read(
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
            return new ConnectionUserinfoEncryptedResponseEncEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ConnectionUserinfoEncryptedResponseEncEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ConnectionUserinfoEncryptedResponseEncEnum ReadAsPropertyName(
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
            return new ConnectionUserinfoEncryptedResponseEncEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ConnectionUserinfoEncryptedResponseEncEnum value,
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
        public const string A128CbcHs256 = "A128CBC-HS256";

        public const string A192CbcHs384 = "A192CBC-HS384";

        public const string A256CbcHs512 = "A256CBC-HS512";

        public const string A128Gcm = "A128GCM";

        public const string A192Gcm = "A192GCM";

        public const string A256Gcm = "A256GCM";
    }
}
