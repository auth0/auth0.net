using Auth0.ManagementApi;
using Auth0.ManagementApi.Test.Unit.MockServer;
using NUnit.Framework;

namespace Auth0.ManagementApi.Test.Unit.MockServer.Roles;

[TestFixture]
[Parallelizable(ParallelScope.Self)]
public class ListTest : BaseMockServerTest
{
    [NUnit.Framework.Test]
    public async Task MockServerTest()
    {
        const string mockResponse = """
            {
              "start": 1.1,
              "limit": 1.1,
              "total": 1.1,
              "total_is_capped": true,
              "roles": [
                {
                  "id": "id",
                  "name": "name",
                  "description": "description",
                  "type": "tenant",
                  "owner_id": "owner_id"
                }
              ]
            }
            """;

        Server
            .Given(
                WireMock
                    .RequestBuilders.Request.Create()
                    .WithPath("/roles")
                    .WithParam("per_page", "1")
                    .WithParam("page", "1")
                    .WithParam("name_filter", "name_filter")
                    .WithParam("type", "tenant")
                    .WithParam("owner_id", "owner_id")
                    .UsingGet()
            )
            .RespondWith(
                WireMock
                    .ResponseBuilders.Response.Create()
                    .WithStatusCode(200)
                    .WithBody(mockResponse)
            );

        var items = await Client.Roles.ListAsync(
            new ListRolesRequestParameters
            {
                PerPage = 1,
                Page = 1,
                IncludeTotals = true,
                NameFilter = "name_filter",
                Type = RoleTypeEnum.Tenant,
                OwnerId = "owner_id",
            }
        );
        await foreach (var item in items)
        {
            Assert.That(item, Is.Not.Null);
            break; // Only check the first item
        }
    }
}
