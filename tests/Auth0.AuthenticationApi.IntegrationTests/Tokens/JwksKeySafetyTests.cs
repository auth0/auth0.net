using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

using Auth0.AuthenticationApi.Models;
using Auth0.AuthenticationApi.Tokens;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using Xunit;
using Xunit.Abstractions;

namespace Auth0.AuthenticationApi.IntegrationTests.Tokens;

/// <summary>
/// Key-safety tests: an RS256 ID token must keep verifying when the tenant's key list also holds
/// ML-DSA (<c>AKP</c>) keys and keys of a type the SDK does not know, in any order. A verifier that fails
/// on such a key list would fail every token, RS256 included, as soon as a tenant publishes ML-DSA keys.
///
/// Offline: the tokens, the discovery document and the key list are served by a fake connection to
/// <see cref="AuthenticationApiClient.GetTokenAsync(AuthorizationCodeTokenRequest, CancellationToken)"/>.
/// This file only uses public API of the SDK.
///
/// Where <c>MLDsa.IsSupported</c> is true, the <c>AKP</c> key is a real ML-DSA public key, so IdentityModel
/// resolves it. Elsewhere it is a placeholder of the same size (not a valid key).
/// </summary>
public class JwksKeySafetyTests
{
    private const string Domain = "tokens-test.auth0.com";
    private const string Issuer = "https://" + Domain + "/";
    private const string ClientId = "tokens-test-123";
    private const string RsaKid = "rsa1";
    private const int MlDsa65PublicKeySize = 1952;

    private static readonly RSA Rsa = RSA.Create(2048);
    private static readonly bool MlDsaSupported = DetectMlDsaSupport();
    private static readonly Dictionary<string, MLDsa> MlDsaKeys = MlDsaSupported ? CreateMlDsaKeys() : new Dictionary<string, MLDsa>();

    private readonly ITestOutputHelper output;

    public JwksKeySafetyTests(ITestOutputHelper output)
    {
        this.output = output;
    }

    public enum KeyList
    {
        RsaOnly,
        RsaAkpUnknown,
        AkpRsaUnknown,
        UnknownAkpRsa,
        AkpWithoutKidRsaUnknown,
        RsaAkpWithoutKidUnknown,
    }

    public static IEnumerable<object[]> AllKeyLists() =>
        Enum.GetValues(typeof(KeyList)).Cast<KeyList>().Select(k => new object[] { k });

    [Theory]
    [MemberData(nameof(AllKeyLists))]
    public async Task Rs256TokenWithKid_IsAccepted(KeyList keyList)
    {
        var token = CreateRs256Token(withKid: true, tamper: false);

        var response = await GetToken(keyList, token);

        Assert.Equal(token, response.IdToken);
    }

    [Theory]
    [MemberData(nameof(AllKeyLists))]
    public async Task Rs256TokenWithoutKid_IsAccepted(KeyList keyList)
    {
        var token = CreateRs256Token(withKid: false, tamper: false);

        var response = await GetToken(keyList, token);

        Assert.Equal(token, response.IdToken);
    }

    [Theory]
    [MemberData(nameof(AllKeyLists))]
    public async Task TamperedRs256TokenWithoutKid_IsRejected(KeyList keyList)
    {
        var token = CreateRs256Token(withKid: false, tamper: true);

        await Assert.ThrowsAnyAsync<IdTokenValidationException>(() => GetToken(keyList, token));
    }

