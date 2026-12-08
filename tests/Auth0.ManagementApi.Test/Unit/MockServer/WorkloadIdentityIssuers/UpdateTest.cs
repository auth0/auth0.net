using Auth0.ManagementApi;
using Auth0.ManagementApi.Test.Unit.MockServer;
using Auth0.ManagementApi.Test.Utils;
using NUnit.Framework;

namespace Auth0.ManagementApi.Test.Unit.MockServer.WorkloadIdentityIssuers;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class UpdateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {}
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
                    .WithPath("/workload-identity-issuers/issuer_id")
                    .WithHeader("Content-Type", "application/json")
                    .UsingPatch()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.WorkloadIdentityIssuers.UpdateAsync(
            "issuer_id",
            new UpdateWorkloadIdentityIssuerRequestContent()
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
