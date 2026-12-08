using Auth0.ManagementApi;
using Auth0.ManagementApi.Test.Unit.MockServer;
using Auth0.ManagementApi.Test.Utils;
using NUnit.Framework;

namespace Auth0.ManagementApi.Test.Unit.MockServer.WorkloadIdentityIssuers;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CreateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "issuer": "issuer",
              "jwks_uri": "jwks_uri"
            }
            """;

        const string mockResponse = """
            {
              "display_name": "display_name",
              "issuer": "issuer",
              "jwks_uri": "jwks_uri",
              "mappings": [
                {
                  "source_claim": "source_claim",
                  "target_claim": "target_claim"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/workload-identity-issuers")
                    .WithHeader("Content-Type", "application/json")
                    .UsingPost()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.WorkloadIdentityIssuers.CreateAsync(
            new CreateWorkloadIdentityIssuerRequestContent
            {
                Issuer = "issuer",
                JwksUri = "jwks_uri",
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
