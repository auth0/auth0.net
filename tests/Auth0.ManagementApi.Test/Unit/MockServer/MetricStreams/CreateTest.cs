using Auth0.ManagementApi;
using Auth0.ManagementApi.Test.Unit.MockServer;
using Auth0.ManagementApi.Test.Utils;
using NUnit.Framework;

namespace Auth0.ManagementApi.Test.Unit.MockServer.MetricStreams;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class CreateTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string requestJson = """
            {
              "name": "name",
              "subscriptions": [
                {
                  "metric_type": "auth0.api_request.count"
                }
              ],
              "destination": {
                "type": "datadog",
                "configuration": {
                  "site": "site",
                  "api_key": "api_key"
                }
              }
            }
            """;

        const string mockResponse = """
            {
              "id": "id",
              "name": "name",
              "subscriptions": [
                {
                  "metric_type": "auth0.api_request.count"
                }
              ],
              "status": "enabled",
              "created_at": "2024-01-15T09:30:00.000Z",
              "updated_at": "2024-01-15T09:30:00.000Z",
              "destination": {
                "type": "datadog",
                "configuration": {
                  "site": "site"
                }
              }
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/metric-streams")
                    .UsingPost()
                    .WithBodyAsJson(requestJson)
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var response = await Client.MetricStreams.CreateAsync(
            new CreateMetricStreamDatadogRequestContent
            {
                Name = "name",
                Subscriptions = new List<MetricTypes>()
                {
                    new MetricTypes
                    {
                        MetricType = MetricStreamMetricTypeEnum.Auth0ApiRequestCount,
                    },
                },
                Destination = new DatadogMetricStreamDestination
                {
                    Type = DatadogDestinationTypeEnum.Datadog,
                    Configuration = new DatadogMetricStreamConfiguration
                    {
                        Site = "site",
                        ApiKey = "api_key",
                    },
                },
            }
        );
        JsonAssert.AreEqual(response, mockResponse);
    }
}
