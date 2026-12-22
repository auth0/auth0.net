using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(
    typeof(ConnectionIdTokenEncryptedResponseEncEnum.ConnectionIdTokenEncryptedResponseEncEnumSerializer)
)]
[Serializable]
public readonly record struct ConnectionIdTokenEncryptedResponseEncEnum : IStringEnum
{
    public static readonly ConnectionIdTokenEncryptedResponseEncEnum A128CbcHs256 = new(
        Values.A128CbcHs256
    );

    public static readonly ConnectionIdTokenEncryptedResponseEncEnum A192CbcHs384 = new(
        Values.A192CbcHs384
    );

    public static readonly ConnectionIdTokenEncryptedResponseEncEnum A256CbcHs512 = new(
        Values.A256CbcHs512
    );

    public static readonly ConnectionIdTokenEncryptedResponseEncEnum A128Gcm = new(Values.A128Gcm);

    public static readonly ConnectionIdTokenEncryptedResponseEncEnum A192Gcm = new(Values.A192Gcm);

    public static readonly ConnectionIdTokenEncryptedResponseEncEnum A256Gcm = new(Values.A256Gcm);

    public ConnectionIdTokenEncryptedResponseEncEnum(string value)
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
    public static ConnectionIdTokenEncryptedResponseEncEnum FromCustom(string value)
    {
        return new ConnectionIdTokenEncryptedResponseEncEnum(value);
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
        ConnectionIdTokenEncryptedResponseEncEnum value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        ConnectionIdTokenEncryptedResponseEncEnum value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(ConnectionIdTokenEncryptedResponseEncEnum value) =>
        value.Value;

    public static explicit operator ConnectionIdTokenEncryptedResponseEncEnum(string value) =>
        new(value);

    internal class ConnectionIdTokenEncryptedResponseEncEnumSerializer
        : JsonConverter<ConnectionIdTokenEncryptedResponseEncEnum>
    {
        public override ConnectionIdTokenEncryptedResponseEncEnum Read(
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
            return new ConnectionIdTokenEncryptedResponseEncEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ConnectionIdTokenEncryptedResponseEncEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ConnectionIdTokenEncryptedResponseEncEnum ReadAsPropertyName(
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
            return new ConnectionIdTokenEncryptedResponseEncEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ConnectionIdTokenEncryptedResponseEncEnum value,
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