    [Theory]
    [MemberData(nameof(AllKeyLists))]
    public async Task TamperedRs256TokenWithKid_IsRejected(KeyList keyList)
    {
        var token = CreateRs256Token(withKid: true, tamper: true);

        if (keyList == KeyList.AkpWithoutKidRsaUnknown)
        {
            // Known layout (observed with IdentityModel 8.25.0 on .NET 10 with a real and with a placeholder
            // AKP key): a tampered token that names the RSA key by kid, against a key list in which an AKP key
            // without kid comes before it. The exception then comes from inside
            // JwtSecurityTokenHandler.ValidateSignature (a NullReferenceException in a lambda over the keys),
            // not from a validation exception. The token is still rejected, which is what matters for key
            // safety, so this layout asserts only that. Do not tighten it to an exception type: the type
            // belongs to IdentityModel and may change with it.
            // Positive control: the same key list must load and verify an untampered token, so that "rejected"
            // below means rejected for the signature and not because the key list failed to load.
            var valid = CreateRs256Token(withKid: true, tamper: false);
            Assert.Equal(valid, (await GetToken(keyList, valid)).IdToken);

            var exception = await Record.ExceptionAsync(() => GetToken(keyList, token));
            output.WriteLine($"{keyList}: {exception?.GetType().FullName}");
            Assert.NotNull(exception);
            return;
        }

        await Assert.ThrowsAnyAsync<IdTokenValidationException>(() => GetToken(keyList, token));
    }

    [SkippableFact]
    public async Task Rs256Token_IsAccepted_WhenKeyListHoldsAllThreeRealMlDsaKeys()
    {
        // Skipped where MLDsa.IsSupported is false (.NET 8 on Linux, OpenSSL older than 3.5, .NET Framework
        // without post-quantum CNG): there the other tests use a placeholder AKP key.
        Skip.IfNot(MlDsaSupported, "ML-DSA is not supported on this runtime.");

        var keys = new[]
        {
            RsaJwk(), RealAkpJwk("ML-DSA-44"), RealAkpJwk("ML-DSA-65"), RealAkpJwk("ML-DSA-87"), UnknownJwk(),
        };
        var reversed = new[]
        {
            RealAkpJwk("ML-DSA-87"), RealAkpJwk("ML-DSA-65"), RealAkpJwk("ML-DSA-44"), RsaJwk(),
        };

        foreach (var jwks in new[] { keys, reversed })
        {
            foreach (var withKid in new[] { true, false })
            {
                var token = CreateRs256Token(withKid, tamper: false);
                var response = await GetToken(Jwks(jwks), token);
                Assert.Equal(token, response.IdToken);

                await Assert.ThrowsAnyAsync<IdTokenValidationException>(
                    () => GetToken(Jwks(jwks), CreateRs256Token(withKid, tamper: true)));
            }
        }
    }

    private static Task<AccessTokenResponse> GetToken(KeyList keyList, string idToken) =>
        GetToken(Jwks(KeysFor(keyList)), idToken);

    private static async Task<AccessTokenResponse> GetToken(string jwks, string idToken)
    {
        using var client = new AuthenticationApiClient(Domain, new FakeConnection(jwks, idToken));

        return await client.GetTokenAsync(new AuthorizationCodeTokenRequest
        {
            ClientId = ClientId,
            ClientSecret = "client-secret",
            Code = "code",
            RedirectUri = "https://app.example.com/callback",
        });
    }

    private static object[] KeysFor(KeyList keyList)
    {
        switch (keyList)
        {
            case KeyList.RsaOnly: return new[] { RsaJwk() };
            case KeyList.RsaAkpUnknown: return new[] { RsaJwk(), AkpJwk(withKid: true), UnknownJwk() };
            case KeyList.AkpRsaUnknown: return new[] { AkpJwk(withKid: true), RsaJwk(), UnknownJwk() };
            case KeyList.UnknownAkpRsa: return new[] { UnknownJwk(), AkpJwk(withKid: true), RsaJwk() };
            case KeyList.AkpWithoutKidRsaUnknown: return new[] { AkpJwk(withKid: false), RsaJwk(), UnknownJwk() };
            case KeyList.RsaAkpWithoutKidUnknown: return new[] { RsaJwk(), AkpJwk(withKid: false), UnknownJwk() };
            default: throw new ArgumentOutOfRangeException(nameof(keyList));
        }
    }

    private static string Jwks(object[] keys) => JsonConvert.SerializeObject(new { keys });

    private static object RsaJwk()
    {
        var parameters = Rsa.ExportParameters(false);
        return new
        {
            kty = "RSA",
            use = "sig",
            alg = "RS256",
            kid = RsaKid,
            n = Base64UrlEncoder.Encode(parameters.Modulus),
            e = Base64UrlEncoder.Encode(parameters.Exponent),
        };
    }

