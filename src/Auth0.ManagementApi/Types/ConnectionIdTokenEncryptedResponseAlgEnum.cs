using Auth0.ManagementApi.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Auth0.ManagementApi;

[JsonConverter(
    typeof(ConnectionIdTokenEncryptedResponseAlgEnum.ConnectionIdTokenEncryptedResponseAlgEnumSerializer)
)]
[Serializable]
public readonly record struct ConnectionIdTokenEncryptedResponseAlgEnum : IStringEnum
{
    public static readonly ConnectionIdTokenEncryptedResponseAlgEnum RsaOaep256 = new(
        Values.RsaOaep256
    );

    public static readonly ConnectionIdTokenEncryptedResponseAlgEnum RsaOaep384 = new(
        Values.RsaOaep384
    );

    public static readonly ConnectionIdTokenEncryptedResponseAlgEnum RsaOaep512 = new(
        Values.RsaOaep512
    );

    public static readonly ConnectionIdTokenEncryptedResponseAlgEnum EcdhEs = new(Values.EcdhEs);

    public static readonly ConnectionIdTokenEncryptedResponseAlgEnum EcdhEsA128Kw = new(
        Values.EcdhEsA128Kw
    );

    public static readonly ConnectionIdTokenEncryptedResponseAlgEnum EcdhEsA192Kw = new(
        Values.EcdhEsA192Kw
    );

    public static readonly ConnectionIdTokenEncryptedResponseAlgEnum EcdhEsA256Kw = new(
        Values.EcdhEsA256Kw
    );

    public ConnectionIdTokenEncryptedResponseAlgEnum(string value)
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
    public static ConnectionIdTokenEncryptedResponseAlgEnum FromCustom(string value)
    {
        return new ConnectionIdTokenEncryptedResponseAlgEnum(value);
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
        ConnectionIdTokenEncryptedResponseAlgEnum value1,
        string value2
    ) => value1.Value.Equals(value2);

    public static bool operator !=(
        ConnectionIdTokenEncryptedResponseAlgEnum value1,
        string value2
    ) => !value1.Value.Equals(value2);

    public static explicit operator string(ConnectionIdTokenEncryptedResponseAlgEnum value) =>
        value.Value;

    public static explicit operator ConnectionIdTokenEncryptedResponseAlgEnum(string value) =>
        new(value);

    internal class ConnectionIdTokenEncryptedResponseAlgEnumSerializer
        : JsonConverter<ConnectionIdTokenEncryptedResponseAlgEnum>
    {
        public override ConnectionIdTokenEncryptedResponseAlgEnum Read(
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
            return new ConnectionIdTokenEncryptedResponseAlgEnum(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ConnectionIdTokenEncryptedResponseAlgEnum value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ConnectionIdTokenEncryptedResponseAlgEnum ReadAsPropertyName(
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
            return new ConnectionIdTokenEncryptedResponseAlgEnum(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ConnectionIdTokenEncryptedResponseAlgEnum value,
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
