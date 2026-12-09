using Auth0.ManagementApi.Branding.Phone;
using Auth0.ManagementApi.Test.Unit.MockServer;
using Auth0.ManagementApi.Test.Utils;
using NUnit.Framework;

namespace Auth0.ManagementApi.Test.Unit.MockServer.Branding.Phone.Templates;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ResetTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {}
            """;

        const string mockResponse = """
            {
              "id": "id",
              "channel": "channel",
              "customizable": true,
              "tenant": "tenant",
              "content": {
                "syntax": "syntax",
                "from": "from",
                "body": {
                  "text": "text",
                  "voice": "voice"
                }
              },
              "type": "otp_verify",
              "disabled": true,
              "created_at": "2024-01-15T09:30:00.000Z",
              "updated_at": "2024-01-15T09:30:00.000Z"
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/branding/phone/templates/id/reset")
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

        var response = await Client.Branding.Phone.Templates.ResetAsync(
            "id",
            new ResetPhoneTemplateRequestContent()
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
