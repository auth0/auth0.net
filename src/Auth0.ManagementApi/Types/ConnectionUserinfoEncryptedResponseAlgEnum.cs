using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(
    typeof(ConnectionUserinfoEncryptedResponseAlgEnum.ConnectionUserinfoEncryptedResponseAlgEnumSerializer)
)]
[Serializable]
public readonly record struct ConnectionUserinfoEncryptedResponseAlgEnum : IStringEnum
{
    public static readonly ConnectionUserinfoEncryptedResponseAlgEnum RsaOaep256 = new(
        Values.RsaOaep256
    );

    public static readonly ConnectionUserinfoEncryptedResponseAlgEnum RsaOaep384 = new(
        Values.RsaOaep384
    );

    public static readonly ConnectionUserinfoEncryptedResponseAlgEnum RsaOaep512 = new(
        Values.RsaOaep512
    );

    public static readonly ConnectionUserinfoEncryptedResponseAlgEnum EcdhEs = new(Values.EcdhEs);

    public static readonly ConnectionUserinfoEncryptedResponseAlgEnum EcdhEsA128Kw = new(
        Values.EcdhEsA128Kw
    );

    public static readonly ConnectionUserinfoEncryptedResponseAlgEnum EcdhEsA192Kw = new(
        Values.EcdhEsA192Kw
    );

    public static readonly ConnectionUserinfoEncryptedResponseAlgEnum EcdhEsA256Kw = new(
        Values.EcdhEsA256Kw
    );

    public ConnectionUserinfoEncryptedResponseAlgEnum(string value)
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
    public static ConnectionUserinfoEncryptedResponseAlgEnum FromCustom(string value)
    {
        return new ConnectionUserinfoEncryptedResponseAlgEnum(value);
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
        ConnectionUserinfoEncryptedResponseAlgEnum value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        ConnectionUserinfoEncryptedResponseAlgEnum value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(ConnectionUserinfoEncryptedResponseAlgEnum value) =>
        value.Value;

    public static explicit operator ConnectionUserinfoEncryptedResponseAlgEnum(string value) =>
        new(value);

    internal class ConnectionUserinfoEncryptedResponseAlgEnumSerializer
        : JsonConverter<ConnectionUserinfoEncryptedResponseAlgEnum>
    {
        public override ConnectionUserinfoEncryptedResponseAlgEnum Read(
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
            return new ConnectionUserinfoEncryptedResponseAlgEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ConnectionUserinfoEncryptedResponseAlgEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ConnectionUserinfoEncryptedResponseAlgEnum ReadAsPropertyName(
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
            return new ConnectionUserinfoEncryptedResponseAlgEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ConnectionUserinfoEncryptedResponseAlgEnum value,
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
        public const string RsaOaep256 = "RSA-OAEP-256";

        public const string RsaOaep384 = "RSA-OAEP-384";

        public const string RsaOaep512 = "RSA-OAEP-512";

        public const string EcdhEs = "ECDH-ES";

        public const string EcdhEsA128Kw = "ECDH-ES+A128KW";

        public const string EcdhEsA192Kw = "ECDH-ES+A192KW";

        public const string EcdhEsA256Kw = "ECDH-ES+A256KW";
    }
}
