# Reference
## Actions
<details><summary><code>client.Actions.<a href="/src/Auth0.ManagementApi/Actions/ActionsClient.cs">ListAsync</a>(ListActionsRequestParameters { ... }) -> Pager&lt;Action&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve all actions.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.ListAsync(
    new ListActionsRequestParameters
    {
        TriggerId = ActionTriggerTypeEnum.PostLogin,
        ActionName = "actionName",
        Deployed = true,
        Page = 1,
        PerPage = 1,
        Installed = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListActionsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Actions.<a href="/src/Auth0.ManagementApi/Actions/ActionsClient.cs">CreateAsync</a>(CreateActionRequestContent { ... }) -> WithRawResponseTask&lt;CreateActionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create an action. Once an action is created, it must be deployed, and then bound to a trigger before it will be executed as part of a flow.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.CreateAsync(
    new CreateActionRequestContent
    {
        Name = "name",
        SupportedTriggers = new List<ActionTrigger>()
        {
            new ActionTrigger { Id = ActionTriggerTypeEnum.PostLogin },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateActionRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Actions.<a href="/src/Auth0.ManagementApi/Actions/ActionsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetActionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve an action by its ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the action to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Actions.<a href="/src/Auth0.ManagementApi/Actions/ActionsClient.cs">DeleteAsync</a>(id, DeleteActionRequestParameters { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes an action and all of its associated versions. An action must be unbound from all triggers before it can be deleted.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.DeleteAsync("id", new DeleteActionRequestParameters { Force = true });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the action to delete.
    
</dd>
</dl>

<dl>
<dd>

**request:** `DeleteActionRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Actions.<a href="/src/Auth0.ManagementApi/Actions/ActionsClient.cs">UpdateAsync</a>(id, UpdateActionRequestContent { ... }) -> WithRawResponseTask&lt;UpdateActionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update an existing action. If this action is currently bound to a trigger, updating it will **not** affect any user flows until the action is deployed.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.UpdateAsync("id", new UpdateActionRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the action to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateActionRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Actions.<a href="/src/Auth0.ManagementApi/Actions/ActionsClient.cs">DeployAsync</a>(id) -> WithRawResponseTask&lt;DeployActionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deploy an action. Deploying an action will create a new immutable version of the action. If the action is currently bound to a trigger, then the system will begin executing the newly deployed version of the action immediately. Otherwise, the action will only be executed as a part of a flow once it is bound to that flow.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.DeployAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of an action.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Actions.<a href="/src/Auth0.ManagementApi/Actions/ActionsClient.cs">TestAsync</a>(id, TestActionRequestContent { ... }) -> WithRawResponseTask&lt;TestActionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Test an action. After updating an action, it can be tested prior to being deployed to ensure it behaves as expected.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.TestAsync(
    "id",
    new TestActionRequestContent
    {
        Payload = new Dictionary<string, object?>() { { "key", "value" } },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the action to test.
    
</dd>
</dl>

<dl>
<dd>

**request:** `TestActionRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Agents
<details><summary><code>client.Agents.<a href="/src/Auth0.ManagementApi/Agents/AgentsClient.cs">ListAsync</a>(ListAgentsRequestParameters { ... }) -> Pager&lt;AgentResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get agents
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Agents.ListAsync(new ListAgentsRequestParameters { From = "from", Take = 1 });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListAgentsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Agents.<a href="/src/Auth0.ManagementApi/Agents/AgentsClient.cs">CreateAsync</a>(CreateAgentRequestContent { ... }) -> WithRawResponseTask&lt;AgentResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create an agent
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Agents.CreateAsync(new CreateAgentRequestContent { Name = "name" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateAgentRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Agents.<a href="/src/Auth0.ManagementApi/Agents/AgentsClient.cs">ReadAsync</a>(id) -> WithRawResponseTask&lt;AgentResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get an agent
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Agents.ReadAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The agent ID
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Agents.<a href="/src/Auth0.ManagementApi/Agents/AgentsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete an agent
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Agents.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The agent ID
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Agents.<a href="/src/Auth0.ManagementApi/Agents/AgentsClient.cs">UpdateAsync</a>(id, PatchAgentRequestParameters { ... }) -> WithRawResponseTask&lt;AgentResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update an agent
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Agents.UpdateAsync("id", new PatchAgentRequestParameters());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The agent ID
    
</dd>
</dl>

<dl>
<dd>

**request:** `PatchAgentRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Branding
<details><summary><code>client.Branding.<a href="/src/Auth0.ManagementApi/Branding/BrandingClient.cs">GetAsync</a>() -> WithRawResponseTask&lt;GetBrandingResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve branding settings.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.GetAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Branding.<a href="/src/Auth0.ManagementApi/Branding/BrandingClient.cs">UpdateAsync</a>(UpdateBrandingRequestContent { ... }) -> WithRawResponseTask&lt;UpdateBrandingResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update branding settings.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.UpdateAsync(new UpdateBrandingRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateBrandingRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## ClientGrants
<details><summary><code>client.ClientGrants.<a href="/src/Auth0.ManagementApi/ClientGrants/ClientGrantsClient.cs">ListAsync</a>(ListClientGrantsRequestParameters { ... }) -> Pager&lt;ClientGrantResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of [client grants](https://auth0.com/docs/get-started/applications/application-access-to-apis-client-grants), including the scopes associated with the application/API pair.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ClientGrants.ListAsync(
    new ListClientGrantsRequestParameters
    {
        IncludeTotals = true,
        From = "from",
        Take = 1,
        Audience = "audience",
        ClientId = "client_id",
        AllowAnyOrganization = true,
        SubjectType = ClientGrantSubjectTypeEnum.Client,
        DefaultFor = ClientGrantDefaultForEnum.ThirdPartyClients,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListClientGrantsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ClientGrants.<a href="/src/Auth0.ManagementApi/ClientGrants/ClientGrantsClient.cs">CreateAsync</a>(CreateClientGrantRequestContent { ... }) -> WithRawResponseTask&lt;CreateClientGrantResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a client grant for a machine-to-machine login flow. To learn more, read [Client Credential Flow](https://www.auth0.com/docs/get-started/authentication-and-authorization-flow/client-credentials-flow).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ClientGrants.CreateAsync(
    new CreateClientGrantRequestContent { Audience = "audience" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateClientGrantRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ClientGrants.<a href="/src/Auth0.ManagementApi/ClientGrants/ClientGrantsClient.cs">SearchAsync</a>(SearchClientGrantsRequestParameters { ... }) -> Pager&lt;ClientGrantResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Search client grants using SCIM or Lucene filter syntax with low-latency, eventually consistent results. Use the parser parameter to specify "scim" or "lucene" syntax (default: "lucene"). This endpoint provides an alternative to the standard GET /client-grants endpoint with better performance for complex queries.
Results may not reflect recent updates immediately.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ClientGrants.SearchAsync(
    new SearchClientGrantsRequestParameters
    {
        Q = "q",
        Parser = SearchParserEnum.Scim,
        Fields = "fields",
        IncludeFields = true,
        Take = 1,
        From = "from",
        Sort = ClientGrantSortFieldEnum.Audience,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SearchClientGrantsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ClientGrants.<a href="/src/Auth0.ManagementApi/ClientGrants/ClientGrantsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetClientGrantResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a single [client grant](https://auth0.com/docs/get-started/applications/application-access-to-apis-client-grants), including the
scopes associated with the application/API pair.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ClientGrants.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the client grant to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ClientGrants.<a href="/src/Auth0.ManagementApi/ClientGrants/ClientGrantsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete the [Client Credential Flow](https://www.auth0.com/docs/get-started/authentication-and-authorization-flow/client-credentials-flow) from your machine-to-machine application.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ClientGrants.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the client grant to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ClientGrants.<a href="/src/Auth0.ManagementApi/ClientGrants/ClientGrantsClient.cs">UpdateAsync</a>(id, UpdateClientGrantRequestContent { ... }) -> WithRawResponseTask&lt;UpdateClientGrantResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update a client grant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ClientGrants.UpdateAsync("id", new UpdateClientGrantRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the client grant to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateClientGrantRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## ClientProfiles
<details><summary><code>client.ClientProfiles.<a href="/src/Auth0.ManagementApi/ClientProfiles/ClientProfilesClient.cs">ListAsync</a>(ListClientProfilesRequestParameters { ... }) -> Pager&lt;ClientProfile&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a paginated list of client profiles for the tenant. Uses checkpoint pagination: pass the <code>next</code> cursor from a previous response as the <code>from</code> query parameter to retrieve the following page.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ClientProfiles.ListAsync(
    new ListClientProfilesRequestParameters { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListClientProfilesRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ClientProfiles.<a href="/src/Auth0.ManagementApi/ClientProfiles/ClientProfilesClient.cs">CreateAsync</a>(CreateClientProfileRequestContent { ... }) -> WithRawResponseTask&lt;ClientProfile&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a client profile. At most one profile is allowed per tenant in this release; attempting to create a second returns <code>409 Conflict</code>. The profile governs Dynamic CIMD clients matched by its <code>apply_policy</code> at runtime.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ClientProfiles.CreateAsync(
    new CreateClientProfileRequestContent
    {
        Name = "name",
        ClientConfiguration = new ClientProfileClientConfiguration(),
        ApplyPolicy = new ClientProfileApplyPolicy
        {
            ExternalMetadataType = ClientProfileApplyPolicyExternalMetadataTypeEnum.Cimd,
            ExternalMetadataCreatedBy =
                ClientProfileApplyPolicyExternalMetadataCreatedByEnum.Client,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateClientProfileRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ClientProfiles.<a href="/src/Auth0.ManagementApi/ClientProfiles/ClientProfilesClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;ClientProfile&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a single client profile by its identifier. Returns <code>404</code> if no profile with the given ID exists for the tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ClientProfiles.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the client profile.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ClientProfiles.<a href="/src/Auth0.ManagementApi/ClientProfiles/ClientProfilesClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a client profile. Idempotent: returns <code>204 No Content</code> whether or not a profile with the given ID existed. Deleting the profile removes fleet governance for matched clients immediately.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ClientProfiles.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the client profile.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ClientProfiles.<a href="/src/Auth0.ManagementApi/ClientProfiles/ClientProfilesClient.cs">UpdateAsync</a>(id, UpdateClientProfileRequestContent { ... }) -> WithRawResponseTask&lt;ClientProfile&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update a client profile. Supports partial updates at the top level (JSON Merge Patch); omitted top-level fields remain unchanged. Nested objects such as <code>client_configuration</code> must be supplied in full.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ClientProfiles.UpdateAsync("id", new UpdateClientProfileRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the client profile.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateClientProfileRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Clients
<details><summary><code>client.Clients.<a href="/src/Auth0.ManagementApi/Clients/ClientsClient.cs">ListAsync</a>(ListClientsRequestParameters { ... }) -> Pager&lt;Client&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve clients (applications and SSO integrations) matching provided filters. A list of fields to include or exclude may also be specified.
For more information, read [Applications in Auth0](https://www.auth0.com/docs/get-started/applications) and [Single Sign-On](https://www.auth0.com/docs/authenticate/single-sign-on).

- The following can be retrieved with any scope:
    `client_id`, `app_type`, `name`, and `description`.
- The following properties can only be retrieved with the `read:clients` or
    `read:client_keys` scope:
    `callbacks`, `oidc_logout`, `allowed_origins`,
    `web_origins`, `tenant`, `global`, `config_route`,
    `callback_url_template`, `jwt_configuration`,
    `jwt_configuration.lifetime_in_seconds`, `jwt_configuration.secret_encoded`,
    `jwt_configuration.scopes`, `jwt_configuration.alg`, `api_type`,
    `logo_uri`, `allowed_clients`, `owners`, `custom_login_page`,
    `custom_login_page_on`, `sso`, `addons`, `form_template`,
    `custom_login_page_codeview`, `resource_servers`, `client_metadata`,
    `mobile`, `mobile.android`, `mobile.ios`, `allowed_logout_urls`,
    `token_endpoint_auth_method`, `is_first_party`, `oidc_conformant`,
    `is_token_endpoint_ip_header_trusted`, `initiate_login_uri`, `grant_types`,
    `refresh_token`, `refresh_token.rotation_type`, `refresh_token.expiration_type`,
    `refresh_token.leeway`, `refresh_token.token_lifetime`, `refresh_token.policies`, `organization_usage`,
    `organization_require_behavior`.
- The following properties can only be retrieved with the
    `read:client_keys` or `read:client_credentials` scope:
    `encryption_key`, `encryption_key.pub`, `encryption_key.cert`,
    `client_secret`, `client_authentication_methods` and `signing_key`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Clients.ListAsync(
    new ListClientsRequestParameters
    {
        Fields = "fields",
        IncludeFields = true,
        Page = 1,
        PerPage = 1,
        IncludeTotals = true,
        IsGlobal = true,
        IsFirstParty = true,
        AppType = "app_type",
        ExternalClientId = "external_client_id",
        AgentId = "agent_id",
        WorkloadIdentityIssuerId = "workload_identity_issuer_id",
        Q = "q",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListClientsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Clients.<a href="/src/Auth0.ManagementApi/Clients/ClientsClient.cs">CreateAsync</a>(CreateClientRequestContent { ... }) -> WithRawResponseTask&lt;CreateClientResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a new client (application or SSO integration). For more information, read [Create Applications](https://www.auth0.com/docs/get-started/auth0-overview/create-applications)
[API Endpoints for Single Sign-On](https://www.auth0.com/docs/authenticate/single-sign-on/api-endpoints-for-single-sign-on).

Notes: 
- We recommend leaving the `client_secret` parameter unspecified to allow the generation of a safe secret.
- The `client_authentication_methods` and `token_endpoint_auth_method` properties are mutually exclusive. Use 
`client_authentication_methods` to configure the client with Private Key JWT authentication method. Otherwise, use `token_endpoint_auth_method`
to configure the client with client secret (basic or post) or with no authentication method (none).
- When using `client_authentication_methods` to configure the client with Private Key JWT authentication method, specify fully defined credentials. 
These credentials will be automatically enabled for Private Key JWT authentication on the client. 
- To configure `client_authentication_methods`, the `create:client_credentials` scope is required.
- To configure `client_authentication_methods`, the property `jwt_configuration.alg` must be set to RS256.

SSO Integrations created via this endpoint will accept login requests and share user profile information.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Clients.CreateAsync(new CreateClientRequestContent { Name = "name" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateClientRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Clients.<a href="/src/Auth0.ManagementApi/Clients/ClientsClient.cs">PreviewCimdMetadataAsync</a>(PreviewCimdMetadataRequestContent { ... }) -> WithRawResponseTask&lt;PreviewCimdMetadataResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>


      Fetches and validates a Client ID Metadata Document without creating a client.
      Returns the raw metadata and how it would be mapped to Auth0 client fields.
      This endpoint is useful for testing metadata URIs before creating CIMD clients.
    
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Clients.PreviewCimdMetadataAsync(
    new PreviewCimdMetadataRequestContent { ExternalClientId = "external_client_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PreviewCimdMetadataRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Clients.<a href="/src/Auth0.ManagementApi/Clients/ClientsClient.cs">RegisterCimdClientAsync</a>(RegisterCimdClientRequestContent { ... }) -> WithRawResponseTask&lt;RegisterCimdClientResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Idempotent registration for Client ID Metadata Document (CIMD) clients.
Uses external_client_id as the unique identifier for upsert operations.

**Create:** Returns 201 when a new client is created (requires `create:clients` scope).
**Update:** Returns 200 when an existing client is updated (requires `update:clients` scope).

This endpoint automatically:
- Fetches and validates the metadata document
- Maps CIMD fields to Auth0 client configuration
- Creates/rotates credentials from the JWKS
- Enforces CIMD security policies (HTTPS-only, no shared secrets)
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Clients.RegisterCimdClientAsync(
    new RegisterCimdClientRequestContent { ExternalClientId = "external_client_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RegisterCimdClientRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Clients.<a href="/src/Auth0.ManagementApi/Clients/ClientsClient.cs">SearchAsync</a>(SearchClientsRequestParameters { ... }) -> Pager&lt;ClientSearchResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Search clients using SCIM or Lucene filter syntax with low-latency, eventually consistent results.
Use the parser parameter to specify "scim" or "lucene" syntax (default: "lucene").
This endpoint provides an alternative to the standard GET /clients endpoint with better performance
for complex queries. Results may not reflect recent updates immediately.

- This endpoint only supports `read:clients` and `read:client_summary` scopes. The `read:client_keys` and `read:client_credentials` scopes are not supported.
- The following fields are never returned by this endpoint:
  - `client_secret`
  - `encryption_key`
  - `signing_keys`
  - `owners`
  - `addons`
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Clients.SearchAsync(
    new SearchClientsRequestParameters
    {
        Q = "q",
        Parser = SearchParserEnum.Scim,
        Fields = "fields",
        IncludeFields = true,
        Take = 1,
        From = "from",
        Sort = ClientSortFieldEnum.Name,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SearchClientsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Clients.<a href="/src/Auth0.ManagementApi/Clients/ClientsClient.cs">GetAsync</a>(id, GetClientRequestParameters { ... }) -> WithRawResponseTask&lt;GetClientResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve client details by ID. Clients are SSO connections or Applications linked with your Auth0 tenant. A list of fields to include or exclude may also be specified. 
For more information, read [Applications in Auth0](https://www.auth0.com/docs/get-started/applications) and [Single Sign-On](https://www.auth0.com/docs/authenticate/single-sign-on).

- The following properties can be retrieved with any of the scopes:
    `client_id`, `app_type`, `name`, and `description`.
- The following properties can only be retrieved with the `read:clients` or
    `read:client_keys` scopes:
    `callbacks`, `oidc_logout`, `allowed_origins`,
    `web_origins`, `tenant`, `global`, `config_route`,
    `callback_url_template`, `jwt_configuration`,
    `jwt_configuration.lifetime_in_seconds`, `jwt_configuration.secret_encoded`,
    `jwt_configuration.scopes`, `jwt_configuration.alg`, `api_type`,
    `logo_uri`, `allowed_clients`, `owners`, `custom_login_page`,
    `custom_login_page_on`, `sso`, `addons`, `form_template`,
    `custom_login_page_codeview`, `resource_servers`, `client_metadata`,
    `mobile`, `mobile.android`, `mobile.ios`, `allowed_logout_urls`,
    `token_endpoint_auth_method`, `is_first_party`, `oidc_conformant`,
    `is_token_endpoint_ip_header_trusted`, `initiate_login_uri`, `grant_types`,
    `refresh_token`, `refresh_token.rotation_type`, `refresh_token.expiration_type`,
    `refresh_token.leeway`, `refresh_token.token_lifetime`, `refresh_token.policies`, `organization_usage`,
    `organization_require_behavior`.
- The following properties can only be retrieved with the `read:client_keys` or `read:client_credentials` scopes:
    `encryption_key`, `encryption_key.pub`, `encryption_key.cert`,
    `client_secret`, `client_authentication_methods` and `signing_key`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Clients.GetAsync(
    "id",
    new GetClientRequestParameters { Fields = "fields", IncludeFields = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the client to retrieve.
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetClientRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Clients.<a href="/src/Auth0.ManagementApi/Clients/ClientsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a client and related configuration (rules, connections, etc).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Clients.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the client to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Clients.<a href="/src/Auth0.ManagementApi/Clients/ClientsClient.cs">UpdateAsync</a>(id, UpdateClientRequestContent { ... }) -> WithRawResponseTask&lt;UpdateClientResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates a client's settings. For more information, read [Applications in Auth0](https://www.auth0.com/docs/get-started/applications) and [Single Sign-On](https://www.auth0.com/docs/authenticate/single-sign-on).

Notes:
- The `client_secret` and `signing_key` attributes can only be updated with the `update:client_keys` scope.
- The `client_authentication_methods` and `token_endpoint_auth_method` properties are mutually exclusive. Use `client_authentication_methods` to configure the client with Private Key JWT authentication method. Otherwise, use `token_endpoint_auth_method` to configure the client with client secret (basic or post) or with no authentication method (none).
- When using `client_authentication_methods` to configure the client with Private Key JWT authentication method, only specify the credential IDs that were generated when creating the credentials on the client.
- To configure `client_authentication_methods`, the `update:client_credentials` scope is required.
- To configure `client_authentication_methods`, the property `jwt_configuration.alg` must be set to RS256.
- To change a client's `is_first_party` property to `false`, the `organization_usage` and `organization_require_behavior` properties must be unset.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Clients.UpdateAsync("id", new UpdateClientRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the client to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateClientRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Clients.<a href="/src/Auth0.ManagementApi/Clients/ClientsClient.cs">RotateSecretAsync</a>(id) -> WithRawResponseTask&lt;RotateClientSecretResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Rotate a client secret.

This endpoint cannot be used with clients configured with Private Key JWT authentication method (client_authentication_methods configured with private_key_jwt). The generated secret is NOT base64 encoded.

For more information, read [Rotate Client Secrets](https://www.auth0.com/docs/get-started/applications/rotate-client-secret).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Clients.RotateSecretAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the client that will rotate secrets.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## ConnectionProfiles
<details><summary><code>client.ConnectionProfiles.<a href="/src/Auth0.ManagementApi/ConnectionProfiles/ConnectionProfilesClient.cs">ListAsync</a>(ListConnectionProfileRequestParameters { ... }) -> Pager&lt;ConnectionProfile&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of Connection Profiles. This endpoint supports Checkpoint pagination.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ConnectionProfiles.ListAsync(
    new ListConnectionProfileRequestParameters { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListConnectionProfileRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ConnectionProfiles.<a href="/src/Auth0.ManagementApi/ConnectionProfiles/ConnectionProfilesClient.cs">CreateAsync</a>(CreateConnectionProfileRequestContent { ... }) -> WithRawResponseTask&lt;CreateConnectionProfileResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a Connection Profile.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ConnectionProfiles.CreateAsync(
    new CreateConnectionProfileRequestContent { Name = "name" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateConnectionProfileRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ConnectionProfiles.<a href="/src/Auth0.ManagementApi/ConnectionProfiles/ConnectionProfilesClient.cs">ListTemplatesAsync</a>() -> WithRawResponseTask&lt;ListConnectionProfileTemplateResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of Connection Profile Templates.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ConnectionProfiles.ListTemplatesAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ConnectionProfiles.<a href="/src/Auth0.ManagementApi/ConnectionProfiles/ConnectionProfilesClient.cs">GetTemplateAsync</a>(id) -> WithRawResponseTask&lt;GetConnectionProfileTemplateResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a Connection Profile Template.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ConnectionProfiles.GetTemplateAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the connection-profile-template to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ConnectionProfiles.<a href="/src/Auth0.ManagementApi/ConnectionProfiles/ConnectionProfilesClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetConnectionProfileResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details about a single Connection Profile specified by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ConnectionProfiles.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the connection-profile to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ConnectionProfiles.<a href="/src/Auth0.ManagementApi/ConnectionProfiles/ConnectionProfilesClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a single Connection Profile specified by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ConnectionProfiles.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the connection-profile to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ConnectionProfiles.<a href="/src/Auth0.ManagementApi/ConnectionProfiles/ConnectionProfilesClient.cs">UpdateAsync</a>(id, UpdateConnectionProfileRequestContent { ... }) -> WithRawResponseTask&lt;UpdateConnectionProfileResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update the details of a specific Connection Profile.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ConnectionProfiles.UpdateAsync("id", new UpdateConnectionProfileRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the connection profile to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateConnectionProfileRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Connections
<details><summary><code>client.Connections.<a href="/src/Auth0.ManagementApi/Connections/ConnectionsClient.cs">ListAsync</a>(ListConnectionsQueryParameters { ... }) -> Pager&lt;ConnectionForList&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves detailed list of all [connections](https://auth0.com/docs/authenticate/identity-providers) that match the specified strategy. If no strategy is provided, all connections within your tenant are retrieved. This action can accept a list of fields to include or exclude from the resulting list of connections. 

This endpoint supports two types of pagination:

- Offset pagination
- Checkpoint pagination

Checkpoint pagination must be used if you need to retrieve more than 1000 connections.

**Checkpoint Pagination**

To search by checkpoint, use the following parameters:

- `from`: Optional id from which to start selection.
- `take`: The total amount of entries to retrieve when using the from parameter. Defaults to 50.

**Note**: The first time you call this endpoint using checkpoint pagination, omit the `from` parameter. If there are more results, a `next` value is included in the response. You can use this for subsequent API calls. When `next` is no longer included in the response, no pages are remaining.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.ListAsync(
    new ListConnectionsQueryParameters
    {
        IncludeTotals = true,
        From = "from",
        Take = 1,
        Strategy = new List<ConnectionStrategyEnum?>() { ConnectionStrategyEnum.Ad },
        Name = "name",
        Fields = "fields",
        IncludeFields = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListConnectionsQueryParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.<a href="/src/Auth0.ManagementApi/Connections/ConnectionsClient.cs">CreateAsync</a>(CreateConnectionRequestContent { ... }) -> WithRawResponseTask&lt;CreateConnectionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a new connection according to the JSON object received in `body`.

**Note:** If a connection with the same name was recently deleted and had a large number of associated users, the deletion may still be processing. Creating a new connection with that name before the deletion completes may fail or produce unexpected results.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.CreateAsync(
    new CreateConnectionRequestContent
    {
        Name = "name",
        Strategy = ConnectionIdentityProviderEnum.Ad,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateConnectionRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.<a href="/src/Auth0.ManagementApi/Connections/ConnectionsClient.cs">GetAsync</a>(id, GetConnectionRequestParameters { ... }) -> WithRawResponseTask&lt;GetConnectionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details for a specified [connection](https://auth0.com/docs/authenticate/identity-providers) along with options that can be used for identity provider configuration.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.GetAsync(
    "id",
    new GetConnectionRequestParameters { Fields = "fields", IncludeFields = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection to retrieve
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetConnectionRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.<a href="/src/Auth0.ManagementApi/Connections/ConnectionsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Removes a specific [connection](https://auth0.com/docs/authenticate/identity-providers) from your tenant. This action cannot be undone. Once removed, users can no longer use this connection to authenticate.

**Note:** If your connection has a large amount of users associated with it, please be aware that this operation can be long running after the response is returned and may impact concurrent [create connection](https://auth0.com/docs/api/management/v2/connections/post-connections) requests, if they use an identical connection name.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection to delete
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.<a href="/src/Auth0.ManagementApi/Connections/ConnectionsClient.cs">UpdateAsync</a>(id, UpdateConnectionRequestContent { ... }) -> WithRawResponseTask&lt;UpdateConnectionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update details for a specific [connection](https://auth0.com/docs/authenticate/identity-providers), including option properties for identity provider configuration.

**Note**: If you use the `options` parameter, the entire `options` object is overridden. To avoid partial data or other issues, ensure all parameters are present when using this option. If any options are unspecified, the default will be used, even if it differs from the existing value.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.UpdateAsync("id", new UpdateConnectionRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection to update
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateConnectionRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.<a href="/src/Auth0.ManagementApi/Connections/ConnectionsClient.cs">CheckStatusAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves the status of an ad/ldap connection referenced by its `ID`. `200 OK` http status code response is returned  when the connection is online, otherwise a `404` status code is returned along with an error message
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.CheckStatusAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the connection to check
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## CustomDomains
<details><summary><code>client.CustomDomains.<a href="/src/Auth0.ManagementApi/CustomDomains/CustomDomainsClient.cs">ListAsync</a>(ListCustomDomainsRequestParameters { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;CustomDomain&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details on [custom domains](https://auth0.com/docs/custom-domains).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CustomDomains.ListAsync(
    new ListCustomDomainsRequestParameters
    {
        Q = "q",
        Fields = "fields",
        IncludeFields = true,
        Sort = "sort",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListCustomDomainsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CustomDomains.<a href="/src/Auth0.ManagementApi/CustomDomains/CustomDomainsClient.cs">CreateAsync</a>(CreateCustomDomainRequestContent { ... }) -> WithRawResponseTask&lt;CreateCustomDomainResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a new custom domain.

Note: The custom domain will need to be verified before it will accept
requests.

Optional attributes that can be updated:

- custom_client_ip_header
- tls_policy

TLS Policies:

- recommended - for modern usage this includes TLS 1.2 only
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CustomDomains.CreateAsync(
    new CreateCustomDomainRequestContent
    {
        Domain = "domain",
        Type = CustomDomainProvisioningTypeEnum.Auth0ManagedCerts,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateCustomDomainRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CustomDomains.<a href="/src/Auth0.ManagementApi/CustomDomains/CustomDomainsClient.cs">GetDefaultAsync</a>() -> WithRawResponseTask&lt;GetDefaultDomainResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the tenant's default domain.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CustomDomains.GetDefaultAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CustomDomains.<a href="/src/Auth0.ManagementApi/CustomDomains/CustomDomainsClient.cs">SetDefaultAsync</a>(SetDefaultCustomDomainRequestContent { ... }) -> WithRawResponseTask&lt;UpdateDefaultDomainResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Set the default custom domain for the tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CustomDomains.SetDefaultAsync(
    new SetDefaultCustomDomainRequestContent { Domain = "domain" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SetDefaultCustomDomainRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CustomDomains.<a href="/src/Auth0.ManagementApi/CustomDomains/CustomDomainsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetCustomDomainResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a custom domain configuration and status.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CustomDomains.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the custom domain to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CustomDomains.<a href="/src/Auth0.ManagementApi/CustomDomains/CustomDomainsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a custom domain and stop serving requests for it.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CustomDomains.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the custom domain to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CustomDomains.<a href="/src/Auth0.ManagementApi/CustomDomains/CustomDomainsClient.cs">UpdateAsync</a>(id, UpdateCustomDomainRequestContent { ... }) -> WithRawResponseTask&lt;UpdateCustomDomainResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update a custom domain.

These are the attributes that can be updated:

- custom_client_ip_header
- tls_policy

**Updating CUSTOM_CLIENT_IP_HEADER for a custom domain**

To update the `custom_client_ip_header` for a domain, the body to
send should be:

```json
{ "custom_client_ip_header": "cf-connecting-ip" }
```

**Updating TLS_POLICY for a custom domain**

To update the `tls_policy` for a domain, the body to send should be:

```json
{ "tls_policy": "recommended" }
```

TLS Policies:

- recommended - for modern usage this includes TLS 1.2 only

Some considerations:

- The TLS ciphers and protocols available in each TLS policy follow industry recommendations, and may be updated occasionally.
- The `compatible` TLS policy is no longer supported.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CustomDomains.UpdateAsync("id", new UpdateCustomDomainRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the custom domain to update
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateCustomDomainRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CustomDomains.<a href="/src/Auth0.ManagementApi/CustomDomains/CustomDomainsClient.cs">TestAsync</a>(id) -> WithRawResponseTask&lt;TestCustomDomainResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Run the test process on a custom domain.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CustomDomains.TestAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the custom domain to test.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.CustomDomains.<a href="/src/Auth0.ManagementApi/CustomDomains/CustomDomainsClient.cs">VerifyAsync</a>(id) -> WithRawResponseTask&lt;VerifyCustomDomainResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Run the verification process on a custom domain.

Note: Check the `status` field to see its verification status. Once verification is complete, it may take up to 10 minutes before the custom domain can start accepting requests.

For `self_managed_certs`, when the custom domain is verified for the first time, the response will also include the `cname_api_key` which you will need to configure your proxy. This key must be kept secret, and is used to validate the proxy requests.

[Learn more](https://auth0.com/docs/custom-domains#step-2-verify-ownership) about verifying custom domains that use Auth0 Managed certificates.
[Learn more](https://auth0.com/docs/custom-domains/self-managed-certificates#step-2-verify-ownership) about verifying custom domains that use Self Managed certificates.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.CustomDomains.VerifyAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the custom domain to verify.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## DeviceCredentials
<details><summary><code>client.DeviceCredentials.<a href="/src/Auth0.ManagementApi/DeviceCredentials/DeviceCredentialsClient.cs">ListAsync</a>(ListDeviceCredentialsRequestParameters { ... }) -> Pager&lt;DeviceCredential&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve device credential information (`public_key`, `refresh_token`, or `rotating_refresh_token`) associated with a specific user.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.DeviceCredentials.ListAsync(
    new ListDeviceCredentialsRequestParameters
    {
        Page = 1,
        PerPage = 1,
        IncludeTotals = true,
        Fields = "fields",
        IncludeFields = true,
        UserId = "user_id",
        ClientId = "client_id",
        Type = DeviceCredentialTypeEnum.PublicKey,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListDeviceCredentialsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.DeviceCredentials.<a href="/src/Auth0.ManagementApi/DeviceCredentials/DeviceCredentialsClient.cs">CreatePublicKeyAsync</a>(CreatePublicKeyDeviceCredentialRequestContent { ... }) -> WithRawResponseTask&lt;CreatePublicKeyDeviceCredentialResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a device credential public key to manage refresh token rotation for a given `user_id`. Device Credentials APIs are designed for ad-hoc administrative use only and paging is by default enabled for GET requests.

When refresh token rotation is enabled, the endpoint becomes consistent. For more information, read [Signing Keys](https://auth0.com/docs/get-started/tenant-settings/signing-keys).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.DeviceCredentials.CreatePublicKeyAsync(
    new CreatePublicKeyDeviceCredentialRequestContent
    {
        DeviceName = "device_name",
        Type = DeviceCredentialPublicKeyTypeEnum.PublicKey,
        Value = "value",
        DeviceId = "device_id",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreatePublicKeyDeviceCredentialRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.DeviceCredentials.<a href="/src/Auth0.ManagementApi/DeviceCredentials/DeviceCredentialsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Permanently delete a device credential (such as a refresh token or public key) with the given ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.DeviceCredentials.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the credential to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## EmailTemplates
<details><summary><code>client.EmailTemplates.<a href="/src/Auth0.ManagementApi/EmailTemplates/EmailTemplatesClient.cs">CreateAsync</a>(CreateEmailTemplateRequestContent { ... }) -> WithRawResponseTask&lt;CreateEmailTemplateResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create an email template.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EmailTemplates.CreateAsync(
    new CreateEmailTemplateRequestContent
    {
        Template = EmailTemplateNameEnum.VerifyEmail,
        Body = null,
        From = null,
        Subject = null,
        Syntax = null,
        Enabled = null,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateEmailTemplateRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EmailTemplates.<a href="/src/Auth0.ManagementApi/EmailTemplates/EmailTemplatesClient.cs">GetAsync</a>(templateName) -> WithRawResponseTask&lt;GetEmailTemplateResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve an email template by pre-defined name. These names are `verify_email`, `verify_email_by_code`, `auth_email_by_code`, `reset_email`, `reset_email_by_code`, `welcome_email`, `blocked_account`, `stolen_credentials`, `enrollment_email`, `mfa_oob_code`, `user_invitation`, and `async_approval`. The names `change_password`, and `password_reset` are also supported for legacy scenarios.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EmailTemplates.GetAsync(EmailTemplateNameEnum.VerifyEmail);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**templateName:** `EmailTemplateNameEnum` — Template name. Can be `verify_email`, `verify_email_by_code`, `auth_email_by_code`, `reset_email`, `reset_email_by_code`, `welcome_email`, `blocked_account`, `stolen_credentials`, `enrollment_email`, `mfa_oob_code`, `user_invitation`, `async_approval`, `change_password` (legacy), or `password_reset` (legacy).
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EmailTemplates.<a href="/src/Auth0.ManagementApi/EmailTemplates/EmailTemplatesClient.cs">SetAsync</a>(templateName, SetEmailTemplateRequestContent { ... }) -> WithRawResponseTask&lt;SetEmailTemplateResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update an email template.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EmailTemplates.SetAsync(
    EmailTemplateNameEnum.VerifyEmail,
    new SetEmailTemplateRequestContent
    {
        Template = EmailTemplateNameEnum.VerifyEmail,
        Body = null,
        From = null,
        Subject = null,
        Syntax = null,
        Enabled = null,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**templateName:** `EmailTemplateNameEnum` — Template name. Can be `verify_email`, `verify_email_by_code`, `auth_email_by_code`, `reset_email`, `reset_email_by_code`, `welcome_email`, `blocked_account`, `stolen_credentials`, `enrollment_email`, `mfa_oob_code`, `user_invitation`, `async_approval`, `change_password` (legacy), or `password_reset` (legacy).
    
</dd>
</dl>

<dl>
<dd>

**request:** `SetEmailTemplateRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EmailTemplates.<a href="/src/Auth0.ManagementApi/EmailTemplates/EmailTemplatesClient.cs">UpdateAsync</a>(templateName, UpdateEmailTemplateRequestContent { ... }) -> WithRawResponseTask&lt;UpdateEmailTemplateResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Modify an email template.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EmailTemplates.UpdateAsync(
    EmailTemplateNameEnum.VerifyEmail,
    new UpdateEmailTemplateRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**templateName:** `EmailTemplateNameEnum` — Template name. Can be `verify_email`, `verify_email_by_code`, `auth_email_by_code`, `reset_email`, `reset_email_by_code`, `welcome_email`, `blocked_account`, `stolen_credentials`, `enrollment_email`, `mfa_oob_code`, `user_invitation`, `async_approval`, `change_password` (legacy), or `password_reset` (legacy).
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateEmailTemplateRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## EventStreams
<details><summary><code>client.EventStreams.<a href="/src/Auth0.ManagementApi/EventStreams/EventStreamsClient.cs">ListAsync</a>(ListEventStreamsRequestParameters { ... }) -> Pager&lt;EventStreamResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EventStreams.ListAsync(
    new ListEventStreamsRequestParameters { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListEventStreamsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EventStreams.<a href="/src/Auth0.ManagementApi/EventStreams/EventStreamsClient.cs">CreateAsync</a>(EventStreamsCreateRequest { ... }) -> WithRawResponseTask&lt;CreateEventStreamResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EventStreams.CreateAsync(
    new CreateEventStreamWebHookRequestContent
    {
        Destination = new EventStreamWebhookDestination
        {
            Type = EventStreamWebhookDestinationTypeEnum.Webhook,
            Configuration = new EventStreamWebhookConfiguration
            {
                WebhookEndpoint = "webhook_endpoint",
                WebhookAuthorization = new EventStreamWebhookBasicAuth
                {
                    Method = EventStreamWebhookBasicAuthMethodEnum.Basic,
                    Username = "username",
                },
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `EventStreamsCreateRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EventStreams.<a href="/src/Auth0.ManagementApi/EventStreams/EventStreamsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetEventStreamResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EventStreams.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the event stream.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EventStreams.<a href="/src/Auth0.ManagementApi/EventStreams/EventStreamsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EventStreams.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the event stream.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EventStreams.<a href="/src/Auth0.ManagementApi/EventStreams/EventStreamsClient.cs">UpdateAsync</a>(id, UpdateEventStreamRequestContent { ... }) -> WithRawResponseTask&lt;UpdateEventStreamResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EventStreams.UpdateAsync("id", new UpdateEventStreamRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the event stream.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateEventStreamRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EventStreams.<a href="/src/Auth0.ManagementApi/EventStreams/EventStreamsClient.cs">TestAsync</a>(id, CreateEventStreamTestEventRequestContent { ... }) -> WithRawResponseTask&lt;CreateEventStreamTestEventResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EventStreams.TestAsync(
    "id",
    new CreateEventStreamTestEventRequestContent
    {
        EventType = EventStreamTestEventTypeEnum.ConnectionCreated,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the event stream.
    
</dd>
</dl>

<dl>
<dd>

**request:** `CreateEventStreamTestEventRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Events
<details><summary><code>client.Events.<a href="/src/Auth0.ManagementApi/Events/EventsClient.cs">SubscribeAsync</a>(SubscribeEventsRequestParameters { ... }) -> WithRawResponseStream&lt;EventStreamSubscribeEventsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Subscribe to events via Server-Sent Events (SSE)
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
client.Events.SubscribeAsync(
    new SubscribeEventsRequestParameters
    {
        From = "from",
        FromTimestamp = "from_timestamp",
        EventType = new List<EventStreamSubscribeEventsEventTypeEnum?>()
        {
            EventStreamSubscribeEventsEventTypeEnum.ConnectionCreated,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SubscribeEventsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Flows
<details><summary><code>client.Flows.<a href="/src/Auth0.ManagementApi/Flows/FlowsClient.cs">ListAsync</a>(ListFlowsRequestParameters { ... }) -> Pager&lt;FlowSummary&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Flows.ListAsync(
    new ListFlowsRequestParameters
    {
        Page = 1,
        PerPage = 1,
        IncludeTotals = true,
        Hydrate = new List<ListFlowsRequestParametersHydrateEnum?>()
        {
            ListFlowsRequestParametersHydrateEnum.FormCount,
        },
        Synchronous = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListFlowsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Flows.<a href="/src/Auth0.ManagementApi/Flows/FlowsClient.cs">CreateAsync</a>(CreateFlowRequestContent { ... }) -> WithRawResponseTask&lt;CreateFlowResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Flows.CreateAsync(new CreateFlowRequestContent { Name = "name" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateFlowRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Flows.<a href="/src/Auth0.ManagementApi/Flows/FlowsClient.cs">GetAsync</a>(id, GetFlowRequestParameters { ... }) -> WithRawResponseTask&lt;GetFlowResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Flows.GetAsync(
    "id",
    new GetFlowRequestParameters
    {
        Hydrate = new List<GetFlowRequestParametersHydrateEnum?>()
        {
            GetFlowRequestParametersHydrateEnum.FormCount,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Flow identifier
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetFlowRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Flows.<a href="/src/Auth0.ManagementApi/Flows/FlowsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Flows.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Flow id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Flows.<a href="/src/Auth0.ManagementApi/Flows/FlowsClient.cs">UpdateAsync</a>(id, UpdateFlowRequestContent { ... }) -> WithRawResponseTask&lt;UpdateFlowResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Flows.UpdateAsync("id", new UpdateFlowRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Flow identifier
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateFlowRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Forms
<details><summary><code>client.Forms.<a href="/src/Auth0.ManagementApi/Forms/FormsClient.cs">ListAsync</a>(ListFormsRequestParameters { ... }) -> Pager&lt;FormSummary&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Forms.ListAsync(
    new ListFormsRequestParameters
    {
        Page = 1,
        PerPage = 1,
        IncludeTotals = true,
        Hydrate = new List<FormsRequestParametersHydrateEnum?>()
        {
            FormsRequestParametersHydrateEnum.FlowCount,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListFormsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Forms.<a href="/src/Auth0.ManagementApi/Forms/FormsClient.cs">CreateAsync</a>(CreateFormRequestContent { ... }) -> WithRawResponseTask&lt;CreateFormResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Forms.CreateAsync(new CreateFormRequestContent { Name = "name" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateFormRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Forms.<a href="/src/Auth0.ManagementApi/Forms/FormsClient.cs">GetAsync</a>(id, GetFormRequestParameters { ... }) -> WithRawResponseTask&lt;GetFormResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Forms.GetAsync(
    "id",
    new GetFormRequestParameters
    {
        Hydrate = new List<FormsRequestParametersHydrateEnum?>()
        {
            FormsRequestParametersHydrateEnum.FlowCount,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the form to retrieve.
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetFormRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Forms.<a href="/src/Auth0.ManagementApi/Forms/FormsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Forms.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the form to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Forms.<a href="/src/Auth0.ManagementApi/Forms/FormsClient.cs">UpdateAsync</a>(id, UpdateFormRequestContent { ... }) -> WithRawResponseTask&lt;UpdateFormResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Forms.UpdateAsync("id", new UpdateFormRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the form to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateFormRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## UserGrants
<details><summary><code>client.UserGrants.<a href="/src/Auth0.ManagementApi/UserGrants/UserGrantsClient.cs">ListAsync</a>(ListUserGrantsRequestParameters { ... }) -> Pager&lt;UserGrant&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the [grants](https://auth0.com/docs/api-auth/which-oauth-flow-to-use) associated with your account.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.UserGrants.ListAsync(
    new ListUserGrantsRequestParameters
    {
        PerPage = 1,
        Page = 1,
        IncludeTotals = true,
        UserId = "user_id",
        ClientId = "client_id",
        Audience = "audience",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListUserGrantsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.UserGrants.<a href="/src/Auth0.ManagementApi/UserGrants/UserGrantsClient.cs">DeleteByUserIdAsync</a>(DeleteUserGrantByUserIdRequestParameters { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a grant associated with your account.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.UserGrants.DeleteByUserIdAsync(
    new DeleteUserGrantByUserIdRequestParameters { UserId = "user_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `DeleteUserGrantByUserIdRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.UserGrants.<a href="/src/Auth0.ManagementApi/UserGrants/UserGrantsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a grant associated with your account.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.UserGrants.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the grant to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Groups
<details><summary><code>client.Groups.<a href="/src/Auth0.ManagementApi/Groups/GroupsClient.cs">ListAsync</a>(ListGroupsRequestParameters { ... }) -> Pager&lt;Group&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

List all groups in your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Groups.ListAsync(
    new ListGroupsRequestParameters
    {
        ConnectionId = "connection_id",
        Name = "name",
        ExternalId = "external_id",
        Search = "search",
        Fields = "fields",
        IncludeFields = true,
        IncludeTotals = true,
        From = "from",
        Take = 1,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListGroupsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Groups.<a href="/src/Auth0.ManagementApi/Groups/GroupsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetGroupResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a group by its ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Groups.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the group (service-generated).
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Groups.<a href="/src/Auth0.ManagementApi/Groups/GroupsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a group by its ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Groups.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the group (service-generated).
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Guardian
<details><summary><code>client.Guardian.<a href="/src/Auth0.ManagementApi/Guardian/GuardianClient.cs">GetAsync</a>() -> WithRawResponseTask&lt;GetGuardianSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

TODO: Link this endpoint to relevant documentation when available.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.GetAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.<a href="/src/Auth0.ManagementApi/Guardian/GuardianClient.cs">SetAsync</a>(SetGuardianSettingsRequestContent { ... }) -> WithRawResponseTask&lt;SetGuardianSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update a tenant's guardian settings such as Remember Me 
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.SetAsync(
    new SetGuardianSettingsRequestContent
    {
        DisplayRememberMeCheckbox = true,
        RememberMeDefaultValue = true,
        MfaSessionInactivityTimeout = 1,
        MfaSessionOverallTimeout = 1,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SetGuardianSettingsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Hooks
<details><summary><code>client.Hooks.<a href="/src/Auth0.ManagementApi/Hooks/HooksClient.cs">ListAsync</a>(ListHooksRequestParameters { ... }) -> Pager&lt;Hook&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve all [hooks](https://auth0.com/docs/hooks). Accepts a list of fields to include or exclude in the result.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Hooks.ListAsync(
    new ListHooksRequestParameters
    {
        Page = 1,
        PerPage = 1,
        IncludeTotals = true,
        Enabled = true,
        Fields = "fields",
        TriggerId = HookTriggerIdEnum.CredentialsExchange,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListHooksRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Hooks.<a href="/src/Auth0.ManagementApi/Hooks/HooksClient.cs">CreateAsync</a>(CreateHookRequestContent { ... }) -> WithRawResponseTask&lt;CreateHookResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a new hook.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Hooks.CreateAsync(
    new CreateHookRequestContent
    {
        Name = "name",
        Script = "script",
        TriggerId = HookTriggerIdEnum.CredentialsExchange,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateHookRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Hooks.<a href="/src/Auth0.ManagementApi/Hooks/HooksClient.cs">GetAsync</a>(id, GetHookRequestParameters { ... }) -> WithRawResponseTask&lt;GetHookResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve [a hook](https://auth0.com/docs/hooks) by its ID. Accepts a list of fields to include in the result.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Hooks.GetAsync("id", new GetHookRequestParameters { Fields = "fields" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the hook to retrieve.
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetHookRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Hooks.<a href="/src/Auth0.ManagementApi/Hooks/HooksClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a hook.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Hooks.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the hook to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Hooks.<a href="/src/Auth0.ManagementApi/Hooks/HooksClient.cs">UpdateAsync</a>(id, UpdateHookRequestContent { ... }) -> WithRawResponseTask&lt;UpdateHookResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update an existing hook.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Hooks.UpdateAsync("id", new UpdateHookRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the hook to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateHookRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Jobs
<details><summary><code>client.Jobs.<a href="/src/Auth0.ManagementApi/Jobs/JobsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetJobResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a job. Useful to check its status.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Jobs.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the job.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## LogStreams
<details><summary><code>client.LogStreams.<a href="/src/Auth0.ManagementApi/LogStreams/LogStreamsClient.cs">ListAsync</a>() -> WithRawResponseTask&lt;IEnumerable&lt;LogStreamResponseSchema&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details on [log streams](https://auth0.com/docs/logs/streams).

**Sample Response**

```json
[{
  "id": "string",
  "name": "string",
  "type": "eventbridge",
  "status": "active|paused|suspended",
  "sink": {
    "awsAccountId": "string",
    "awsRegion": "string",
    "awsPartnerEventSource": "string"
  }
}, {
  "id": "string",
  "name": "string",
  "type": "http",
  "status": "active|paused|suspended",
  "sink": {
    "httpContentFormat": "JSONLINES|JSONARRAY",
    "httpContentType": "string",
    "httpEndpoint": "string",
    "httpAuthorization": "string"
  }
},
{
  "id": "string",
  "name": "string",
  "type": "eventgrid",
  "status": "active|paused|suspended",
  "sink": {
    "azureSubscriptionId": "string",
    "azureResourceGroup": "string",
    "azureRegion": "string",
    "azurePartnerTopic": "string"
  }
},
{
  "id": "string",
  "name": "string",
  "type": "splunk",
  "status": "active|paused|suspended",
  "sink": {
    "splunkDomain": "string",
    "splunkToken": "string",
    "splunkPort": "string",
    "splunkSecure": "boolean"
  }
},
{
  "id": "string",
  "name": "string",
  "type": "sumo",
  "status": "active|paused|suspended",
  "sink": {
    "sumoSourceAddress": "string"
  }
},
{
  "id": "string",
  "name": "string",
  "type": "datadog",
  "status": "active|paused|suspended",
  "sink": {
    "datadogRegion": "string",
    "datadogApiKey": "string"
  }
}]
```
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.LogStreams.ListAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.LogStreams.<a href="/src/Auth0.ManagementApi/LogStreams/LogStreamsClient.cs">CreateAsync</a>(CreateLogStreamRequestContent { ... }) -> WithRawResponseTask&lt;CreateLogStreamResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a log stream.

**Log Stream Types**

The `type` of log stream being created determines the properties required in the `sink` payload.

**HTTP Stream**

For an `http` Stream, the `sink` properties are listed in the payload below.

**Request:**
```json
{
  "name": "string",
  "type": "http",
  "sink": {
    "httpEndpoint": "string",
    "httpContentType": "string",
    "httpContentFormat": "JSONLINES|JSONARRAY",
    "httpAuthorization": "string"
  }
}
```

**Response:**
```json
{
  "id": "string",
  "name": "string",
  "type": "http",
  "status": "active",
  "sink": {
    "httpEndpoint": "string",
    "httpContentType": "string",
    "httpContentFormat": "JSONLINES|JSONARRAY",
    "httpAuthorization": "string"
  }
}
```

**Amazon EventBridge Stream**

For an `eventbridge` Stream, the `sink` properties are listed in the payload below.

**Request:**
```json
{
  "name": "string",
  "type": "eventbridge",
  "sink": {
    "awsRegion": "string",
    "awsAccountId": "string"
  }
}
```

The response will include an additional field `awsPartnerEventSource` in the `sink`:

**Response:**
```json
{
  "id": "string",
  "name": "string",
  "type": "eventbridge",
  "status": "active",
  "sink": {
    "awsAccountId": "string",
    "awsRegion": "string",
    "awsPartnerEventSource": "string"
  }
}
```

**Azure Event Grid Stream**

For an `Azure Event Grid` Stream, the `sink` properties are listed in the payload below.

**Request:**
```json
{
  "name": "string",
  "type": "eventgrid",
  "sink": {
    "azureSubscriptionId": "string",
    "azureResourceGroup": "string",
    "azureRegion": "string"
  }
}
```

**Response:**
```json
{
  "id": "string",
  "name": "string",
  "type": "http",
  "status": "active",
  "sink": {
    "azureSubscriptionId": "string",
    "azureResourceGroup": "string",
    "azureRegion": "string",
    "azurePartnerTopic": "string"
  }
}
```

**Datadog Stream**

For a `Datadog` Stream, the `sink` properties are listed in the payload below.

**Request:**
```json
{
  "name": "string",
  "type": "datadog",
  "sink": {
    "datadogRegion": "string",
    "datadogApiKey": "string"
  }
}
```

**Response:**
```json
{
  "id": "string",
  "name": "string",
  "type": "datadog",
  "status": "active",
  "sink": {
    "datadogRegion": "string",
    "datadogApiKey": "string"
  }
}
```

**Splunk Stream**

For a `Splunk` Stream, the `sink` properties are listed in the payload below.

**Request:**
```json
{
  "name": "string",
  "type": "splunk",
  "sink": {
    "splunkDomain": "string",
    "splunkToken": "string",
    "splunkPort": "string",
    "splunkSecure": "boolean"
  }
}
```

**Response:**
```json
{
  "id": "string",
  "name": "string",
  "type": "splunk",
  "status": "active",
  "sink": {
    "splunkDomain": "string",
    "splunkToken": "string",
    "splunkPort": "string",
    "splunkSecure": "boolean"
  }
}
```

**Sumo Logic Stream**

For a `Sumo Logic` Stream, the `sink` properties are listed in the payload below.

**Request:**
```json
{
  "name": "string",
  "type": "sumo",
  "sink": {
    "sumoSourceAddress": "string"
  }
}
```

**Response:**
```json
{
  "id": "string",
  "name": "string",
  "type": "sumo",
  "status": "active",
  "sink": {
    "sumoSourceAddress": "string"
  }
}
```
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.LogStreams.CreateAsync(
    new CreateLogStreamHttpRequestBody
    {
        Type = LogStreamHttpEnum.Http,
        Sink = new LogStreamHttpSink { HttpEndpoint = "httpEndpoint" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateLogStreamRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.LogStreams.<a href="/src/Auth0.ManagementApi/LogStreams/LogStreamsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetLogStreamResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a log stream configuration and status.

**Sample responses**

**Amazon EventBridge Log Stream**

```json
{
  "id": "string",
  "name": "string",
  "type": "eventbridge",
  "status": "active|paused|suspended",
  "sink": {
    "awsAccountId": "string",
    "awsRegion": "string",
    "awsPartnerEventSource": "string"
  }
}
```

**HTTP Log Stream**

```json
{
  "id": "string",
  "name": "string",
  "type": "http",
  "status": "active|paused|suspended",
  "sink": {
    "httpContentFormat": "JSONLINES|JSONARRAY",
    "httpContentType": "string",
    "httpEndpoint": "string",
    "httpAuthorization": "string"
  }
}
```

**Datadog Log Stream**

```json
{
  "id": "string",
  "name": "string",
  "type": "datadog",
  "status": "active|paused|suspended",
  "sink": {
    "datadogRegion": "string",
    "datadogApiKey": "string"
  }
}
```

**Mixpanel**

**Request:**

```json
{
  "name": "string",
  "type": "mixpanel",
  "sink": {
    "mixpanelRegion": "string",
    "mixpanelProjectId": "string",
    "mixpanelServiceAccountUsername": "string",
    "mixpanelServiceAccountPassword": "string"
  }
}
```

**Response:**

```json
{
  "id": "string",
  "name": "string",
  "type": "mixpanel",
  "status": "active",
  "sink": {
    "mixpanelRegion": "string",
    "mixpanelProjectId": "string",
    "mixpanelServiceAccountUsername": "string",
    "mixpanelServiceAccountPassword": "string"
  }
}
```

**Segment**

**Request:**

```json
{
  "name": "string",
  "type": "segment",
  "sink": {
    "segmentWriteKey": "string"
  }
}
```

**Response:**

```json
{
  "id": "string",
  "name": "string",
  "type": "segment",
  "status": "active",
  "sink": {
    "segmentWriteKey": "string"
  }
}
```

**Splunk Log Stream**

```json
{
  "id": "string",
  "name": "string",
  "type": "splunk",
  "status": "active|paused|suspended",
  "sink": {
    "splunkDomain": "string",
    "splunkToken": "string",
    "splunkPort": "string",
    "splunkSecure": "boolean"
  }
}
```

**Sumo Logic Log Stream**

```json
{
  "id": "string",
  "name": "string",
  "type": "sumo",
  "status": "active|paused|suspended",
  "sink": {
    "sumoSourceAddress": "string"
  }
}
```

**Status**

The `status` of a log stream maybe any of the following:

1. `active` - Stream is currently enabled.
2. `paused` - Stream is currently user disabled and will not attempt log delivery.
3. `suspended` - Stream is currently disabled because of errors and will not attempt log delivery.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.LogStreams.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the log stream to get
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.LogStreams.<a href="/src/Auth0.ManagementApi/LogStreams/LogStreamsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a log stream.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.LogStreams.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the log stream to delete
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.LogStreams.<a href="/src/Auth0.ManagementApi/LogStreams/LogStreamsClient.cs">UpdateAsync</a>(id, UpdateLogStreamRequestContent { ... }) -> WithRawResponseTask&lt;UpdateLogStreamResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update a log stream.

**Examples of how to use the PATCH endpoint.**

The following fields may be updated in a PATCH operation:

- name
- status
- sink

Note: For log streams of type `eventbridge` and `eventgrid`, updating the `sink` is not permitted.

**Update the status of a log stream**

```json
{
  "status": "active|paused"
}
```

**Update the name of a log stream**

```json
{
  "name": "string"
}
```

**Update the sink properties of a stream of type `http`**

```json
{
  "sink": {
    "httpEndpoint": "string",
    "httpContentType": "string",
    "httpContentFormat": "JSONARRAY|JSONLINES",
    "httpAuthorization": "string"
  }
}
```

**Update the sink properties of a stream of type `datadog`**

```json
{
  "sink": {
    "datadogRegion": "string",
    "datadogApiKey": "string"
  }
}
```

**Update the sink properties of a stream of type `splunk`**

```json
{
  "sink": {
    "splunkDomain": "string",
    "splunkToken": "string",
    "splunkPort": "string",
    "splunkSecure": "boolean"
  }
}
```

**Update the sink properties of a stream of type `sumo`**

```json
{
  "sink": {
    "sumoSourceAddress": "string"
  }
}
```
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.LogStreams.UpdateAsync("id", new UpdateLogStreamRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the log stream to get
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateLogStreamRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Logs
<details><summary><code>client.Logs.<a href="/src/Auth0.ManagementApi/Logs/LogsClient.cs">ListAsync</a>(ListLogsRequestParameters { ... }) -> Pager&lt;Log&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve log entries that match the specified search criteria (or all log entries if no criteria specified).

Set custom search criteria using the `q` parameter, or search from a specific log ID (_"search from checkpoint"_).

For more information on all possible event types, their respective acronyms, and descriptions, see [Log Event Type Codes](https://auth0.com/docs/logs/log-event-type-codes).

**To set custom search criteria, use the following parameters:**

- **q:** Search Criteria using [Query String Syntax](https://auth0.com/docs/logs/log-search-query-syntax)
- **page:** Page index of the results to return. First page is 0.
- **per_page:** Number of results per page.
- **sort:** Field to use for sorting appended with `:1` for ascending and `:-1` for descending. e.g. `date:-1`
- **fields:** Comma-separated list of fields to include or exclude (depending on include_fields) from the result, empty to retrieve all fields.
- **include_fields:** Whether specified fields are to be included (true) or excluded (false).
- **include_totals:** Return results inside an object that contains the total result count (true) or as a direct array of results (false, default). **Deprecated:** this field is deprecated and should be removed from use. See [Search Engine V3 Breaking Changes](https://auth0.com/docs/product-lifecycle/deprecations-and-migrations/migrate-to-tenant-log-search-v3#pagination)

For more information on the list of fields that can be used in `fields` and `sort`, see [Searchable Fields](https://auth0.com/docs/logs/log-search-query-syntax#searchable-fields).

Auth0 [limits the number of logs](https://auth0.com/docs/logs/retrieve-log-events-using-mgmt-api#limitations) you can return by search criteria to 100 logs per request. Furthermore, you may paginate only through 1,000 search results. If you exceed this threshold, please redefine your search or use the [get logs by checkpoint method](https://auth0.com/docs/logs/retrieve-log-events-using-mgmt-api#retrieve-logs-by-checkpoint).

**To search from a checkpoint log ID, use the following parameters:**

- **from:** Log Event ID from which to start retrieving logs. You can limit the number of logs returned using the `take` parameter. If you use `from` at the same time as `q`, `from` takes precedence and `q` is ignored.
- **take:** Number of entries to retrieve when using the `from` parameter.

**Important:** When fetching logs from a checkpoint log ID, any parameter other than `from` and `take` will be ignored, and date ordering is not guaranteed.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Logs.ListAsync(
    new ListLogsRequestParameters
    {
        Page = 1,
        PerPage = 1,
        Sort = "sort",
        Fields = "fields",
        IncludeFields = true,
        IncludeTotals = true,
        Search = "search",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListLogsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Logs.<a href="/src/Auth0.ManagementApi/Logs/LogsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetLogResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve an individual log event.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Logs.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — log_id of the log to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## MetricStreams
<details><summary><code>client.MetricStreams.<a href="/src/Auth0.ManagementApi/MetricStreams/MetricStreamsClient.cs">ListAsync</a>(ListMetricStreamsRequestParameters { ... }) -> Pager&lt;MetricStreamResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of metric streams available in your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MetricStreams.ListAsync(
    new ListMetricStreamsRequestParameters { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListMetricStreamsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MetricStreams.<a href="/src/Auth0.ManagementApi/MetricStreams/MetricStreamsClient.cs">CreateAsync</a>(CreateMetricStreamRequestContent { ... }) -> WithRawResponseTask&lt;CreateMetricStreamResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a new metric stream. The request body must contain the properties of the metric stream to be created.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MetricStreams.CreateAsync(
    new CreateMetricStreamDatadogRequestContent
    {
        Name = "name",
        Subscriptions = new List<MetricTypes>()
        {
            new MetricTypes { MetricType = MetricStreamMetricTypeEnum.Auth0ApiRequestCount },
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
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateMetricStreamRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MetricStreams.<a href="/src/Auth0.ManagementApi/MetricStreams/MetricStreamsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetMetricStreamResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details about a single metric stream specified by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MetricStreams.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the metric stream.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MetricStreams.<a href="/src/Auth0.ManagementApi/MetricStreams/MetricStreamsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a metric stream specified by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MetricStreams.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the metric stream.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.MetricStreams.<a href="/src/Auth0.ManagementApi/MetricStreams/MetricStreamsClient.cs">UpdateAsync</a>(id, UpdateMetricStreamRequestContent { ... }) -> WithRawResponseTask&lt;UpdateMetricStreamResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update a metric stream specified by ID. The request body must contain the updated properties of the metric stream.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.MetricStreams.UpdateAsync("id", new UpdateMetricStreamRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the metric stream.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateMetricStreamRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## NetworkAcls
<details><summary><code>client.NetworkAcls.<a href="/src/Auth0.ManagementApi/NetworkAcls/NetworkAclsClient.cs">ListAsync</a>(ListNetworkAclsRequestParameters { ... }) -> Pager&lt;NetworkAclsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get all access control list entries for your client.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NetworkAcls.ListAsync(
    new ListNetworkAclsRequestParameters
    {
        Page = 1,
        PerPage = 1,
        IncludeTotals = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListNetworkAclsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.NetworkAcls.<a href="/src/Auth0.ManagementApi/NetworkAcls/NetworkAclsClient.cs">CreateAsync</a>(CreateNetworkAclRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a new access control list for your client.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NetworkAcls.CreateAsync(
    new CreateNetworkAclRequestContent
    {
        Description = "description",
        Active = true,
        Rule = new NetworkAclRule
        {
            Action = new NetworkAclAction(),
            Scope = NetworkAclRuleScopeEnum.Management,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateNetworkAclRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.NetworkAcls.<a href="/src/Auth0.ManagementApi/NetworkAcls/NetworkAclsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetNetworkAclsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get a specific access control list entry for your client.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NetworkAcls.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the access control list to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.NetworkAcls.<a href="/src/Auth0.ManagementApi/NetworkAcls/NetworkAclsClient.cs">SetAsync</a>(id, SetNetworkAclRequestContent { ... }) -> WithRawResponseTask&lt;SetNetworkAclsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update existing access control list for your client.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NetworkAcls.SetAsync(
    "id",
    new SetNetworkAclRequestContent
    {
        Description = "description",
        Active = true,
        Rule = new NetworkAclRule
        {
            Action = new NetworkAclAction(),
            Scope = NetworkAclRuleScopeEnum.Management,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the ACL to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `SetNetworkAclRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.NetworkAcls.<a href="/src/Auth0.ManagementApi/NetworkAcls/NetworkAclsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete existing access control list for your client.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NetworkAcls.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the ACL to delete
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.NetworkAcls.<a href="/src/Auth0.ManagementApi/NetworkAcls/NetworkAclsClient.cs">UpdateAsync</a>(id, UpdateNetworkAclRequestContent { ... }) -> WithRawResponseTask&lt;UpdateNetworkAclResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update existing access control list for your client.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.NetworkAcls.UpdateAsync("id", new UpdateNetworkAclRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the ACL to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateNetworkAclRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## OrganizationTemplates
<details><summary><code>client.OrganizationTemplates.<a href="/src/Auth0.ManagementApi/OrganizationTemplates/OrganizationTemplatesClient.cs">ListAsync</a>(ListOrganizationTemplatesRequestParameters { ... }) -> Pager&lt;OrganizationTemplate&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of Organization Templates. This endpoint supports Checkpoint pagination. Results are returned in a stable order, sorted by their identifier (`id`) in ascending order.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.OrganizationTemplates.ListAsync(
    new ListOrganizationTemplatesRequestParameters { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListOrganizationTemplatesRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.OrganizationTemplates.<a href="/src/Auth0.ManagementApi/OrganizationTemplates/OrganizationTemplatesClient.cs">CreateAsync</a>(CreateOrganizationTemplateRequestContent { ... }) -> WithRawResponseTask&lt;OrganizationTemplate&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create an Organization Template.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.OrganizationTemplates.CreateAsync(
    new CreateOrganizationTemplateRequestContent
    {
        Name = "name",
        OrganizationDeletionBehavior = OrganizationDeletionBehaviorEnum.Allow,
        EnforcePermissionCeiling = true,
        EnforceSelfAssignmentRestriction = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateOrganizationTemplateRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.OrganizationTemplates.<a href="/src/Auth0.ManagementApi/OrganizationTemplates/OrganizationTemplatesClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;OrganizationTemplate&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details about a single Organization Template specified by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.OrganizationTemplates.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization Template identifier.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.OrganizationTemplates.<a href="/src/Auth0.ManagementApi/OrganizationTemplates/OrganizationTemplatesClient.cs">UpdateAsync</a>(id, UpdateOrganizationTemplateRequestContent { ... }) -> WithRawResponseTask&lt;OrganizationTemplate&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update the details of a specific Organization Template.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.OrganizationTemplates.UpdateAsync(
    "id",
    new UpdateOrganizationTemplateRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization Template identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateOrganizationTemplateRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.OrganizationTemplates.<a href="/src/Auth0.ManagementApi/OrganizationTemplates/OrganizationTemplatesClient.cs">ListOrganizationsAsync</a>(id, ListTemplateOrganizationsRequestParameters { ... }) -> Pager&lt;OrganizationTemplateAssignedOrganization&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of organizations assigned to an Organization Template. This endpoint supports Checkpoint pagination. Results are returned in a stable order, sorted by their identifier (`id`) in ascending order.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.OrganizationTemplates.ListOrganizationsAsync(
    "id",
    new ListTemplateOrganizationsRequestParameters { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the organization template.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListTemplateOrganizationsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organizations
<details><summary><code>client.Organizations.<a href="/src/Auth0.ManagementApi/Organizations/OrganizationsClient.cs">ListAsync</a>(ListOrganizationsRequestParameters { ... }) -> Pager&lt;Organization&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve detailed list of all Organizations available in your tenant. For more information, see Auth0 Organizations.

This endpoint supports two types of pagination:

- Offset pagination
- Checkpoint pagination

Checkpoint pagination must be used if you need to retrieve more than 1000 organizations.

**Checkpoint Pagination**

To search by checkpoint, use the following parameters:

- `from`: Optional id from which to start selection.
- `take`: The total number of entries to retrieve when using the `from` parameter. Defaults to 50.

**Note**: The first time you call this endpoint using checkpoint pagination, omit the `from` parameter. If there are more results, a `next` value is included in the response. You can use this for subsequent API calls. When `next` is no longer included in the response, no pages are remaining.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.ListAsync(
    new ListOrganizationsRequestParameters
    {
        IncludeTotals = true,
        From = "from",
        Take = 1,
        Sort = "sort",
        IncludeClientAssociationFor = "include_client_association_for",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListOrganizationsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.<a href="/src/Auth0.ManagementApi/Organizations/OrganizationsClient.cs">CreateAsync</a>(CreateOrganizationRequestContent { ... }) -> WithRawResponseTask&lt;CreateOrganizationResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a new Organization within your tenant.  To learn more about Organization settings, behavior, and configuration options, review [Create Your First Organization](https://auth0.com/docs/manage-users/organizations/create-first-organization).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.CreateAsync(new CreateOrganizationRequestContent { Name = "name" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateOrganizationRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.<a href="/src/Auth0.ManagementApi/Organizations/OrganizationsClient.cs">GetByNameAsync</a>(name) -> WithRawResponseTask&lt;GetOrganizationByNameResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details about a single Organization specified by name.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.GetByNameAsync("name");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**name:** `string` — name of the organization to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.<a href="/src/Auth0.ManagementApi/Organizations/OrganizationsClient.cs">SearchAsync</a>(SearchOrganizationsRequestParameters { ... }) -> Pager&lt;SearchOrganization&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details of organizations matching a search criteria. It is possible to:

- Specify a search criteria for organizations
- Search via `name`
- Search via `display_name`
- Substring matching (`contains` and `ends-with`) requires at least 3 characters
- Use wildcards

The `q` query parameter can be used to get organizations that match the specified criteria on `name` OR `display_name`.

This endpoint supports SCIM or Lucene filter syntax with low-latency, cursor-based pagination. Use the `parser` parameter to specify "scim" or "lucene" syntax (default: "lucene").

Results are eventually consistent and may not reflect recent updates immediately.

**Sortable fields:** `name`, `display_name`, `created_at` (ascending only). Defaults to insertion order (oldest first).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.SearchAsync(
    new SearchOrganizationsRequestParameters
    {
        Q = "q",
        Parser = SearchParserEnum.Scim,
        Take = 1,
        From = "from",
        Sort = OrganizationSortFieldEnum.Name,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SearchOrganizationsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.<a href="/src/Auth0.ManagementApi/Organizations/OrganizationsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetOrganizationResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details about a single Organization specified by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the organization to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.<a href="/src/Auth0.ManagementApi/Organizations/OrganizationsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove an Organization from your tenant.  This action cannot be undone. 

**Note**: Members are automatically disassociated from an Organization when it is deleted. However, this action does **not** delete these users from your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.<a href="/src/Auth0.ManagementApi/Organizations/OrganizationsClient.cs">UpdateAsync</a>(id, UpdateOrganizationRequestContent { ... }) -> WithRawResponseTask&lt;UpdateOrganizationResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update the details of a specific [Organization](https://auth0.com/docs/manage-users/organizations/configure-organizations/create-organizations), such as name and display name, branding options, and metadata.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.UpdateAsync("id", new UpdateOrganizationRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the organization to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateOrganizationRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Portals
<details><summary><code>client.Portals.<a href="/src/Auth0.ManagementApi/Portals/PortalsClient.cs">ListAsync</a>() -> WithRawResponseTask&lt;ListPortalsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Portals.ListAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Portals.<a href="/src/Auth0.ManagementApi/Portals/PortalsClient.cs">CreateAsync</a>(CreatePortalRequestContent { ... }) -> WithRawResponseTask&lt;Portal&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Portals.CreateAsync(
    new CreatePortalRequestContent
    {
        Slug = "slug",
        Name = "name",
        Client = new PortalClientSecretPostRequest
        {
            TokenEndpointAuthMethod =
                PortalClientSecretPostRequestTokenEndpointAuthMethod.ClientSecretPost,
            ClientId = "client_id",
            ClientSecret = "client_secret",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreatePortalRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Portals.<a href="/src/Auth0.ManagementApi/Portals/PortalsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;Portal&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Portals.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Portals.<a href="/src/Auth0.ManagementApi/Portals/PortalsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Portals.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Portals.<a href="/src/Auth0.ManagementApi/Portals/PortalsClient.cs">UpdateAsync</a>(id, UpdatePortalRequestContent { ... }) -> WithRawResponseTask&lt;Portal&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Portals.UpdateAsync("id", new UpdatePortalRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdatePortalRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Prompts
<details><summary><code>client.Prompts.<a href="/src/Auth0.ManagementApi/Prompts/PromptsClient.cs">GetSettingsAsync</a>() -> WithRawResponseTask&lt;GetSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details of the Universal Login configuration of your tenant. This includes the <a href="https://auth0.com/docs/authenticate/login/auth0-universal-login/identifier-first">Identifier First Authentication</a> and <a href="https://auth0.com/docs/secure/multi-factor-authentication/fido-authentication-with-webauthn/configure-webauthn-device-biometrics-for-mfa">WebAuthn with Device Biometrics for MFA</a> features.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Prompts.GetSettingsAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Prompts.<a href="/src/Auth0.ManagementApi/Prompts/PromptsClient.cs">UpdateSettingsAsync</a>(UpdateSettingsRequestContent { ... }) -> WithRawResponseTask&lt;UpdateSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update the Universal Login configuration of your tenant. This includes the <a href="https://auth0.com/docs/authenticate/login/auth0-universal-login/identifier-first">Identifier First Authentication</a> and <a href="https://auth0.com/docs/secure/multi-factor-authentication/fido-authentication-with-webauthn/configure-webauthn-device-biometrics-for-mfa">WebAuthn with Device Biometrics for MFA</a> features.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Prompts.UpdateSettingsAsync(new UpdateSettingsRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateSettingsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## RateLimitPolicies
<details><summary><code>client.RateLimitPolicies.<a href="/src/Auth0.ManagementApi/RateLimitPolicies/RateLimitPoliciesClient.cs">ListAsync</a>(ListRateLimitPoliciesRequestParameters { ... }) -> Pager&lt;RateLimitPolicy&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.RateLimitPolicies.ListAsync(
    new ListRateLimitPoliciesRequestParameters
    {
        Resource = RateLimitPolicyResourceEnum.OauthAuthenticationApi,
        Consumer = RateLimitPolicyConsumerEnum.Client,
        ConsumerSelector = "consumer_selector",
        Take = 1,
        From = "from",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListRateLimitPoliciesRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.RateLimitPolicies.<a href="/src/Auth0.ManagementApi/RateLimitPolicies/RateLimitPoliciesClient.cs">CreateAsync</a>(CreateRateLimitPolicyRequestContent { ... }) -> WithRawResponseTask&lt;CreateRateLimitPolicyResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.RateLimitPolicies.CreateAsync(
    new CreateRateLimitPolicyRequestContent
    {
        Resource = RateLimitPolicyResourceEnum.OauthAuthenticationApi,
        Consumer = RateLimitPolicyConsumerEnum.Client,
        ConsumerSelector = "consumer_selector",
        Configuration = new RateLimitPolicyConfigurationZero
        {
            Action = RateLimitPolicyConfigurationZeroAction.Allow,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateRateLimitPolicyRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.RateLimitPolicies.<a href="/src/Auth0.ManagementApi/RateLimitPolicies/RateLimitPoliciesClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetRateLimitPolicyResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.RateLimitPolicies.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the Rate Limit Policy.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.RateLimitPolicies.<a href="/src/Auth0.ManagementApi/RateLimitPolicies/RateLimitPoliciesClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.RateLimitPolicies.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the Rate Limit Policy.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.RateLimitPolicies.<a href="/src/Auth0.ManagementApi/RateLimitPolicies/RateLimitPoliciesClient.cs">UpdateAsync</a>(id, PatchRateLimitPolicyRequestContent { ... }) -> WithRawResponseTask&lt;UpdateRateLimitPolicyResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.RateLimitPolicies.UpdateAsync(
    "id",
    new PatchRateLimitPolicyRequestContent
    {
        Configuration = new PatchRateLimitPolicyConfigurationRequestContentZero
        {
            Action = PatchRateLimitPolicyConfigurationRequestContentZeroAction.Allow,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the Rate Limit Policy.
    
</dd>
</dl>

<dl>
<dd>

**request:** `PatchRateLimitPolicyRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## RefreshTokens
<details><summary><code>client.RefreshTokens.<a href="/src/Auth0.ManagementApi/RefreshTokens/RefreshTokensClient.cs">ListAsync</a>(GetRefreshTokensRequestParameters { ... }) -> Pager&lt;RefreshTokenResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a paginated list of refresh tokens for a specific user, with optional filtering by client ID. Results are sorted by credential_id ascending.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.RefreshTokens.ListAsync(
    new GetRefreshTokensRequestParameters
    {
        UserId = "user_id",
        ClientId = "client_id",
        From = "from",
        Take = 1,
        Fields = "fields",
        IncludeFields = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetRefreshTokensRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.RefreshTokens.<a href="/src/Auth0.ManagementApi/RefreshTokens/RefreshTokensClient.cs">RevokeAsync</a>(RevokeRefreshTokensRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Revoke refresh tokens in bulk by ID list, user, user+client, or user+client+audience.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.RefreshTokens.RevokeAsync(new RevokeRefreshTokensRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `RevokeRefreshTokensRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.RefreshTokens.<a href="/src/Auth0.ManagementApi/RefreshTokens/RefreshTokensClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetRefreshTokenResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve refresh token information.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.RefreshTokens.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID refresh token to retrieve
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.RefreshTokens.<a href="/src/Auth0.ManagementApi/RefreshTokens/RefreshTokensClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a refresh token by its ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.RefreshTokens.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the refresh token to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.RefreshTokens.<a href="/src/Auth0.ManagementApi/RefreshTokens/RefreshTokensClient.cs">UpdateAsync</a>(id, UpdateRefreshTokenRequestContent { ... }) -> WithRawResponseTask&lt;UpdateRefreshTokenResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update a refresh token by its ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.RefreshTokens.UpdateAsync("id", new UpdateRefreshTokenRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the refresh token to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateRefreshTokenRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## ResourceServers
<details><summary><code>client.ResourceServers.<a href="/src/Auth0.ManagementApi/ResourceServers/ResourceServersClient.cs">ListAsync</a>(ListResourceServerRequestParameters { ... }) -> Pager&lt;ResourceServer&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details of all APIs associated with your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ResourceServers.ListAsync(
    new ListResourceServerRequestParameters
    {
        Identifiers = new List<string?>() { "identifiers" },
        Page = 1,
        PerPage = 1,
        IncludeTotals = true,
        IncludeFields = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListResourceServerRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ResourceServers.<a href="/src/Auth0.ManagementApi/ResourceServers/ResourceServersClient.cs">CreateAsync</a>(CreateResourceServerRequestContent { ... }) -> WithRawResponseTask&lt;CreateResourceServerResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a new API associated with your tenant. Note that all new APIs must be registered with Auth0. For more information, read <a href="https://www.auth0.com/docs/get-started/apis"> APIs</a>.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ResourceServers.CreateAsync(
    new CreateResourceServerRequestContent { Identifier = "identifier" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateResourceServerRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ResourceServers.<a href="/src/Auth0.ManagementApi/ResourceServers/ResourceServersClient.cs">SearchAsync</a>(SearchResourceServersRequestParameters { ... }) -> Pager&lt;ResourceServerSearchResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Search resource servers using SCIM or Lucene filter syntax with low-latency, eventually consistent results. Use the parser parameter to specify "scim" or "lucene" syntax (default: "lucene"). This endpoint provides an alternative to the standard GET /resource-servers endpoint with better performance for complex queries.
Results may not reflect recent updates immediately.

The `signing_secret` field is not supported by this endpoint.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ResourceServers.SearchAsync(
    new SearchResourceServersRequestParameters
    {
        Q = "q",
        Parser = SearchParserEnum.Scim,
        Fields = "fields",
        IncludeFields = true,
        Take = 1,
        From = "from",
        Sort = ResourceServerSortFieldEnum.Identifier,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SearchResourceServersRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ResourceServers.<a href="/src/Auth0.ManagementApi/ResourceServers/ResourceServersClient.cs">GetAsync</a>(id, GetResourceServerRequestParameters { ... }) -> WithRawResponseTask&lt;GetResourceServerResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve <a href="https://auth0.com/docs/apis">API</a> details with the given ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ResourceServers.GetAsync(
    "id",
    new GetResourceServerRequestParameters { IncludeFields = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID or audience of the resource server to retrieve.
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetResourceServerRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ResourceServers.<a href="/src/Auth0.ManagementApi/ResourceServers/ResourceServersClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete an existing API by ID. For more information, read <a href="https://www.auth0.com/docs/get-started/apis/api-settings">API Settings</a>.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ResourceServers.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID or the audience of the resource server to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.ResourceServers.<a href="/src/Auth0.ManagementApi/ResourceServers/ResourceServersClient.cs">UpdateAsync</a>(id, UpdateResourceServerRequestContent { ... }) -> WithRawResponseTask&lt;UpdateResourceServerResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Change an existing API setting by resource server ID. For more information, read <a href="https://www.auth0.com/docs/get-started/apis/api-settings">API Settings</a>.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ResourceServers.UpdateAsync("id", new UpdateResourceServerRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID or audience of the resource server to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateResourceServerRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Roles
<details><summary><code>client.Roles.<a href="/src/Auth0.ManagementApi/Roles/RolesClient.cs">ListAsync</a>(ListRolesRequestParameters { ... }) -> Pager&lt;Role&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of roles. Includes roles created in your tenant and, when `owner_id=auth0` is supplied, Auth0-managed System Roles.

**Note**: The returned list does not include standard roles available for tenant members, such as Admin or Support Access.

**Note**: When `include_totals=true`, the response may include a `total_is_capped` boolean. When `true`, `total` is a lower bound and the actual number of roles may be greater.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Roles.ListAsync(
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
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListRolesRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Roles.<a href="/src/Auth0.ManagementApi/Roles/RolesClient.cs">CreateAsync</a>(CreateRoleRequestContent { ... }) -> WithRawResponseTask&lt;CreateRoleResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a user role for [Role-Based Access Control](https://auth0.com/docs/manage-users/access-control/rbac).

**Note**: New roles are not associated with any permissions by default. To assign existing permissions to your role, review Associate Permissions with a Role. To create new permissions, review Add API Permissions.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Roles.CreateAsync(new CreateRoleRequestContent { Name = "name" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateRoleRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Roles.<a href="/src/Auth0.ManagementApi/Roles/RolesClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetRoleResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details about a specific [user role](https://auth0.com/docs/manage-users/access-control/rbac) specified by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Roles.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the role to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Roles.<a href="/src/Auth0.ManagementApi/Roles/RolesClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a specific [user role](https://auth0.com/docs/manage-users/access-control/rbac) from your tenant. Once deleted, it is removed from any user who was previously assigned that role. This action cannot be undone.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Roles.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the role to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Roles.<a href="/src/Auth0.ManagementApi/Roles/RolesClient.cs">UpdateAsync</a>(id, UpdateRoleRequestContent { ... }) -> WithRawResponseTask&lt;UpdateRoleResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Modify the details of a specific [user role](https://auth0.com/docs/manage-users/access-control/rbac) specified by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Roles.UpdateAsync("id", new UpdateRoleRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the role to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateRoleRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Rules
<details><summary><code>client.Rules.<a href="/src/Auth0.ManagementApi/Rules/RulesClient.cs">ListAsync</a>(ListRulesRequestParameters { ... }) -> Pager&lt;Rule&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a filtered list of [rules](https://auth0.com/docs/rules). Accepts a list of fields to include or exclude.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Rules.ListAsync(
    new ListRulesRequestParameters
    {
        Page = 1,
        PerPage = 1,
        IncludeTotals = true,
        Enabled = true,
        Fields = "fields",
        IncludeFields = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListRulesRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Rules.<a href="/src/Auth0.ManagementApi/Rules/RulesClient.cs">CreateAsync</a>(CreateRuleRequestContent { ... }) -> WithRawResponseTask&lt;CreateRuleResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a [new rule](https://auth0.com/docs/rules#create-a-new-rule-using-the-management-api).

Note: Changing a rule's stage of execution from the default `login_success` can change the rule's function signature to have user omitted.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Rules.CreateAsync(new CreateRuleRequestContent { Name = "name", Script = "script" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateRuleRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Rules.<a href="/src/Auth0.ManagementApi/Rules/RulesClient.cs">GetAsync</a>(id, GetRuleRequestParameters { ... }) -> WithRawResponseTask&lt;GetRuleResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve [rule](https://auth0.com/docs/rules) details. Accepts a list of fields to include or exclude in the result.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Rules.GetAsync(
    "id",
    new GetRuleRequestParameters { Fields = "fields", IncludeFields = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the rule to retrieve.
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetRuleRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Rules.<a href="/src/Auth0.ManagementApi/Rules/RulesClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a rule.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Rules.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the rule to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Rules.<a href="/src/Auth0.ManagementApi/Rules/RulesClient.cs">UpdateAsync</a>(id, UpdateRuleRequestContent { ... }) -> WithRawResponseTask&lt;UpdateRuleResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update an existing rule.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Rules.UpdateAsync("id", new UpdateRuleRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the rule to retrieve.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateRuleRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## RulesConfigs
<details><summary><code>client.RulesConfigs.<a href="/src/Auth0.ManagementApi/RulesConfigs/RulesConfigsClient.cs">ListAsync</a>() -> WithRawResponseTask&lt;IEnumerable&lt;RulesConfig&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve rules config variable keys.

    Note: For security, config variable values cannot be retrieved outside rule execution.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.RulesConfigs.ListAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.RulesConfigs.<a href="/src/Auth0.ManagementApi/RulesConfigs/RulesConfigsClient.cs">SetAsync</a>(key, SetRulesConfigRequestContent { ... }) -> WithRawResponseTask&lt;SetRulesConfigResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Sets a rules config variable.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.RulesConfigs.SetAsync("key", new SetRulesConfigRequestContent { Value = "value" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**key:** `string` — Key of the rules config variable to set (max length: 127 characters).
    
</dd>
</dl>

<dl>
<dd>

**request:** `SetRulesConfigRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.RulesConfigs.<a href="/src/Auth0.ManagementApi/RulesConfigs/RulesConfigsClient.cs">DeleteAsync</a>(key) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a rules config variable identified by its key.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.RulesConfigs.DeleteAsync("key");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**key:** `string` — Key of the rules config variable to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## SelfServiceProfiles
<details><summary><code>client.SelfServiceProfiles.<a href="/src/Auth0.ManagementApi/SelfServiceProfiles/SelfServiceProfilesClient.cs">ListAsync</a>(ListSelfServiceProfilesRequestParameters { ... }) -> Pager&lt;SelfServiceProfile&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves self-service profiles.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.SelfServiceProfiles.ListAsync(
    new ListSelfServiceProfilesRequestParameters
    {
        Page = 1,
        PerPage = 1,
        IncludeTotals = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListSelfServiceProfilesRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.SelfServiceProfiles.<a href="/src/Auth0.ManagementApi/SelfServiceProfiles/SelfServiceProfilesClient.cs">CreateAsync</a>(CreateSelfServiceProfileRequestContent { ... }) -> WithRawResponseTask&lt;CreateSelfServiceProfileResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a self-service profile.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.SelfServiceProfiles.CreateAsync(
    new CreateSelfServiceProfileRequestContent { Name = "name" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateSelfServiceProfileRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.SelfServiceProfiles.<a href="/src/Auth0.ManagementApi/SelfServiceProfiles/SelfServiceProfilesClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetSelfServiceProfileResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a self-service profile by Id.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.SelfServiceProfiles.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the self-service profile to retrieve
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.SelfServiceProfiles.<a href="/src/Auth0.ManagementApi/SelfServiceProfiles/SelfServiceProfilesClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes a self-service profile by Id.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.SelfServiceProfiles.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the self-service profile to delete
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.SelfServiceProfiles.<a href="/src/Auth0.ManagementApi/SelfServiceProfiles/SelfServiceProfilesClient.cs">UpdateAsync</a>(id, UpdateSelfServiceProfileRequestContent { ... }) -> WithRawResponseTask&lt;UpdateSelfServiceProfileResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates a self-service profile.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.SelfServiceProfiles.UpdateAsync("id", new UpdateSelfServiceProfileRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the self-service profile to update
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateSelfServiceProfileRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Sessions
<details><summary><code>client.Sessions.<a href="/src/Auth0.ManagementApi/Sessions/SessionsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetSessionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve session information.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Sessions.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of session to retrieve
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Sessions.<a href="/src/Auth0.ManagementApi/Sessions/SessionsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a session by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Sessions.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the session to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Sessions.<a href="/src/Auth0.ManagementApi/Sessions/SessionsClient.cs">UpdateAsync</a>(id, UpdateSessionRequestContent { ... }) -> WithRawResponseTask&lt;UpdateSessionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update session information.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Sessions.UpdateAsync("id", new UpdateSessionRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the session to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateSessionRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Sessions.<a href="/src/Auth0.ManagementApi/Sessions/SessionsClient.cs">RevokeAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Revokes a session by ID and all associated refresh tokens.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Sessions.RevokeAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the session to revoke.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Stats
<details><summary><code>client.Stats.<a href="/src/Auth0.ManagementApi/Stats/StatsClient.cs">GetActiveUsersCountAsync</a>() -> WithRawResponseTask&lt;double&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the number of active users that logged in during the last 30 days.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Stats.GetActiveUsersCountAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Stats.<a href="/src/Auth0.ManagementApi/Stats/StatsClient.cs">GetDailyAsync</a>(GetDailyStatsRequestParameters { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;DailyStats&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the number of logins, signups and breached-password detections (subscription required) that occurred each day within a specified date range.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Stats.GetDailyAsync(new GetDailyStatsRequestParameters { From = "from", To = "to" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetDailyStatsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## SupplementalSignals
<details><summary><code>client.SupplementalSignals.<a href="/src/Auth0.ManagementApi/SupplementalSignals/SupplementalSignalsClient.cs">GetAsync</a>() -> WithRawResponseTask&lt;GetSupplementalSignalsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get the supplemental signals configuration for a tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.SupplementalSignals.GetAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.SupplementalSignals.<a href="/src/Auth0.ManagementApi/SupplementalSignals/SupplementalSignalsClient.cs">PatchAsync</a>(UpdateSupplementalSignalsRequestContent { ... }) -> WithRawResponseTask&lt;PatchSupplementalSignalsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update the supplemental signals configuration for a tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.SupplementalSignals.PatchAsync(
    new UpdateSupplementalSignalsRequestContent { AkamaiEnabled = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateSupplementalSignalsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Tickets
<details><summary><code>client.Tickets.<a href="/src/Auth0.ManagementApi/Tickets/TicketsClient.cs">VerifyEmailAsync</a>(VerifyEmailTicketRequestContent { ... }) -> WithRawResponseTask&lt;VerifyEmailTicketResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create an email verification ticket for a given user. An email verification ticket is a generated URL that the user can consume to verify their email address.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Tickets.VerifyEmailAsync(new VerifyEmailTicketRequestContent { UserId = "user_id" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `VerifyEmailTicketRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Tickets.<a href="/src/Auth0.ManagementApi/Tickets/TicketsClient.cs">ChangePasswordAsync</a>(ChangePasswordTicketRequestContent { ... }) -> WithRawResponseTask&lt;ChangePasswordTicketResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a password change ticket for a given user. A password change ticket is a generated URL that the user can consume to start a reset password flow.

Note: This endpoint does not verify the given user’s identity. If you call this endpoint within your application, you must design your application to verify the user’s identity.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Tickets.ChangePasswordAsync(new ChangePasswordTicketRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ChangePasswordTicketRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## TokenExchangeProfiles
<details><summary><code>client.TokenExchangeProfiles.<a href="/src/Auth0.ManagementApi/TokenExchangeProfiles/TokenExchangeProfilesClient.cs">ListAsync</a>(TokenExchangeProfilesListRequest { ... }) -> Pager&lt;TokenExchangeProfileResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of all Token Exchange Profiles available in your tenant.

By using this feature, you agree to the applicable Free Trial terms in [Okta’s Master Subscription Agreement](https://www.okta.com/legal/). It is your responsibility to securely validate the user’s subject_token. See [User Guide](https://auth0.com/docs/authenticate/custom-token-exchange) for more details.

This endpoint supports Checkpoint pagination. To search by checkpoint, use the following parameters:

- `from`: Optional id from which to start selection.
- `take`: The total amount of entries to retrieve when using the from parameter. Defaults to 50.

**Note**: The first time you call this endpoint using checkpoint pagination, omit the `from` parameter. If there are more results, a `next` value is included in the response. You can use this for subsequent API calls. When `next` is no longer included in the response, no pages are remaining.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.TokenExchangeProfiles.ListAsync(
    new TokenExchangeProfilesListRequest { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `TokenExchangeProfilesListRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.TokenExchangeProfiles.<a href="/src/Auth0.ManagementApi/TokenExchangeProfiles/TokenExchangeProfilesClient.cs">CreateAsync</a>(CreateTokenExchangeProfileRequestContent { ... }) -> WithRawResponseTask&lt;CreateTokenExchangeProfileResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a new Token Exchange Profile within your tenant.

By using this feature, you agree to the applicable Free Trial terms in [Okta’s Master Subscription Agreement](https://www.okta.com/legal/). It is your responsibility to securely validate the user’s subject_token. See [User Guide](https://auth0.com/docs/authenticate/custom-token-exchange) for more details.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.TokenExchangeProfiles.CreateAsync(
    new CreateTokenExchangeProfileRequestContent
    {
        Name = "name",
        SubjectTokenType = "subject_token_type",
        ActionId = "action_id",
        Type = TokenExchangeProfileTypeEnum.CustomAuthentication,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateTokenExchangeProfileRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.TokenExchangeProfiles.<a href="/src/Auth0.ManagementApi/TokenExchangeProfiles/TokenExchangeProfilesClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetTokenExchangeProfileResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details about a single Token Exchange Profile specified by ID.

By using this feature, you agree to the applicable Free Trial terms in [Okta’s Master Subscription Agreement](https://www.okta.com/legal/). It is your responsibility to securely validate the user’s subject_token. See [User Guide](https://auth0.com/docs/authenticate/custom-token-exchange) for more details.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.TokenExchangeProfiles.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the Token Exchange Profile to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.TokenExchangeProfiles.<a href="/src/Auth0.ManagementApi/TokenExchangeProfiles/TokenExchangeProfilesClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a Token Exchange Profile within your tenant.

By using this feature, you agree to the applicable Free Trial terms in [Okta's Master Subscription Agreement](https://www.okta.com/legal/). It is your responsibility to securely validate the user's subject_token. See [User Guide](https://auth0.com/docs/authenticate/custom-token-exchange) for more details.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.TokenExchangeProfiles.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the Token Exchange Profile to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.TokenExchangeProfiles.<a href="/src/Auth0.ManagementApi/TokenExchangeProfiles/TokenExchangeProfilesClient.cs">UpdateAsync</a>(id, UpdateTokenExchangeProfileRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update a Token Exchange Profile within your tenant.

By using this feature, you agree to the applicable Free Trial terms in [Okta's Master Subscription Agreement](https://www.okta.com/legal/). It is your responsibility to securely validate the user's subject_token. See [User Guide](https://auth0.com/docs/authenticate/custom-token-exchange) for more details.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.TokenExchangeProfiles.UpdateAsync(
    "id",
    new UpdateTokenExchangeProfileRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the Token Exchange Profile to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateTokenExchangeProfileRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## UserAttributeProfiles
<details><summary><code>client.UserAttributeProfiles.<a href="/src/Auth0.ManagementApi/UserAttributeProfiles/UserAttributeProfilesClient.cs">ListAsync</a>(ListUserAttributeProfileRequestParameters { ... }) -> Pager&lt;UserAttributeProfile&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of User Attribute Profiles. This endpoint supports Checkpoint pagination.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.UserAttributeProfiles.ListAsync(
    new ListUserAttributeProfileRequestParameters { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListUserAttributeProfileRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.UserAttributeProfiles.<a href="/src/Auth0.ManagementApi/UserAttributeProfiles/UserAttributeProfilesClient.cs">CreateAsync</a>(CreateUserAttributeProfileRequestContent { ... }) -> WithRawResponseTask&lt;CreateUserAttributeProfileResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a User Attribute Profile.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.UserAttributeProfiles.CreateAsync(
    new CreateUserAttributeProfileRequestContent
    {
        Name = "name",
        UserAttributes = new Dictionary<
            string,
            UserAttributeProfileUserAttributeAdditionalProperties
        >()
        {
            {
                "key",
                new UserAttributeProfileUserAttributeAdditionalProperties
                {
                    Description = "description",
                    Label = "label",
                    ProfileRequired = true,
                    Auth0Mapping = "auth0_mapping",
                }
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateUserAttributeProfileRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.UserAttributeProfiles.<a href="/src/Auth0.ManagementApi/UserAttributeProfiles/UserAttributeProfilesClient.cs">ListTemplatesAsync</a>() -> WithRawResponseTask&lt;ListUserAttributeProfileTemplateResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of User Attribute Profile Templates.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.UserAttributeProfiles.ListTemplatesAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.UserAttributeProfiles.<a href="/src/Auth0.ManagementApi/UserAttributeProfiles/UserAttributeProfilesClient.cs">GetTemplateAsync</a>(id) -> WithRawResponseTask&lt;GetUserAttributeProfileTemplateResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a User Attribute Profile Template.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.UserAttributeProfiles.GetTemplateAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user-attribute-profile-template to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.UserAttributeProfiles.<a href="/src/Auth0.ManagementApi/UserAttributeProfiles/UserAttributeProfilesClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetUserAttributeProfileResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details about a single User Attribute Profile specified by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.UserAttributeProfiles.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user-attribute-profile to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.UserAttributeProfiles.<a href="/src/Auth0.ManagementApi/UserAttributeProfiles/UserAttributeProfilesClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a single User Attribute Profile specified by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.UserAttributeProfiles.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user-attribute-profile to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.UserAttributeProfiles.<a href="/src/Auth0.ManagementApi/UserAttributeProfiles/UserAttributeProfilesClient.cs">UpdateAsync</a>(id, UpdateUserAttributeProfileRequestContent { ... }) -> WithRawResponseTask&lt;UpdateUserAttributeProfileResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update the details of a specific User attribute profile, such as name, user_id and user_attributes.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.UserAttributeProfiles.UpdateAsync(
    "id",
    new UpdateUserAttributeProfileRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user attribute profile to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateUserAttributeProfileRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## UserBlocks
<details><summary><code>client.UserBlocks.<a href="/src/Auth0.ManagementApi/UserBlocks/UserBlocksClient.cs">ListByIdentifierAsync</a>(ListUserBlocksByIdentifierRequestParameters { ... }) -> WithRawResponseTask&lt;ListUserBlocksByIdentifierResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details of all [Brute-force Protection](https://auth0.com/docs/secure/attack-protection/brute-force-protection) blocks for a user with the given identifier (username, phone number, or email).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.UserBlocks.ListByIdentifierAsync(
    new ListUserBlocksByIdentifierRequestParameters
    {
        Identifier = "identifier",
        ConsiderBruteForceEnablement = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListUserBlocksByIdentifierRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.UserBlocks.<a href="/src/Auth0.ManagementApi/UserBlocks/UserBlocksClient.cs">DeleteByIdentifierAsync</a>(DeleteUserBlocksByIdentifierRequestParameters { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove all [Brute-force Protection](https://auth0.com/docs/secure/attack-protection/brute-force-protection) blocks for the user with the given identifier (username, phone number, or email).

Note: This endpoint does not unblock users that were [blocked by a tenant administrator](https://auth0.com/docs/user-profile#block-and-unblock-a-user).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.UserBlocks.DeleteByIdentifierAsync(
    new DeleteUserBlocksByIdentifierRequestParameters { Identifier = "identifier" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `DeleteUserBlocksByIdentifierRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.UserBlocks.<a href="/src/Auth0.ManagementApi/UserBlocks/UserBlocksClient.cs">ListAsync</a>(id, ListUserBlocksRequestParameters { ... }) -> WithRawResponseTask&lt;ListUserBlocksResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details of all [Brute-force Protection](https://auth0.com/docs/secure/attack-protection/brute-force-protection) blocks for the user with the given ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.UserBlocks.ListAsync(
    "id",
    new ListUserBlocksRequestParameters { ConsiderBruteForceEnablement = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — user_id of the user blocks to retrieve.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListUserBlocksRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.UserBlocks.<a href="/src/Auth0.ManagementApi/UserBlocks/UserBlocksClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove all [Brute-force Protection](https://auth0.com/docs/secure/attack-protection/brute-force-protection) blocks for the user with the given ID.

Note: This endpoint does not unblock users that were [blocked by a tenant administrator](https://auth0.com/docs/user-profile#block-and-unblock-a-user).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.UserBlocks.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The user_id of the user to update.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Users
<details><summary><code>client.Users.<a href="/src/Auth0.ManagementApi/Users/UsersClient.cs">ListAsync</a>(ListUsersRequestParameters { ... }) -> Pager&lt;UserResponseSchema&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

This endpoint retrieves details of users. It's best suited to interactive, best-effort search and lookups where slightly stale results are acceptable. With it, you can:

- Specify search criteria for users
- Sort the users to be returned
- Select the fields to be returned
- Specify the number of users to retrieve per page and the page index

This endpoint is **not suited for use in critical paths**. It is eventually consistent and runs under a short (~2 second) query time limit, so results can be stale and heavy queries can return a 503.

- Do not use this endpoint for authentication, account linking, or logic inside login-flow Actions. Instead, [look users up directly by ID or email](https://auth0.com/docs/manage-users/user-search/get-users-by-id-or-email#management-api) to get their current state.
- Do not use this endpoint to keep an external system in sync with user data. Instead, subscribe to [Event Streams](https://auth0.com/docs/customize/events/sync-data-across-systems) to receive every change as it happens.
- Do not use this endpoint to enumerate or export your entire user base. Instead, run a [bulk user export](https://auth0.com/docs/manage-users/user-migration/bulk-user-exports) to retrieve the full set.

Use the `q` query parameter to match users with [query string syntax](https://auth0.com/docs/manage-users/user-search/user-search-query-syntax). For full instructions and guidance, see [How to List and Search Users](https://auth0.com/docs/manage-users/user-search/list-and-search-users).

For efficient queries, prefer indexed top-level fields and exact matches. Certain kinds of queries can be slow and may time out, such as filtering on freeform or multi-value fields (like user-defined attributes in `app_metadata` or `user_metadata`) or using leading wildcards.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.ListAsync(
    new ListUsersRequestParameters
    {
        Page = 1,
        PerPage = 1,
        IncludeTotals = true,
        Sort = "sort",
        Connection = "connection",
        Fields = "fields",
        IncludeFields = true,
        Q = "q",
        SearchEngine = SearchEngineVersionsEnum.V1,
        PrimaryOrder = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListUsersRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.<a href="/src/Auth0.ManagementApi/Users/UsersClient.cs">CreateAsync</a>(CreateUserRequestContent { ... }) -> WithRawResponseTask&lt;CreateUserResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a new user for a given [database](https://auth0.com/docs/connections/database) or [passwordless](https://auth0.com/docs/connections/passwordless) connection.

Note: `connection` is required but other parameters such as `email` and `password` are dependent upon the type of connection.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.CreateAsync(new CreateUserRequestContent { Connection = "connection" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateUserRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.<a href="/src/Auth0.ManagementApi/Users/UsersClient.cs">ListUsersByEmailAsync</a>(ListUsersByEmailRequestParameters { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;UserResponseSchema&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Find users by email. If Auth0 is the identity provider (idP), the email address associated with a user is saved in lower case, regardless of how you initially provided it. 

For example, if you register a user as JohnSmith@example.com, Auth0 saves the user's email as johnsmith@example.com. 

Therefore, when using this endpoint, make sure that you are searching for users via email addresses using the correct case.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.ListUsersByEmailAsync(
    new ListUsersByEmailRequestParameters
    {
        Fields = "fields",
        IncludeFields = true,
        Email = "email",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListUsersByEmailRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.<a href="/src/Auth0.ManagementApi/Users/UsersClient.cs">GetAsync</a>(id, GetUserRequestParameters { ... }) -> WithRawResponseTask&lt;GetUserResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve user details. A list of fields to include or exclude may also be specified. For more information, see [Retrieve Users with the Get Users Endpoint](https://auth0.com/docs/manage-users/user-search/retrieve-users-with-get-users-endpoint).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.GetAsync(
    "id",
    new GetUserRequestParameters { Fields = "fields", IncludeFields = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user to retrieve.
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetUserRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.<a href="/src/Auth0.ManagementApi/Users/UsersClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a user by user ID. This action cannot be undone. For Auth0 Dashboard instructions, see [Delete Users](https://auth0.com/docs/manage-users/user-accounts/delete-users).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.<a href="/src/Auth0.ManagementApi/Users/UsersClient.cs">UpdateAsync</a>(id, UpdateUserRequestContent { ... }) -> WithRawResponseTask&lt;UpdateUserResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update a user.

These are the attributes that can be updated at the root level:

- app_metadata
- blocked
- email
- email_verified
- family_name
- given_name
- name
- nickname
- password
- phone_number
- phone_verified
- picture
- username
- user_metadata
- verify_email

Some considerations:

- The properties of the new object will replace the old ones.
- The metadata fields are an exception to this rule (`user_metadata` and `app_metadata`). These properties are merged instead of being replaced but be careful, the merge only occurs on the first level.
- If you are updating `email`, `email_verified`, `phone_number`, `phone_verified`, `username` or `password` of a secondary identity, you need to specify the `connection` property too.
- If you are updating `email` or `phone_number` you can specify, optionally, the `client_id` property.
- Updating `email_verified` is not supported for enterprise and passwordless sms connections.
- Updating the `blocked` to `false` does not affect the user's blocked state from an excessive amount of incorrectly provided credentials. Use the "Unblock a user" endpoint from the "User Blocks" API to change the user's state.
- Supported attributes can be unset by supplying `null` as the value.

**Updating a field (non-metadata property)**

To mark the email address of a user as verified, the body to send should be:

```json
{ "email_verified": true }
```

**Updating a user metadata root property**

Let's assume that our test user has the following `user_metadata`:

```json
{ "user_metadata" : { "profileCode": 1479 } }
```

To add the field `addresses` the body to send should be:

```json
{ "user_metadata" : { "addresses": {"work_address": "100 Industrial Way"} }}
```

The modified object ends up with the following `user_metadata` property:

```json
{
  "user_metadata": {
    "profileCode": 1479,
    "addresses": { "work_address": "100 Industrial Way" }
  }
}
```

**Updating an inner user metadata property**

If there's existing user metadata to which we want to add  `"home_address": "742 Evergreen Terrace"` (using the `addresses` property) we should send the whole `addresses` object. Since this is a first-level object, the object will be merged in, but its own properties will not be. The body to send should be:

```json
{
  "user_metadata": {
    "addresses": {
      "work_address": "100 Industrial Way",
      "home_address": "742 Evergreen Terrace"
    }
  }
}
```

The modified object ends up with the following `user_metadata` property:

```json
{
  "user_metadata": {
    "profileCode": 1479,
    "addresses": {
      "work_address": "100 Industrial Way",
      "home_address": "742 Evergreen Terrace"
    }
  }
}
```
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.UpdateAsync("id", new UpdateUserRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateUserRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.<a href="/src/Auth0.ManagementApi/Users/UsersClient.cs">ListConsentSigningKeysAsync</a>(id) -> WithRawResponseTask&lt;ListUserConsentSigningKeysResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve all consent signing keys registered for a user. Returns an empty `keys` array when the user has no keys registered.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.ListConsentSigningKeysAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the user.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.<a href="/src/Auth0.ManagementApi/Users/UsersClient.cs">GetConsentSigningKeyAsync</a>(id, kid) -> WithRawResponseTask&lt;ConsentSigningKey&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a single consent signing key for a user by its key identifier (kid). Returns 404 if the key does not exist.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.GetConsentSigningKeyAsync("id", "kid");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the user.
    
</dd>
</dl>

<dl>
<dd>

**kid:** `string` — The key identifier of the consent signing key.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.<a href="/src/Auth0.ManagementApi/Users/UsersClient.cs">DeleteConsentSigningKeyAsync</a>(id, kid) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove a single consent signing key for a user by its key identifier (kid). The operation is idempotent and returns 204 whether or not the key existed.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.DeleteConsentSigningKeyAsync("id", "kid");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the user.
    
</dd>
</dl>

<dl>
<dd>

**kid:** `string` — The key identifier of the consent signing key.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.<a href="/src/Auth0.ManagementApi/Users/UsersClient.cs">RegenerateRecoveryCodeAsync</a>(id) -> WithRawResponseTask&lt;RegenerateUsersRecoveryCodeResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove an existing multi-factor authentication (MFA) [recovery code](https://auth0.com/docs/secure/multi-factor-authentication/reset-user-mfa) and generate a new one. If a user cannot access the original device or account used for MFA enrollment, they can use a recovery code to authenticate.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.RegenerateRecoveryCodeAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user to regenerate a multi-factor authentication recovery code for.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.<a href="/src/Auth0.ManagementApi/Users/UsersClient.cs">RevokeAccessAsync</a>(id, RevokeUserAccessRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Revokes selected resources related to a user (sessions, refresh tokens, ...).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.RevokeAccessAsync("id", new RevokeUserAccessRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user.
    
</dd>
</dl>

<dl>
<dd>

**request:** `RevokeUserAccessRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## WorkloadIdentityIssuers
<details><summary><code>client.WorkloadIdentityIssuers.<a href="/src/Auth0.ManagementApi/WorkloadIdentityIssuers/WorkloadIdentityIssuersClient.cs">ListAsync</a>(ListWorkloadIdentityIssuersRequestParameters { ... }) -> Pager&lt;WorkloadIdentityIssuer&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

List the tenant's workload identity issuers, newest first by <code>created_at</code>. Uses checkpoint pagination: pass the <code>next</code> cursor from a previous response as the <code>from</code> query parameter to retrieve the following page.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.WorkloadIdentityIssuers.ListAsync(
    new ListWorkloadIdentityIssuersRequestParameters { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListWorkloadIdentityIssuersRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.WorkloadIdentityIssuers.<a href="/src/Auth0.ManagementApi/WorkloadIdentityIssuers/WorkloadIdentityIssuersClient.cs">CreateAsync</a>(CreateWorkloadIdentityIssuerRequestContent { ... }) -> WithRawResponseTask&lt;WorkloadIdentityIssuer&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a workload identity issuer for the tenant. A tenant may hold at most 10 issuers, and the <code>issuer</code> URL is unique per tenant, so a duplicate returns <code>409 Conflict</code>.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.WorkloadIdentityIssuers.CreateAsync(
    new CreateWorkloadIdentityIssuerRequestContent { Issuer = "issuer", JwksUri = "jwks_uri" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateWorkloadIdentityIssuerRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.WorkloadIdentityIssuers.<a href="/src/Auth0.ManagementApi/WorkloadIdentityIssuers/WorkloadIdentityIssuersClient.cs">GetAsync</a>(issuerId) -> WithRawResponseTask&lt;WorkloadIdentityIssuer&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a single workload identity issuer by its identifier. Returns <code>404</code> if no issuer with the given ID exists for the tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.WorkloadIdentityIssuers.GetAsync("issuer_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**issuerId:** `string` — ID of the workload identity issuer.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.WorkloadIdentityIssuers.<a href="/src/Auth0.ManagementApi/WorkloadIdentityIssuers/WorkloadIdentityIssuersClient.cs">DeleteAsync</a>(issuerId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a workload identity issuer. Idempotent: returns <code>204 No Content</code> whether or not an issuer with the given ID existed. Deleting an issuer that a client is still associated with returns <code>409 Conflict</code>.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.WorkloadIdentityIssuers.DeleteAsync("issuer_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**issuerId:** `string` — ID of the workload identity issuer.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.WorkloadIdentityIssuers.<a href="/src/Auth0.ManagementApi/WorkloadIdentityIssuers/WorkloadIdentityIssuersClient.cs">UpdateAsync</a>(issuerId, UpdateWorkloadIdentityIssuerRequestContent { ... }) -> WithRawResponseTask&lt;WorkloadIdentityIssuer&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update a workload identity issuer. Omitted top-level fields remain unchanged, and a supplied <code>mappings</code> replaces the stored array. <code>issuer</code> and <code>jwks_uri</code> cannot be cleared.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.WorkloadIdentityIssuers.UpdateAsync(
    "issuer_id",
    new UpdateWorkloadIdentityIssuerRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**issuerId:** `string` — ID of the workload identity issuer.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateWorkloadIdentityIssuerRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Actions Versions
<details><summary><code>client.Actions.Versions.<a href="/src/Auth0.ManagementApi/Actions/Versions/VersionsClient.cs">ListAsync</a>(actionId, ListActionVersionsRequestParameters { ... }) -> Pager&lt;ActionVersion&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve all of an action's versions. An action version is created whenever an action is deployed. An action version is immutable, once created.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.Versions.ListAsync(
    "actionId",
    new ListActionVersionsRequestParameters { Page = 1, PerPage = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**actionId:** `string` — The ID of the action.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListActionVersionsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Actions.Versions.<a href="/src/Auth0.ManagementApi/Actions/Versions/VersionsClient.cs">GetAsync</a>(actionId, id) -> WithRawResponseTask&lt;GetActionVersionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a specific version of an action. An action version is created whenever an action is deployed. An action version is immutable, once created.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.Versions.GetAsync("actionId", "id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**actionId:** `string` — The ID of the action.
    
</dd>
</dl>

<dl>
<dd>

**id:** `string` — The ID of the action version.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Actions.Versions.<a href="/src/Auth0.ManagementApi/Actions/Versions/VersionsClient.cs">DeployAsync</a>(actionId, id, Optional&lt;DeployActionVersionRequestContent?&gt; { ... }) -> WithRawResponseTask&lt;DeployActionVersionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Performs the equivalent of a roll-back of an action to an earlier, specified version. Creates a new, deployed action version that is identical to the specified version. If this action is currently bound to a trigger, the system will begin executing the newly-created version immediately.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.Versions.DeployAsync(
    "actionId",
    "id",
    new DeployActionVersionRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**actionId:** `string` — The ID of an action.
    
</dd>
</dl>

<dl>
<dd>

**id:** `string` — The ID of an action version.
    
</dd>
</dl>

<dl>
<dd>

**request:** `Optional<DeployActionVersionRequestContent?>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Actions Executions
<details><summary><code>client.Actions.Executions.<a href="/src/Auth0.ManagementApi/Actions/Executions/ExecutionsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetActionExecutionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve information about a specific execution of a trigger. Relevant execution IDs will be included in tenant logs generated as part of that authentication flow. Executions will only be stored for 10 days after their creation.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.Executions.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the execution to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Actions Modules
<details><summary><code>client.Actions.Modules.<a href="/src/Auth0.ManagementApi/Actions/Modules/ModulesClient.cs">ListAsync</a>(GetActionModulesRequestParameters { ... }) -> Pager&lt;ActionModuleListItem&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a paginated list of all Actions Modules with optional filtering and totals.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.Modules.ListAsync(
    new GetActionModulesRequestParameters { Page = 1, PerPage = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetActionModulesRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Actions.Modules.<a href="/src/Auth0.ManagementApi/Actions/Modules/ModulesClient.cs">CreateAsync</a>(CreateActionModuleRequestContent { ... }) -> WithRawResponseTask&lt;CreateActionModuleResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a new Actions Module for reusable code across actions.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.Modules.CreateAsync(
    new CreateActionModuleRequestContent { Name = "name", Code = "code" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateActionModuleRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Actions.Modules.<a href="/src/Auth0.ManagementApi/Actions/Modules/ModulesClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetActionModuleResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details of a specific Actions Module by its unique identifier.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.Modules.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the action module to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Actions.Modules.<a href="/src/Auth0.ManagementApi/Actions/Modules/ModulesClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Permanently delete an Actions Module. This will fail if the module is still in use by any actions.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.Modules.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the Actions Module to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Actions.Modules.<a href="/src/Auth0.ManagementApi/Actions/Modules/ModulesClient.cs">UpdateAsync</a>(id, UpdateActionModuleRequestContent { ... }) -> WithRawResponseTask&lt;UpdateActionModuleResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update properties of an existing Actions Module, such as code, dependencies, or secrets.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.Modules.UpdateAsync("id", new UpdateActionModuleRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the action module to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateActionModuleRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Actions.Modules.<a href="/src/Auth0.ManagementApi/Actions/Modules/ModulesClient.cs">ListActionsAsync</a>(id, GetActionModuleActionsRequestParameters { ... }) -> Pager&lt;ActionModuleAction&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists all actions that are using a specific Actions Module, showing which deployed action versions reference this Actions Module.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.Modules.ListActionsAsync(
    "id",
    new GetActionModuleActionsRequestParameters { Page = 1, PerPage = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The unique ID of the module.
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetActionModuleActionsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Actions.Modules.<a href="/src/Auth0.ManagementApi/Actions/Modules/ModulesClient.cs">RollbackAsync</a>(id, RollbackActionModuleRequestParameters { ... }) -> WithRawResponseTask&lt;RollbackActionModuleResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Rolls back an Actions Module's draft to a previously created version. This action copies the code, dependencies, and secrets from the specified version into the current draft.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.Modules.RollbackAsync(
    "id",
    new RollbackActionModuleRequestParameters { ModuleVersionId = "module_version_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The unique ID of the module to roll back.
    
</dd>
</dl>

<dl>
<dd>

**request:** `RollbackActionModuleRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Actions Triggers
<details><summary><code>client.Actions.Triggers.<a href="/src/Auth0.ManagementApi/Actions/Triggers/TriggersClient.cs">ListAsync</a>() -> WithRawResponseTask&lt;ListActionTriggersResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the set of triggers currently available within actions. A trigger is an extensibility point to which actions can be bound.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.Triggers.ListAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Actions Modules Versions
<details><summary><code>client.Actions.Modules.Versions.<a href="/src/Auth0.ManagementApi/Actions/Modules/Versions/VersionsClient.cs">ListAsync</a>(id, GetActionModuleVersionsRequestParameters { ... }) -> Pager&lt;ActionModuleVersion&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

List all published versions of a specific Actions Module.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.Modules.Versions.ListAsync(
    "id",
    new GetActionModuleVersionsRequestParameters { Page = 1, PerPage = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The unique ID of the module.
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetActionModuleVersionsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Actions.Modules.Versions.<a href="/src/Auth0.ManagementApi/Actions/Modules/Versions/VersionsClient.cs">CreateAsync</a>(id) -> WithRawResponseTask&lt;CreateActionModuleVersionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates a new immutable version of an Actions Module from the current draft version. This publishes the draft as a new version that can be referenced by actions, while maintaining the existing draft for continued development.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.Modules.Versions.CreateAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the action module to create a version for.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Actions.Modules.Versions.<a href="/src/Auth0.ManagementApi/Actions/Modules/Versions/VersionsClient.cs">GetAsync</a>(id, versionId) -> WithRawResponseTask&lt;GetActionModuleVersionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the details of a specific, immutable version of an Actions Module.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.Modules.Versions.GetAsync("id", "versionId");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The unique ID of the module.
    
</dd>
</dl>

<dl>
<dd>

**versionId:** `string` — The unique ID of the module version to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Actions Triggers Bindings
<details><summary><code>client.Actions.Triggers.Bindings.<a href="/src/Auth0.ManagementApi/Actions/Triggers/Bindings/BindingsClient.cs">ListAsync</a>(triggerId, ListActionTriggerBindingsRequestParameters { ... }) -> Pager&lt;ActionBinding&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the actions that are bound to a trigger. Once an action is created and deployed, it must be attached (i.e. bound) to a trigger so that it will be executed as part of a flow. The list of actions returned reflects the order in which they will be executed during the appropriate flow.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.Triggers.Bindings.ListAsync(
    ActionTriggerTypeEnum.PostLogin,
    new ListActionTriggerBindingsRequestParameters { Page = 1, PerPage = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**triggerId:** `ActionTriggerTypeEnum` — An actions extensibility point.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListActionTriggerBindingsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Actions.Triggers.Bindings.<a href="/src/Auth0.ManagementApi/Actions/Triggers/Bindings/BindingsClient.cs">UpdateManyAsync</a>(triggerId, UpdateActionBindingsRequestContent { ... }) -> WithRawResponseTask&lt;UpdateActionBindingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update the actions that are bound (i.e. attached) to a trigger. Once an action is created and deployed, it must be attached (i.e. bound) to a trigger so that it will be executed as part of a flow. The order in which the actions are provided will determine the order in which they are executed.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Actions.Triggers.Bindings.UpdateManyAsync(
    ActionTriggerTypeEnum.PostLogin,
    new UpdateActionBindingsRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**triggerId:** `ActionTriggerTypeEnum` — An actions extensibility point.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateActionBindingsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Anomaly Blocks
<details><summary><code>client.Anomaly.Blocks.<a href="/src/Auth0.ManagementApi/Anomaly/Blocks/BlocksClient.cs">CheckIpAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Check if the given IP address is blocked via the <a href="https://auth0.com/docs/configure/attack-protection/suspicious-ip-throttling">Suspicious IP Throttling</a> due to multiple suspicious attempts.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Anomaly.Blocks.CheckIpAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — IP address to check.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Anomaly.Blocks.<a href="/src/Auth0.ManagementApi/Anomaly/Blocks/BlocksClient.cs">UnblockIpAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove a block imposed by <a href="https://auth0.com/docs/configure/attack-protection/suspicious-ip-throttling">Suspicious IP Throttling</a> for the given IP address.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Anomaly.Blocks.UnblockIpAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — IP address to unblock.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## AttackProtection BotDetection
<details><summary><code>client.AttackProtection.BotDetection.<a href="/src/Auth0.ManagementApi/AttackProtection/BotDetection/BotDetectionClient.cs">GetAsync</a>() -> WithRawResponseTask&lt;GetBotDetectionSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get the Bot Detection configuration of your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.AttackProtection.BotDetection.GetAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.AttackProtection.BotDetection.<a href="/src/Auth0.ManagementApi/AttackProtection/BotDetection/BotDetectionClient.cs">UpdateAsync</a>(UpdateBotDetectionSettingsRequestContent { ... }) -> WithRawResponseTask&lt;UpdateBotDetectionSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update the Bot Detection configuration of your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.AttackProtection.BotDetection.UpdateAsync(
    new UpdateBotDetectionSettingsRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateBotDetectionSettingsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## AttackProtection BreachedPasswordDetection
<details><summary><code>client.AttackProtection.BreachedPasswordDetection.<a href="/src/Auth0.ManagementApi/AttackProtection/BreachedPasswordDetection/BreachedPasswordDetectionClient.cs">GetAsync</a>() -> WithRawResponseTask&lt;GetBreachedPasswordDetectionSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details of the Breached Password Detection configuration of your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.AttackProtection.BreachedPasswordDetection.GetAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.AttackProtection.BreachedPasswordDetection.<a href="/src/Auth0.ManagementApi/AttackProtection/BreachedPasswordDetection/BreachedPasswordDetectionClient.cs">UpdateAsync</a>(UpdateBreachedPasswordDetectionSettingsRequestContent { ... }) -> WithRawResponseTask&lt;UpdateBreachedPasswordDetectionSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update details of the Breached Password Detection configuration of your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.AttackProtection.BreachedPasswordDetection.UpdateAsync(
    new UpdateBreachedPasswordDetectionSettingsRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateBreachedPasswordDetectionSettingsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## AttackProtection BruteForceProtection
<details><summary><code>client.AttackProtection.BruteForceProtection.<a href="/src/Auth0.ManagementApi/AttackProtection/BruteForceProtection/BruteForceProtectionClient.cs">GetAsync</a>() -> WithRawResponseTask&lt;GetBruteForceSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details of the Brute-force Protection configuration of your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.AttackProtection.BruteForceProtection.GetAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.AttackProtection.BruteForceProtection.<a href="/src/Auth0.ManagementApi/AttackProtection/BruteForceProtection/BruteForceProtectionClient.cs">UpdateAsync</a>(UpdateBruteForceSettingsRequestContent { ... }) -> WithRawResponseTask&lt;UpdateBruteForceSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update the Brute-force Protection configuration of your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.AttackProtection.BruteForceProtection.UpdateAsync(
    new UpdateBruteForceSettingsRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateBruteForceSettingsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## AttackProtection Captcha
<details><summary><code>client.AttackProtection.Captcha.<a href="/src/Auth0.ManagementApi/AttackProtection/Captcha/CaptchaClient.cs">GetAsync</a>() -> WithRawResponseTask&lt;GetAttackProtectionCaptchaResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get the CAPTCHA configuration for your client.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.AttackProtection.Captcha.GetAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.AttackProtection.Captcha.<a href="/src/Auth0.ManagementApi/AttackProtection/Captcha/CaptchaClient.cs">UpdateAsync</a>(UpdateAttackProtectionCaptchaRequestContent { ... }) -> WithRawResponseTask&lt;UpdateAttackProtectionCaptchaResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update existing CAPTCHA configuration for your client.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.AttackProtection.Captcha.UpdateAsync(
    new UpdateAttackProtectionCaptchaRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateAttackProtectionCaptchaRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## AttackProtection PhoneProviderProtection
<details><summary><code>client.AttackProtection.PhoneProviderProtection.<a href="/src/Auth0.ManagementApi/AttackProtection/PhoneProviderProtection/PhoneProviderProtectionClient.cs">GetAsync</a>() -> WithRawResponseTask&lt;GetPhoneProviderProtectionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get the phone provider protection configuration for a tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.AttackProtection.PhoneProviderProtection.GetAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.AttackProtection.PhoneProviderProtection.<a href="/src/Auth0.ManagementApi/AttackProtection/PhoneProviderProtection/PhoneProviderProtectionClient.cs">PatchAsync</a>(PatchPhoneProviderProtectionRequestContent { ... }) -> WithRawResponseTask&lt;PatchPhoneProviderProtectionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update the phone provider protection configuration for a tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.AttackProtection.PhoneProviderProtection.PatchAsync(
    new PatchPhoneProviderProtectionRequestContent
    {
        Type = PhoneProviderProtectionBackoffStrategyEnum.Exponential,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `PatchPhoneProviderProtectionRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## AttackProtection SuspiciousIpThrottling
<details><summary><code>client.AttackProtection.SuspiciousIpThrottling.<a href="/src/Auth0.ManagementApi/AttackProtection/SuspiciousIpThrottling/SuspiciousIpThrottlingClient.cs">GetAsync</a>() -> WithRawResponseTask&lt;GetSuspiciousIpThrottlingSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details of the Suspicious IP Throttling configuration of your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.AttackProtection.SuspiciousIpThrottling.GetAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.AttackProtection.SuspiciousIpThrottling.<a href="/src/Auth0.ManagementApi/AttackProtection/SuspiciousIpThrottling/SuspiciousIpThrottlingClient.cs">UpdateAsync</a>(UpdateSuspiciousIpThrottlingSettingsRequestContent { ... }) -> WithRawResponseTask&lt;UpdateSuspiciousIpThrottlingSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update the details of the Suspicious IP Throttling configuration of your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.AttackProtection.SuspiciousIpThrottling.UpdateAsync(
    new UpdateSuspiciousIpThrottlingSettingsRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateSuspiciousIpThrottlingSettingsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Branding Templates
<details><summary><code>client.Branding.Templates.<a href="/src/Auth0.ManagementApi/Branding/Templates/TemplatesClient.cs">GetUniversalLoginAsync</a>() -> WithRawResponseTask&lt;GetUniversalLoginTemplateResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.Templates.GetUniversalLoginAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Branding.Templates.<a href="/src/Auth0.ManagementApi/Branding/Templates/TemplatesClient.cs">UpdateUniversalLoginAsync</a>(UpdateUniversalLoginTemplateRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update the Universal Login branding template.

When `content-type` header is set to `application/json`:

```json
{
  "template": "<!DOCTYPE html>{% assign resolved_dir = dir | default: \"auto\" %}<html lang=\"{{locale}}\" dir=\"{{resolved_dir}}\"><head>{%- auth0:head -%}</head><body class=\"_widget-auto-layout\">{%- auth0:widget -%}</body></html>"
}
```

When `content-type` header is set to `text/html`:

```html
<!DOCTYPE html>
{% assign resolved_dir = dir | default: "auto" %}
<html lang="{{locale}}" dir="{{resolved_dir}}">
  <head>
    {%- auth0:head -%}
  </head>
  <body class="_widget-auto-layout">
    {%- auth0:widget -%}
  </body>
</html>
```
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.Templates.UpdateUniversalLoginAsync("string");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateUniversalLoginTemplateRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Branding.Templates.<a href="/src/Auth0.ManagementApi/Branding/Templates/TemplatesClient.cs">DeleteUniversalLoginAsync</a>() -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.Templates.DeleteUniversalLoginAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Branding Themes
<details><summary><code>client.Branding.Themes.<a href="/src/Auth0.ManagementApi/Branding/Themes/ThemesClient.cs">CreateAsync</a>(CreateBrandingThemeRequestContent { ... }) -> WithRawResponseTask&lt;CreateBrandingThemeResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create branding theme.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.Themes.CreateAsync(
    new CreateBrandingThemeRequestContent
    {
        Borders = new BrandingThemeBorders
        {
            ButtonBorderRadius = 1.1,
            ButtonBorderWeight = 1.1,
            ButtonsStyle = BrandingThemeBordersButtonsStyleEnum.Pill,
            InputBorderRadius = 1.1,
            InputBorderWeight = 1.1,
            InputsStyle = BrandingThemeBordersInputsStyleEnum.Pill,
            ShowWidgetShadow = true,
            WidgetBorderWeight = 1.1,
            WidgetCornerRadius = 1.1,
        },
        Colors = new BrandingThemeColors
        {
            BodyText = "body_text",
            Error = "error",
            Header = "header",
            Icons = "icons",
            InputBackground = "input_background",
            InputBorder = "input_border",
            InputFilledText = "input_filled_text",
            InputLabelsPlaceholders = "input_labels_placeholders",
            LinksFocusedComponents = "links_focused_components",
            PrimaryButton = "primary_button",
            PrimaryButtonLabel = "primary_button_label",
            SecondaryButtonBorder = "secondary_button_border",
            SecondaryButtonLabel = "secondary_button_label",
            Success = "success",
            WidgetBackground = "widget_background",
            WidgetBorder = "widget_border",
        },
        Fonts = new BrandingThemeFonts
        {
            BodyText = new BrandingThemeFontBodyText { Bold = true, Size = 1.1 },
            ButtonsText = new BrandingThemeFontButtonsText { Bold = true, Size = 1.1 },
            FontUrl = "font_url",
            InputLabels = new BrandingThemeFontInputLabels { Bold = true, Size = 1.1 },
            Links = new BrandingThemeFontLinks { Bold = true, Size = 1.1 },
            LinksStyle = BrandingThemeFontLinksStyleEnum.Normal,
            ReferenceTextSize = 1.1,
            Subtitle = new BrandingThemeFontSubtitle { Bold = true, Size = 1.1 },
            Title = new BrandingThemeFontTitle { Bold = true, Size = 1.1 },
        },
        PageBackground = new BrandingThemePageBackground
        {
            BackgroundColor = "background_color",
            BackgroundImageUrl = "background_image_url",
            PageLayout = BrandingThemePageBackgroundPageLayoutEnum.Center,
        },
        Widget = new BrandingThemeWidget
        {
            HeaderTextAlignment = BrandingThemeWidgetHeaderTextAlignmentEnum.Center,
            LogoHeight = 1.1,
            LogoPosition = BrandingThemeWidgetLogoPositionEnum.Center,
            LogoUrl = "logo_url",
            SocialButtonsLayout = BrandingThemeWidgetSocialButtonsLayoutEnum.Bottom,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateBrandingThemeRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Branding.Themes.<a href="/src/Auth0.ManagementApi/Branding/Themes/ThemesClient.cs">GetDefaultAsync</a>() -> WithRawResponseTask&lt;GetBrandingDefaultThemeResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve default branding theme.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.Themes.GetDefaultAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Branding.Themes.<a href="/src/Auth0.ManagementApi/Branding/Themes/ThemesClient.cs">GetAsync</a>(themeId) -> WithRawResponseTask&lt;GetBrandingThemeResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve branding theme.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.Themes.GetAsync("themeId");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**themeId:** `string` — The ID of the theme
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Branding.Themes.<a href="/src/Auth0.ManagementApi/Branding/Themes/ThemesClient.cs">DeleteAsync</a>(themeId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete branding theme.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.Themes.DeleteAsync("themeId");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**themeId:** `string` — The ID of the theme
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Branding.Themes.<a href="/src/Auth0.ManagementApi/Branding/Themes/ThemesClient.cs">UpdateAsync</a>(themeId, UpdateBrandingThemeRequestContent { ... }) -> WithRawResponseTask&lt;UpdateBrandingThemeResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update branding theme.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.Themes.UpdateAsync(
    "themeId",
    new UpdateBrandingThemeRequestContent
    {
        Borders = new BrandingThemeBorders
        {
            ButtonBorderRadius = 1.1,
            ButtonBorderWeight = 1.1,
            ButtonsStyle = BrandingThemeBordersButtonsStyleEnum.Pill,
            InputBorderRadius = 1.1,
            InputBorderWeight = 1.1,
            InputsStyle = BrandingThemeBordersInputsStyleEnum.Pill,
            ShowWidgetShadow = true,
            WidgetBorderWeight = 1.1,
            WidgetCornerRadius = 1.1,
        },
        Colors = new BrandingThemeColors
        {
            BodyText = "body_text",
            Error = "error",
            Header = "header",
            Icons = "icons",
            InputBackground = "input_background",
            InputBorder = "input_border",
            InputFilledText = "input_filled_text",
            InputLabelsPlaceholders = "input_labels_placeholders",
            LinksFocusedComponents = "links_focused_components",
            PrimaryButton = "primary_button",
            PrimaryButtonLabel = "primary_button_label",
            SecondaryButtonBorder = "secondary_button_border",
            SecondaryButtonLabel = "secondary_button_label",
            Success = "success",
            WidgetBackground = "widget_background",
            WidgetBorder = "widget_border",
        },
        Fonts = new BrandingThemeFonts
        {
            BodyText = new BrandingThemeFontBodyText { Bold = true, Size = 1.1 },
            ButtonsText = new BrandingThemeFontButtonsText { Bold = true, Size = 1.1 },
            FontUrl = "font_url",
            InputLabels = new BrandingThemeFontInputLabels { Bold = true, Size = 1.1 },
            Links = new BrandingThemeFontLinks { Bold = true, Size = 1.1 },
            LinksStyle = BrandingThemeFontLinksStyleEnum.Normal,
            ReferenceTextSize = 1.1,
            Subtitle = new BrandingThemeFontSubtitle { Bold = true, Size = 1.1 },
            Title = new BrandingThemeFontTitle { Bold = true, Size = 1.1 },
        },
        PageBackground = new BrandingThemePageBackground
        {
            BackgroundColor = "background_color",
            BackgroundImageUrl = "background_image_url",
            PageLayout = BrandingThemePageBackgroundPageLayoutEnum.Center,
        },
        Widget = new BrandingThemeWidget
        {
            HeaderTextAlignment = BrandingThemeWidgetHeaderTextAlignmentEnum.Center,
            LogoHeight = 1.1,
            LogoPosition = BrandingThemeWidgetLogoPositionEnum.Center,
            LogoUrl = "logo_url",
            SocialButtonsLayout = BrandingThemeWidgetSocialButtonsLayoutEnum.Bottom,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**themeId:** `string` — The ID of the theme
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateBrandingThemeRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Branding Phone Providers
<details><summary><code>client.Branding.Phone.Providers.<a href="/src/Auth0.ManagementApi/Branding/Phone/Providers/ProvidersClient.cs">ListAsync</a>(ListBrandingPhoneProvidersRequestParameters { ... }) -> WithRawResponseTask&lt;ListBrandingPhoneProvidersResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of [phone providers](https://auth0.com/docs/customize/phone-messages/configure-phone-messaging-providers) details set for a Tenant. A list of fields to include or exclude may also be specified.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.Phone.Providers.ListAsync(
    new ListBrandingPhoneProvidersRequestParameters { Disabled = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListBrandingPhoneProvidersRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Branding.Phone.Providers.<a href="/src/Auth0.ManagementApi/Branding/Phone/Providers/ProvidersClient.cs">CreateAsync</a>(CreateBrandingPhoneProviderRequestContent { ... }) -> WithRawResponseTask&lt;CreateBrandingPhoneProviderResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a [phone provider](https://auth0.com/docs/customize/phone-messages/configure-phone-messaging-providers).
The `credentials` object requires different properties depending on the phone provider (which is specified using the `name` property).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.Phone.Providers.CreateAsync(
    new CreateBrandingPhoneProviderRequestContent
    {
        Name = PhoneProviderNameEnum.Twilio,
        Credentials = new TwilioProviderCredentials { AuthToken = "auth_token" },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateBrandingPhoneProviderRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Branding.Phone.Providers.<a href="/src/Auth0.ManagementApi/Branding/Phone/Providers/ProvidersClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetBrandingPhoneProviderResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve [phone provider](https://auth0.com/docs/customize/phone-messages/configure-phone-messaging-providers) details. A list of fields to include or exclude may also be specified.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.Phone.Providers.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Branding.Phone.Providers.<a href="/src/Auth0.ManagementApi/Branding/Phone/Providers/ProvidersClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete the configured phone provider.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.Phone.Providers.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Branding.Phone.Providers.<a href="/src/Auth0.ManagementApi/Branding/Phone/Providers/ProvidersClient.cs">UpdateAsync</a>(id, UpdateBrandingPhoneProviderRequestContent { ... }) -> WithRawResponseTask&lt;UpdateBrandingPhoneProviderResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update a [phone provider](https://auth0.com/docs/customize/phone-messages/configure-phone-messaging-providers).
The `credentials` object requires different properties depending on the phone provider (which is specified using the `name` property).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.Phone.Providers.UpdateAsync(
    "id",
    new UpdateBrandingPhoneProviderRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateBrandingPhoneProviderRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Branding.Phone.Providers.<a href="/src/Auth0.ManagementApi/Branding/Phone/Providers/ProvidersClient.cs">TestAsync</a>(id, CreatePhoneProviderSendTestRequestContent { ... }) -> WithRawResponseTask&lt;CreatePhoneProviderSendTestResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.Phone.Providers.TestAsync(
    "id",
    new CreatePhoneProviderSendTestRequestContent { To = "to" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `CreatePhoneProviderSendTestRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Branding Phone Templates
<details><summary><code>client.Branding.Phone.Templates.<a href="/src/Auth0.ManagementApi/Branding/Phone/Templates/TemplatesClient.cs">ListAsync</a>(ListPhoneTemplatesRequestParameters { ... }) -> WithRawResponseTask&lt;ListPhoneTemplatesResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.Phone.Templates.ListAsync(
    new ListPhoneTemplatesRequestParameters { Disabled = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListPhoneTemplatesRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Branding.Phone.Templates.<a href="/src/Auth0.ManagementApi/Branding/Phone/Templates/TemplatesClient.cs">CreateAsync</a>(CreatePhoneTemplateRequestContent { ... }) -> WithRawResponseTask&lt;CreatePhoneTemplateResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.Phone.Templates.CreateAsync(new CreatePhoneTemplateRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreatePhoneTemplateRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Branding.Phone.Templates.<a href="/src/Auth0.ManagementApi/Branding/Phone/Templates/TemplatesClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetPhoneTemplateResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.Phone.Templates.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Branding.Phone.Templates.<a href="/src/Auth0.ManagementApi/Branding/Phone/Templates/TemplatesClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.Phone.Templates.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Branding.Phone.Templates.<a href="/src/Auth0.ManagementApi/Branding/Phone/Templates/TemplatesClient.cs">UpdateAsync</a>(id, UpdatePhoneTemplateRequestContent { ... }) -> WithRawResponseTask&lt;UpdatePhoneTemplateResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.Phone.Templates.UpdateAsync("id", new UpdatePhoneTemplateRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdatePhoneTemplateRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Branding.Phone.Templates.<a href="/src/Auth0.ManagementApi/Branding/Phone/Templates/TemplatesClient.cs">ResetAsync</a>(id, ResetPhoneTemplateRequestContent { ... }) -> WithRawResponseTask&lt;ResetPhoneTemplateResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.Phone.Templates.ResetAsync("id", new ResetPhoneTemplateRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `ResetPhoneTemplateRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Branding.Phone.Templates.<a href="/src/Auth0.ManagementApi/Branding/Phone/Templates/TemplatesClient.cs">TestAsync</a>(id, CreatePhoneTemplateTestNotificationRequestContent { ... }) -> WithRawResponseTask&lt;CreatePhoneTemplateTestNotificationResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Branding.Phone.Templates.TestAsync(
    "id",
    new CreatePhoneTemplateTestNotificationRequestContent { To = "to" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` 
    
</dd>
</dl>

<dl>
<dd>

**request:** `CreatePhoneTemplateTestNotificationRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## ClientGrants Organizations
<details><summary><code>client.ClientGrants.Organizations.<a href="/src/Auth0.ManagementApi/ClientGrants/Organizations/OrganizationsClient.cs">ListAsync</a>(id, ListClientGrantOrganizationsRequestParameters { ... }) -> Pager&lt;Organization&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.ClientGrants.Organizations.ListAsync(
    "id",
    new ListClientGrantOrganizationsRequestParameters
    {
        IncludeTotals = true,
        From = "from",
        Take = 1,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the client grant
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListClientGrantOrganizationsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Clients Credentials
<details><summary><code>client.Clients.Credentials.<a href="/src/Auth0.ManagementApi/Clients/Credentials/CredentialsClient.cs">ListAsync</a>(clientId) -> WithRawResponseTask&lt;IEnumerable&lt;ClientCredential&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get the details of a client credential.

**Important**: To enable credentials to be used for a client authentication method, set the `client_authentication_methods` property on the client. To enable credentials to be used for JWT-Secured Authorization requests set the `signed_request_object` property on the client.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Clients.Credentials.ListAsync("client_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**clientId:** `string` — ID of the client.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Clients.Credentials.<a href="/src/Auth0.ManagementApi/Clients/Credentials/CredentialsClient.cs">CreateAsync</a>(clientId, PostClientCredentialRequestContent { ... }) -> WithRawResponseTask&lt;PostClientCredentialResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a client credential associated to your application. Credentials can be used to configure Private Key JWT and mTLS authentication methods, as well as for JWT-secured Authorization requests.

**Public Key**

Public Key credentials can be used to set up Private Key JWT client authentication and JWT-secured Authorization requests.

Sample: 

```json
{
  "credential_type": "public_key",
  "name": "string",
  "pem": "string",
  "alg": "RS256",
  "parse_expiry_from_cert": false,
  "expires_at": "2022-12-31T23:59:59Z"
}
```

**Certificate (CA-signed & self-signed)**

Certificate credentials can be used to set up mTLS client authentication. CA-signed certificates can be configured either with a signed certificate or with just the certificate Subject DN.

CA-signed Certificate Sample (pem): 

```json
{
  "credential_type": "x509_cert",
  "name": "string",
  "pem": "string"
}
```

CA-signed Certificate Sample (subject_dn): 

```json
{
  "credential_type": "cert_subject_dn",
  "name": "string",
  "subject_dn": "string"
}
```

Self-signed Certificate Sample: 

```json
{
  "credential_type": "cert_subject_dn",
  "name": "string",
  "pem": "string"
}
```

The credential will be created but not yet enabled for use until you set the corresponding properties in the client:

- To enable the credential for Private Key JWT or mTLS authentication methods, set the `client_authentication_methods` property on the client. For more information, read [Configure Private Key JWT Authentication](https://auth0.com/docs/get-started/applications/configure-private-key-jwt) and [Configure mTLS Authentication](https://auth0.com/docs/get-started/applications/configure-mtls)
- To enable the credential for JWT-secured Authorization requests, set the `signed_request_object`property on the client. For more information, read [Configure JWT-secured Authorization Requests (JAR)](https://auth0.com/docs/get-started/applications/configure-jar)
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Clients.Credentials.CreateAsync(
    "client_id",
    new PostClientCredentialRequestContent { CredentialType = ClientCredentialTypeEnum.PublicKey }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**clientId:** `string` — ID of the client.
    
</dd>
</dl>

<dl>
<dd>

**request:** `PostClientCredentialRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Clients.Credentials.<a href="/src/Auth0.ManagementApi/Clients/Credentials/CredentialsClient.cs">GetAsync</a>(clientId, credentialId) -> WithRawResponseTask&lt;GetClientCredentialResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get the details of a client credential.

**Important**: To enable credentials to be used for a client authentication method, set the `client_authentication_methods` property on the client. To enable credentials to be used for JWT-Secured Authorization requests set the `signed_request_object` property on the client.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Clients.Credentials.GetAsync("client_id", "credential_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**clientId:** `string` — ID of the client.
    
</dd>
</dl>

<dl>
<dd>

**credentialId:** `string` — ID of the credential.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Clients.Credentials.<a href="/src/Auth0.ManagementApi/Clients/Credentials/CredentialsClient.cs">DeleteAsync</a>(clientId, credentialId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a client credential you previously created. May be enabled or disabled. For more information, read <a href="https://www.auth0.com/docs/get-started/authentication-and-authorization-flow/client-credentials-flow">Client Credential Flow</a>.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Clients.Credentials.DeleteAsync("client_id", "credential_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**clientId:** `string` — ID of the client.
    
</dd>
</dl>

<dl>
<dd>

**credentialId:** `string` — ID of the credential to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Clients.Credentials.<a href="/src/Auth0.ManagementApi/Clients/Credentials/CredentialsClient.cs">UpdateAsync</a>(clientId, credentialId, PatchClientCredentialRequestContent { ... }) -> WithRawResponseTask&lt;PatchClientCredentialResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Change a client credential you previously created. May be enabled or disabled. For more information, read <a href="https://www.auth0.com/docs/get-started/authentication-and-authorization-flow/client-credentials-flow">Client Credential Flow</a>.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Clients.Credentials.UpdateAsync(
    "client_id",
    "credential_id",
    new PatchClientCredentialRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**clientId:** `string` — ID of the client.
    
</dd>
</dl>

<dl>
<dd>

**credentialId:** `string` — ID of the credential.
    
</dd>
</dl>

<dl>
<dd>

**request:** `PatchClientCredentialRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Clients Connections
<details><summary><code>client.Clients.Connections.<a href="/src/Auth0.ManagementApi/Clients/Connections/ConnectionsClient.cs">GetAsync</a>(id, ConnectionsGetRequest { ... }) -> Pager&lt;ConnectionForList&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve all connections that are enabled for the specified [Application](https://www.auth0.com/docs/get-started/applications), using checkpoint pagination. A list of fields to include or exclude for each connection may also be specified.

- This endpoint requires the `read:connections` scope and any one of `read:clients` or `read:client_summary`.
- **Note**: The first time you call this endpoint, omit the `from` parameter. If there are more results, a `next` value is included in the response. You can use this for subsequent API calls. When `next` is no longer included in the response, no further results are remaining.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Clients.Connections.GetAsync(
    "id",
    new ConnectionsGetRequest
    {
        Strategy = new List<ConnectionStrategyEnum?>() { ConnectionStrategyEnum.Ad },
        From = "from",
        Take = 1,
        Fields = "fields",
        IncludeFields = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the client for which to retrieve enabled connections.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ConnectionsGetRequest` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Connections DirectoryProvisioning
<details><summary><code>client.Connections.DirectoryProvisioning.<a href="/src/Auth0.ManagementApi/Connections/DirectoryProvisioning/DirectoryProvisioningClient.cs">ListAsync</a>(ListDirectoryProvisioningsRequestParameters { ... }) -> Pager&lt;DirectoryProvisioning&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of directory provisioning configurations of a tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.DirectoryProvisioning.ListAsync(
    new ListDirectoryProvisioningsRequestParameters { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListDirectoryProvisioningsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.DirectoryProvisioning.<a href="/src/Auth0.ManagementApi/Connections/DirectoryProvisioning/DirectoryProvisioningClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetDirectoryProvisioningResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the directory provisioning configuration of a connection.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.DirectoryProvisioning.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection to retrieve its directory provisioning configuration
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.DirectoryProvisioning.<a href="/src/Auth0.ManagementApi/Connections/DirectoryProvisioning/DirectoryProvisioningClient.cs">CreateAsync</a>(id, Optional&lt;CreateDirectoryProvisioningRequestContent?&gt; { ... }) -> WithRawResponseTask&lt;CreateDirectoryProvisioningResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a directory provisioning configuration for a connection.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.DirectoryProvisioning.CreateAsync(
    "id",
    new CreateDirectoryProvisioningRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection to create its directory provisioning configuration
    
</dd>
</dl>

<dl>
<dd>

**request:** `Optional<CreateDirectoryProvisioningRequestContent?>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.DirectoryProvisioning.<a href="/src/Auth0.ManagementApi/Connections/DirectoryProvisioning/DirectoryProvisioningClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete the directory provisioning configuration of a connection.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.DirectoryProvisioning.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection to delete its directory provisioning configuration
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.DirectoryProvisioning.<a href="/src/Auth0.ManagementApi/Connections/DirectoryProvisioning/DirectoryProvisioningClient.cs">UpdateAsync</a>(id, Optional&lt;UpdateDirectoryProvisioningRequestContent?&gt; { ... }) -> WithRawResponseTask&lt;UpdateDirectoryProvisioningResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update the directory provisioning configuration of a connection.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.DirectoryProvisioning.UpdateAsync(
    "id",
    new UpdateDirectoryProvisioningRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection to create its directory provisioning configuration
    
</dd>
</dl>

<dl>
<dd>

**request:** `Optional<UpdateDirectoryProvisioningRequestContent?>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.DirectoryProvisioning.<a href="/src/Auth0.ManagementApi/Connections/DirectoryProvisioning/DirectoryProvisioningClient.cs">GetDefaultMappingAsync</a>(id) -> WithRawResponseTask&lt;GetDirectoryProvisioningDefaultMappingResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the directory provisioning default attribute mapping of a connection.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.DirectoryProvisioning.GetDefaultMappingAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection to retrieve its directory provisioning configuration
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.DirectoryProvisioning.<a href="/src/Auth0.ManagementApi/Connections/DirectoryProvisioning/DirectoryProvisioningClient.cs">ListSynchronizedGroupsAsync</a>(id, ListSynchronizedGroupsRequestParameters { ... }) -> Pager&lt;SynchronizedGroupPayload&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the configured synchronized groups for a connection directory provisioning configuration.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.DirectoryProvisioning.ListSynchronizedGroupsAsync(
    "id",
    new ListSynchronizedGroupsRequestParameters
    {
        From = "from",
        Take = 1,
        Q = "q",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection to list synchronized groups for.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListSynchronizedGroupsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.DirectoryProvisioning.<a href="/src/Auth0.ManagementApi/Connections/DirectoryProvisioning/DirectoryProvisioningClient.cs">AddSynchronizedGroupSelectionsAsync</a>(id, AddSynchronizedGroupsRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Add synchronized group selections to a directory provisioning configuration.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.DirectoryProvisioning.AddSynchronizedGroupSelectionsAsync(
    "id",
    new AddSynchronizedGroupsRequestContent
    {
        Groups = new List<SynchronizedGroupPayload>()
        {
            new SynchronizedGroupPayload { Id = "id" },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection to add synchronized groups to
    
</dd>
</dl>

<dl>
<dd>

**request:** `AddSynchronizedGroupsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.DirectoryProvisioning.<a href="/src/Auth0.ManagementApi/Connections/DirectoryProvisioning/DirectoryProvisioningClient.cs">SetAsync</a>(id, ReplaceSynchronizedGroupsRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create or replace the selected groups for a connection directory provisioning configuration.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.DirectoryProvisioning.SetAsync(
    "id",
    new ReplaceSynchronizedGroupsRequestContent
    {
        Groups = new List<SynchronizedGroupPayload>()
        {
            new SynchronizedGroupPayload { Id = "id" },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection to create or replace synchronized groups for
    
</dd>
</dl>

<dl>
<dd>

**request:** `ReplaceSynchronizedGroupsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.DirectoryProvisioning.<a href="/src/Auth0.ManagementApi/Connections/DirectoryProvisioning/DirectoryProvisioningClient.cs">DeleteSynchronizedGroupSelectionsAsync</a>(id, DeleteSynchronizedGroupsRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete synchronized group selections for a directory provisioning configuration
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.DirectoryProvisioning.DeleteSynchronizedGroupSelectionsAsync(
    "id",
    new DeleteSynchronizedGroupsRequestContent
    {
        Groups = new List<SynchronizedGroupSelectionId>()
        {
            new SynchronizedGroupSelectionId { Id = "id" },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection to delete synchronized group selections for
    
</dd>
</dl>

<dl>
<dd>

**request:** `DeleteSynchronizedGroupsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Connections ScimConfiguration
<details><summary><code>client.Connections.ScimConfiguration.<a href="/src/Auth0.ManagementApi/Connections/ScimConfiguration/ScimConfigurationClient.cs">ListAsync</a>(ListScimConfigurationsRequestParameters { ... }) -> Pager&lt;ScimConfiguration&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a list of SCIM configurations of a tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.ScimConfiguration.ListAsync(
    new ListScimConfigurationsRequestParameters { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListScimConfigurationsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.ScimConfiguration.<a href="/src/Auth0.ManagementApi/Connections/ScimConfiguration/ScimConfigurationClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetScimConfigurationResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a scim configuration by its `connectionId`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.ScimConfiguration.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection to retrieve its SCIM configuration
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.ScimConfiguration.<a href="/src/Auth0.ManagementApi/Connections/ScimConfiguration/ScimConfigurationClient.cs">CreateAsync</a>(id, Optional&lt;CreateScimConfigurationRequestContent?&gt; { ... }) -> WithRawResponseTask&lt;CreateScimConfigurationResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a scim configuration for a connection.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.ScimConfiguration.CreateAsync(
    "id",
    new CreateScimConfigurationRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection to create its SCIM configuration
    
</dd>
</dl>

<dl>
<dd>

**request:** `Optional<CreateScimConfigurationRequestContent?>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.ScimConfiguration.<a href="/src/Auth0.ManagementApi/Connections/ScimConfiguration/ScimConfigurationClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes a scim configuration by its `connectionId`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.ScimConfiguration.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection to delete its SCIM configuration
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.ScimConfiguration.<a href="/src/Auth0.ManagementApi/Connections/ScimConfiguration/ScimConfigurationClient.cs">UpdateAsync</a>(id, UpdateScimConfigurationRequestContent { ... }) -> WithRawResponseTask&lt;UpdateScimConfigurationResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update a scim configuration by its `connectionId`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.ScimConfiguration.UpdateAsync(
    "id",
    new UpdateScimConfigurationRequestContent
    {
        UserIdAttribute = "user_id_attribute",
        Mapping = new List<ScimMappingItem>() { new ScimMappingItem() },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection to update its SCIM configuration
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateScimConfigurationRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.ScimConfiguration.<a href="/src/Auth0.ManagementApi/Connections/ScimConfiguration/ScimConfigurationClient.cs">GetDefaultMappingAsync</a>(id) -> WithRawResponseTask&lt;GetScimConfigurationDefaultMappingResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves a scim configuration's default mapping by its `connectionId`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.ScimConfiguration.GetDefaultMappingAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection to retrieve its default SCIM mapping
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Connections Clients
<details><summary><code>client.Connections.Clients.<a href="/src/Auth0.ManagementApi/Connections/Clients/ClientsClient.cs">GetAsync</a>(id, GetConnectionEnabledClientsRequestParameters { ... }) -> Pager&lt;ConnectionEnabledClient&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve all clients that have the specified [connection](https://auth0.com/docs/authenticate/identity-providers) enabled.

**Note**: The first time you call this endpoint, omit the `from` parameter. If there are more results, a `next` value is included in the response. You can use this for subsequent API calls. When `next` is no longer included in the response, no further results are remaining.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.Clients.GetAsync(
    "id",
    new GetConnectionEnabledClientsRequestParameters { Take = 1, From = "from" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection for which enabled clients are to be retrieved
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetConnectionEnabledClientsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.Clients.<a href="/src/Auth0.ManagementApi/Connections/Clients/ClientsClient.cs">UpdateAsync</a>(id, IEnumerable&lt;UpdateEnabledClientConnectionsRequestContentItem&gt; { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.Clients.UpdateAsync(
    "id",
    new List<UpdateEnabledClientConnectionsRequestContentItem>()
    {
        new UpdateEnabledClientConnectionsRequestContentItem
        {
            ClientId = "client_id",
            Status = true,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection to modify
    
</dd>
</dl>

<dl>
<dd>

**request:** `IEnumerable<UpdateEnabledClientConnectionsRequestContentItem>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Connections Keys
<details><summary><code>client.Connections.Keys.<a href="/src/Auth0.ManagementApi/Connections/Keys/KeysClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;IEnumerable&lt;ConnectionKey&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets the connection keys for the Okta, OIDC, or SAML (samlp) connection strategy. The response includes both signing keys and encryption keys, told apart by `key_use`. Encryption keys apply only to OIDC and Okta connections.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.Keys.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the connection
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.Keys.<a href="/src/Auth0.ManagementApi/Connections/Keys/KeysClient.cs">CreateAsync</a>(id, Optional&lt;PostConnectionKeysRequestContent?&gt; { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;PostConnectionsKeysResponseContentItem&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Provision initial connection keys for Okta, OIDC, or SAML (samlp) connection strategies. This endpoint allows you to create keys before configuring the connection to use Private Key JWT authentication or encrypted ID tokens, enabling zero-downtime transitions.

Set `key_use` to `signing` (default) to provision signing keys, optionally choosing `signing_alg`, or to `encryption` to provision encryption keys, optionally choosing `encryption_alg`. `signing_alg` and `encryption_alg` each apply only to their own key use. Encryption keys and encrypted ID tokens apply only to OIDC and Okta connections. The response lists all of the connection's keys.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.Keys.CreateAsync("id", new PostConnectionKeysRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the connection
    
</dd>
</dl>

<dl>
<dd>

**request:** `Optional<PostConnectionKeysRequestContent?>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.Keys.<a href="/src/Auth0.ManagementApi/Connections/Keys/KeysClient.cs">RotateAsync</a>(id, Optional&lt;RotateConnectionKeysRequestContent?&gt; { ... }) -> WithRawResponseTask&lt;RotateConnectionsKeysResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Rotates the connection keys for the Okta, OIDC, or SAML (samlp) connection strategies.

Set `key_use` to `signing` (default) to rotate the signing key, optionally choosing `signing_alg`, or to `encryption` to rotate the encryption key, optionally choosing `encryption_alg`. Rotating signing keys requires the connection to be configured to use JWT Client Authentication. Rotating encryption keys requires the connection to be configured to use encrypted ID tokens (`id_token_encrypted_response_alg` set), which applies only to OIDC and Okta connections. When `encryption_alg` is omitted, the new encryption key uses `id_token_encrypted_response_alg`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.Keys.RotateAsync("id", new RotateConnectionKeysRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the connection
    
</dd>
</dl>

<dl>
<dd>

**request:** `Optional<RotateConnectionKeysRequestContent?>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Connections Users
<details><summary><code>client.Connections.Users.<a href="/src/Auth0.ManagementApi/Connections/Users/UsersClient.cs">DeleteByEmailAsync</a>(id, DeleteConnectionUsersByEmailQueryParameters { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes a specified connection user by its email (you cannot delete all users from specific connection). Currently, only Database Connections are supported.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.Users.DeleteByEmailAsync(
    "id",
    new DeleteConnectionUsersByEmailQueryParameters { Email = "email" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection (currently only database connections are supported)
    
</dd>
</dl>

<dl>
<dd>

**request:** `DeleteConnectionUsersByEmailQueryParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Connections DirectoryProvisioning Synchronizations
<details><summary><code>client.Connections.DirectoryProvisioning.Synchronizations.<a href="/src/Auth0.ManagementApi/Connections/DirectoryProvisioning/Synchronizations/SynchronizationsClient.cs">CreateAsync</a>(id) -> WithRawResponseTask&lt;CreateDirectorySynchronizationResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Request an on-demand synchronization of the directory.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.DirectoryProvisioning.Synchronizations.CreateAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection to trigger synchronization for
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Connections ScimConfiguration Tokens
<details><summary><code>client.Connections.ScimConfiguration.Tokens.<a href="/src/Auth0.ManagementApi/Connections/ScimConfiguration/Tokens/TokensClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;IEnumerable&lt;ScimTokenItem&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves all scim tokens by its connection `id`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.ScimConfiguration.Tokens.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection to retrieve its SCIM configuration
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.ScimConfiguration.Tokens.<a href="/src/Auth0.ManagementApi/Connections/ScimConfiguration/Tokens/TokensClient.cs">CreateAsync</a>(id, CreateScimTokenRequestContent { ... }) -> WithRawResponseTask&lt;CreateScimTokenResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a scim token for a scim client.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.ScimConfiguration.Tokens.CreateAsync(
    "id",
    new CreateScimTokenRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the connection to create its SCIM token
    
</dd>
</dl>

<dl>
<dd>

**request:** `CreateScimTokenRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Connections.ScimConfiguration.Tokens.<a href="/src/Auth0.ManagementApi/Connections/ScimConfiguration/Tokens/TokensClient.cs">DeleteAsync</a>(id, tokenId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Deletes a scim token by its connection `id` and `tokenId`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Connections.ScimConfiguration.Tokens.DeleteAsync("id", "tokenId");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The connection id that owns the SCIM token to delete
    
</dd>
</dl>

<dl>
<dd>

**tokenId:** `string` — The id of the scim token to delete
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Emails Provider
<details><summary><code>client.Emails.Provider.<a href="/src/Auth0.ManagementApi/Emails/Provider/ProviderClient.cs">GetAsync</a>(GetEmailProviderRequestParameters { ... }) -> WithRawResponseTask&lt;GetEmailProviderResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details of the [email provider configuration](https://auth0.com/docs/customize/email/smtp-email-providers) in your tenant. A list of fields to include or exclude may also be specified.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Emails.Provider.GetAsync(
    new GetEmailProviderRequestParameters { Fields = "fields", IncludeFields = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetEmailProviderRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Emails.Provider.<a href="/src/Auth0.ManagementApi/Emails/Provider/ProviderClient.cs">CreateAsync</a>(CreateEmailProviderRequestContent { ... }) -> WithRawResponseTask&lt;CreateEmailProviderResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create an [email provider](https://auth0.com/docs/email/providers). The `credentials` object
requires different properties depending on the email provider (which is specified using the `name` property):

- `mandrill` requires `api_key`
- `sendgrid` requires `api_key`
- `sparkpost` requires `api_key`. Optionally, set `region` to `eu` to use
    the SparkPost service hosted in Western Europe; set to `null` to use the SparkPost service hosted in
    North America. `eu` or `null` are the only valid values for `region`.
- `mailgun` requires `api_key` and `domain`. Optionally, set `region` to
    `eu` to use the Mailgun service hosted in Europe; set to `null` otherwise. `eu` or
    `null` are the only valid values for `region`.
- `ses` requires `accessKeyId`, `secretAccessKey`, and `region`
- `smtp` requires `smtp_host`, `smtp_port`, `smtp_user`, and
    `smtp_pass`

Depending on the type of provider it is possible to specify `settings` object with different configuration
options, which will be used when sending an email:

- `smtp` provider, `settings` may contain `headers` object.
    - When using AWS SES SMTP host, you may provide a name of configuration set in
      `X-SES-Configuration-Set` header. Value must be a string.
    - When using Sparkpost host, you may provide value for
      `X-MSYS_API` header. Value must be an object.
- For `ses` provider, `settings` may contain `message` object, where you can provide
  a name of configuration set in `configuration_set_name` property. Value must be a string.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Emails.Provider.CreateAsync(
    new CreateEmailProviderRequestContent { Name = EmailProviderNameEnum.Mailgun }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateEmailProviderRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Emails.Provider.<a href="/src/Auth0.ManagementApi/Emails/Provider/ProviderClient.cs">DeleteAsync</a>() -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete the email provider.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Emails.Provider.DeleteAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Emails.Provider.<a href="/src/Auth0.ManagementApi/Emails/Provider/ProviderClient.cs">UpdateAsync</a>(UpdateEmailProviderRequestContent { ... }) -> WithRawResponseTask&lt;UpdateEmailProviderResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update an [email provider](https://auth0.com/docs/email/providers). The `credentials` object
requires different properties depending on the email provider (which is specified using the `name` property):

- `mandrill` requires `api_key`
- `sendgrid` requires `api_key`
- `sparkpost` requires `api_key`. Optionally, set `region` to `eu` to use
    the SparkPost service hosted in Western Europe; set to `null` to use the SparkPost service hosted in
    North America. `eu` or `null` are the only valid values for `region`.
- `mailgun` requires `api_key` and `domain`. Optionally, set `region` to
    `eu` to use the Mailgun service hosted in Europe; set to `null` otherwise. `eu` or
    `null` are the only valid values for `region`.
- `ses` requires `accessKeyId`, `secretAccessKey`, and `region`
- `smtp` requires `smtp_host`, `smtp_port`, `smtp_user`, and
    `smtp_pass`

Depending on the type of provider it is possible to specify `settings` object with different configuration
options, which will be used when sending an email:

- `smtp` provider, `settings` may contain `headers` object.
    - When using AWS SES SMTP host, you may provide a name of configuration set in
      `X-SES-Configuration-Set` header. Value must be a string.
    - When using Sparkpost host, you may provide value for
      `X-MSYS_API` header. Value must be an object.

  For `ses` provider, `settings` may contain `message` object, where you can provide
  a name of configuration set in `configuration_set_name` property. Value must be a string.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Emails.Provider.UpdateAsync(new UpdateEmailProviderRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateEmailProviderRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## EventStreams Deliveries
<details><summary><code>client.EventStreams.Deliveries.<a href="/src/Auth0.ManagementApi/EventStreams/Deliveries/DeliveriesClient.cs">ListAsync</a>(id, ListEventStreamDeliveriesRequestParameters { ... }) -> Pager&lt;EventStreamDelivery&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EventStreams.Deliveries.ListAsync(
    "id",
    new ListEventStreamDeliveriesRequestParameters
    {
        Statuses = "statuses",
        EventTypes = "event_types",
        DateFrom = "date_from",
        DateTo = "date_to",
        From = "from",
        Take = 1,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the event stream.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListEventStreamDeliveriesRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EventStreams.Deliveries.<a href="/src/Auth0.ManagementApi/EventStreams/Deliveries/DeliveriesClient.cs">GetHistoryAsync</a>(id, eventId) -> WithRawResponseTask&lt;GetEventStreamDeliveryHistoryResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EventStreams.Deliveries.GetHistoryAsync("id", "event_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the event stream.
    
</dd>
</dl>

<dl>
<dd>

**eventId:** `string` — Unique identifier for the event
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## EventStreams Redeliveries
<details><summary><code>client.EventStreams.Redeliveries.<a href="/src/Auth0.ManagementApi/EventStreams/Redeliveries/RedeliveriesClient.cs">CreateAsync</a>(id, CreateEventStreamRedeliveryRequestContent { ... }) -> WithRawResponseTask&lt;CreateEventStreamRedeliveryResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EventStreams.Redeliveries.CreateAsync(
    "id",
    new CreateEventStreamRedeliveryRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the event stream.
    
</dd>
</dl>

<dl>
<dd>

**request:** `CreateEventStreamRedeliveryRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.EventStreams.Redeliveries.<a href="/src/Auth0.ManagementApi/EventStreams/Redeliveries/RedeliveriesClient.cs">CreateByIdAsync</a>(id, eventId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.EventStreams.Redeliveries.CreateByIdAsync("id", "event_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the event stream.
    
</dd>
</dl>

<dl>
<dd>

**eventId:** `string` — Unique identifier for the event
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Experimentation Experiments
<details><summary><code>client.Experimentation.Experiments.<a href="/src/Auth0.ManagementApi/Experimentation/Experiments/ExperimentsClient.cs">ListAsync</a>(ListExperimentsRequestParameters { ... }) -> Pager&lt;ExperimentListItem&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a paginated list of experiments for the tenant, with optional filters.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Experimentation.Experiments.ListAsync(
    new ListExperimentsRequestParameters
    {
        From = "from",
        Take = 1,
        Status = ExperimentStatusEnum.Draft,
        AuthenticationFlow = "authentication_flow",
        FeatureFlagId = "feature_flag_id",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListExperimentsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Experimentation.Experiments.<a href="/src/Auth0.ManagementApi/Experimentation/Experiments/ExperimentsClient.cs">CreateAsync</a>(CreateExperimentRequestContent { ... }) -> WithRawResponseTask&lt;CreateExperimentResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a new experiment for A/B testing.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Experimentation.Experiments.CreateAsync(
    new CreateExperimentRequestContent
    {
        Name = "name",
        FeatureFlagId = "feature_flag_id",
        AuthenticationFlow = AuthenticationFlowEnum.Authentication,
        AllocationStrategy = AllocationStrategyEnum.Percentage,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateExperimentRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Experimentation.Experiments.<a href="/src/Auth0.ManagementApi/Experimentation/Experiments/ExperimentsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetExperimentResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a single experiment with its allocations by ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Experimentation.Experiments.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the experiment to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Experimentation.Experiments.<a href="/src/Auth0.ManagementApi/Experimentation/Experiments/ExperimentsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Permanently delete an experiment and its allocations by ID. Active experiments cannot be deleted; pause or complete first. Idempotent: returns 204 even if the experiment does not exist.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Experimentation.Experiments.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the experiment to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Experimentation.Experiments.<a href="/src/Auth0.ManagementApi/Experimentation/Experiments/ExperimentsClient.cs">UpdateAsync</a>(id, UpdateExperimentRequestParameters { ... }) -> WithRawResponseTask&lt;UpdateExperimentResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Partially update an experiment by ID. Only provided fields are updated. Providing allocations replaces the entire allocations set.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Experimentation.Experiments.UpdateAsync("id", new UpdateExperimentRequestParameters());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the experiment to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateExperimentRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Experimentation.Experiments.<a href="/src/Auth0.ManagementApi/Experimentation/Experiments/ExperimentsClient.cs">AdvanceRampAsync</a>(id, AdvanceRampRequestContent { ... }) -> WithRawResponseTask&lt;AdvanceRampResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Increments the current ramp index to the requested target level. Up-only: the target must be the immediate next level in the schedule. Idempotent: calling with the current level returns success without writing anything.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Experimentation.Experiments.AdvanceRampAsync(
    "id",
    new AdvanceRampRequestContent { TargetLevel = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the experiment to advance.
    
</dd>
</dl>

<dl>
<dd>

**request:** `AdvanceRampRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Experimentation.Experiments.<a href="/src/Auth0.ManagementApi/Experimentation/Experiments/ExperimentsClient.cs">ValidateAsync</a>(id) -> WithRawResponseTask&lt;ValidateExperimentResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Checks whether an experiment is ready to be activated. Returns is_valid boolean and an errors array describing any blockers. Read-only; no state is modified.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Experimentation.Experiments.ValidateAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the experiment to validate.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Experimentation FeatureFlags
<details><summary><code>client.Experimentation.FeatureFlags.<a href="/src/Auth0.ManagementApi/Experimentation/FeatureFlags/FeatureFlagsClient.cs">ListAsync</a>(ListFeatureFlagsRequestParameters { ... }) -> Pager&lt;FeatureFlag&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a paginated list of feature flags for the tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Experimentation.FeatureFlags.ListAsync(
    new ListFeatureFlagsRequestParameters
    {
        From = "from",
        Take = 1,
        Type = FeatureFlagTypeEnum.Auth0,
        Status = FeatureFlagStatusEnum.Draft,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListFeatureFlagsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Experimentation.FeatureFlags.<a href="/src/Auth0.ManagementApi/Experimentation/FeatureFlags/FeatureFlagsClient.cs">CreateAsync</a>(CreateFeatureFlagRequestContent { ... }) -> WithRawResponseTask&lt;CreateFeatureFlagResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a new feature flag with parameters for use in experiments.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Experimentation.FeatureFlags.CreateAsync(
    new CreateFeatureFlagRequestContent
    {
        Name = "name",
        Parameters = new Dictionary<string, FeatureFlagConfigParam>() { },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateFeatureFlagRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Experimentation.FeatureFlags.<a href="/src/Auth0.ManagementApi/Experimentation/FeatureFlags/FeatureFlagsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetFeatureFlagResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a single feature flag by its ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Experimentation.FeatureFlags.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the feature flag to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Experimentation.FeatureFlags.<a href="/src/Auth0.ManagementApi/Experimentation/FeatureFlags/FeatureFlagsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a feature flag by ID. Idempotent: returns 204 even if flag does not exist.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Experimentation.FeatureFlags.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the feature flag to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Experimentation.FeatureFlags.<a href="/src/Auth0.ManagementApi/Experimentation/FeatureFlags/FeatureFlagsClient.cs">UpdateAsync</a>(id, UpdateFeatureFlagRequestContent { ... }) -> WithRawResponseTask&lt;UpdateFeatureFlagResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Partially update a feature flag by ID. Only provided fields are updated.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Experimentation.FeatureFlags.UpdateAsync("id", new UpdateFeatureFlagRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the feature flag to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateFeatureFlagRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Experimentation Segments
<details><summary><code>client.Experimentation.Segments.<a href="/src/Auth0.ManagementApi/Experimentation/Segments/SegmentsClient.cs">ListAsync</a>(ListSegmentsRequestParameters { ... }) -> Pager&lt;Segment&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a paginated list of segments for the tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Experimentation.Segments.ListAsync(
    new ListSegmentsRequestParameters
    {
        From = "from",
        Take = 1,
        Type = SegmentTypeFilterEnum.Auth0,
        Status = SegmentStatusEnum.Active,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListSegmentsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Experimentation.Segments.<a href="/src/Auth0.ManagementApi/Experimentation/Segments/SegmentsClient.cs">CreateAsync</a>(CreateSegmentRequestContent { ... }) -> WithRawResponseTask&lt;CreateSegmentResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a new segment with rule-based membership criteria for use in experiments.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Experimentation.Segments.CreateAsync(
    new CreateSegmentRequestContent
    {
        Name = "name",
        Rules = new List<SegmentRule>() { new SegmentRule() },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateSegmentRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Experimentation.Segments.<a href="/src/Auth0.ManagementApi/Experimentation/Segments/SegmentsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetSegmentResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a single segment by its ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Experimentation.Segments.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the segment to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Experimentation.Segments.<a href="/src/Auth0.ManagementApi/Experimentation/Segments/SegmentsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a segment by ID. Idempotent: returns 204 even if segment does not exist.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Experimentation.Segments.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the segment to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Experimentation.Segments.<a href="/src/Auth0.ManagementApi/Experimentation/Segments/SegmentsClient.cs">UpdateAsync</a>(id, UpdateSegmentRequestContent { ... }) -> WithRawResponseTask&lt;UpdateSegmentResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Partially update a segment by ID. Only provided fields are updated. Sending rules replaces the entire rules array.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Experimentation.Segments.UpdateAsync("id", new UpdateSegmentRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the segment to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateSegmentRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Experimentation FeatureFlags Variations
<details><summary><code>client.Experimentation.FeatureFlags.Variations.<a href="/src/Auth0.ManagementApi/Experimentation/FeatureFlags/Variations/VariationsClient.cs">ListAsync</a>(id) -> WithRawResponseTask&lt;ListVariationsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve all variations defined for a specific feature flag.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Experimentation.FeatureFlags.Variations.ListAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the parent feature flag.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Experimentation.FeatureFlags.Variations.<a href="/src/Auth0.ManagementApi/Experimentation/FeatureFlags/Variations/VariationsClient.cs">CreateAsync</a>(id, CreateVariationRequestContent { ... }) -> WithRawResponseTask&lt;CreateVariationResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a new variation with parameter overrides for a specific feature flag.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Experimentation.FeatureFlags.Variations.CreateAsync(
    "id",
    new CreateVariationRequestContent
    {
        Name = "name",
        Overrides = new Dictionary<string, object?>() { { "key", "value" } },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the parent feature flag.
    
</dd>
</dl>

<dl>
<dd>

**request:** `CreateVariationRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Experimentation.FeatureFlags.Variations.<a href="/src/Auth0.ManagementApi/Experimentation/FeatureFlags/Variations/VariationsClient.cs">GetAsync</a>(id, vid) -> WithRawResponseTask&lt;GetVariationResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a single variation by its ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Experimentation.FeatureFlags.Variations.GetAsync("id", "vid");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the parent feature flag.
    
</dd>
</dl>

<dl>
<dd>

**vid:** `string` — The ID of the variation to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Experimentation.FeatureFlags.Variations.<a href="/src/Auth0.ManagementApi/Experimentation/FeatureFlags/Variations/VariationsClient.cs">DeleteAsync</a>(id, vid) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a variation by ID. Returns 204 if the variation does not exist. Returns 404 if the parent feature flag does not exist.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Experimentation.FeatureFlags.Variations.DeleteAsync("id", "vid");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the parent feature flag.
    
</dd>
</dl>

<dl>
<dd>

**vid:** `string` — The ID of the variation to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Experimentation.FeatureFlags.Variations.<a href="/src/Auth0.ManagementApi/Experimentation/FeatureFlags/Variations/VariationsClient.cs">UpdateAsync</a>(id, vid, UpdateVariationRequestContent { ... }) -> WithRawResponseTask&lt;UpdateVariationResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Partially update a variation by ID. Only provided fields are updated.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Experimentation.FeatureFlags.Variations.UpdateAsync(
    "id",
    "vid",
    new UpdateVariationRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the parent feature flag.
    
</dd>
</dl>

<dl>
<dd>

**vid:** `string` — The ID of the variation to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateVariationRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Flows Executions
<details><summary><code>client.Flows.Executions.<a href="/src/Auth0.ManagementApi/Flows/Executions/ExecutionsClient.cs">ListAsync</a>(flowId, ListFlowExecutionsRequestParameters { ... }) -> Pager&lt;FlowExecutionSummary&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Flows.Executions.ListAsync(
    "flow_id",
    new ListFlowExecutionsRequestParameters
    {
        IncludeTotals = true,
        From = "from",
        Take = 1,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**flowId:** `string` — Flow id
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListFlowExecutionsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Flows.Executions.<a href="/src/Auth0.ManagementApi/Flows/Executions/ExecutionsClient.cs">GetAsync</a>(flowId, executionId, GetFlowExecutionRequestParameters { ... }) -> WithRawResponseTask&lt;GetFlowExecutionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Flows.Executions.GetAsync(
    "flow_id",
    "execution_id",
    new GetFlowExecutionRequestParameters
    {
        Hydrate = new List<GetFlowExecutionRequestParametersHydrateEnum?>()
        {
            GetFlowExecutionRequestParametersHydrateEnum.Debug,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**flowId:** `string` — Flow id
    
</dd>
</dl>

<dl>
<dd>

**executionId:** `string` — Flow execution id
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetFlowExecutionRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Flows.Executions.<a href="/src/Auth0.ManagementApi/Flows/Executions/ExecutionsClient.cs">DeleteAsync</a>(flowId, executionId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Flows.Executions.DeleteAsync("flow_id", "execution_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**flowId:** `string` — Flows id
    
</dd>
</dl>

<dl>
<dd>

**executionId:** `string` — Flow execution identifier
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Flows Vault Connections
<details><summary><code>client.Flows.Vault.Connections.<a href="/src/Auth0.ManagementApi/Flows/Vault/Connections/ConnectionsClient.cs">ListAsync</a>(ListFlowsVaultConnectionsRequestParameters { ... }) -> Pager&lt;FlowsVaultConnectionSummary&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Flows.Vault.Connections.ListAsync(
    new ListFlowsVaultConnectionsRequestParameters
    {
        Page = 1,
        PerPage = 1,
        IncludeTotals = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListFlowsVaultConnectionsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Flows.Vault.Connections.<a href="/src/Auth0.ManagementApi/Flows/Vault/Connections/ConnectionsClient.cs">CreateAsync</a>(CreateFlowsVaultConnectionRequestContent { ... }) -> WithRawResponseTask&lt;CreateFlowsVaultConnectionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Flows.Vault.Connections.CreateAsync(
    new CreateFlowsVaultConnectionActivecampaignApiKey
    {
        Name = "name",
        AppId = FlowsVaultConnectionAppIdActivecampaignEnum.Activecampaign,
        Setup = new FlowsVaultConnectioSetupApiKeyWithBaseUrl
        {
            Type = FlowsVaultConnectioSetupTypeApiKeyEnum.ApiKey,
            ApiKey = "api_key",
            BaseUrl = "base_url",
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateFlowsVaultConnectionRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Flows.Vault.Connections.<a href="/src/Auth0.ManagementApi/Flows/Vault/Connections/ConnectionsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetFlowsVaultConnectionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Flows.Vault.Connections.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Flows Vault connection ID
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Flows.Vault.Connections.<a href="/src/Auth0.ManagementApi/Flows/Vault/Connections/ConnectionsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Flows.Vault.Connections.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Vault connection id
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Flows.Vault.Connections.<a href="/src/Auth0.ManagementApi/Flows/Vault/Connections/ConnectionsClient.cs">UpdateAsync</a>(id, UpdateFlowsVaultConnectionRequestContent { ... }) -> WithRawResponseTask&lt;UpdateFlowsVaultConnectionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Flows.Vault.Connections.UpdateAsync(
    "id",
    new UpdateFlowsVaultConnectionRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Flows Vault connection ID
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateFlowsVaultConnectionRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Groups Members
<details><summary><code>client.Groups.Members.<a href="/src/Auth0.ManagementApi/Groups/Members/MembersClient.cs">GetAsync</a>(id, GetGroupMembersRequestParameters { ... }) -> Pager&lt;GroupMember&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

List all users that are a member of this group.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Groups.Members.GetAsync(
    "id",
    new GetGroupMembersRequestParameters
    {
        Fields = "fields",
        IncludeFields = true,
        From = "from",
        Take = 1,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the group (service-generated).
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetGroupMembersRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Groups Roles
<details><summary><code>client.Groups.Roles.<a href="/src/Auth0.ManagementApi/Groups/Roles/RolesClient.cs">ListAsync</a>(id, ListGroupRolesRequestParameters { ... }) -> Pager&lt;Role&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists the [roles](https://auth0.com/docs/manage-users/access-control/rbac) assigned to a group.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Groups.Roles.ListAsync(
    "id",
    new ListGroupRolesRequestParameters { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the group (service-generated).
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListGroupRolesRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Groups.Roles.<a href="/src/Auth0.ManagementApi/Groups/Roles/RolesClient.cs">CreateAsync</a>(id, CreateGroupRolesRequestParameters { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Assign one or more [roles](https://auth0.com/docs/manage-users/access-control/rbac) to a specified group.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Groups.Roles.CreateAsync(
    "id",
    new CreateGroupRolesRequestParameters { Roles = new List<string>() { "roles" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the group (service-generated).
    
</dd>
</dl>

<dl>
<dd>

**request:** `CreateGroupRolesRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Groups.Roles.<a href="/src/Auth0.ManagementApi/Groups/Roles/RolesClient.cs">DeleteAsync</a>(id, DeleteGroupRolesRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Unassign one or more [roles](https://auth0.com/docs/manage-users/access-control/rbac) from a specified group.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Groups.Roles.DeleteAsync(
    "id",
    new DeleteGroupRolesRequestContent { Roles = new List<string>() { "roles" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the group (service-generated).
    
</dd>
</dl>

<dl>
<dd>

**request:** `DeleteGroupRolesRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Guardian Enrollments
<details><summary><code>client.Guardian.Enrollments.<a href="/src/Auth0.ManagementApi/Guardian/Enrollments/EnrollmentsClient.cs">CreateTicketAsync</a>(CreateGuardianEnrollmentTicketRequestContent { ... }) -> WithRawResponseTask&lt;CreateGuardianEnrollmentTicketResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a [multi-factor authentication (MFA) enrollment ticket](https://auth0.com/docs/secure/multi-factor-authentication/auth0-guardian/create-custom-enrollment-tickets), and optionally send an email with the created ticket to a given user. Enrollment tickets can specify which factor users must enroll with or allow existing MFA users to enroll in additional factors.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Enrollments.CreateTicketAsync(
    new CreateGuardianEnrollmentTicketRequestContent { UserId = "user_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateGuardianEnrollmentTicketRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Enrollments.<a href="/src/Auth0.ManagementApi/Guardian/Enrollments/EnrollmentsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetGuardianEnrollmentResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details, such as status and type, for a specific multi-factor authentication enrollment registered to a user account.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Enrollments.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the enrollment to be retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Enrollments.<a href="/src/Auth0.ManagementApi/Guardian/Enrollments/EnrollmentsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove a specific multi-factor authentication (MFA) enrollment from a user's account. This allows the user to re-enroll with MFA. For more information, review [Reset User Multi-Factor Authentication and Recovery Codes](https://auth0.com/docs/secure/multi-factor-authentication/reset-user-mfa).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Enrollments.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the enrollment to be deleted.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Guardian Factors
<details><summary><code>client.Guardian.Factors.<a href="/src/Auth0.ManagementApi/Guardian/Factors/FactorsClient.cs">ListAsync</a>() -> WithRawResponseTask&lt;IEnumerable&lt;GuardianFactor&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details of all <a href="https://auth0.com/docs/secure/multi-factor-authentication/multi-factor-authentication-factors">multi-factor authentication factors</a> associated with your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.ListAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.<a href="/src/Auth0.ManagementApi/Guardian/Factors/FactorsClient.cs">SetAsync</a>(name, SetGuardianFactorRequestContent { ... }) -> WithRawResponseTask&lt;SetGuardianFactorResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update the status (i.e., enabled or disabled) of a specific multi-factor authentication factor.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.SetAsync(
    GuardianFactorNameEnum.PushNotification,
    new SetGuardianFactorRequestContent { Enabled = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**name:** `GuardianFactorNameEnum` — Factor name. Can be `sms`, `push-notification`, `email`, `duo`, `otp`, `webauthn-roaming`, `webauthn-platform`, `recovery-code`, or `passkey`.
    
</dd>
</dl>

<dl>
<dd>

**request:** `SetGuardianFactorRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Guardian Policies
<details><summary><code>client.Guardian.Policies.<a href="/src/Auth0.ManagementApi/Guardian/Policies/PoliciesClient.cs">ListAsync</a>() -> WithRawResponseTask&lt;IEnumerable&lt;MfaPolicyEnum&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the [multi-factor authentication (MFA) policies](https://auth0.com/docs/secure/multi-factor-authentication/enable-mfa) configured for your tenant.

The following policies are supported:

- `all-applications` policy prompts with MFA for all logins.
- `confidence-score` policy prompts with MFA only for low confidence logins.

**Note**: The `confidence-score` policy is part of the [Adaptive MFA feature](https://auth0.com/docs/secure/multi-factor-authentication/adaptive-mfa). Adaptive MFA requires an add-on for the Enterprise plan; review [Auth0 Pricing](https://auth0.com/pricing) for more details.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Policies.ListAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Policies.<a href="/src/Auth0.ManagementApi/Guardian/Policies/PoliciesClient.cs">SetAsync</a>(IEnumerable&lt;MfaPolicyEnum&gt; { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;MfaPolicyEnum&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Set [multi-factor authentication (MFA) policies](https://auth0.com/docs/secure/multi-factor-authentication/enable-mfa) for your tenant.

The following policies are supported:

- `all-applications` policy prompts with MFA for all logins.
- `confidence-score` policy prompts with MFA only for low confidence logins.

**Note**: The `confidence-score` policy is part of the [Adaptive MFA feature](https://auth0.com/docs/secure/multi-factor-authentication/adaptive-mfa). Adaptive MFA requires an add-on for the Enterprise plan; review [Auth0 Pricing](https://auth0.com/pricing) for more details.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Policies.SetAsync(
    new List<MfaPolicyEnum>() { MfaPolicyEnum.AllApplications }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `IEnumerable<MfaPolicyEnum>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Guardian Factors Email
<details><summary><code>client.Guardian.Factors.Email.<a href="/src/Auth0.ManagementApi/Guardian/Factors/Email/EmailClient.cs">GetAsync</a>() -> WithRawResponseTask&lt;GetEmailFactorSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

TODO: Link this endpoint to relevant documentation when available.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.Email.GetAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.Email.<a href="/src/Auth0.ManagementApi/Guardian/Factors/Email/EmailClient.cs">SetAsync</a>(SetEmailFactorSettingsRequestContent { ... }) -> WithRawResponseTask&lt;SetEmailFactorSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

TODO: Link this endpoint to relevant documentation when available.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.Email.SetAsync(
    new SetEmailFactorSettingsRequestContent { OtpLength = 1, OtpExpirationTime = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SetEmailFactorSettingsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Guardian Factors Phone
<details><summary><code>client.Guardian.Factors.Phone.<a href="/src/Auth0.ManagementApi/Guardian/Factors/Phone/PhoneClient.cs">GetMessageTypesAsync</a>() -> WithRawResponseTask&lt;GetGuardianFactorPhoneMessageTypesResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve list of <a href="https://auth0.com/docs/secure/multi-factor-authentication/multi-factor-authentication-factors/configure-sms-voice-notifications-mfa">phone-type MFA factors</a> (i.e., sms and voice) that are enabled for your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.Phone.GetMessageTypesAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.Phone.<a href="/src/Auth0.ManagementApi/Guardian/Factors/Phone/PhoneClient.cs">SetMessageTypesAsync</a>(SetGuardianFactorPhoneMessageTypesRequestContent { ... }) -> WithRawResponseTask&lt;SetGuardianFactorPhoneMessageTypesResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Replace the list of <a href="https://auth0.com/docs/secure/multi-factor-authentication/multi-factor-authentication-factors/configure-sms-voice-notifications-mfa">phone-type MFA factors</a> (i.e., sms and voice) that are enabled for your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.Phone.SetMessageTypesAsync(
    new SetGuardianFactorPhoneMessageTypesRequestContent
    {
        MessageTypes = new List<GuardianFactorPhoneFactorMessageTypeEnum>()
        {
            GuardianFactorPhoneFactorMessageTypeEnum.Sms,
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SetGuardianFactorPhoneMessageTypesRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.Phone.<a href="/src/Auth0.ManagementApi/Guardian/Factors/Phone/PhoneClient.cs">GetTwilioProviderAsync</a>() -> WithRawResponseTask&lt;GetGuardianFactorsProviderPhoneTwilioResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve configuration details for a Twilio phone provider that has been set up in your tenant. To learn more, review <a href="https://auth0.com/docs/secure/multi-factor-authentication/multi-factor-authentication-factors/configure-sms-voice-notifications-mfa">Configure SMS and Voice Notifications for MFA</a>. 
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.Phone.GetTwilioProviderAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.Phone.<a href="/src/Auth0.ManagementApi/Guardian/Factors/Phone/PhoneClient.cs">SetTwilioProviderAsync</a>(SetGuardianFactorsProviderPhoneTwilioRequestContent { ... }) -> WithRawResponseTask&lt;SetGuardianFactorsProviderPhoneTwilioResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update the configuration of a Twilio phone provider that has been set up in your tenant. To learn more, review <a href="https://auth0.com/docs/secure/multi-factor-authentication/multi-factor-authentication-factors/configure-sms-voice-notifications-mfa">Configure SMS and Voice Notifications for MFA</a>. 
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.Phone.SetTwilioProviderAsync(
    new SetGuardianFactorsProviderPhoneTwilioRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SetGuardianFactorsProviderPhoneTwilioRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.Phone.<a href="/src/Auth0.ManagementApi/Guardian/Factors/Phone/PhoneClient.cs">GetSelectedProviderAsync</a>() -> WithRawResponseTask&lt;GetGuardianFactorsProviderPhoneResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details of the multi-factor authentication phone provider configured for your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.Phone.GetSelectedProviderAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.Phone.<a href="/src/Auth0.ManagementApi/Guardian/Factors/Phone/PhoneClient.cs">SetProviderAsync</a>(SetGuardianFactorsProviderPhoneRequestContent { ... }) -> WithRawResponseTask&lt;SetGuardianFactorsProviderPhoneResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.Phone.SetProviderAsync(
    new SetGuardianFactorsProviderPhoneRequestContent
    {
        Provider = GuardianFactorsProviderSmsProviderEnum.Auth0,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SetGuardianFactorsProviderPhoneRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.Phone.<a href="/src/Auth0.ManagementApi/Guardian/Factors/Phone/PhoneClient.cs">GetAsync</a>() -> WithRawResponseTask&lt;GetPhoneFactorSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

TODO: Link this endpoint to relevant documentation when available.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.Phone.GetAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.Phone.<a href="/src/Auth0.ManagementApi/Guardian/Factors/Phone/PhoneClient.cs">SetAsync</a>(SetPhoneFactorSettingsRequestContent { ... }) -> WithRawResponseTask&lt;SetPhoneFactorSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

TODO: Link this endpoint to relevant documentation when available.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.Phone.SetAsync(
    new SetPhoneFactorSettingsRequestContent { OtpLength = 1, OtpExpirationTime = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SetPhoneFactorSettingsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.Phone.<a href="/src/Auth0.ManagementApi/Guardian/Factors/Phone/PhoneClient.cs">GetTemplatesAsync</a>() -> WithRawResponseTask&lt;GetGuardianFactorPhoneTemplatesResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details of the multi-factor authentication enrollment and verification templates for phone-type factors available in your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.Phone.GetTemplatesAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.Phone.<a href="/src/Auth0.ManagementApi/Guardian/Factors/Phone/PhoneClient.cs">SetTemplatesAsync</a>(SetGuardianFactorPhoneTemplatesRequestContent { ... }) -> WithRawResponseTask&lt;SetGuardianFactorPhoneTemplatesResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Customize the messages sent to complete phone enrollment and verification (subscription required).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.Phone.SetTemplatesAsync(
    new SetGuardianFactorPhoneTemplatesRequestContent
    {
        EnrollmentMessage = "enrollment_message",
        VerificationMessage = "verification_message",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SetGuardianFactorPhoneTemplatesRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Guardian Factors PushNotification
<details><summary><code>client.Guardian.Factors.PushNotification.<a href="/src/Auth0.ManagementApi/Guardian/Factors/PushNotification/PushNotificationClient.cs">GetApnsProviderAsync</a>() -> WithRawResponseTask&lt;GetGuardianFactorsProviderApnsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve configuration details for the multi-factor authentication APNS provider associated with your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.PushNotification.GetApnsProviderAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.PushNotification.<a href="/src/Auth0.ManagementApi/Guardian/Factors/PushNotification/PushNotificationClient.cs">SetApnsProviderAsync</a>(SetGuardianFactorsProviderPushNotificationApnsRequestContent { ... }) -> WithRawResponseTask&lt;SetGuardianFactorsProviderPushNotificationApnsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Overwrite all configuration details of the multi-factor authentication APNS provider associated with your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.PushNotification.SetApnsProviderAsync(
    new SetGuardianFactorsProviderPushNotificationApnsRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SetGuardianFactorsProviderPushNotificationApnsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.PushNotification.<a href="/src/Auth0.ManagementApi/Guardian/Factors/PushNotification/PushNotificationClient.cs">UpdateApnsProviderAsync</a>(UpdateGuardianFactorsProviderPushNotificationApnsRequestContent { ... }) -> WithRawResponseTask&lt;UpdateGuardianFactorsProviderPushNotificationApnsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Modify configuration details of the multi-factor authentication APNS provider associated with your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.PushNotification.UpdateApnsProviderAsync(
    new UpdateGuardianFactorsProviderPushNotificationApnsRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateGuardianFactorsProviderPushNotificationApnsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.PushNotification.<a href="/src/Auth0.ManagementApi/Guardian/Factors/PushNotification/PushNotificationClient.cs">SetFcmProviderAsync</a>(SetGuardianFactorsProviderPushNotificationFcmRequestContent { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Overwrite all configuration details of the multi-factor authentication FCM provider associated with your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.PushNotification.SetFcmProviderAsync(
    new SetGuardianFactorsProviderPushNotificationFcmRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SetGuardianFactorsProviderPushNotificationFcmRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.PushNotification.<a href="/src/Auth0.ManagementApi/Guardian/Factors/PushNotification/PushNotificationClient.cs">UpdateFcmProviderAsync</a>(UpdateGuardianFactorsProviderPushNotificationFcmRequestContent { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Modify configuration details of the multi-factor authentication FCM provider associated with your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.PushNotification.UpdateFcmProviderAsync(
    new UpdateGuardianFactorsProviderPushNotificationFcmRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateGuardianFactorsProviderPushNotificationFcmRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.PushNotification.<a href="/src/Auth0.ManagementApi/Guardian/Factors/PushNotification/PushNotificationClient.cs">SetFcmv1ProviderAsync</a>(SetGuardianFactorsProviderPushNotificationFcmv1RequestContent { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Overwrite all configuration details of the multi-factor authentication FCMV1 provider associated with your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.PushNotification.SetFcmv1ProviderAsync(
    new SetGuardianFactorsProviderPushNotificationFcmv1RequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SetGuardianFactorsProviderPushNotificationFcmv1RequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.PushNotification.<a href="/src/Auth0.ManagementApi/Guardian/Factors/PushNotification/PushNotificationClient.cs">UpdateFcmv1ProviderAsync</a>(UpdateGuardianFactorsProviderPushNotificationFcmv1RequestContent { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Modify configuration details of the multi-factor authentication FCMV1 provider associated with your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.PushNotification.UpdateFcmv1ProviderAsync(
    new UpdateGuardianFactorsProviderPushNotificationFcmv1RequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateGuardianFactorsProviderPushNotificationFcmv1RequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.PushNotification.<a href="/src/Auth0.ManagementApi/Guardian/Factors/PushNotification/PushNotificationClient.cs">GetSnsProviderAsync</a>() -> WithRawResponseTask&lt;GetGuardianFactorsProviderSnsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve configuration details for an AWS SNS push notification provider that has been enabled for MFA. To learn more, review [Configure Push Notifications for MFA](https://auth0.com/docs/secure/multi-factor-authentication/multi-factor-authentication-factors/configure-push-notifications-for-mfa).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.PushNotification.GetSnsProviderAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.PushNotification.<a href="/src/Auth0.ManagementApi/Guardian/Factors/PushNotification/PushNotificationClient.cs">SetSnsProviderAsync</a>(SetGuardianFactorsProviderPushNotificationSnsRequestContent { ... }) -> WithRawResponseTask&lt;SetGuardianFactorsProviderPushNotificationSnsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Configure the [AWS SNS push notification provider configuration](https://auth0.com/docs/multifactor-authentication/developer/sns-configuration) (subscription required).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.PushNotification.SetSnsProviderAsync(
    new SetGuardianFactorsProviderPushNotificationSnsRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SetGuardianFactorsProviderPushNotificationSnsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.PushNotification.<a href="/src/Auth0.ManagementApi/Guardian/Factors/PushNotification/PushNotificationClient.cs">UpdateSnsProviderAsync</a>(UpdateGuardianFactorsProviderPushNotificationSnsRequestContent { ... }) -> WithRawResponseTask&lt;UpdateGuardianFactorsProviderPushNotificationSnsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Configure the [AWS SNS push notification provider configuration](https://auth0.com/docs/multifactor-authentication/developer/sns-configuration) (subscription required).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.PushNotification.UpdateSnsProviderAsync(
    new UpdateGuardianFactorsProviderPushNotificationSnsRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateGuardianFactorsProviderPushNotificationSnsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.PushNotification.<a href="/src/Auth0.ManagementApi/Guardian/Factors/PushNotification/PushNotificationClient.cs">GetSelectedProviderAsync</a>() -> WithRawResponseTask&lt;GetGuardianFactorsProviderPushNotificationResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Modify the push notification provider configured for your tenant. For more information, review <a href="https://auth0.com/docs/secure/multi-factor-authentication/multi-factor-authentication-factors/configure-push-notifications-for-mfa">Configure Push Notifications for MFA</a>. 
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.PushNotification.GetSelectedProviderAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.PushNotification.<a href="/src/Auth0.ManagementApi/Guardian/Factors/PushNotification/PushNotificationClient.cs">SetProviderAsync</a>(SetGuardianFactorsProviderPushNotificationRequestContent { ... }) -> WithRawResponseTask&lt;SetGuardianFactorsProviderPushNotificationResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Modify the push notification provider configured for your tenant. For more information, review <a href="https://auth0.com/docs/secure/multi-factor-authentication/multi-factor-authentication-factors/configure-push-notifications-for-mfa">Configure Push Notifications for MFA</a>. 
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.PushNotification.SetProviderAsync(
    new SetGuardianFactorsProviderPushNotificationRequestContent
    {
        Provider = GuardianFactorsProviderPushNotificationProviderDataEnum.Guardian,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SetGuardianFactorsProviderPushNotificationRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Guardian Factors Sms
<details><summary><code>client.Guardian.Factors.Sms.<a href="/src/Auth0.ManagementApi/Guardian/Factors/Sms/SmsClient.cs">GetTwilioProviderAsync</a>() -> WithRawResponseTask&lt;GetGuardianFactorsProviderSmsTwilioResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the <a href="https://auth0.com/docs/multifactor-authentication/twilio-configuration">Twilio SMS provider configuration</a> (subscription required).

    A new endpoint is available to retrieve the Twilio configuration related to phone factors (<a href='https://auth0.com/docs/api/management/v2/#!/Guardian/get_twilio'>phone Twilio configuration</a>). It has the same payload as this one. Please use it instead.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.Sms.GetTwilioProviderAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.Sms.<a href="/src/Auth0.ManagementApi/Guardian/Factors/Sms/SmsClient.cs">SetTwilioProviderAsync</a>(SetGuardianFactorsProviderSmsTwilioRequestContent { ... }) -> WithRawResponseTask&lt;SetGuardianFactorsProviderSmsTwilioResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

This endpoint has been deprecated. To complete this action, use the <a href="https://auth0.com/docs/api/management/v2/guardian/put-twilio">Update Twilio phone configuration</a> endpoint.

    <b>Previous functionality</b>: Update the Twilio SMS provider configuration.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.Sms.SetTwilioProviderAsync(
    new SetGuardianFactorsProviderSmsTwilioRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SetGuardianFactorsProviderSmsTwilioRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.Sms.<a href="/src/Auth0.ManagementApi/Guardian/Factors/Sms/SmsClient.cs">GetSelectedProviderAsync</a>() -> WithRawResponseTask&lt;GetGuardianFactorsProviderSmsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

This endpoint has been deprecated. To complete this action, use the <a href="https://auth0.com/docs/api/management/v2/guardian/get-phone-providers">Retrieve phone configuration</a> endpoint instead.

    <b>Previous functionality</b>: Retrieve details for the multi-factor authentication SMS provider configured for your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.Sms.GetSelectedProviderAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.Sms.<a href="/src/Auth0.ManagementApi/Guardian/Factors/Sms/SmsClient.cs">SetProviderAsync</a>(SetGuardianFactorsProviderSmsRequestContent { ... }) -> WithRawResponseTask&lt;SetGuardianFactorsProviderSmsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

This endpoint has been deprecated. To complete this action, use the <a href="https://auth0.com/docs/api/management/v2/guardian/put-phone-providers">Update phone configuration</a> endpoint instead.

    <b>Previous functionality</b>: Update the multi-factor authentication SMS provider configuration in your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.Sms.SetProviderAsync(
    new SetGuardianFactorsProviderSmsRequestContent
    {
        Provider = GuardianFactorsProviderSmsProviderEnum.Auth0,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SetGuardianFactorsProviderSmsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.Sms.<a href="/src/Auth0.ManagementApi/Guardian/Factors/Sms/SmsClient.cs">GetTemplatesAsync</a>() -> WithRawResponseTask&lt;GetGuardianFactorSmsTemplatesResponseContent?&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

This endpoint has been deprecated. To complete this action, use the <a href="https://auth0.com/docs/api/management/v2/guardian/get-factor-phone-templates">Retrieve enrollment and verification phone templates</a> endpoint instead.

    <b>Previous function</b>: Retrieve details of SMS enrollment and verification templates configured for your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.Sms.GetTemplatesAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.Sms.<a href="/src/Auth0.ManagementApi/Guardian/Factors/Sms/SmsClient.cs">SetTemplatesAsync</a>(SetGuardianFactorSmsTemplatesRequestContent { ... }) -> WithRawResponseTask&lt;SetGuardianFactorSmsTemplatesResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

This endpoint has been deprecated. To complete this action, use the <a href="https://auth0.com/docs/api/management/v2/guardian/put-factor-phone-templates">Update enrollment and verification phone templates</a> endpoint instead.

    <b>Previous functionality</b>: Customize the messages sent to complete SMS enrollment and verification.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.Sms.SetTemplatesAsync(
    new SetGuardianFactorSmsTemplatesRequestContent
    {
        EnrollmentMessage = "enrollment_message",
        VerificationMessage = "verification_message",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SetGuardianFactorSmsTemplatesRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Guardian Factors Duo Settings
<details><summary><code>client.Guardian.Factors.Duo.Settings.<a href="/src/Auth0.ManagementApi/Guardian/Factors/Duo/Settings/SettingsClient.cs">GetAsync</a>() -> WithRawResponseTask&lt;GetGuardianFactorDuoSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves the DUO account and factor configuration.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.Duo.Settings.GetAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.Duo.Settings.<a href="/src/Auth0.ManagementApi/Guardian/Factors/Duo/Settings/SettingsClient.cs">SetAsync</a>(SetGuardianFactorDuoSettingsRequestContent { ... }) -> WithRawResponseTask&lt;SetGuardianFactorDuoSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Set the DUO account configuration and other properties specific to this factor.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.Duo.Settings.SetAsync(
    new SetGuardianFactorDuoSettingsRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SetGuardianFactorDuoSettingsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Guardian.Factors.Duo.Settings.<a href="/src/Auth0.ManagementApi/Guardian/Factors/Duo/Settings/SettingsClient.cs">UpdateAsync</a>(UpdateGuardianFactorDuoSettingsRequestContent { ... }) -> WithRawResponseTask&lt;UpdateGuardianFactorDuoSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Guardian.Factors.Duo.Settings.UpdateAsync(
    new UpdateGuardianFactorDuoSettingsRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateGuardianFactorDuoSettingsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Hooks Secrets
<details><summary><code>client.Hooks.Secrets.<a href="/src/Auth0.ManagementApi/Hooks/Secrets/SecretsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;Dictionary&lt;string, string&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a hook's secrets by the ID of the hook.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Hooks.Secrets.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the hook to retrieve secrets from.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Hooks.Secrets.<a href="/src/Auth0.ManagementApi/Hooks/Secrets/SecretsClient.cs">CreateAsync</a>(id, Dictionary&lt;string, string&gt; { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Add one or more secrets to an existing hook. Accepts an object of key-value pairs, where the key is the name of the secret. A hook can have a maximum of 20 secrets.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Hooks.Secrets.CreateAsync(
    "id",
    new Dictionary<string, string>() { { "key", "value" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the hook to retrieve
    
</dd>
</dl>

<dl>
<dd>

**request:** `Dictionary<string, string>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Hooks.Secrets.<a href="/src/Auth0.ManagementApi/Hooks/Secrets/SecretsClient.cs">DeleteAsync</a>(id, IEnumerable&lt;string&gt; { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete one or more existing secrets for a given hook. Accepts an array of secret names to delete.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Hooks.Secrets.DeleteAsync("id", new List<string>() { "string" });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the hook whose secrets to delete.
    
</dd>
</dl>

<dl>
<dd>

**request:** `IEnumerable<string>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Hooks.Secrets.<a href="/src/Auth0.ManagementApi/Hooks/Secrets/SecretsClient.cs">UpdateAsync</a>(id, Dictionary&lt;string, string&gt; { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update one or more existing secrets for an existing hook. Accepts an object of key-value pairs, where the key is the name of the existing secret.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Hooks.Secrets.UpdateAsync(
    "id",
    new Dictionary<string, string>() { { "key", "value" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the hook whose secrets to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `Dictionary<string, string>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Jobs UsersExports
<details><summary><code>client.Jobs.UsersExports.<a href="/src/Auth0.ManagementApi/Jobs/UsersExports/UsersExportsClient.cs">CreateAsync</a>(CreateExportUsersRequestContent { ... }) -> WithRawResponseTask&lt;CreateExportUsersResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Export all users to a file via a long-running job.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Jobs.UsersExports.CreateAsync(new CreateExportUsersRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateExportUsersRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Jobs UsersImports
<details><summary><code>client.Jobs.UsersImports.<a href="/src/Auth0.ManagementApi/Jobs/UsersImports/UsersImportsClient.cs">CreateAsync</a>(CreateImportUsersRequestContent { ... }) -> WithRawResponseTask&lt;CreateImportUsersResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Import users from a <a href="https://auth0.com/docs/users/references/bulk-import-database-schema-examples">formatted file</a> into a connection via a long-running job. When importing users, with or without upsert, the `email_verified` is set to `false` when the email address is added or updated. Users must verify their email address. To avoid this behavior, set `email_verified` to `true` in the imported data.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Jobs.UsersImports.CreateAsync(
    new CreateImportUsersRequestContent { ConnectionId = "connection_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateImportUsersRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Jobs VerificationEmail
<details><summary><code>client.Jobs.VerificationEmail.<a href="/src/Auth0.ManagementApi/Jobs/VerificationEmail/VerificationEmailClient.cs">CreateAsync</a>(CreateVerificationEmailRequestContent { ... }) -> WithRawResponseTask&lt;CreateVerificationEmailResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Send an email to the specified user that asks them to click a link to [verify their email address](https://auth0.com/docs/email/custom#verification-email).

Note: You must have the `Status` toggle enabled for the verification email template for the email to be sent.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Jobs.VerificationEmail.CreateAsync(
    new CreateVerificationEmailRequestContent { UserId = "user_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateVerificationEmailRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Jobs Errors
<details><summary><code>client.Jobs.Errors.<a href="/src/Auth0.ManagementApi/Jobs/Errors/ErrorsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;ErrorsGetResponse?&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve error details of a failed job.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Jobs.Errors.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the job.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Keys CustomSigning
<details><summary><code>client.Keys.CustomSigning.<a href="/src/Auth0.ManagementApi/Keys/CustomSigning/CustomSigningClient.cs">GetAsync</a>() -> WithRawResponseTask&lt;GetCustomSigningKeysResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get entire jwks representation of custom signing keys.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Keys.CustomSigning.GetAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Keys.CustomSigning.<a href="/src/Auth0.ManagementApi/Keys/CustomSigning/CustomSigningClient.cs">SetAsync</a>(SetCustomSigningKeysRequestContent { ... }) -> WithRawResponseTask&lt;SetCustomSigningKeysResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create or replace entire jwks representation of custom signing keys.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Keys.CustomSigning.SetAsync(
    new SetCustomSigningKeysRequestContent
    {
        Keys = new List<CustomSigningKeyJwk>()
        {
            new CustomSigningKeyJwk { Kty = CustomSigningKeyTypeEnum.Ec },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `SetCustomSigningKeysRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Keys.CustomSigning.<a href="/src/Auth0.ManagementApi/Keys/CustomSigning/CustomSigningClient.cs">DeleteAsync</a>() -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete entire jwks representation of custom signing keys.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Keys.CustomSigning.DeleteAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Keys Encryption
<details><summary><code>client.Keys.Encryption.<a href="/src/Auth0.ManagementApi/Keys/Encryption/EncryptionClient.cs">ListAsync</a>(ListEncryptionKeysRequestParameters { ... }) -> Pager&lt;EncryptionKey&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details of all the encryption keys associated with your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Keys.Encryption.ListAsync(
    new ListEncryptionKeysRequestParameters
    {
        Page = 1,
        PerPage = 1,
        IncludeTotals = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListEncryptionKeysRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Keys.Encryption.<a href="/src/Auth0.ManagementApi/Keys/Encryption/EncryptionClient.cs">CreateAsync</a>(CreateEncryptionKeyRequestContent { ... }) -> WithRawResponseTask&lt;CreateEncryptionKeyResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create the new, pre-activated encryption key, without the key material.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Keys.Encryption.CreateAsync(
    new CreateEncryptionKeyRequestContent { Type = CreateEncryptionKeyType.CustomerProvidedRootKey }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateEncryptionKeyRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Keys.Encryption.<a href="/src/Auth0.ManagementApi/Keys/Encryption/EncryptionClient.cs">RekeyAsync</a>() -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Perform rekeying operation on the key hierarchy.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Keys.Encryption.RekeyAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Keys.Encryption.<a href="/src/Auth0.ManagementApi/Keys/Encryption/EncryptionClient.cs">GetAsync</a>(kid) -> WithRawResponseTask&lt;GetEncryptionKeyResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details of the encryption key with the given ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Keys.Encryption.GetAsync("kid");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**kid:** `string` — Encryption key ID
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Keys.Encryption.<a href="/src/Auth0.ManagementApi/Keys/Encryption/EncryptionClient.cs">ImportAsync</a>(kid, ImportEncryptionKeyRequestContent { ... }) -> WithRawResponseTask&lt;ImportEncryptionKeyResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Import wrapped key material and activate encryption key.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Keys.Encryption.ImportAsync(
    "kid",
    new ImportEncryptionKeyRequestContent { WrappedKey = "wrapped_key" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**kid:** `string` — Encryption key ID
    
</dd>
</dl>

<dl>
<dd>

**request:** `ImportEncryptionKeyRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Keys.Encryption.<a href="/src/Auth0.ManagementApi/Keys/Encryption/EncryptionClient.cs">DeleteAsync</a>(kid) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete the custom provided encryption key with the given ID and move back to using native encryption key.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Keys.Encryption.DeleteAsync("kid");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**kid:** `string` — Encryption key ID
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Keys.Encryption.<a href="/src/Auth0.ManagementApi/Keys/Encryption/EncryptionClient.cs">CreatePublicWrappingKeyAsync</a>(kid) -> WithRawResponseTask&lt;CreateEncryptionKeyPublicWrappingResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create the public wrapping key to wrap your own encryption key material.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Keys.Encryption.CreatePublicWrappingKeyAsync("kid");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**kid:** `string` — Encryption key ID
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Keys NetworkAcls
<details><summary><code>client.Keys.NetworkAcls.<a href="/src/Auth0.ManagementApi/Keys/NetworkAcls/NetworkAclsClient.cs">ListAsync</a>() -> WithRawResponseTask&lt;GetAllKeysNetworkAclsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve all keys used to verify HTTP Message Signatures on Network ACL rules, ordered by creation time descending.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Keys.NetworkAcls.ListAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Keys.NetworkAcls.<a href="/src/Auth0.ManagementApi/Keys/NetworkAcls/NetworkAclsClient.cs">CreateAsync</a>(CreateKeysNetworkAclsRequestContent { ... }) -> WithRawResponseTask&lt;CreateKeysNetworkAclsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a new key used to verify HTTP Message Signatures on Network ACL rules.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Keys.NetworkAcls.CreateAsync(
    new CreateKeysNetworkAclsRequestContent
    {
        Name = "name",
        Alg = NetworkAclKeyAlgorithmEnum.HmacSha256,
        Value = "value",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateKeysNetworkAclsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Keys.NetworkAcls.<a href="/src/Auth0.ManagementApi/Keys/NetworkAcls/NetworkAclsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;NetworkAclKey&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a specific key used to verify HTTP Message Signatures on Network ACL rules.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Keys.NetworkAcls.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the Network ACL Key to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Keys.NetworkAcls.<a href="/src/Auth0.ManagementApi/Keys/NetworkAcls/NetworkAclsClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a key used to verify HTTP Message Signatures on Network ACL rules
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Keys.NetworkAcls.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the Network ACL Key to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Keys Signing
<details><summary><code>client.Keys.Signing.<a href="/src/Auth0.ManagementApi/Keys/Signing/SigningClient.cs">ListAsync</a>() -> WithRawResponseTask&lt;IEnumerable&lt;SigningKeys&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details of all the application signing keys associated with your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Keys.Signing.ListAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Keys.Signing.<a href="/src/Auth0.ManagementApi/Keys/Signing/SigningClient.cs">RotateAsync</a>() -> WithRawResponseTask&lt;RotateSigningKeysResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Rotate the application signing key of your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Keys.Signing.RotateAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Keys.Signing.<a href="/src/Auth0.ManagementApi/Keys/Signing/SigningClient.cs">GetAsync</a>(kid) -> WithRawResponseTask&lt;GetSigningKeysResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details of the application signing key with the given ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Keys.Signing.GetAsync("kid");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**kid:** `string` — Key id of the key to retrieve
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Keys.Signing.<a href="/src/Auth0.ManagementApi/Keys/Signing/SigningClient.cs">RevokeAsync</a>(kid) -> WithRawResponseTask&lt;RevokedSigningKeysResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Revoke the application signing key with the given ID.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Keys.Signing.RevokeAsync("kid");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**kid:** `string` — Key id of the key to revoke
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organizations ClientGrants
<details><summary><code>client.Organizations.ClientGrants.<a href="/src/Auth0.ManagementApi/Organizations/ClientGrants/ClientGrantsClient.cs">ListAsync</a>(id, ListOrganizationClientGrantsRequestParameters { ... }) -> Pager&lt;OrganizationClientGrant&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.ClientGrants.ListAsync(
    "id",
    new ListOrganizationClientGrantsRequestParameters
    {
        Audience = "audience",
        ClientId = "client_id",
        GrantIds = new List<string?>() { "grant_ids" },
        Page = 1,
        PerPage = 1,
        IncludeTotals = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListOrganizationClientGrantsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.ClientGrants.<a href="/src/Auth0.ManagementApi/Organizations/ClientGrants/ClientGrantsClient.cs">CreateAsync</a>(id, AssociateOrganizationClientGrantRequestContent { ... }) -> WithRawResponseTask&lt;AssociateOrganizationClientGrantResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.ClientGrants.CreateAsync(
    "id",
    new AssociateOrganizationClientGrantRequestContent { GrantId = "grant_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `AssociateOrganizationClientGrantRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.ClientGrants.<a href="/src/Auth0.ManagementApi/Organizations/ClientGrants/ClientGrantsClient.cs">DeleteAsync</a>(id, grantId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.ClientGrants.DeleteAsync("id", "grant_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**grantId:** `string` — The Client Grant ID to remove from the organization
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organizations Clients
<details><summary><code>client.Organizations.Clients.<a href="/src/Auth0.ManagementApi/Organizations/Clients/ClientsClient.cs">ListAsync</a>(id, ListOrganizationClientsRequestParameters { ... }) -> Pager&lt;OrganizationClient&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

List all clients associated with an organization, using checkpoint pagination.
<ul>
  <li>
    <b>Note</b>: The first time you call this endpoint, omit the <code>from</code> parameter. If there are more results, a <code>next</code> value is included in the response. You can use this for subsequent API calls. When <code>next</code> is no longer included in the response, no further results are remaining.
  </li>
</ul>
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Clients.ListAsync(
    "id",
    new ListOrganizationClientsRequestParameters { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the organization.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListOrganizationClientsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.Clients.<a href="/src/Auth0.ManagementApi/Organizations/Clients/ClientsClient.cs">CreateAsync</a>(id, CreateOrganizationClientsRequestContent { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;OrganizationClient&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Associate one or more clients with an organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Clients.CreateAsync(
    "id",
    new CreateOrganizationClientsRequestContent
    {
        Clients = new List<CreateOrganizationClientRequestItem>()
        {
            new CreateOrganizationClientRequestItem
            {
                ClientId = "client_id",
                UseForMemberAccess = true,
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the organization.
    
</dd>
</dl>

<dl>
<dd>

**request:** `CreateOrganizationClientsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.Clients.<a href="/src/Auth0.ManagementApi/Organizations/Clients/ClientsClient.cs">DeleteAsync</a>(id, DeleteOrganizationClientsRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove one or more client associations from an organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Clients.DeleteAsync(
    "id",
    new DeleteOrganizationClientsRequestContent { Clients = new List<string>() { "clients" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the organization.
    
</dd>
</dl>

<dl>
<dd>

**request:** `DeleteOrganizationClientsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.Clients.<a href="/src/Auth0.ManagementApi/Organizations/Clients/ClientsClient.cs">GetAsync</a>(id, clientId) -> WithRawResponseTask&lt;GetOrganizationClientResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get a specific client association for an organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Clients.GetAsync("id", "client_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the organization.
    
</dd>
</dl>

<dl>
<dd>

**clientId:** `string` — ID of the client association to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.Clients.<a href="/src/Auth0.ManagementApi/Organizations/Clients/ClientsClient.cs">UpdateAsync</a>(id, clientId, UpdateOrganizationClientRequestContent { ... }) -> WithRawResponseTask&lt;UpdateOrganizationClientResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update an organization client association.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Clients.UpdateAsync(
    "id",
    "client_id",
    new UpdateOrganizationClientRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the organization.
    
</dd>
</dl>

<dl>
<dd>

**clientId:** `string` — ID of the client association to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateOrganizationClientRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organizations Connections
<details><summary><code>client.Organizations.Connections.<a href="/src/Auth0.ManagementApi/Organizations/Connections/ConnectionsClient.cs">ListAsync</a>(id, ListOrganizationAllConnectionsRequestParameters { ... }) -> Pager&lt;OrganizationAllConnectionPost&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Connections.ListAsync(
    "id",
    new ListOrganizationAllConnectionsRequestParameters
    {
        Page = 1,
        PerPage = 1,
        IncludeTotals = true,
        IsEnabled = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListOrganizationAllConnectionsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.Connections.<a href="/src/Auth0.ManagementApi/Organizations/Connections/ConnectionsClient.cs">CreateAsync</a>(id, CreateOrganizationAllConnectionRequestParameters { ... }) -> WithRawResponseTask&lt;CreateOrganizationAllConnectionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Connections.CreateAsync(
    "id",
    new CreateOrganizationAllConnectionRequestParameters { ConnectionId = "connection_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `CreateOrganizationAllConnectionRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.Connections.<a href="/src/Auth0.ManagementApi/Organizations/Connections/ConnectionsClient.cs">GetAsync</a>(id, connectionId) -> WithRawResponseTask&lt;GetOrganizationAllConnectionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Connections.GetAsync("id", "connection_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**connectionId:** `string` — Connection identifier.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.Connections.<a href="/src/Auth0.ManagementApi/Organizations/Connections/ConnectionsClient.cs">DeleteAsync</a>(id, connectionId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Connections.DeleteAsync("id", "connection_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**connectionId:** `string` — Connection identifier.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.Connections.<a href="/src/Auth0.ManagementApi/Organizations/Connections/ConnectionsClient.cs">UpdateAsync</a>(id, connectionId, UpdateOrganizationConnectionRequestParameters { ... }) -> WithRawResponseTask&lt;UpdateOrganizationAllConnectionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Connections.UpdateAsync(
    "id",
    "connection_id",
    new UpdateOrganizationConnectionRequestParameters()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**connectionId:** `string` — Connection identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateOrganizationConnectionRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organizations DiscoveryDomains
<details><summary><code>client.Organizations.DiscoveryDomains.<a href="/src/Auth0.ManagementApi/Organizations/DiscoveryDomains/DiscoveryDomainsClient.cs">ListAsync</a>(id, ListOrganizationDiscoveryDomainsRequestParameters { ... }) -> Pager&lt;OrganizationDiscoveryDomain&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve list of all organization discovery domains associated with the specified organization.
This endpoint is subject to eventual consistency; newly created, updated, or deleted discovery domains may not immediately appear in the response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.DiscoveryDomains.ListAsync(
    "id",
    new ListOrganizationDiscoveryDomainsRequestParameters { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the organization.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListOrganizationDiscoveryDomainsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.DiscoveryDomains.<a href="/src/Auth0.ManagementApi/Organizations/DiscoveryDomains/DiscoveryDomainsClient.cs">CreateAsync</a>(id, CreateOrganizationDiscoveryDomainRequestContent { ... }) -> WithRawResponseTask&lt;CreateOrganizationDiscoveryDomainResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a new discovery domain for an organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.DiscoveryDomains.CreateAsync(
    "id",
    new CreateOrganizationDiscoveryDomainRequestContent { Domain = "domain" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the organization.
    
</dd>
</dl>

<dl>
<dd>

**request:** `CreateOrganizationDiscoveryDomainRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.DiscoveryDomains.<a href="/src/Auth0.ManagementApi/Organizations/DiscoveryDomains/DiscoveryDomainsClient.cs">GetByNameAsync</a>(id, discoveryDomain) -> WithRawResponseTask&lt;GetOrganizationDiscoveryDomainByNameResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details about a single organization discovery domain specified by domain name.
This endpoint is subject to eventual consistency; newly created, updated, or deleted discovery domains may not immediately appear in the response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.DiscoveryDomains.GetByNameAsync("id", "discovery_domain");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the organization.
    
</dd>
</dl>

<dl>
<dd>

**discoveryDomain:** `string` — Domain name of the discovery domain.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.DiscoveryDomains.<a href="/src/Auth0.ManagementApi/Organizations/DiscoveryDomains/DiscoveryDomainsClient.cs">GetAsync</a>(id, discoveryDomainId) -> WithRawResponseTask&lt;GetOrganizationDiscoveryDomainResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details about a single organization discovery domain specified by ID.
This endpoint is subject to eventual consistency; newly created, updated, or deleted discovery domains may not immediately appear in the response.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.DiscoveryDomains.GetAsync("id", "discovery_domain_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the organization.
    
</dd>
</dl>

<dl>
<dd>

**discoveryDomainId:** `string` — ID of the discovery domain.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.DiscoveryDomains.<a href="/src/Auth0.ManagementApi/Organizations/DiscoveryDomains/DiscoveryDomainsClient.cs">DeleteAsync</a>(id, discoveryDomainId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove a discovery domain from an organization. This action cannot be undone.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.DiscoveryDomains.DeleteAsync("id", "discovery_domain_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the organization.
    
</dd>
</dl>

<dl>
<dd>

**discoveryDomainId:** `string` — ID of the discovery domain.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.DiscoveryDomains.<a href="/src/Auth0.ManagementApi/Organizations/DiscoveryDomains/DiscoveryDomainsClient.cs">UpdateAsync</a>(id, discoveryDomainId, UpdateOrganizationDiscoveryDomainRequestContent { ... }) -> WithRawResponseTask&lt;UpdateOrganizationDiscoveryDomainResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update the verification status and/or use_for_organization_discovery for an organization discovery domain. The `status` field must be either `pending` or `verified`. The `use_for_organization_discovery` field can be `true` or `false` (default: `true`).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.DiscoveryDomains.UpdateAsync(
    "id",
    "discovery_domain_id",
    new UpdateOrganizationDiscoveryDomainRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the organization.
    
</dd>
</dl>

<dl>
<dd>

**discoveryDomainId:** `string` — ID of the discovery domain to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateOrganizationDiscoveryDomainRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organizations EnabledConnections
<details><summary><code>client.Organizations.EnabledConnections.<a href="/src/Auth0.ManagementApi/Organizations/EnabledConnections/EnabledConnectionsClient.cs">ListAsync</a>(id, ListOrganizationConnectionsRequestParameters { ... }) -> Pager&lt;OrganizationConnection&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details about a specific connection currently enabled for an Organization. Information returned includes details such as connection ID, name, strategy, and whether the connection automatically grants membership upon login.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.EnabledConnections.ListAsync(
    "id",
    new ListOrganizationConnectionsRequestParameters
    {
        Page = 1,
        PerPage = 1,
        IncludeTotals = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListOrganizationConnectionsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.EnabledConnections.<a href="/src/Auth0.ManagementApi/Organizations/EnabledConnections/EnabledConnectionsClient.cs">AddAsync</a>(id, AddOrganizationConnectionRequestContent { ... }) -> WithRawResponseTask&lt;AddOrganizationConnectionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Enable a specific connection for a given Organization. To enable a connection, it must already exist within your tenant; connections cannot be created through this action.

[Connections](https://auth0.com/docs/authenticate/identity-providers) represent the relationship between Auth0 and a source of users. Available types of connections include database, enterprise, and social.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.EnabledConnections.AddAsync(
    "id",
    new AddOrganizationConnectionRequestContent { ConnectionId = "connection_id" }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `AddOrganizationConnectionRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.EnabledConnections.<a href="/src/Auth0.ManagementApi/Organizations/EnabledConnections/EnabledConnectionsClient.cs">GetAsync</a>(id, connectionId) -> WithRawResponseTask&lt;GetOrganizationConnectionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details about a specific connection currently enabled for an Organization. Information returned includes details such as connection ID, name, strategy, and whether the connection automatically grants membership upon login.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.EnabledConnections.GetAsync("id", "connectionId");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**connectionId:** `string` — Connection identifier.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.EnabledConnections.<a href="/src/Auth0.ManagementApi/Organizations/EnabledConnections/EnabledConnectionsClient.cs">DeleteAsync</a>(id, connectionId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Disable a specific connection for an Organization. Once disabled, Organization members can no longer use that connection to authenticate. 

**Note**: This action does not remove the connection from your tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.EnabledConnections.DeleteAsync("id", "connectionId");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**connectionId:** `string` — Connection identifier.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.EnabledConnections.<a href="/src/Auth0.ManagementApi/Organizations/EnabledConnections/EnabledConnectionsClient.cs">UpdateAsync</a>(id, connectionId, UpdateOrganizationConnectionRequestContent { ... }) -> WithRawResponseTask&lt;UpdateOrganizationConnectionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Modify the details of a specific connection currently enabled for an Organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.EnabledConnections.UpdateAsync(
    "id",
    "connectionId",
    new UpdateOrganizationConnectionRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**connectionId:** `string` — Connection identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateOrganizationConnectionRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organizations Invitations
<details><summary><code>client.Organizations.Invitations.<a href="/src/Auth0.ManagementApi/Organizations/Invitations/InvitationsClient.cs">ListAsync</a>(id, ListOrganizationInvitationsRequestParameters { ... }) -> Pager&lt;OrganizationInvitation&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve a detailed list of invitations sent to users for a specific Organization. The list includes details such as inviter and invitee information, invitation URLs, and dates of creation and expiration. To learn more about Organization invitations, review [Invite Organization Members](https://auth0.com/docs/manage-users/organizations/configure-organizations/invite-members).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Invitations.ListAsync(
    "id",
    new ListOrganizationInvitationsRequestParameters
    {
        Page = 1,
        PerPage = 1,
        IncludeTotals = true,
        Fields = "fields",
        IncludeFields = true,
        Sort = "sort",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListOrganizationInvitationsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.Invitations.<a href="/src/Auth0.ManagementApi/Organizations/Invitations/InvitationsClient.cs">CreateAsync</a>(id, CreateOrganizationInvitationRequestContent { ... }) -> WithRawResponseTask&lt;CreateOrganizationInvitationResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a user invitation for a specific Organization. Upon creation, the listed user receives an email inviting them to join the Organization. To learn more about Organization invitations, review [Invite Organization Members](https://auth0.com/docs/manage-users/organizations/configure-organizations/invite-members).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Invitations.CreateAsync(
    "id",
    new CreateOrganizationInvitationRequestContent
    {
        Inviter = new OrganizationInvitationInviter { Name = "name" },
        Invitee = new OrganizationInvitationInvitee { Email = "email" },
        ClientId = "client_id",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `CreateOrganizationInvitationRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.Invitations.<a href="/src/Auth0.ManagementApi/Organizations/Invitations/InvitationsClient.cs">GetAsync</a>(id, invitationId, GetOrganizationInvitationRequestParameters { ... }) -> WithRawResponseTask&lt;GetOrganizationInvitationResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Invitations.GetAsync(
    "id",
    "invitation_id",
    new GetOrganizationInvitationRequestParameters { Fields = "fields", IncludeFields = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**invitationId:** `string` — The id of the user invitation.
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetOrganizationInvitationRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.Invitations.<a href="/src/Auth0.ManagementApi/Organizations/Invitations/InvitationsClient.cs">DeleteAsync</a>(id, invitationId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Invitations.DeleteAsync("id", "invitation_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**invitationId:** `string` — The id of the user invitation.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organizations Members
<details><summary><code>client.Organizations.Members.<a href="/src/Auth0.ManagementApi/Organizations/Members/MembersClient.cs">ListAsync</a>(id, ListOrganizationMembersRequestParameters { ... }) -> Pager&lt;OrganizationMember&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

List organization members.
This endpoint is subject to eventual consistency. New users may not be immediately included in the response and deleted users may not be immediately removed from it.

- Use the `fields` parameter to optionally define the specific member details retrieved. If `fields` is left blank, all fields (except roles) are returned.
- Member roles are not sent by default. Use `fields=roles` to retrieve the roles assigned to each listed member. To use this parameter, you must include the `read:organization_member_roles` scope in the token. Only directly assigned roles are returned. To also include group-based role assignments, use `GET /api/v2/organizations/{id}/members/{user_id}/effective-roles`.

This endpoint supports two types of pagination:

- Offset pagination
- Checkpoint pagination

Checkpoint pagination must be used if you need to retrieve more than 1000 organization members.

**Checkpoint Pagination**

To search by checkpoint, use the following parameters: - from: Optional id from which to start selection. - take: The total amount of entries to retrieve when using the from parameter. Defaults to 50. Note: The first time you call this endpoint using Checkpoint Pagination, you should omit the `from` parameter. If there are more results, a `next` value will be included in the response. You can use this for subsequent API calls. When `next` is no longer included in the response, this indicates there are no more pages remaining.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Members.ListAsync(
    "id",
    new ListOrganizationMembersRequestParameters
    {
        IncludeTotals = true,
        From = "from",
        Take = 1,
        Fields = "fields",
        IncludeFields = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListOrganizationMembersRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.Members.<a href="/src/Auth0.ManagementApi/Organizations/Members/MembersClient.cs">CreateAsync</a>(id, CreateOrganizationMemberRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Set one or more existing users as members of a specific [Organization](https://auth0.com/docs/manage-users/organizations).

To add a user to an Organization through this action, the user must already exist in your tenant. If a user does not yet exist, you can [invite them to create an account](https://auth0.com/docs/manage-users/organizations/configure-organizations/invite-members), manually create them through the Auth0 Dashboard, or use the Management API.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Members.CreateAsync(
    "id",
    new CreateOrganizationMemberRequestContent { Members = new List<string>() { "members" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `CreateOrganizationMemberRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.Members.<a href="/src/Auth0.ManagementApi/Organizations/Members/MembersClient.cs">DeleteAsync</a>(id, DeleteOrganizationMembersRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Members.DeleteAsync(
    "id",
    new DeleteOrganizationMembersRequestContent { Members = new List<string>() { "members" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**request:** `DeleteOrganizationMembersRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organizations OrganizationTemplate
<details><summary><code>client.Organizations.OrganizationTemplate.<a href="/src/Auth0.ManagementApi/Organizations/OrganizationTemplate/OrganizationTemplateClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;OrganizationTemplate&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the organization template assigned to a specific organization. Returns the template object if one is explicitly assigned, or a 404 if no template is assigned.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.OrganizationTemplate.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the organization.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.OrganizationTemplate.<a href="/src/Auth0.ManagementApi/Organizations/OrganizationTemplate/OrganizationTemplateClient.cs">AssignOrganizationTemplateAsync</a>(id, templateId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Assign an Organization Template to an organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.OrganizationTemplate.AssignOrganizationTemplateAsync(
    "id",
    "template_id"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the organization.
    
</dd>
</dl>

<dl>
<dd>

**templateId:** `string` — The ID of the organization template to assign.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.OrganizationTemplate.<a href="/src/Auth0.ManagementApi/Organizations/OrganizationTemplate/OrganizationTemplateClient.cs">UnassignOrganizationTemplateAsync</a>(id, templateId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove an Organization Template assignment from an organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.OrganizationTemplate.UnassignOrganizationTemplateAsync(
    "id",
    "template_id"
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the organization.
    
</dd>
</dl>

<dl>
<dd>

**templateId:** `string` — The ID of the organization template to unassign.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organizations Groups
<details><summary><code>client.Organizations.Groups.<a href="/src/Auth0.ManagementApi/Organizations/Groups/GroupsClient.cs">ListAsync</a>(organizationId, ListOrganizationGroupsRequestParameters { ... }) -> Pager&lt;Group&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists the groups that are assigned to the specified organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Groups.ListAsync(
    "organization_id",
    new ListOrganizationGroupsRequestParameters { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**organizationId:** `string` — ID of the organization
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListOrganizationGroupsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organizations Groups Roles
<details><summary><code>client.Organizations.Groups.Roles.<a href="/src/Auth0.ManagementApi/Organizations/Groups/Roles/RolesClient.cs">ListAsync</a>(organizationId, groupId, ListOrganizationGroupRolesRequestParameters { ... }) -> Pager&lt;Role&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists the roles assigned to the specified group in the context of an organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Groups.Roles.ListAsync(
    "organization_id",
    "group_id",
    new ListOrganizationGroupRolesRequestParameters { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**organizationId:** `string` — ID of the organization
    
</dd>
</dl>

<dl>
<dd>

**groupId:** `string` — ID of the group
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListOrganizationGroupRolesRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.Groups.Roles.<a href="/src/Auth0.ManagementApi/Organizations/Groups/Roles/RolesClient.cs">CreateAsync</a>(organizationId, groupId, CreateOrganizationGroupRolesRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Assign one or more roles to a specified group in the context of an organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Groups.Roles.CreateAsync(
    "organization_id",
    "group_id",
    new CreateOrganizationGroupRolesRequestContent { Roles = new List<string>() { "roles" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**organizationId:** `string` — ID of the organization
    
</dd>
</dl>

<dl>
<dd>

**groupId:** `string` — ID of the group
    
</dd>
</dl>

<dl>
<dd>

**request:** `CreateOrganizationGroupRolesRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.Groups.Roles.<a href="/src/Auth0.ManagementApi/Organizations/Groups/Roles/RolesClient.cs">DeleteAsync</a>(organizationId, groupId, DeleteOrganizationGroupRolesRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Unassign one or more roles from a specified group in the context of an organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Groups.Roles.DeleteAsync(
    "organization_id",
    "group_id",
    new DeleteOrganizationGroupRolesRequestContent { Roles = new List<string>() { "roles" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**organizationId:** `string` — ID of the organization
    
</dd>
</dl>

<dl>
<dd>

**groupId:** `string` — ID of the group
    
</dd>
</dl>

<dl>
<dd>

**request:** `DeleteOrganizationGroupRolesRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organizations Members EffectiveRoles
<details><summary><code>client.Organizations.Members.EffectiveRoles.<a href="/src/Auth0.ManagementApi/Organizations/Members/EffectiveRoles/EffectiveRolesClient.cs">ListAsync</a>(id, userId, ListOrganizationMemberEffectiveRolesRequestParameters { ... }) -> Pager&lt;OrganizationMemberEffectiveRole&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists the roles assigned to an organization member directly or through group membership.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Members.EffectiveRoles.ListAsync(
    "id",
    "user_id",
    new ListOrganizationMemberEffectiveRolesRequestParameters { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**userId:** `string` — ID of the user to list effective roles for.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListOrganizationMemberEffectiveRolesRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organizations Members Roles
<details><summary><code>client.Organizations.Members.Roles.<a href="/src/Auth0.ManagementApi/Organizations/Members/Roles/RolesClient.cs">ListAsync</a>(id, userId, ListOrganizationMemberRolesRequestParameters { ... }) -> Pager&lt;Role&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve detailed list of roles assigned to a given user within the context of a specific Organization. 

Users can be members of multiple Organizations with unique roles assigned for each membership. This action only returns the roles associated with the specified Organization; any roles assigned to the user within other Organizations are not included.

**Note**: Returns only direct role assignments for this member. To also include group-based role assignments, use `GET /api/v2/organizations/{id}/members/{user_id}/effective-roles`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Members.Roles.ListAsync(
    "id",
    "user_id",
    new ListOrganizationMemberRolesRequestParameters
    {
        Page = 1,
        PerPage = 1,
        IncludeTotals = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**userId:** `string` — ID of the user to associate roles with.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListOrganizationMemberRolesRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.Members.Roles.<a href="/src/Auth0.ManagementApi/Organizations/Members/Roles/RolesClient.cs">AssignAsync</a>(id, userId, AssignOrganizationMemberRolesRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Assign one or more [roles](https://auth0.com/docs/manage-users/access-control/rbac) to a user to determine their access for a specific Organization.

Users can be members of multiple Organizations with unique roles assigned for each membership. This action assigns roles to a user only for the specified Organization. Roles cannot be assigned to a user across multiple Organizations in the same call.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Members.Roles.AssignAsync(
    "id",
    "user_id",
    new AssignOrganizationMemberRolesRequestContent { Roles = new List<string>() { "roles" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**userId:** `string` — ID of the user to associate roles with.
    
</dd>
</dl>

<dl>
<dd>

**request:** `AssignOrganizationMemberRolesRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Organizations.Members.Roles.<a href="/src/Auth0.ManagementApi/Organizations/Members/Roles/RolesClient.cs">DeleteAsync</a>(id, userId, DeleteOrganizationMemberRolesRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove one or more Organization-specific [roles](https://auth0.com/docs/manage-users/access-control/rbac) from a given user.

Users can be members of multiple Organizations with unique roles assigned for each membership. This action removes roles from a user in relation to the specified Organization. Roles assigned to the user within a different Organization cannot be managed in the same call.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Members.Roles.DeleteAsync(
    "id",
    "user_id",
    new DeleteOrganizationMemberRolesRequestContent { Roles = new List<string>() { "roles" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**userId:** `string` — User ID of the organization member to remove roles from.
    
</dd>
</dl>

<dl>
<dd>

**request:** `DeleteOrganizationMemberRolesRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organizations Members EffectiveRoles Sources Groups
<details><summary><code>client.Organizations.Members.EffectiveRoles.Sources.Groups.<a href="/src/Auth0.ManagementApi/Organizations/Members/EffectiveRoles/Sources/Groups/GroupsClient.cs">ListAsync</a>(id, userId, ListOrganizationMemberRoleSourceGroupsRequestParameters { ... }) -> Pager&lt;Group&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists the groups which grant the org member a given role.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Members.EffectiveRoles.Sources.Groups.ListAsync(
    "id",
    "user_id",
    new ListOrganizationMemberRoleSourceGroupsRequestParameters
    {
        From = "from",
        Take = 1,
        RoleId = "role_id",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Organization identifier.
    
</dd>
</dl>

<dl>
<dd>

**userId:** `string` — ID of the user to list role source groups for.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListOrganizationMemberRoleSourceGroupsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organizations Roles Members
<details><summary><code>client.Organizations.Roles.Members.<a href="/src/Auth0.ManagementApi/Organizations/Roles/Members/MembersClient.cs">ListAsync</a>(id, roleId, ListOrganizationRoleMembersRequestParameters { ... }) -> Pager&lt;RoleMember&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

List the organization members assigned a specific role within the context of an organization.
<ul>
  <li>
    <b>Note</b>: Returns only members with direct role assignments. For groups assigned to this role within the organization, use <code>GET /api/v2/organizations/{organization_id}/roles/{role_id}/groups</code>.
  </li>
</ul>
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Roles.Members.ListAsync(
    "id",
    "role_id",
    new ListOrganizationRoleMembersRequestParameters
    {
        From = "from",
        Take = 1,
        Fields = "fields",
        IncludeFields = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the organization.
    
</dd>
</dl>

<dl>
<dd>

**roleId:** `string` — ID of the role to retrieve the assigned members for.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListOrganizationRoleMembersRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Organizations Roles Groups
<details><summary><code>client.Organizations.Roles.Groups.<a href="/src/Auth0.ManagementApi/Organizations/Roles/Groups/GroupsClient.cs">ListAsync</a>(organizationId, roleId, ListOrganizationRoleGroupsRequestParameters { ... }) -> Pager&lt;RoleGroup&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the list of groups assigned to a role in the context of an organization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Organizations.Roles.Groups.ListAsync(
    "organization_id",
    "role_id",
    new ListOrganizationRoleGroupsRequestParameters { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**organizationId:** `string` — ID of the organization.
    
</dd>
</dl>

<dl>
<dd>

**roleId:** `string` — ID of the role.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListOrganizationRoleGroupsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Prompts Rendering
<details><summary><code>client.Prompts.Rendering.<a href="/src/Auth0.ManagementApi/Prompts/Rendering/RenderingClient.cs">ListAsync</a>(ListAculsRequestParameters { ... }) -> Pager&lt;ListAculsResponseContentItem&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get render setting configurations for all screens.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Prompts.Rendering.ListAsync(
    new ListAculsRequestParameters
    {
        Fields = "fields",
        IncludeFields = true,
        Page = 1,
        PerPage = 1,
        IncludeTotals = true,
        Prompt = "prompt",
        Screen = "screen",
        RenderingMode = AculRenderingModeEnum.Advanced,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListAculsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Prompts.Rendering.<a href="/src/Auth0.ManagementApi/Prompts/Rendering/RenderingClient.cs">BulkUpdateAsync</a>(BulkUpdateAculRequestContent { ... }) -> WithRawResponseTask&lt;BulkUpdateAculResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Learn more about [configuring render settings](https://auth0.com/docs/customize/login-pages/advanced-customizations/getting-started/configure-acul-screens) for advanced customization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Prompts.Rendering.BulkUpdateAsync(
    new BulkUpdateAculRequestContent
    {
        Configs = new List<AculConfigsItem>()
        {
            new AculConfigsItem
            {
                Prompt = PromptGroupNameEnum.Login,
                Screen = ScreenGroupNameEnum.Login,
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `BulkUpdateAculRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Prompts.Rendering.<a href="/src/Auth0.ManagementApi/Prompts/Rendering/RenderingClient.cs">GetAsync</a>(prompt, screen) -> WithRawResponseTask&lt;GetAculResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get render settings for a screen.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Prompts.Rendering.GetAsync(PromptGroupNameEnum.Login, ScreenGroupNameEnum.Login);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**prompt:** `PromptGroupNameEnum` — Name of the prompt
    
</dd>
</dl>

<dl>
<dd>

**screen:** `ScreenGroupNameEnum` — Name of the screen
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Prompts.Rendering.<a href="/src/Auth0.ManagementApi/Prompts/Rendering/RenderingClient.cs">UpdateAsync</a>(prompt, screen, UpdateAculRequestContent { ... }) -> WithRawResponseTask&lt;UpdateAculResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Learn more about [configuring render settings](https://auth0.com/docs/customize/login-pages/advanced-customizations/getting-started/configure-acul-screens) for advanced customization.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Prompts.Rendering.UpdateAsync(
    PromptGroupNameEnum.Login,
    ScreenGroupNameEnum.Login,
    new UpdateAculRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**prompt:** `PromptGroupNameEnum` — Name of the prompt
    
</dd>
</dl>

<dl>
<dd>

**screen:** `ScreenGroupNameEnum` — Name of the screen
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateAculRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Prompts CustomText
<details><summary><code>client.Prompts.CustomText.<a href="/src/Auth0.ManagementApi/Prompts/CustomText/CustomTextClient.cs">GetAsync</a>(prompt, language) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve custom text for a specific prompt and language.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Prompts.CustomText.GetAsync(PromptGroupNameEnum.Login, PromptLanguageEnum.Am);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**prompt:** `PromptGroupNameEnum` — Name of the prompt.
    
</dd>
</dl>

<dl>
<dd>

**language:** `PromptLanguageEnum` — Language to update.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Prompts.CustomText.<a href="/src/Auth0.ManagementApi/Prompts/CustomText/CustomTextClient.cs">SetAsync</a>(prompt, language, Dictionary&lt;string, object?&gt; { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Set custom text for a specific prompt. Existing texts will be overwritten.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Prompts.CustomText.SetAsync(
    PromptGroupNameEnum.Login,
    PromptLanguageEnum.Am,
    new Dictionary<string, object?>() { { "key", "value" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**prompt:** `PromptGroupNameEnum` — Name of the prompt.
    
</dd>
</dl>

<dl>
<dd>

**language:** `PromptLanguageEnum` — Language to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `Dictionary<string, object?>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Prompts Partials
<details><summary><code>client.Prompts.Partials.<a href="/src/Auth0.ManagementApi/Prompts/Partials/PartialsClient.cs">GetAsync</a>(prompt) -> WithRawResponseTask&lt;Dictionary&lt;string, object?&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get template partials for a prompt
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Prompts.Partials.GetAsync(PartialGroupsEnum.Login);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**prompt:** `PartialGroupsEnum` — Name of the prompt.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Prompts.Partials.<a href="/src/Auth0.ManagementApi/Prompts/Partials/PartialsClient.cs">SetAsync</a>(prompt, Dictionary&lt;string, object?&gt; { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Set template partials for a prompt
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Prompts.Partials.SetAsync(
    PartialGroupsEnum.Login,
    new Dictionary<string, object?>() { { "key", "value" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**prompt:** `PartialGroupsEnum` — Name of the prompt.
    
</dd>
</dl>

<dl>
<dd>

**request:** `Dictionary<string, object?>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## RiskAssessments Settings
<details><summary><code>client.RiskAssessments.Settings.<a href="/src/Auth0.ManagementApi/RiskAssessments/Settings/SettingsClient.cs">GetAsync</a>() -> WithRawResponseTask&lt;GetRiskAssessmentsSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets the tenant settings for risk assessments
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.RiskAssessments.Settings.GetAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.RiskAssessments.Settings.<a href="/src/Auth0.ManagementApi/RiskAssessments/Settings/SettingsClient.cs">UpdateAsync</a>(UpdateRiskAssessmentsSettingsRequestContent { ... }) -> WithRawResponseTask&lt;UpdateRiskAssessmentsSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates the tenant settings for risk assessments
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.RiskAssessments.Settings.UpdateAsync(
    new UpdateRiskAssessmentsSettingsRequestContent { Enabled = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateRiskAssessmentsSettingsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## RiskAssessments Settings NewDevice
<details><summary><code>client.RiskAssessments.Settings.NewDevice.<a href="/src/Auth0.ManagementApi/RiskAssessments/Settings/NewDevice/NewDeviceClient.cs">GetAsync</a>() -> WithRawResponseTask&lt;GetRiskAssessmentsSettingsNewDeviceResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Gets the risk assessment settings for the new device assessor
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.RiskAssessments.Settings.NewDevice.GetAsync();
```
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.RiskAssessments.Settings.NewDevice.<a href="/src/Auth0.ManagementApi/RiskAssessments/Settings/NewDevice/NewDeviceClient.cs">UpdateAsync</a>(UpdateRiskAssessmentsSettingsNewDeviceRequestContent { ... }) -> WithRawResponseTask&lt;UpdateRiskAssessmentsSettingsNewDeviceResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates the risk assessment settings for the new device assessor
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.RiskAssessments.Settings.NewDevice.UpdateAsync(
    new UpdateRiskAssessmentsSettingsNewDeviceRequestContent { RememberFor = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateRiskAssessmentsSettingsNewDeviceRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Roles Groups
<details><summary><code>client.Roles.Groups.<a href="/src/Auth0.ManagementApi/Roles/Groups/GroupsClient.cs">GetAsync</a>(id, ListRoleGroupsParameters { ... }) -> Pager&lt;Group&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists the groups to which the specified role is assigned.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Roles.Groups.GetAsync("id", new ListRoleGroupsParameters { From = "from", Take = 1 });
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the role (service-generated).
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListRoleGroupsParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Roles.Groups.<a href="/src/Auth0.ManagementApi/Roles/Groups/GroupsClient.cs">CreateAsync</a>(id, AssignRoleGroupsRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Assign one or more groups to a specified role.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Roles.Groups.CreateAsync(
    "id",
    new AssignRoleGroupsRequestContent { Groups = new List<string>() { "groups" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the role (service-generated).
    
</dd>
</dl>

<dl>
<dd>

**request:** `AssignRoleGroupsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Roles.Groups.<a href="/src/Auth0.ManagementApi/Roles/Groups/GroupsClient.cs">DeleteAsync</a>(id, DeleteRoleGroupsRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Unassign one or more groups from a specified role.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Roles.Groups.DeleteAsync(
    "id",
    new DeleteRoleGroupsRequestContent { Groups = new List<string>() { "groups" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — Unique identifier for the role (service-generated).
    
</dd>
</dl>

<dl>
<dd>

**request:** `DeleteRoleGroupsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Roles Permissions
<details><summary><code>client.Roles.Permissions.<a href="/src/Auth0.ManagementApi/Roles/Permissions/PermissionsClient.cs">ListAsync</a>(id, ListRolePermissionsRequestParameters { ... }) -> Pager&lt;PermissionsResponsePayload&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve detailed list (name, description, resource server) of permissions granted by a specified user role.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Roles.Permissions.ListAsync(
    "id",
    new ListRolePermissionsRequestParameters
    {
        PerPage = 1,
        Page = 1,
        IncludeTotals = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the role to list granted permissions.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListRolePermissionsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Roles.Permissions.<a href="/src/Auth0.ManagementApi/Roles/Permissions/PermissionsClient.cs">AddAsync</a>(id, AddRolePermissionsRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Add one or more [permissions](https://auth0.com/docs/manage-users/access-control/configure-core-rbac/manage-permissions) to a specified user role.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Roles.Permissions.AddAsync(
    "id",
    new AddRolePermissionsRequestContent
    {
        Permissions = new List<PermissionRequestPayload>()
        {
            new PermissionRequestPayload
            {
                ResourceServerIdentifier = "resource_server_identifier",
                PermissionName = "permission_name",
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the role to add permissions to.
    
</dd>
</dl>

<dl>
<dd>

**request:** `AddRolePermissionsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Roles.Permissions.<a href="/src/Auth0.ManagementApi/Roles/Permissions/PermissionsClient.cs">DeleteAsync</a>(id, DeleteRolePermissionsRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove one or more [permissions](https://auth0.com/docs/manage-users/access-control/configure-core-rbac/manage-permissions) from a specified user role.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Roles.Permissions.DeleteAsync(
    "id",
    new DeleteRolePermissionsRequestContent
    {
        Permissions = new List<PermissionRequestPayload>()
        {
            new PermissionRequestPayload
            {
                ResourceServerIdentifier = "resource_server_identifier",
                PermissionName = "permission_name",
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the role to remove permissions from.
    
</dd>
</dl>

<dl>
<dd>

**request:** `DeleteRolePermissionsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Roles Users
<details><summary><code>client.Roles.Users.<a href="/src/Auth0.ManagementApi/Roles/Users/UsersClient.cs">ListAsync</a>(id, ListRoleUsersRequestParameters { ... }) -> Pager&lt;RoleUser&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve list of users associated with a specific role. For Dashboard instructions, review [View Users Assigned to Roles](https://auth0.com/docs/manage-users/access-control/configure-core-rbac/roles/view-users-assigned-to-roles).

**Note**: Returns only users with direct role assignments. For groups assigned to this role, use `GET /api/v2/roles/{id}/groups`.

This endpoint supports two types of pagination:

- Offset pagination
- Checkpoint pagination

Checkpoint pagination must be used if you need to retrieve more than 1000 organization members.

**Checkpoint Pagination**

To search by checkpoint, use the following parameters:

- `from`: Optional id from which to start selection.
- `take`: The total amount of entries to retrieve when using the from parameter. Defaults to 50.

**Note**: The first time you call this endpoint using checkpoint pagination, omit the `from` parameter. If there are more results, a `next` value is included in the response. You can use this for subsequent API calls. When `next` is no longer included in the response, no pages are remaining.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Roles.Users.ListAsync(
    "id",
    new ListRoleUsersRequestParameters
    {
        IncludeTotals = true,
        From = "from",
        Take = 1,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the role to retrieve a list of users associated with.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListRoleUsersRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Roles.Users.<a href="/src/Auth0.ManagementApi/Roles/Users/UsersClient.cs">AssignAsync</a>(id, AssignRoleUsersRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Assign one or more users to an existing user role. To learn more, review [Role-Based Access Control](https://auth0.com/docs/manage-users/access-control/rbac).

**Note**: New roles cannot be created through this action.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Roles.Users.AssignAsync(
    "id",
    new AssignRoleUsersRequestContent { Users = new List<string>() { "users" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the role to assign users to.
    
</dd>
</dl>

<dl>
<dd>

**request:** `AssignRoleUsersRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## SelfServiceProfiles CustomText
<details><summary><code>client.SelfServiceProfiles.CustomText.<a href="/src/Auth0.ManagementApi/SelfServiceProfiles/CustomText/CustomTextClient.cs">ListAsync</a>(id, language, page) -> WithRawResponseTask&lt;Dictionary&lt;string, string&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieves text customizations for a given self-service profile, language and Self-Service Enterprise Configuration flow page.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.SelfServiceProfiles.CustomText.ListAsync(
    "id",
    SelfServiceProfileCustomTextLanguageEnum.En,
    SelfServiceProfileCustomTextPageEnum.GetStarted
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the self-service profile.
    
</dd>
</dl>

<dl>
<dd>

**language:** `SelfServiceProfileCustomTextLanguageEnum` — The language of the custom text.
    
</dd>
</dl>

<dl>
<dd>

**page:** `SelfServiceProfileCustomTextPageEnum` — The page where the custom text is shown.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.SelfServiceProfiles.CustomText.<a href="/src/Auth0.ManagementApi/SelfServiceProfiles/CustomText/CustomTextClient.cs">SetAsync</a>(id, language, page, Dictionary&lt;string, string&gt; { ... }) -> WithRawResponseTask&lt;Dictionary&lt;string, string&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Updates text customizations for a given self-service profile, language and Self-Service Enterprise Configuration flow page.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.SelfServiceProfiles.CustomText.SetAsync(
    "id",
    SelfServiceProfileCustomTextLanguageEnum.En,
    SelfServiceProfileCustomTextPageEnum.GetStarted,
    new Dictionary<string, string>() { { "key", "value" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the self-service profile.
    
</dd>
</dl>

<dl>
<dd>

**language:** `SelfServiceProfileCustomTextLanguageEnum` — The language of the custom text.
    
</dd>
</dl>

<dl>
<dd>

**page:** `SelfServiceProfileCustomTextPageEnum` — The page where the custom text is shown.
    
</dd>
</dl>

<dl>
<dd>

**request:** `Dictionary<string, string>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## SelfServiceProfiles SsoTicket
<details><summary><code>client.SelfServiceProfiles.SsoTicket.<a href="/src/Auth0.ManagementApi/SelfServiceProfiles/SsoTicket/SsoTicketClient.cs">CreateAsync</a>(id, CreateSelfServiceProfileSsoTicketRequestContent { ... }) -> WithRawResponseTask&lt;CreateSelfServiceProfileSsoTicketResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Creates an access ticket to initiate the Self-Service Enterprise Configuration flow using a self-service profile.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.SelfServiceProfiles.SsoTicket.CreateAsync(
    "id",
    new CreateSelfServiceProfileSsoTicketRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The id of the self-service profile to retrieve
    
</dd>
</dl>

<dl>
<dd>

**request:** `CreateSelfServiceProfileSsoTicketRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.SelfServiceProfiles.SsoTicket.<a href="/src/Auth0.ManagementApi/SelfServiceProfiles/SsoTicket/SsoTicketClient.cs">RevokeAsync</a>(profileId, id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Revokes a Self-Service Enterprise Configuration access ticket and invalidates associated sessions. The ticket will no longer be accepted to initiate a Self-Service Enterprise Configuration session. If any users have already started a session through this ticket, their session will be terminated. Clients should expect a `202 Accepted` response upon successful processing, indicating that the request has been acknowledged and that the revocation is underway but may not be fully completed at the time of response. If the specified ticket does not exist, a `202 Accepted` response is also returned, signaling that no further action is required.
Clients should treat these `202` responses as an acknowledgment that the request has been accepted and is in progress, even if the ticket was not found.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.SelfServiceProfiles.SsoTicket.RevokeAsync("profileId", "id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**profileId:** `string` — The id of the self-service profile
    
</dd>
</dl>

<dl>
<dd>

**id:** `string` — The id of the ticket to revoke
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Tenants Settings
<details><summary><code>client.Tenants.Settings.<a href="/src/Auth0.ManagementApi/Tenants/Settings/SettingsClient.cs">GetAsync</a>(GetTenantSettingsRequestParameters { ... }) -> WithRawResponseTask&lt;GetTenantSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve tenant settings. A list of fields to include or exclude may also be specified.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Tenants.Settings.GetAsync(
    new GetTenantSettingsRequestParameters { Fields = "fields", IncludeFields = true }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `GetTenantSettingsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Tenants.Settings.<a href="/src/Auth0.ManagementApi/Tenants/Settings/SettingsClient.cs">UpdateAsync</a>(UpdateTenantSettingsRequestContent { ... }) -> WithRawResponseTask&lt;UpdateTenantSettingsResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update settings for a tenant.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Tenants.Settings.UpdateAsync(new UpdateTenantSettingsRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `UpdateTenantSettingsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Users AuthenticationMethods
<details><summary><code>client.Users.AuthenticationMethods.<a href="/src/Auth0.ManagementApi/Users/AuthenticationMethods/AuthenticationMethodsClient.cs">ListAsync</a>(id, ListUserAuthenticationMethodsRequestParameters { ... }) -> Pager&lt;UserAuthenticationMethod&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve detailed list of authentication methods associated with a specified user.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.AuthenticationMethods.ListAsync(
    "id",
    new ListUserAuthenticationMethodsRequestParameters
    {
        Page = 1,
        PerPage = 1,
        IncludeTotals = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the user in question.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListUserAuthenticationMethodsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.AuthenticationMethods.<a href="/src/Auth0.ManagementApi/Users/AuthenticationMethods/AuthenticationMethodsClient.cs">CreateAsync</a>(id, CreateUserAuthenticationMethodRequestContent { ... }) -> WithRawResponseTask&lt;CreateUserAuthenticationMethodResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create an authentication method. Authentication methods created via this endpoint will be auto confirmed and should already have verification completed.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.AuthenticationMethods.CreateAsync(
    "id",
    new CreateUserAuthenticationMethodRequestContent
    {
        Type = CreatedUserAuthenticationMethodTypeEnum.Phone,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the user to whom the new authentication method will be assigned.
    
</dd>
</dl>

<dl>
<dd>

**request:** `CreateUserAuthenticationMethodRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.AuthenticationMethods.<a href="/src/Auth0.ManagementApi/Users/AuthenticationMethods/AuthenticationMethodsClient.cs">SetAsync</a>(id, IEnumerable&lt;SetUserAuthenticationMethods&gt; { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;SetUserAuthenticationMethodResponseContent&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Replace the specified user <a href="https://auth0.com/docs/secure/multi-factor-authentication/multi-factor-authentication-factors"> authentication methods</a> with supplied values.

    <b>Note</b>: Authentication methods supplied through this action do not iterate on existing methods. Instead, any methods passed will overwrite the user&#8217s existing settings.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.AuthenticationMethods.SetAsync(
    "id",
    new List<SetUserAuthenticationMethods>()
    {
        new SetUserAuthenticationMethods { Type = AuthenticationTypeEnum.Phone },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the user in question.
    
</dd>
</dl>

<dl>
<dd>

**request:** `IEnumerable<SetUserAuthenticationMethods>` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.AuthenticationMethods.<a href="/src/Auth0.ManagementApi/Users/AuthenticationMethods/AuthenticationMethodsClient.cs">DeleteAllAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove all authentication methods (i.e., enrolled MFA factors) from the specified user account. This action cannot be undone. 
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.AuthenticationMethods.DeleteAllAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the user in question.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.AuthenticationMethods.<a href="/src/Auth0.ManagementApi/Users/AuthenticationMethods/AuthenticationMethodsClient.cs">GetAsync</a>(id, authenticationMethodId) -> WithRawResponseTask&lt;GetUserAuthenticationMethodResponseContent&gt;</code></summary>
<dl>
<dd>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.AuthenticationMethods.GetAsync("id", "authentication_method_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the user in question.
    
</dd>
</dl>

<dl>
<dd>

**authenticationMethodId:** `string` — The ID of the authentication methods in question.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.AuthenticationMethods.<a href="/src/Auth0.ManagementApi/Users/AuthenticationMethods/AuthenticationMethodsClient.cs">DeleteAsync</a>(id, authenticationMethodId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove the authentication method with the given ID from the specified user. For more information, review <a href="https://auth0.com/docs/secure/multi-factor-authentication/manage-mfa-auth0-apis/manage-authentication-methods-with-management-api">Manage Authentication Methods with Management API</a>.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.AuthenticationMethods.DeleteAsync("id", "authentication_method_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the user in question.
    
</dd>
</dl>

<dl>
<dd>

**authenticationMethodId:** `string` — The ID of the authentication method to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.AuthenticationMethods.<a href="/src/Auth0.ManagementApi/Users/AuthenticationMethods/AuthenticationMethodsClient.cs">UpdateAsync</a>(id, authenticationMethodId, UpdateUserAuthenticationMethodRequestContent { ... }) -> WithRawResponseTask&lt;UpdateUserAuthenticationMethodResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Modify the authentication method with the given ID from the specified user. For more information, review <a href="https://auth0.com/docs/secure/multi-factor-authentication/manage-mfa-auth0-apis/manage-authentication-methods-with-management-api">Manage Authentication Methods with Management API</a>.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.AuthenticationMethods.UpdateAsync(
    "id",
    "authentication_method_id",
    new UpdateUserAuthenticationMethodRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — The ID of the user in question.
    
</dd>
</dl>

<dl>
<dd>

**authenticationMethodId:** `string` — The ID of the authentication method to update.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateUserAuthenticationMethodRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Users Authenticators
<details><summary><code>client.Users.Authenticators.<a href="/src/Auth0.ManagementApi/Users/Authenticators/AuthenticatorsClient.cs">DeleteAllAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove all authenticators registered to a given user ID, such as OTP, email, phone, and push-notification. This action cannot be undone. For more information, review [Manage Authentication Methods with Management API](https://auth0.com/docs/secure/multi-factor-authentication/manage-mfa-auth0-apis/manage-authentication-methods-with-management-api).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.Authenticators.DeleteAllAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user to delete.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Users ConnectedAccounts
<details><summary><code>client.Users.ConnectedAccounts.<a href="/src/Auth0.ManagementApi/Users/ConnectedAccounts/ConnectedAccountsClient.cs">ListAsync</a>(id, GetUserConnectedAccountsRequestParameters { ... }) -> Pager&lt;ConnectedAccount&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve all connected accounts associated with the user.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.ConnectedAccounts.ListAsync(
    "id",
    new GetUserConnectedAccountsRequestParameters { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user to list connected accounts for.
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetUserConnectedAccountsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Users EffectivePermissions
<details><summary><code>client.Users.EffectivePermissions.<a href="/src/Auth0.ManagementApi/Users/EffectivePermissions/EffectivePermissionsClient.cs">ListAsync</a>(id, ListUserEffectivePermissionsRequestParameters { ... }) -> Pager&lt;UserEffectivePermissionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Returns the list of effective permissions for a user, taking into account permissions granted directly to the user, as well as those inherited through roles and group memberships.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.EffectivePermissions.ListAsync(
    "id",
    new ListUserEffectivePermissionsRequestParameters
    {
        From = "from",
        Take = 1,
        ResourceServerIdentifier = "resource_server_identifier",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user to retrieve the permissions for.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListUserEffectivePermissionsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Users EffectiveRoles
<details><summary><code>client.Users.EffectiveRoles.<a href="/src/Auth0.ManagementApi/Users/EffectiveRoles/EffectiveRolesClient.cs">ListAsync</a>(id, ListUserEffectiveRolesRequestParameters { ... }) -> Pager&lt;UserEffectiveRole&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve detailed list of effective roles for a user, including roles assigned directly and through group memberships.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.EffectiveRoles.ListAsync(
    "id",
    new ListUserEffectiveRolesRequestParameters { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user to list effective roles for.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListUserEffectiveRolesRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Users Enrollments
<details><summary><code>client.Users.Enrollments.<a href="/src/Auth0.ManagementApi/Users/Enrollments/EnrollmentsClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;IEnumerable&lt;UsersEnrollment&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve the first [multi-factor authentication](https://auth0.com/docs/secure/multi-factor-authentication/multi-factor-authentication-factors) enrollment that a specific user has confirmed.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.Enrollments.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user to list enrollments for.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Users Groups
<details><summary><code>client.Users.Groups.<a href="/src/Auth0.ManagementApi/Users/Groups/GroupsClient.cs">GetAsync</a>(id, GetUserGroupsRequestParameters { ... }) -> Pager&lt;UserGroupsResponseSchema&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

List all groups to which this user belongs.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.Groups.GetAsync(
    "id",
    new GetUserGroupsRequestParameters
    {
        Fields = "fields",
        IncludeFields = true,
        IncludeTotals = true,
        From = "from",
        Take = 1,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user to list groups for.
    
</dd>
</dl>

<dl>
<dd>

**request:** `GetUserGroupsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Users Identities
<details><summary><code>client.Users.Identities.<a href="/src/Auth0.ManagementApi/Users/Identities/IdentitiesClient.cs">LinkAsync</a>(id, LinkUserIdentityRequestContent { ... }) -> WithRawResponseTask&lt;IEnumerable&lt;UserIdentity&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Link two user accounts together forming a primary and secondary relationship. On successful linking, the endpoint returns the new array of the primary account identities.

Note: There are two ways of invoking the endpoint:

- With the authenticated primary account's JWT in the Authorization header, which has the `update:current_user_identities` scope:

  ```http
  POST /api/v2/users/PRIMARY_ACCOUNT_USER_ID/identities
  Authorization: "Bearer PRIMARY_ACCOUNT_JWT"
  {
    "link_with": "SECONDARY_ACCOUNT_JWT"
  }
  ```

  In this case, only the `link_with` param is required in the body, which also contains the JWT obtained upon the secondary account's authentication.

- With a token generated by the API V2 containing the `update:users` scope:

  ```http
  POST /api/v2/users/PRIMARY_ACCOUNT_USER_ID/identities
  Authorization: "Bearer YOUR_API_V2_TOKEN"
  {
    "provider": "SECONDARY_ACCOUNT_PROVIDER",
    "connection_id": "SECONDARY_ACCOUNT_CONNECTION_ID(OPTIONAL)",
    "user_id": "SECONDARY_ACCOUNT_USER_ID"
  }
  ```

  In this case you need to send `provider` and `user_id` in the body. Optionally you can also send the `connection_id` param which is suitable for identifying a particular database connection for the 'auth0' provider.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.Identities.LinkAsync("id", new LinkUserIdentityRequestContent());
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the primary user account to link a second user account to.
    
</dd>
</dl>

<dl>
<dd>

**request:** `LinkUserIdentityRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.Identities.<a href="/src/Auth0.ManagementApi/Users/Identities/IdentitiesClient.cs">DeleteAsync</a>(id, provider, userId) -> WithRawResponseTask&lt;IEnumerable&lt;DeleteUserIdentityResponseContentItem&gt;&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Unlink a specific secondary account from a target user. This action requires the ID of both the target user and the secondary account. 

Unlinking the secondary account removes it from the identities array of the target user and creates a new standalone profile for the secondary account. To learn more, review [Unlink User Accounts](https://auth0.com/docs/manage-users/user-accounts/user-account-linking/unlink-user-accounts).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.Identities.DeleteAsync("id", UserIdentityProviderEnum.Ad, "user_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the primary user account.
    
</dd>
</dl>

<dl>
<dd>

**provider:** `UserIdentityProviderEnum` — Identity provider name of the secondary linked account (e.g. `google-oauth2`).
    
</dd>
</dl>

<dl>
<dd>

**userId:** `string` — ID of the secondary linked account (e.g. `123456789081523216417` part after the `|` in `google-oauth2|123456789081523216417`).
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Users Logs
<details><summary><code>client.Users.Logs.<a href="/src/Auth0.ManagementApi/Users/Logs/LogsClient.cs">ListAsync</a>(id, ListUserLogsRequestParameters { ... }) -> Pager&lt;Log&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve log events for a specific user.

Note: For more information on all possible event types, their respective acronyms and descriptions, see <a href="https://auth0.com/docs/logs/log-event-type-codes">Log Event Type Codes</a>.

For more information on the list of fields that can be used in `sort`, see <a href="https://auth0.com/docs/logs/log-search-query-syntax#searchable-fields">Searchable Fields</a>.

Auth0 <a href="https://auth0.com/docs/logs/retrieve-log-events-using-mgmt-api#limitations">limits the number of logs</a> you can return by search criteria to 100 logs per request. Furthermore, you may only paginate through up to 1,000 search results. If you exceed this threshold, please redefine your search.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.Logs.ListAsync(
    "id",
    new ListUserLogsRequestParameters
    {
        Page = 1,
        PerPage = 1,
        Sort = "sort",
        IncludeTotals = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user of the logs to retrieve
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListUserLogsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Users Multifactor
<details><summary><code>client.Users.Multifactor.<a href="/src/Auth0.ManagementApi/Users/Multifactor/MultifactorClient.cs">InvalidateRememberBrowserAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Invalidate all remembered browsers across all [authentication factors](https://auth0.com/docs/multifactor-authentication) for a user.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.Multifactor.InvalidateRememberBrowserAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user to invalidate all remembered browsers and authentication factors for.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.Multifactor.<a href="/src/Auth0.ManagementApi/Users/Multifactor/MultifactorClient.cs">DeleteProviderAsync</a>(id, provider) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove a [multifactor](https://auth0.com/docs/multifactor-authentication) authentication configuration from a user's account. This forces the user to manually reconfigure the multi-factor provider.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.Multifactor.DeleteProviderAsync("id", UserMultifactorProviderEnum.Duo);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user to remove a multifactor configuration from.
    
</dd>
</dl>

<dl>
<dd>

**provider:** `UserMultifactorProviderEnum` — The multi-factor provider. Supported values 'duo' or 'google-authenticator'
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Users Organizations
<details><summary><code>client.Users.Organizations.<a href="/src/Auth0.ManagementApi/Users/Organizations/OrganizationsClient.cs">ListAsync</a>(id, ListUserOrganizationsRequestParameters { ... }) -> Pager&lt;Organization&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve list of the specified user's current Organization memberships. User must be specified by user ID. For more information, review [Auth0 Organizations](https://auth0.com/docs/manage-users/organizations).

This endpoint supports two types of pagination:

- Offset pagination
- Checkpoint pagination

Checkpoint pagination must be used if you need to retrieve more than 1000 organizations.

**Checkpoint Pagination**

To search by checkpoint, use the following parameters:

- `from`: Optional id from which to start selection.
- `take`: The total number of entries to retrieve when using the `from` parameter. Defaults to 50.

**Note**: The first time you call this endpoint using checkpoint pagination, omit the `from` parameter. If there are more results, a `next` value is included in the response. You can use this for subsequent API calls. When `next` is no longer included in the response, no pages are remaining.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.Organizations.ListAsync(
    "id",
    new ListUserOrganizationsRequestParameters
    {
        Page = 1,
        PerPage = 1,
        IncludeTotals = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user to retrieve the organizations for.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListUserOrganizationsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Users Permissions
<details><summary><code>client.Users.Permissions.<a href="/src/Auth0.ManagementApi/Users/Permissions/PermissionsClient.cs">ListAsync</a>(id, ListUserPermissionsRequestParameters { ... }) -> Pager&lt;UserPermissionSchema&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve all permissions associated with the user.

**Note**: Returns only permissions from direct assignments and directly assigned roles. For permissions a user has via group-based role assignments, use `GET /api/v2/users/{id}/effective-permissions`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.Permissions.ListAsync(
    "id",
    new ListUserPermissionsRequestParameters
    {
        PerPage = 1,
        Page = 1,
        IncludeTotals = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user to retrieve the permissions for.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListUserPermissionsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.Permissions.<a href="/src/Auth0.ManagementApi/Users/Permissions/PermissionsClient.cs">CreateAsync</a>(id, CreateUserPermissionsRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Assign permissions to a user.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.Permissions.CreateAsync(
    "id",
    new CreateUserPermissionsRequestContent
    {
        Permissions = new List<PermissionRequestPayload>()
        {
            new PermissionRequestPayload
            {
                ResourceServerIdentifier = "resource_server_identifier",
                PermissionName = "permission_name",
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user to assign permissions to.
    
</dd>
</dl>

<dl>
<dd>

**request:** `CreateUserPermissionsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.Permissions.<a href="/src/Auth0.ManagementApi/Users/Permissions/PermissionsClient.cs">DeleteAsync</a>(id, DeleteUserPermissionsRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove permissions from a user.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.Permissions.DeleteAsync(
    "id",
    new DeleteUserPermissionsRequestContent
    {
        Permissions = new List<PermissionRequestPayload>()
        {
            new PermissionRequestPayload
            {
                ResourceServerIdentifier = "resource_server_identifier",
                PermissionName = "permission_name",
            },
        },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user to remove permissions from.
    
</dd>
</dl>

<dl>
<dd>

**request:** `DeleteUserPermissionsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Users RiskAssessments
<details><summary><code>client.Users.RiskAssessments.<a href="/src/Auth0.ManagementApi/Users/RiskAssessments/RiskAssessmentsClient.cs">ClearAsync</a>(id, ClearAssessorsRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Clear risk assessment assessors for a specific user
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.RiskAssessments.ClearAsync(
    "id",
    new ClearAssessorsRequestContent
    {
        Connection = "connection",
        Assessors = new List<AssessorsTypeEnum>() { AssessorsTypeEnum.NewDevice },
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user to clear assessors for.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ClearAssessorsRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Users Roles
<details><summary><code>client.Users.Roles.<a href="/src/Auth0.ManagementApi/Users/Roles/RolesClient.cs">ListAsync</a>(id, ListUserRolesRequestParameters { ... }) -> Pager&lt;Role&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve detailed list of all user roles currently assigned to a user.

**Note**: This action retrieves all roles assigned to a user in the context of your whole tenant. To retrieve Organization-specific roles, use the following endpoint: [Get user roles assigned to an Organization member](https://auth0.com/docs/api/management/v2/organizations/get-organization-member-roles).

**Note**: Returns only direct role assignments. To also include group-based role assignments, use `GET /api/v2/users/{id}/effective-roles`.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.Roles.ListAsync(
    "id",
    new ListUserRolesRequestParameters
    {
        PerPage = 1,
        Page = 1,
        IncludeTotals = true,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user to list roles for.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListUserRolesRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.Roles.<a href="/src/Auth0.ManagementApi/Users/Roles/RolesClient.cs">AssignAsync</a>(id, AssignUserRolesRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Assign one or more existing user roles to a user. For more information, review [Role-Based Access Control](https://auth0.com/docs/manage-users/access-control/rbac).

**Note**: New roles cannot be created through this action. Additionally, this action is used to assign roles to a user in the context of your whole tenant. To assign roles in the context of a specific Organization, use the following endpoint: [Assign user roles to an Organization member](https://auth0.com/docs/api/management/v2/organizations/post-organization-member-roles).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.Roles.AssignAsync(
    "id",
    new AssignUserRolesRequestContent { Roles = new List<string>() { "roles" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user to associate roles with.
    
</dd>
</dl>

<dl>
<dd>

**request:** `AssignUserRolesRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.Roles.<a href="/src/Auth0.ManagementApi/Users/Roles/RolesClient.cs">DeleteAsync</a>(id, DeleteUserRolesRequestContent { ... }) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Remove one or more specified user roles assigned to a user.

**Note**: This action removes a role from a user in the context of your whole tenant. If you want to unassign a role from a user in the context of a specific Organization, use the following endpoint: [Delete user roles from an Organization member](https://auth0.com/docs/api/management/v2/organizations/delete-organization-member-roles).
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.Roles.DeleteAsync(
    "id",
    new DeleteUserRolesRequestContent { Roles = new List<string>() { "roles" } }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user to remove roles from.
    
</dd>
</dl>

<dl>
<dd>

**request:** `DeleteUserRolesRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Users RefreshToken
<details><summary><code>client.Users.RefreshToken.<a href="/src/Auth0.ManagementApi/Users/RefreshToken/RefreshTokenClient.cs">ListAsync</a>(userId, ListRefreshTokensRequestParameters { ... }) -> Pager&lt;RefreshTokenResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details for a user's refresh tokens.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.RefreshToken.ListAsync(
    "user_id",
    new ListRefreshTokensRequestParameters
    {
        IncludeTotals = true,
        From = "from",
        Take = 1,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**userId:** `string` — ID of the user to get refresh tokens for
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListRefreshTokensRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.RefreshToken.<a href="/src/Auth0.ManagementApi/Users/RefreshToken/RefreshTokenClient.cs">DeleteAsync</a>(userId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete all refresh tokens for a user.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.RefreshToken.DeleteAsync("user_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**userId:** `string` — ID of the user to get remove refresh tokens for
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Users Sessions
<details><summary><code>client.Users.Sessions.<a href="/src/Auth0.ManagementApi/Users/Sessions/SessionsClient.cs">ListAsync</a>(userId, ListUserSessionsRequestParameters { ... }) -> Pager&lt;SessionResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Retrieve details for a user's sessions.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.Sessions.ListAsync(
    "user_id",
    new ListUserSessionsRequestParameters
    {
        IncludeTotals = true,
        From = "from",
        Take = 1,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**userId:** `string` — ID of the user to get sessions for
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListUserSessionsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.Users.Sessions.<a href="/src/Auth0.ManagementApi/Users/Sessions/SessionsClient.cs">DeleteAsync</a>(userId) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete all sessions for a user.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.Sessions.DeleteAsync("user_id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**userId:** `string` — ID of the user to get sessions for
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Users EffectivePermissions Sources Roles
<details><summary><code>client.Users.EffectivePermissions.Sources.Roles.<a href="/src/Auth0.ManagementApi/Users/EffectivePermissions/Sources/Roles/RolesClient.cs">ListAsync</a>(id, ListUserEffectivePermissionRoleSourceRequestParameters { ... }) -> Pager&lt;UserEffectivePermissionRoleSourceResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists the roles which grant the user a given permission, including roles assigned directly to the user and those inherited through group memberships.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.EffectivePermissions.Sources.Roles.ListAsync(
    "id",
    new ListUserEffectivePermissionRoleSourceRequestParameters
    {
        From = "from",
        Take = 1,
        ResourceServerIdentifier = "resource_server_identifier",
        PermissionName = "permission_name",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user to retrieve the permissions for.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListUserEffectivePermissionRoleSourceRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## Users EffectiveRoles Sources Groups
<details><summary><code>client.Users.EffectiveRoles.Sources.Groups.<a href="/src/Auth0.ManagementApi/Users/EffectiveRoles/Sources/Groups/GroupsClient.cs">ListAsync</a>(id, ListUserRoleSourceGroupsRequestParameters { ... }) -> Pager&lt;Group&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Lists the groups that grant a user a specific role.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.Users.EffectiveRoles.Sources.Groups.ListAsync(
    "id",
    new ListUserRoleSourceGroupsRequestParameters
    {
        RoleId = "role_id",
        From = "from",
        Take = 1,
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the user to list role source groups for.
    
</dd>
</dl>

<dl>
<dd>

**request:** `ListUserRoleSourceGroupsRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

## VerifiableCredentials Verification Templates
<details><summary><code>client.VerifiableCredentials.Verification.Templates.<a href="/src/Auth0.ManagementApi/VerifiableCredentials/Verification/Templates/TemplatesClient.cs">ListAsync</a>(ListVerifiableCredentialTemplatesRequestParameters { ... }) -> Pager&lt;VerifiableCredentialTemplateResponse&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

List verifiable credential templates.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.VerifiableCredentials.Verification.Templates.ListAsync(
    new ListVerifiableCredentialTemplatesRequestParameters { From = "from", Take = 1 }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `ListVerifiableCredentialTemplatesRequestParameters` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.VerifiableCredentials.Verification.Templates.<a href="/src/Auth0.ManagementApi/VerifiableCredentials/Verification/Templates/TemplatesClient.cs">CreateAsync</a>(CreateVerifiableCredentialTemplateRequestContent { ... }) -> WithRawResponseTask&lt;CreateVerifiableCredentialTemplateResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Create a verifiable credential template.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.VerifiableCredentials.Verification.Templates.CreateAsync(
    new CreateVerifiableCredentialTemplateRequestContent
    {
        Name = "name",
        Type = "type",
        Dialect = "dialect",
        Presentation = new MdlPresentationRequest
        {
            OrgIso1801351MDl = new MdlPresentationRequestProperties
            {
                OrgIso1801351 = new MdlPresentationProperties(),
            },
        },
        WellKnownTrustedIssuers = "well_known_trusted_issuers",
    }
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**request:** `CreateVerifiableCredentialTemplateRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.VerifiableCredentials.Verification.Templates.<a href="/src/Auth0.ManagementApi/VerifiableCredentials/Verification/Templates/TemplatesClient.cs">GetAsync</a>(id) -> WithRawResponseTask&lt;GetVerifiableCredentialTemplateResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Get a verifiable credential template.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.VerifiableCredentials.Verification.Templates.GetAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the template to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.VerifiableCredentials.Verification.Templates.<a href="/src/Auth0.ManagementApi/VerifiableCredentials/Verification/Templates/TemplatesClient.cs">DeleteAsync</a>(id) -> WithRawResponseTask</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Delete a verifiable credential template.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.VerifiableCredentials.Verification.Templates.DeleteAsync("id");
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the template to retrieve.
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

<details><summary><code>client.VerifiableCredentials.Verification.Templates.<a href="/src/Auth0.ManagementApi/VerifiableCredentials/Verification/Templates/TemplatesClient.cs">UpdateAsync</a>(id, UpdateVerifiableCredentialTemplateRequestContent { ... }) -> WithRawResponseTask&lt;UpdateVerifiableCredentialTemplateResponseContent&gt;</code></summary>
<dl>
<dd>

#### 📝 Description

<dl>
<dd>

<dl>
<dd>

Update a verifiable credential template.
</dd>
</dl>
</dd>
</dl>

#### 🔌 Usage

<dl>
<dd>

<dl>
<dd>

```csharp
await client.VerifiableCredentials.Verification.Templates.UpdateAsync(
    "id",
    new UpdateVerifiableCredentialTemplateRequestContent()
);
```
</dd>
</dl>
</dd>
</dl>

#### ⚙️ Parameters

<dl>
<dd>

<dl>
<dd>

**id:** `string` — ID of the template to retrieve.
    
</dd>
</dl>

<dl>
<dd>

**request:** `UpdateVerifiableCredentialTemplateRequestContent` 
    
</dd>
</dl>
</dd>
</dl>


</dd>
</dl>
</details>