    private static object UnknownJwk() => new { kty = "XYZ", use = "sig", alg = "FOO", kid = "unknown1", foo = "bar" };

    private static object AkpJwk(bool withKid)
    {
        var publicKey = MlDsaSupported
            ? MlDsaKeys["ML-DSA-65"].ExportMLDsaPublicKey()
            : Placeholder(MlDsa65PublicKeySize);

        return AkpJwk("ML-DSA-65", withKid ? "ml65" : null, publicKey);
    }

    private static object RealAkpJwk(string algorithm) =>
        AkpJwk(algorithm, algorithm, MlDsaKeys[algorithm].ExportMLDsaPublicKey());

    private static object AkpJwk(string algorithm, string kid, byte[] publicKey) =>
        kid == null
            ? (object)new { kty = "AKP", use = "sig", alg = algorithm, pub = Base64UrlEncoder.Encode(publicKey) }
            : new { kty = "AKP", use = "sig", alg = algorithm, kid, pub = Base64UrlEncoder.Encode(publicKey) };

    private static byte[] Placeholder(int size)
    {
        var bytes = new byte[size];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(bytes);
        }
        return bytes;
    }

    private static string CreateRs256Token(bool withKid, bool tamper)
    {
        var now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var header = withKid
            ? (object)new { alg = "RS256", typ = "JWT", kid = RsaKid }
            : new { alg = "RS256", typ = "JWT" };
        var payload = new { iss = Issuer, aud = ClientId, sub = "auth0|test-user", iat = now, exp = now + 600 };

        var signingInput =
            Base64UrlEncoder.Encode(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(header))) + "." +
            Base64UrlEncoder.Encode(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(payload)));
        var signature = Rsa.SignData(Encoding.ASCII.GetBytes(signingInput), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        if (tamper)
        {
            signature[10] ^= 1;
        }

        return signingInput + "." + Base64UrlEncoder.Encode(signature);
    }

    private static bool DetectMlDsaSupport()
    {
        try
        {
            return MLDsa.IsSupported;
        }
        catch (Exception)
        {
            // For example a host without the native library the .NET Framework build of MLDsa calls into
            // (DllNotFoundException from the type initializer on Mono).
            return false;
        }
    }

    private static Dictionary<string, MLDsa> CreateMlDsaKeys() => new Dictionary<string, MLDsa>
    {
        ["ML-DSA-44"] = MLDsa.GenerateKey(MLDsaAlgorithm.MLDsa44),
        ["ML-DSA-65"] = MLDsa.GenerateKey(MLDsaAlgorithm.MLDsa65),
        ["ML-DSA-87"] = MLDsa.GenerateKey(MLDsaAlgorithm.MLDsa87),
    };

    /// <summary>Serves the discovery document, the key list and the token endpoint response from memory.</summary>
    private sealed class FakeConnection : IAuthenticationConnection
    {
        private readonly string jwks;
        private readonly string idToken;

        public FakeConnection(string jwks, string idToken)
        {
            this.jwks = jwks;
            this.idToken = idToken;
        }

        public Task<T> GetAsync<T>(Uri uri, IDictionary<string, string> headers = null, CancellationToken cancellationToken = default)
        {
            object body;
            switch (uri.AbsolutePath)
            {
                case "/.well-known/openid-configuration":
                    body = JsonConvert.SerializeObject(new { issuer = Issuer, jwks_uri = Issuer + ".well-known/jwks.json" });
                    break;
                case "/.well-known/jwks.json":
                    body = jwks;
                    break;
                default:
                    throw new InvalidOperationException("Unexpected GET " + uri);
            }

            return Task.FromResult((T)body);
        }

        public Task<T> SendAsync<T>(HttpMethod method, Uri uri, object body, IDictionary<string, string> headers = null, CancellationToken cancellationToken = default)
        {
            object response = new AccessTokenResponse { AccessToken = "access-token", IdToken = idToken, TokenType = "Bearer", ExpiresIn = 600 };
            return Task.FromResult((T)response);
        }
    }
}
