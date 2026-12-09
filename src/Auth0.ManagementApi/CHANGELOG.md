# Change Log

## [mgmt-10.8.0](https://github.com/auth0/auth0.net/tree/mgmt-10.8.0) (2026-12-09)
[Full Changelog](https://github.com/auth0/auth0.net/compare/mgmt-10.7.0...mgmt-10.8.0)

**⚠️ BREAKING CHANGES**

_Phone template reset now takes a typed request - [\#1165](https://github.com/auth0/auth0.net/pull/1165) ([fern-api[bot]](https://github.com/apps/fern-api))_
- Resetting a phone template now takes a `ResetPhoneTemplateRequestContent` instead of an untyped `object`. Code that passes a dictionary or anonymous object will fail to compile and should pass `new ResetPhoneTemplateRequestContent()` instead.

_Organization client grant association response ID renamed - [\#1165](https://github.com/auth0/auth0.net/pull/1165) ([fern-api[bot]](https://github.com/apps/fern-api))_
- The response returned when associating a client grant with an organization now exposes the grant ID as `GrantId` instead of `Id`. Code that reads `Id` will fail to compile and must use `GrantId`.

_New required fields on organization client grants and phone templates - [\#1165](https://github.com/auth0/auth0.net/pull/1165) ([fern-api[bot]](https://github.com/apps/fern-api))_
- Organization client grants now always include a subject type, and phone templates now always include their created and updated timestamps. Reading them is unaffected, but code that builds these response objects itself (for example, in tests) must now supply the new values.

_Branding theme display name is now optional - [\#1165](https://github.com/auth0/auth0.net/pull/1165) ([fern-api[bot]](https://github.com/apps/fern-api))_
- The display name on branding theme responses is now optional. Code that assumes the value is always set should handle it being absent.

**Added**
- **Metric Streams:** Create, list, retrieve, update, and delete metric streams that export tenant metrics to Amazon CloudWatch, Datadog, or an OpenTelemetry (OTLP) endpoint [\#1165](https://github.com/auth0/auth0.net/pull/1165) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Organization Templates:** Create, list, retrieve, and update organization templates that define default settings, such as allowed connection strategies, connection and user attribute profiles, and creator admin roles, for organizations. List the organizations assigned to a template, and assign, retrieve, or remove the template for an individual organization. Includes the related OAuth scopes [\#1165](https://github.com/auth0/auth0.net/pull/1165) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Workload Identity Issuers:** Create, list, retrieve, update, and delete workload identity issuers for the tenant. Applications can use the new workload federation authentication method to trust an issuer, and clients can be listed by their associated issuer. Includes the related OAuth scopes [\#1165](https://github.com/auth0/auth0.net/pull/1165) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Role and organization client event streams:** Event streams can now subscribe to role created, updated, and deleted events, user role assigned and removed events, and organization client added, updated, and removed events. Organization event payloads also report whether app entitlement is active [\#1165](https://github.com/auth0/auth0.net/pull/1165) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Connection profile domain aliases:** Connection profiles can configure domain aliases settings, including whether domain verification is required, for the connections created from them [\#1165](https://github.com/auth0/auth0.net/pull/1165) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Additional updates:** Organization client grants report their subject type and whether all scopes are allowed, phone templates report when they were created and last updated, role lists report whether the total count is capped, Universal Portals support a My Organization SSO provider management page component, and some agent, CAPTCHA, phone provider protection, and phone template operations now throw typed errors for additional status codes [\#1165](https://github.com/auth0/auth0.net/pull/1165) ([fern-api[bot]](https://github.com/apps/fern-api))

**Deprecated**
- The tenant `allow_legacy_delegation_grant_types` flag is deprecated. It only lets first-party applications add the legacy delegation grant types and does not enable the `/delegation` endpoint [\#1165](https://github.com/auth0/auth0.net/pull/1165) ([fern-api[bot]](https://github.com/apps/fern-api))

**Security**
- Bump `System.Text.Json` to `9.0.23` [\#1156](https://github.com/auth0/auth0.net/pull/1156) ([kailash-b](https://github.com/kailash-b))
- Bump `System.Net.ServerSentEvents` to `9.0.23` [\#1155](https://github.com/auth0/auth0.net/pull/1155) ([kailash-b](https://github.com/kailash-b))
- Bump `Microsoft.Bcl.AsyncInterfaces` to `9.0.23` [\#1154](https://github.com/auth0/auth0.net/pull/1154) ([kailash-b](https://github.com/kailash-b))

## [mgmt-10.7.0](https://github.com/auth0/auth0.net/tree/mgmt-10.7.0) (2026-11-23)
[Full Changelog](https://github.com/auth0/auth0.net/compare/mgmt-10.6.0...mgmt-10.7.0)

**⚠️ BREAKING CHANGES**

_Tenant `genai_trial` flag removed - [\#1145](https://github.com/auth0/auth0.net/pull/1145) ([fern-api[bot]](https://github.com/apps/fern-api))_
- The `GenaiTrial` property has been removed from the tenant settings flags. Code that references it will fail to compile and must be removed.

**Added**
- **OIN listing URL:** Applications can set the URL of their Okta Integration Network (OIN) catalog listing in their Express Configuration [\#1145](https://github.com/auth0/auth0.net/pull/1145) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Universal Logout in Self-Service Enterprise Configuration:** Self-service SSO tickets can let the end user set up Universal Logout [\#1145](https://github.com/auth0/auth0.net/pull/1145) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Connection encryption keys:** Connection keys can be provisioned and rotated as encryption keys for encrypted ID tokens (OIDC and Okta connections only), in addition to signing keys (the default) [\#1145](https://github.com/auth0/auth0.net/pull/1145) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Google account linking:** Applications can enable or clear Google streamlined account linking, and connections accept a client ID and additional Google client IDs allowed as the ID token audience [\#1145](https://github.com/auth0/auth0.net/pull/1145) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Model Context Protocol resource servers:** A new resource server type for Model Context Protocol servers [\#1145](https://github.com/auth0/auth0.net/pull/1145) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Additional updates:** Password dictionaries can match blocked words exactly or as a substring, client credential responses can report the ES256 and PS384 algorithms, and log streams can filter on Agent Gateway authentication and operation events [\#1145](https://github.com/auth0/auth0.net/pull/1145) ([fern-api[bot]](https://github.com/apps/fern-api))

**Changed**
- Credentials are now optional when creating an email provider [\#1145](https://github.com/auth0/auth0.net/pull/1145) ([fern-api[bot]](https://github.com/apps/fern-api))

## [mgmt-10.6.0](https://github.com/auth0/auth0.net/tree/mgmt-10.6.0) (2026-11-12)
[Full Changelog](https://github.com/auth0/auth0.net/compare/mgmt-10.5.0...mgmt-10.6.0)

**⚠️ BREAKING CHANGES**

_CAPTCHA attack protection policies removed - [\#1132](https://github.com/auth0/auth0.net/pull/1132) ([fern-api[bot]](https://github.com/apps/fern-api))_
- The CAPTCHA policy management operations introduced in mgmt-10.5.0 have been removed, along with their related models. Existing code that calls them will fail to compile and must be removed.

_Experiment allocation strategy is now required - [\#1132](https://github.com/auth0/auth0.net/pull/1132) ([fern-api[bot]](https://github.com/apps/fern-api))_
- Creating an experiment now requires an allocation strategy. Code that creates experiments without setting one will fail to compile.

**Added**
- **Universal Portals:** Create, list, retrieve, update, and delete portals, including their pages, sidebar navigation, page components, and custom code [\#1134](https://github.com/auth0/auth0.net/pull/1134) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Agent association on clients:** Applications can now be linked to an agent on create and update (or unlinked on update), and clients can be listed by their associated agent [\#1134](https://github.com/auth0/auth0.net/pull/1134) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Consent signing keys for users:** List, retrieve, and delete the consent signing keys registered for a user [\#1132](https://github.com/auth0/auth0.net/pull/1132) [\#1134](https://github.com/auth0/auth0.net/pull/1134) ([fern-api[bot]](https://github.com/apps/fern-api))
- **OIDC support on clients and client profiles:** Applications now return their OIDC support configuration, which controls whether they can receive ID tokens, use the UserInfo endpoint, and which user profile scopes they may request. Client profiles can also define default OIDC support for the clients they apply to [\#1132](https://github.com/auth0/auth0.net/pull/1132) [\#1134](https://github.com/auth0/auth0.net/pull/1134) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Universal Commerce Protocol resource servers:** Resource servers can now be created with the Universal Commerce Protocol server type [\#1132](https://github.com/auth0/auth0.net/pull/1132) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Agent subject claims on resource servers:** Resource servers can now configure how agent subject claims are included in issued tokens [\#1134](https://github.com/auth0/auth0.net/pull/1134) ([fern-api[bot]](https://github.com/apps/fern-api))
- **SAML connection enhancements:** SAML connections now accept client credentials and token endpoint authentication settings, and support provisioning and rotating connection keys [\#1132](https://github.com/auth0/auth0.net/pull/1132) [\#1134](https://github.com/auth0/auth0.net/pull/1134) ([fern-api[bot]](https://github.com/apps/fern-api))
- **One-time password settings on connections:** Database connections can configure OTP length and expiry separately for the email and phone channels [\#1132](https://github.com/auth0/auth0.net/pull/1132) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Passkey enhancements:** Passkey is now available as a Guardian MFA factor, and passkey authentication on connections supports a signup behavior setting [\#1132](https://github.com/auth0/auth0.net/pull/1132) [\#1134](https://github.com/auth0/auth0.net/pull/1134) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Event stream transaction context:** Event stream payloads can now include details of the authentication transaction that triggered the event, such as the requested scopes, protocol, and locale [\#1132](https://github.com/auth0/auth0.net/pull/1132) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Additional updates:** Experiment Center segments can be filtered by status, experiments report whether they are ready to activate, feature flag variation overrides can be cleared on update, and a new pending-consent prompt screen group is available [\#1132](https://github.com/auth0/auth0.net/pull/1132) [\#1134](https://github.com/auth0/auth0.net/pull/1134) ([fern-api[bot]](https://github.com/apps/fern-api))

**Deprecated**
- The tenant `dashboard_insights_view` flag no longer has any effect and is retained only for backward compatibility [\#1132](https://github.com/auth0/auth0.net/pull/1132) ([fern-api[bot]](https://github.com/apps/fern-api))

## [mgmt-10.5.0](https://github.com/auth0/auth0.net/tree/mgmt-10.5.0) (2026-10-14)
[Full Changelog](https://github.com/auth0/auth0.net/compare/mgmt-10.4.0...mgmt-10.5.0)

**⚠️ BREAKING CHANGES**

_Experiment Center status transitions moved into update - [\#1125](https://github.com/auth0/auth0.net/pull/1125) ([fern-api[bot]](https://github.com/apps/fern-api))_
- The dedicated status-transition operations for experiments and feature flags have been removed. To activate, pause, complete, or archive an experiment or feature flag, set the target status on the regular update call instead. Existing code that calls the removed operations will fail to compile.

_Organization search results no longer include metadata - [\#1125](https://github.com/auth0/auth0.net/pull/1125) ([fern-api[bot]](https://github.com/apps/fern-api))_
- Organization search responses no longer return organization metadata. Fetch the organization directly if you need its metadata.

_Connection display name is now always present - [\#1125](https://github.com/auth0/auth0.net/pull/1125) ([fern-api[bot]](https://github.com/apps/fern-api))_
- Connection responses now always include a display name, so the field is no longer optional. Reading it is unaffected, but code that builds connection response objects itself (for example, in tests) must now supply a display name.

_Event stream ID is now optional on event payloads - [\#1125](https://github.com/auth0/auth0.net/pull/1125) ([fern-api[bot]](https://github.com/apps/fern-api))_
- The event stream ID on event stream payloads is now optional. It is only present when an event is delivered through an event stream, not when events are retrieved via the Events API. Code that assumes the value is always set should handle it being absent.

**Added**
- **Client Profiles:** Manage client profiles that apply a consistent configuration, such as refresh token, organization, and proof-of-possession settings, to dynamically registered Client ID Metadata Document (CIMD) clients. Includes the related OAuth scopes [\#1125](https://github.com/auth0/auth0.net/pull/1125) ([fern-api[bot]](https://github.com/apps/fern-api))
- **CAPTCHA attack protection policies:** Create and manage prioritized CAPTCHA policies that choose a provider and match on criteria such as country [\#1125](https://github.com/auth0/auth0.net/pull/1125) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Client and client grant search:** Search applications and client grants using SCIM or Lucene filter syntax, with fast, eventually consistent, paginated results [\#1125](https://github.com/auth0/auth0.net/pull/1125) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Dynamic CIMD and DPoP tenant settings:** Tenants can now enable dynamic client registration from a client ID metadata URL and strict DPoP refresh token binding (RFC 9449) [\#1125](https://github.com/auth0/auth0.net/pull/1125) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Client enhancements:** Applications support network binding for anonymous session transfer, expose the availability of their external metadata, and accept OIDC support settings on update [\#1125](https://github.com/auth0/auth0.net/pull/1125) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Brute-force protection form submission mode:** Brute-force protection settings now include a form submission mode [\#1125](https://github.com/auth0/auth0.net/pull/1125) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Google Workspace provisioning on connection profiles:** Connection profiles can now configure Google Workspace user sync [\#1125](https://github.com/auth0/auth0.net/pull/1125) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Experiment Center segment lifecycle:** Segments now report a status and can be archived through update [\#1125](https://github.com/auth0/auth0.net/pull/1125) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Additional updates:** Organization-connection events now include the member access level, a new Directory Sync connection feature is available, and listing roles can now return Auth0-managed system roles [\#1125](https://github.com/auth0/auth0.net/pull/1125) ([fern-api[bot]](https://github.com/apps/fern-api))

**Fixed**
- mgmt: Restore MIT license metadata on Auth0.ManagementApi NuGet package [\#1122](https://github.com/auth0/auth0.net/pull/1122) ([Hashim1999164](https://github.com/Hashim1999164) / [kailash-b](https://github.com/kailash-b))

## [mgmt-10.4.0](https://github.com/auth0/auth0.net/tree/mgmt-10.4.0) (2026-09-30)
[Full Changelog](https://github.com/auth0/auth0.net/compare/mgmt-10.3.0...mgmt-10.4.0)

**⚠️ BREAKING CHANGES**

_`Organizations.OrganizationTemplate` sub-client removed - [\#1117](https://github.com/auth0/auth0.net/pull/1117) ([fern-api[bot]](https://github.com/apps/fern-api))_
- The per-organization `client.Organizations.OrganizationTemplate` sub-client (added in mgmt-10.1.0) has been removed, along with its `OrganizationTemplate` model and `OrganizationTemplateAllowedStrategyEnum`. The `OauthScope.ReadOrganizationTemplates` scope (`read:organization_templates`) has been removed as well. Any code that references `client.Organizations.OrganizationTemplate` or that scope constant will fail to compile and must be removed.

**Added**
- **Experiment Center (Early Access):** Introduces a full experimentation surface under `client.Experimentation` for running A/B tests across authentication flows. `client.Experimentation.Experiments` now supports the complete lifecycle - `ListAsync` (checkpoint-paginated, filterable by status, authentication flow, and feature flag), `CreateAsync`, `GetAsync`, `UpdateAsync`, `DeleteAsync`, `UpdateStatusAsync` (transitioning through `draft → active → paused → completed`, with full readiness validation on activation), and `ValidateAsync` (a read-only readiness check returning `is_valid` and an `errors` list). Experiments support `percentage` and `segment` allocation strategies with per-variation weights, control/fallback flags, and priority ordering; gradual rollout via configurable exposure `levels` advanced one step at a time through `AdvanceRampAsync`; copy-on-activate feature-flag, variation, and segment snapshots captured on first activation; and an `editable_fields` list indicating which fields remain mutable for the experiment's current status [\#1117](https://github.com/auth0/auth0.net/pull/1117) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Experiment Center feature flags and segments:** Two new sub-clients complete the experimentation entity model. `client.Experimentation.FeatureFlags` exposes `ListAsync`, `CreateAsync`, `GetAsync`, `UpdateAsync`, `DeleteAsync`, and `UpdateStatusAsync`, with a nested `client.Experimentation.FeatureFlags.Variations` sub-client (`ListAsync`, `CreateAsync`, `GetAsync`, `UpdateAsync`, `DeleteAsync`) for managing a flag's variations. `client.Experimentation.Segments` (`ListAsync`, `CreateAsync`, `GetAsync`, `UpdateAsync`, `DeleteAsync`) manages targeting segments with a rich match model - match/not-match conditions built from contains, starts-with, ends-with, and exists expressions [\#1117](https://github.com/auth0/auth0.net/pull/1117) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Experimentation OAuth scopes:** Three new scopes are available for authorizing experimentation operations - `OauthScope.CreateExperimentation` (`create:experimentation`), `OauthScope.ReadExperimentation` (`read:experimentation`), and `OauthScope.DeleteExperimentation` (`delete:experimentation`) [\#1117](https://github.com/auth0/auth0.net/pull/1117) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Consent non-repudiation on resource servers:** Resource servers now support a `RequireConsentNonRepudiation` boolean on create, update, and read (including list and search responses). When enabled, the authorization server rejects consent decisions that are not digitally signed, so an approver cannot later deny a consent they granted. Defaults to `false`; a configured value is still returned even after the related entitlement is disabled [\#1117](https://github.com/auth0/auth0.net/pull/1117) ([fern-api[bot]](https://github.com/apps/fern-api))
- **OIDC support configuration on clients:** Application client creation now accepts an `OidcSupport` block (`ClientOidcSupportPost`) that declares whether OIDC support is allowed and, when it is, either allows all scopes or restricts access to an explicit `AllowedScopes` list [\#1117](https://github.com/auth0/auth0.net/pull/1117) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Certificate thumbprints on SAML-family connections:** SAML, AD, ADFS, Azure AD, PingFederate, and common SAML connection options now accept `Thumbprints` and `ThumbprintsSha384` lists for pinning signing certificates by thumbprint [\#1117](https://github.com/auth0/auth0.net/pull/1117) ([fern-api[bot]](https://github.com/apps/fern-api))
- **My-account async-approval notification channel:** A new `my-account` value is available on the async-approval notifications channel enum [\#1117](https://github.com/auth0/auth0.net/pull/1117) ([fern-api[bot]](https://github.com/apps/fern-api))

## [mgmt-10.3.0](https://github.com/auth0/auth0.net/tree/mgmt-10.3.0) (2026-09-16)
[Full Changelog](https://github.com/auth0/auth0.net/compare/mgmt-10.2.0...mgmt-10.3.0)

**Added**
- **My Organization member management controls (EA):** Two new optional safety controls are available on the `my_organization_configuration` block of application clients. Setting `EnforcePermissionCeiling = true` ensures that organization admins can only assign permissions to members that they themselves already hold - preventing privilege escalation within the organization. Setting `EnforceSelfAssignmentRestriction = true` prevents admins from assigning permissions to themselves. Both settings default to `false` and are available when creating, updating, or reading a client [\#1110](https://github.com/auth0/auth0.net/pull/1110) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Organization connection member access level:** Organization connections now expose an `OrganizationMemberAccessLevel` field that specifies the level of access members gain through that connection when joining an organization. The supported values are `none`, `readonly`, `limited`, and `full`. The field is available on connection create, update, and read operations [\#1110](https://github.com/auth0/auth0.net/pull/1110) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Access token custom claims mapping on resource servers and tenant settings:** Resource servers and tenant settings now accept an `AccessToken.ClaimsMapping.CustomClaims` list of mapping rules. Each rule pairs a `Name` - the claim name to emit in the access token - with an `Expression`, a dot-path into the anonymous-session context (e.g. `anonymous_session.metadata.country`). This lets you declaratively map values from an anonymous session into named claims on the issued access token without writing an Action [\#1110](https://github.com/auth0/auth0.net/pull/1110) ([fern-api[bot]](https://github.com/apps/fern-api))

## [mgmt-10.2.0](https://github.com/auth0/auth0.net/tree/mgmt-10.2.0) (2026-09-11)
[Full Changelog](https://github.com/auth0/auth0.net/compare/mgmt-10.1.0...mgmt-10.2.0)

**⚠️ BREAKING CHANGES**

_`OrganizationTemplates` sub-client removed - [\#1108](https://github.com/auth0/auth0.net/pull/1108) ([fern-api[bot]](https://github.com/apps/fern-api))_
- The top-level `client.OrganizationTemplates` sub-client introduced in mgmt-10.1.0 has been removed along with its associated request and parameter types (`CreateOrganizationTemplateRequestContent`, `UpdateOrganizationTemplateRequestContent`, `ListOrganizationTemplatesRequestParameters`, `ListTemplateOrganizationsRequestParameters`). Any code that references `client.OrganizationTemplates` will fail to compile and must be removed.

**Added**
- **Guardian tenant-level MFA settings:** `client.Guardian` now exposes `GetAsync()` and `SetAsync()` to read and write tenant-level MFA settings - whether the "Remember Me" checkbox is shown on the Universal Login MFA prompt and its default checked state, plus the inactivity and overall session timeouts that control how long an MFA session remains valid [\#1108](https://github.com/auth0/auth0.net/pull/1108) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Guardian email and phone factor settings:** Two new sub-clients, `client.Guardian.Factors.Email` and `client.Guardian.Factors.Phone`, each expose `GetAsync()` and `SetAsync()` to configure factor-specific settings such as OTP length and expiry for the email and phone MFA factors [\#1108](https://github.com/auth0/auth0.net/pull/1108) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Anonymous sessions on application clients:** Application clients now support an `AnonymousSessions` property on create, update, and read operations. Setting `Active = true` permits the client to initiate anonymous sessions [\#1108](https://github.com/auth0/auth0.net/pull/1108) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Anonymous session tenant settings:** Tenant settings now expose a `Sessions.Anonymous` block (`TenantSettingsSessionsAnonymous`) for configuring anonymous sessions at the tenant level - the session lifetime in minutes (defaulting to 30 days, up to 1 year) and whether the `auth0_anon` cookie is issued [\#1108](https://github.com/auth0/auth0.net/pull/1108) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Anonymous user access policy on resource servers:** Resource server subject-type authorization now includes a `ResourceServerSubjectTypeAuthorizationAnonymousUser` block, with a `Policy` field that controls whether anonymous users may obtain access tokens for the API - either `deny_all` or `require_client_grant` [\#1108](https://github.com/auth0/auth0.net/pull/1108) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Organization search API:** `client.Organizations.SearchAsync(SearchOrganizationsRequestParameters)` enables Lucene and SCIM-syntax queries over organizations, returning cursor-paginated results (`Pager<SearchOrganization>`). Requests support a free-text query (`Q`), parser selection (`SearchParserEnum.Lucene` / `Scim`), sort by `OrganizationSortFieldEnum`, and checkpoint pagination via `From` / `Take` [\#1108](https://github.com/auth0/auth0.net/pull/1108) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Resource server search API:** `client.ResourceServers.SearchAsync(SearchResourceServersRequestParameters)` adds the same query-and-pagination capability for APIs/resource servers, returning `Pager<ResourceServerSearchResponse>` and supporting Lucene or SCIM queries, field projection (`Fields`, `IncludeFields`), and sort by `ResourceServerSortFieldEnum` [\#1108](https://github.com/auth0/auth0.net/pull/1108) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Experimentation: advance ramp:** A new `client.Experimentation.Experiments.AdvanceRampAsync(id, request)` call progresses a feature-flag experiment's traffic ramp. `client.Experimentation` is now part of the `IManagementApiClient` interface, and a new `OauthScope.UpdateExperimentation` (`update:experimentation`) scope is available for authorizing these operations [\#1108](https://github.com/auth0/auth0.net/pull/1108) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Gateway timeout error:** A typed `GatewayTimeoutError` is now raised on HTTP 504 responses, making upstream-timeout failures distinguishable from other error conditions [\#1108](https://github.com/auth0/auth0.net/pull/1108) ([fern-api[bot]](https://github.com/apps/fern-api))

## [mgmt-10.1.0](https://github.com/auth0/auth0.net/tree/mgmt-10.1.0) (2026-09-03)
[Full Changelog](https://github.com/auth0/auth0.net/compare/mgmt-10.0.0...mgmt-10.1.0)

**⚠️ BREAKING CHANGES**

_`ClientAppTypeEnum.B2BIntegration` removed - [\#1101](https://github.com/auth0/auth0.net/pull/1101) ([fern-api[bot]](https://github.com/apps/fern-api))_
- The `b2b_integration` value has been removed from the client app type enum as part of the Enterprise Connect general availability promotion. Any code that references this value will fail to compile. B2B integration clients are now configured via the new `B2BIntegrationConfiguration` property instead.

_`EventStreamCloudEventContextTenant.TenantId` renamed to `Id` - [\#1101](https://github.com/auth0/auth0.net/pull/1101) ([fern-api[bot]](https://github.com/apps/fern-api))_
- The `TenantId` property on the tenant context of event stream cloud events has been renamed to `Id`, and the underlying JSON field has changed from `tenant_id` to `id`. The semantics have also shifted - it now represents the user-provided tenant identifier rather than a machine-generated one. Code reading this field must be updated.

**Added**
- **Organization Templates:** Introduces reusable organization templates - blueprints that define a standard configuration (display settings, branding, metadata, and more) that can be applied to one or many organizations. Manage templates via the new `client.OrganizationTemplates` sub-client (`ListAsync`, `CreateAsync`, `GetAsync`, `UpdateAsync`, and `ListOrganizationsAsync` using checkpoint pagination). A matching `client.Organizations.OrganizationTemplate` sub-client lets you retrieve, assign, or remove a template from an individual organization [\#1101](https://github.com/auth0/auth0.net/pull/1101) ([fern-api[bot]](https://github.com/apps/fern-api))
- **B2B Integration Configuration on clients:** Application clients now support a `B2BIntegrationConfiguration` property, which links one or more SSO profiles to the client and declares its integration type (`custom_auth_server`, `third_party`, or `application`). The setting is available when creating, updating, or reading a client [\#1101](https://github.com/auth0/auth0.net/pull/1101) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Network ACL signature key deletion:** Completes the Network ACL key-management lifecycle with `client.Keys.NetworkAcls.DeleteAsync(id)`. Keys used to verify HTTP Message Signatures on Network ACL rules can now be created, listed, retrieved, and deleted. Note: deleting a key that is still referenced by an ACL rule raises a conflict error [\#1101](https://github.com/auth0/auth0.net/pull/1101) ([fern-api[bot]](https://github.com/apps/fern-api))
- **HTTP Message Signature matching on Network ACL rules:** Network ACL rule match criteria now support an `HttpMessageSignature` signal alongside the existing IP, ASN, and geo signals, enabling rules to be evaluated against request signatures [\#1101](https://github.com/auth0/auth0.net/pull/1101) ([fern-api[bot]](https://github.com/apps/fern-api))
- **SCIM provisioning on connection profiles:** Connection profile create and update requests now accept a `Provisioning` block, allowing SCIM token scopes and related provisioning settings to be configured directly on a connection profile [\#1101](https://github.com/auth0/auth0.net/pull/1101) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Connection deletion behavior control in templates:** Organization templates now expose a deletion-behavior setting that controls whether a connection included in the template may be deleted freely (`allow`) or only when it has no member associations (`allow_if_empty`) [\#1101](https://github.com/auth0/auth0.net/pull/1101) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Post-credential-validation action trigger:** A `post-credential-validation` trigger type is now available for Actions, enabling custom logic to run immediately after a user's credentials are validated [\#1101](https://github.com/auth0/auth0.net/pull/1101) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Pushed Authorization Request (PAR) support on OIDC connections:** OIDC and common OIDC connection options now surface whether PAR is enabled and the PAR endpoint URL, enabling discovery and enforcement of the Pushed Authorization Request flow when configuring enterprise OIDC connections [\#1101](https://github.com/auth0/auth0.net/pull/1101) ([fern-api[bot]](https://github.com/apps/fern-api))
- **OIDC metadata and discovery URL on SAML connections:** SAML connections now accept a `DiscoveryUrl` and an `OidcMetadata` block, expanding the OIDC configuration surface available when setting up SAML-backed connections [\#1101](https://github.com/auth0/auth0.net/pull/1101) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Typed EventStream cloud event payloads:** Added strongly typed payloads for `connection.created`, `connection.updated`, `connection.deleted`, `group.created`, and `user.updated` event stream cloud events, including full `previous_object` shapes for each connection strategy variant [\#1101](https://github.com/auth0/auth0.net/pull/1101) ([fern-api[bot]](https://github.com/apps/fern-api))

**Fixed**
- **Typed errors for HTTP 422 and 409 responses:** Connection create and update operations now raise a specific unprocessable-entity error on HTTP 422 responses (previously surfaced as a generic error), and SCIM configuration operations now raise a typed conflict error on HTTP 409 responses, making validation and conflict failures easier to catch and handle programmatically [\#1101](https://github.com/auth0/auth0.net/pull/1101) ([fern-api[bot]](https://github.com/apps/fern-api))

## [mgmt-10.0.0](https://github.com/auth0/auth0.net/tree/mgmt-10.0.0) (2026-08-19)
[Full Changelog](https://github.com/auth0/auth0.net/compare/mgmt-9.2.0...mgmt-10.0.0)

This is a **major release**. Please review the [v9 → v10 Migration Guide](https://github.com/auth0/auth0.net/blob/master/V10_MIGRATION_GUIDE.md) before upgrading. The breaking change below requires source-level updates only for consumers that *read* date-valued properties on session and refresh-token responses; everything else in this release is additive. Client initialization, request/response type naming, pagination (`Pager<T>`), and the sub-client organization are unchanged from v9.

**⚠️ BREAKING CHANGES**

_Response date fields now wrapped in `Optional<T>` - [\#1096](https://github.com/auth0/auth0.net/pull/1096) ([fern-api[bot]](https://github.com/apps/fern-api))_
- Several date-valued properties on session and refresh-token response types - plus two nested fields - changed from a plain nullable type (`T?`) to `Optional<T?>`. This makes them consistent with how the SDK represents "field may be absent" everywhere else and lets you distinguish a field the API **omitted** from one it returned as **`null`**. Because `Optional<T>` defines no implicit conversion *to* its underlying type, any code that **reads** one of these properties as its old type will no longer compile.
  - **Refresh-token responses** (`GetRefreshTokenResponseContent`, `RefreshTokenResponseContent`, `UpdateRefreshTokenResponseContent`) - `CreatedAt`, `IdleExpiresAt`, `ExpiresAt`, `LastExchangedAt`: `RefreshTokenDate?` → `Optional<RefreshTokenDate?>`.
  - **Session responses** (`GetSessionResponseContent`, `SessionResponseContent`, `UpdateSessionResponseContent`) - `CreatedAt`, `UpdatedAt`, `AuthenticatedAt`, `IdleExpiresAt`, `ExpiresAt`, `LastInteractedAt`: `SessionDate?` → `Optional<SessionDate?>`.
  - **Nested types** - `SessionAuthenticationSignal.Timestamp` (`SessionDate?` → `Optional<SessionDate?>`) and `FlowActionFlowMapValueParams.Fallback` (`FlowActionFlowMapValueParamsFallback?` → `Optional<FlowActionFlowMapValueParamsFallback?>`).
  - **Migration:** read with `.GetValueOrDefault()` for the old nullable semantics, or `.IsDefined` / `.TryGetValue(out ...)` to tell an omitted field apart from a `null` one. Only reads are affected - constructing these types still works, since `Optional<T>` defines an implicit conversion *from* `T`. See the [migration guide](https://github.com/auth0/auth0.net/blob/master/V10_MIGRATION_GUIDE.md#response-date-fields-now-wrapped-in-optionalt).

**Added**
- **Network ACL Keys:** new `client.Keys.NetworkAcls` sub-client (`CreateAsync`, `ListAsync`, `GetAsync`) for managing the keys used to verify HTTP Message Signatures on Network ACL rules, backed by the `NetworkAclKey` type [\#1096](https://github.com/auth0/auth0.net/pull/1096) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Cross-App Access on connection profiles:** `ConnectionProfile` gains an optional `CrossAppAccessResourceApp` property (JSON `cross_app_access_resource_app`), typed `ConnectionProfileCrossAppAccessResourceApp?` [\#1096](https://github.com/auth0/auth0.net/pull/1096) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Third-party client access on `ClientMyOrganization`:** `ClientMyOrganizationPostConfiguration`, `ClientMyOrganizationPatchConfiguration`, and `ClientMyOrganizationResponseConfiguration` gain an optional `ThirdPartyClientAccess` property (JSON `third_party_client_access`) [\#1096](https://github.com/auth0/auth0.net/pull/1096) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Network ACL rule `match_all`:** `NetworkAclRule` gains an optional `MatchAll` property (`bool?`, JSON `match_all`) [\#1096](https://github.com/auth0/auth0.net/pull/1096) ([fern-api[bot]](https://github.com/apps/fern-api))
- **New OAuth scopes:** `OauthScope.CreateNetworkAclKeys` (`create:network_acl_keys`) and `OauthScope.ReadNetworkAclKeys` (`read:network_acl_keys`) for the Network ACL Keys endpoints [\#1096](https://github.com/auth0/auth0.net/pull/1096) ([fern-api[bot]](https://github.com/apps/fern-api))

**Changed**
- Widespread SDK regeneration by Fern after upgrading the C# generator version, with customer customizations preserved [\#1097](https://github.com/auth0/auth0.net/pull/1097) ([kailash-b](https://github.com/kailash-b))
- Added a v9 → v10 migration guide (`V10_MIGRATION_GUIDE.md`) describing the breaking change and the additive features [\#1098](https://github.com/auth0/auth0.net/pull/1098) ([kailash-b](https://github.com/kailash-b))

**Fixed**
- **Event-stream redelivery date precision:** `Redeliveries.CreateAsync` (`POST /event-streams/{id}/redeliver`) serialized `date_from` / `date_to` with millisecond precision (24 chars), which the API rejects with **HTTP 400**, making the call unusable. A per-property `Rfc3339SecondsDateTimeConverter` now emits seconds-only RFC 3339 (20 chars) for `CreateEventStreamRedeliveryRequestContent.DateFrom` / `.DateTo`, preserving the caller's wall-clock value ([\#1067](https://github.com/auth0/auth0.net/issues/1067)) [\#1087](https://github.com/auth0/auth0.net/pull/1087) ([willkendall01](https://github.com/willkendall01))

> **Note:** With the release of v10, the v9 line of `Auth0.ManagementApi` is now in maintenance mode and will receive **bug fixes and security patches only**. New features and API additions will land in v10 and later.

## [mgmt-9.2.0](https://github.com/auth0/auth0.net/tree/mgmt-9.2.0) (2026-08-05)
[Full Changelog](https://github.com/auth0/auth0.net/compare/mgmt-9.1.0...mgmt-9.2.0)

**Added**
- **Organization-level roles:** Roles can now be scoped to an organization instead of the tenant. Role create requests and responses carry a role `type` (`tenant` or `organization`, defaulting to `tenant`) and an `owner_id` identifying the owning organization, and role listing can be filtered by both. A new `client.Organizations.Roles.Groups.ListAsync(...)` sub-client lists the groups assigned to a role within an organization using checkpoint pagination, and four `*:organization_clients` OAuth scopes were added. Note that the existing role-member and role-user listings return **direct assignments only** - group-based assignments are retrieved through the new groups listing or the organization effective-roles endpoint [\#1088](https://github.com/auth0/auth0.net/pull/1088) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Organization-to-app entitlement:** A new `client.Organizations.Clients` sub-client associates clients with an organization and manages those associations - list (checkpoint paginated), associate one or more clients, remove associations, and get or update a single association, including whether a client is used for member access. Organizations expose an `is_app_entitlement_active` flag on create, update, and read, and organization listing accepts an `include_client_association_for` client ID that annotates each returned organization with the matching client association [\#1088](https://github.com/auth0/auth0.net/pull/1088) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Google Workspace group synchronization:** Directory provisioning gains incremental group-selection management - `AddSynchronizedGroupSelectionsAsync(...)` and `DeleteSynchronizedGroupSelectionsAsync(...)` add and remove individual groups without replacing the whole selection set, complementing the existing full-replacement call. Synchronized groups now report their name, email, and direct member count, group listing supports a Lucene prefix-search query, and Self-Service SSO tickets can enable group sync for Google Workspace alongside user sync [\#1088](https://github.com/auth0/auth0.net/pull/1088) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Agents client:** New top-level `client.Agents` sub-client for managing agent identities - list (checkpoint paginated), create, read, update, and delete. Agents carry a name, arbitrary metadata, an optional associated client ID, and an optional immutable tenant-unique external identifier. Four `*:agents` OAuth scopes were added for these operations [\#1088](https://github.com/auth0/auth0.net/pull/1088) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Guardian factor settings:** MFA factors can now return factor-specific settings (OTP length and OTP expiration time) when requested [\#1088](https://github.com/auth0/auth0.net/pull/1088) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Connected accounts without an upstream user ID:** Connection connected-accounts configuration accepts `allow_missing_user_id`, permitting at most one connected account per user per connection with no upstream identity provider user ID. The default preserves the existing strict behaviour [\#1088](https://github.com/auth0/auth0.net/pull/1088) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Event stream delivery timing:** Delivery attempts now report their `duration` in milliseconds, and the `country_codes` ACUL screen context was added [\#1088](https://github.com/auth0/auth0.net/pull/1088) ([fern-api[bot]](https://github.com/apps/fern-api))
- **`include_totals` on more listings:** Client grants, client-grant organizations, connections, flow executions, groups, organizations, and organization members listings now accept `include_totals` to return a result count alongside the results [\#1088](https://github.com/auth0/auth0.net/pull/1088) ([fern-api[bot]](https://github.com/apps/fern-api))

**Changed**
- Enabling an organization connection can now surface a `409 Conflict`, with `ConflictSchema` and `NotFoundSchema` added as typed error bodies [\#1088](https://github.com/auth0/auth0.net/pull/1088) ([fern-api[bot]](https://github.com/apps/fern-api))

**Fixed**

- **`EventStreams.Deliveries.ListAsync(...)` return type changed** from `WithRawResponseTask<IEnumerable<EventStreamDelivery>>` to `Task<Pager<EventStreamDelivery>>`, bringing deliveries in line with the checkpoint pagination used elsewhere in the SDK. `await foreach` over the result still works; code that assigned the result to an `IEnumerable<...>` variable, enumerated it synchronously, or called `.WithRawResponse()` on it must be updated.
- **`EventStreamCloudEvent.Data` type changed** from an encoded `string` to a dictionary of event properties, so event contents no longer need manual deserialization. Code that read `Data` as a string - or deserialized it itself - must be updated to read the properties directly.

## [mgmt-9.1.0](https://github.com/auth0/auth0.net/tree/mgmt-9.1.0) (2026-07-22)
[Full Changelog](https://github.com/auth0/auth0.net/compare/mgmt-9.0.0...mgmt-9.1.0)

**Added**
- Cross-App Access (resource-app side): Added `CrossAppAccessResourceApp` support to connections via `CreateCrossAppAccessResourceApp` / `UpdateCrossAppAccessResourceApp` request types, the `ConnectionCrossAppAccessResourceApp` response type, and the `CrossAppAccessResourceAppStatusEnum` / `ConnectionCrossAppAccessResourceAppStatusEnum` status enums. A `CrossAppAccessResourceApp` property is added to connection create/update requests and responses (`CreateConnectionRequestContent`, `UpdateConnectionRequestContent`, `CreateConnectionRequestContentOidc`, `UpdateConnectionRequestContentOidc`, `ConnectionResponseContentOidc`, `ConnectionForList`, and the connection response types), letting a connection act as the resource-app side of a Cross App Access relationship [\#1072](https://github.com/auth0/auth0.net/pull/1072) ([fern-api[bot]](https://github.com/apps/fern-api))
- Identity Assertion Authorization Grant (ID-JAG for Cross App Access): Added `IdentityAssertionAuthorizationGrant` type with `CreateIdentityAssertionAuthorizationGrant` / `UpdateIdentityAssertionAuthorizationGrant` request types, exposed as an `IdentityAssertionAuthorizationGrant` property on `CreateClientRequestContent`, `UpdateClientRequestContent`, and the `Client` response. When `active`, a client can exchange ID-JAGs for access tokens [\#1072](https://github.com/auth0/auth0.net/pull/1072) ([fern-api[bot]](https://github.com/apps/fern-api))
- Session Actor: Added `SessionActorMetadata` type and the `SessionActorClaimValue` union (string/bool/number), exposed as an `Actor` property on the session response types (`GetSessionResponseContent`, `SessionResponseContent`, `UpdateSessionResponseContent`) - represents the delegating party on delegated sessions (`sub` plus up to 5 additional primitive claims) [\#1072](https://github.com/auth0/auth0.net/pull/1072) ([fern-api[bot]](https://github.com/apps/fern-api))
- Self-Service Profiles: Added `ThirdPartyClientAccessConfig` type and a `ThirdPartyClientAccessConfig` property on `CreateSelfServiceProfileSsoTicketRequestContent`, controlling whether third-party apps can configure the connection as a domain-level connection during Self-Service Enterprise Configuration [\#1072](https://github.com/auth0/auth0.net/pull/1072) ([fern-api[bot]](https://github.com/apps/fern-api))
- Branding Themes: Added `BrandingThemeIdentifiers` type with login display, OTP autocomplete, and phone display formatting/masking enums (`BrandingThemeIdentifiersLoginDisplayEnum`, `BrandingThemeIdentifiersPhoneDisplay`, `BrandingThemeIdentifiersPhoneDisplayFormattingEnum`, `BrandingThemeIdentifiersPhoneDisplayMaskingEnum`), plus an `Identifiers` property on the theme create/update request and response types (`CreateBrandingThemeRequestContent`, `UpdateBrandingThemeRequestContent`, `CreateBrandingThemeResponseContent`, `UpdateBrandingThemeResponseContent`, `GetBrandingThemeResponseContent`, `GetBrandingDefaultThemeResponseContent`) [\#1072](https://github.com/auth0/auth0.net/pull/1072) ([fern-api[bot]](https://github.com/apps/fern-api))
- Attack Protection: Added `SuspiciousIpThrottlingPreCustomTokenExchangeStage`, added as a `pre-custom-token-exchange` stage on `SuspiciousIpThrottlingStage` [\#1072](https://github.com/auth0/auth0.net/pull/1072) ([fern-api[bot]](https://github.com/apps/fern-api))
- `TenantDomain` client option: Added `ClientOptions.TenantDomain`; when set without an explicit `BaseUrl`, `ManagementApiClient` derives `BaseUrl` as `https://{TenantDomain}/api/v2`. An explicit `BaseUrl` always takes precedence [\#1072](https://github.com/auth0/auth0.net/pull/1072) ([fern-api[bot]](https://github.com/apps/fern-api))
- Response decompression: Added gzip/deflate response decompression via a new `DefaultHttpClientFactory` [\#1072](https://github.com/auth0/auth0.net/pull/1072) ([fern-api[bot]](https://github.com/apps/fern-api))

## [mgmt-9.0.0](https://github.com/auth0/auth0.net/tree/mgmt-9.0.0) (2026-07-15)
[Full Changelog](https://github.com/auth0/auth0.net/compare/mgmt-8.6.0...mgmt-9.0.0)

This is a **major release**. Please review the [v8 → v9 Migration Guide](https://github.com/auth0/auth0.net/blob/master/V9_MIGRATION_GUIDE.md) before upgrading. The breaking changes below require source-level updates for affected consumers.

**⚠️ BREAKING CHANGES**

_Removed API surface - [\#1053](https://github.com/auth0/auth0.net/pull/1053) ([fern-api[bot]](https://github.com/apps/fern-api))_
- **Federated Connections Tokensets removed:** The entire `client.Users.FederatedConnectionsTokensets` sub-client (`ListAsync`, `DeleteAsync`), the `FederatedConnectionsTokensetsClient` / `IFederatedConnectionsTokensetsClient` types, and the `FederatedConnectionTokenSet` response model have been removed. The backing endpoints were deleted upstream.
- **`FederatedConnectionsAccessTokens` connection option removed:** The property and its backing `ConnectionFederatedConnectionsAccessTokens` model have been removed from `ConnectionOptionsAzureAd`, `ConnectionOptionsCommonOidc`, `ConnectionOptionsGoogleApps`, `ConnectionOptionsOidc`, `ConnectionOptionsOkta`, `ConnectionPropertiesOptions`, and `UpdateConnectionOptions`.
- **OAuth scopes removed:** `OauthScope.ReadFederatedConnectionsTokens` (`read:federated_connections_tokens`) and `OauthScope.DeleteFederatedConnectionsTokens` (`delete:federated_connections_tokens`).
- **Enum value removed:** `ClientSessionTransferDelegationDeviceBindingEnum.Asn` (`"asn"`); only `Ip` remains.

_Return-type & model changes - [\#1043](https://github.com/auth0/auth0.net/pull/1043) ([fern-api[bot]](https://github.com/apps/fern-api))_
- **`DeleteAsync` return type changed** across the API from `Task` to `WithRawResponseTask`. `await`-ing the call still works; explicit `Task`-typed assignments must be updated.
- **`Events.SubscribeAsync` return type changed** from `IAsyncEnumerable<EventStreamSubscribeEventsResponseContent>` to `WithRawResponseStream<...>` (adds streaming + transparent reconnection support). Direct `await foreach` still works; code that stored the result in an `IAsyncEnumerable<...>` variable must be updated.
- **`ConnectionAttributeIdentifier` removed** and split into `EmailAttributeIdentifier`, `PhoneAttributeIdentifier`, and `UsernameAttributeIdentifier`. Callers constructing `ConnectionAttributeIdentifier` must switch to the type-specific class.
- **Retry-count semantics changed:** the retry loop now performs up to `MaxRetries + 1` total sends for retryable requests (previously initial send + `MaxRetries`). Review any code that depends on exact attempt counts.

**Added**
- **Organization Role Members:** Added `client.Organizations.Roles.Members.ListAsync(...)` to list organization members assigned a specific role, backed by new `RolesClient`, `MembersClient`, `RoleMember`, and `ListOrganizationRoleMembersRequestParameters` types [\#1043](https://github.com/auth0/auth0.net/pull/1043) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Resumable SSE streaming:** Added `WithRawResponseStream<T>` (dual-mode wrapper supporting `await foreach` over parsed values or `.WithRawResponse()` for response metadata) and `SseReconnectHelper` for transparent mid-stream reconnection via the `Last-Event-ID` header. `RequestOptions` / `IRequestOptions` gain `MaxStreamReconnectAttempts` and `DisableStreamReconnection` (apply only to resumable SSE streams) [\#1043](https://github.com/auth0/auth0.net/pull/1043) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Raw response on exceptions:** `ManagementApiException.RawResponse` exposes the status code, URL, and headers of a failed request; all typed error subclasses (`TooManyRequestsError`, `NotFoundError`, etc.) now forward `rawResponse` and expose typed error bodies (`TooManyRequestsErrorBody`, `NotFoundErrorBody`) [\#1043](https://github.com/auth0/auth0.net/pull/1043) ([fern-api[bot]](https://github.com/apps/fern-api))
- **Typed error and rate-limit details on exceptions:** `ManagementApiException` gains `ApiError`, `Description`, `ErrorCode`, and `RateLimit` properties (parsed lazily and cached). New public types `ApiError`, `RateLimit`, `QuotaLimit`, `ClientQuotaLimit`, and `OrganizationQuotaLimit` surface structured error bodies and the `x-ratelimit-*`, `retry-after`, `Auth0-Client-Quota-Limit`, and `Auth0-Organization-Quota-Limit` headers without manual parsing. Because `RateLimit` lives on the base exception, any error type (not just 429s) can surface rate-limit/quota data when present. Parsing is defensive - malformed headers/bodies yield `null` rather than throwing [\#1049](https://github.com/auth0/auth0.net/pull/1049) ([kailash-b](https://github.com/kailash-b))
- **`NetworkAclMatch.Auth0Managed`:** new optional `auth0_managed` property (`IEnumerable<string>?`) [\#1053](https://github.com/auth0/auth0.net/pull/1053) ([fern-api[bot]](https://github.com/apps/fern-api))

**Changed**
- **Retry engine reworked (`Core/RawClient.cs`):** each retry attempt now sends a fresh request clone (fixes `HttpClient` disposing `request.Content` under HTTP/2), `MaxRetries` is floored at 0, and `CloneRequestAsync` honors the `CancellationToken` on `NET5_0_OR_GREATER` [\#1043](https://github.com/auth0/auth0.net/pull/1043) ([fern-api[bot]](https://github.com/apps/fern-api))
- Widespread SDK regeneration by Fern (`fernapi/fern-csharp-sdk` 2.72.1) across resource clients (Actions, Branding, Clients, Connections, CustomDomains, EventStreams, Flows, Forms, Organizations, and others), `reference.md`, and `Page`/`Pager` helpers, with customer customizations preserved [\#1043](https://github.com/auth0/auth0.net/pull/1043) ([fern-api[bot]](https://github.com/apps/fern-api))
- Added a **v8 → v9 migration guidance doc** describing what changed, what breaks, and how to migrate [\#1050](https://github.com/auth0/auth0.net/pull/1050) ([kailash-b](https://github.com/kailash-b))

**Security**
- Bumped `System.IdentityModel.Tokens.Jwt` and `Microsoft.IdentityModel.Protocols.OpenIdConnect` from `8.18.0` to `8.19.1`, `PolySharp` from `1.15.0` to `1.16.0`, and several GitHub Actions (`actions/cache` 5→6, `actions/checkout` 5→7, `codecov/codecov-action` 6.0.0→7.0.0, `snyk/actions/dotnet` 0.4.0→1.0.0) [\#1044](https://github.com/auth0/auth0.net/pull/1044) ([kailash-b](https://github.com/kailash-b))
- Suppressed Snyk false positives via `.snyk` policy [\#1045](https://github.com/auth0/auth0.net/pull/1045) ([kailash-b](https://github.com/kailash-b))

> **Note:** With the release of v9, the v8 line of `Auth0.ManagementApi` is now in maintenance mode and will receive **bug fixes and security patches only**. New features and API additions will land in v9 and later.

## [mgmt-8.6.0](https://github.com/auth0/auth0.net/tree/mgmt-8.6.0) (2026-06-29)
[Full Changelog](https://github.com/auth0/auth0.net/compare/mgmt-8.5.0...mgmt-8.6.0)

**Breaking Changes**
- User date fields: `CreatedAt`, `UpdatedAt`, `MultifactorLastModified`, `LastLogin`, and `LastPasswordReset` on the user response types (`GetUserResponseContent`, `CreateUserResponseContent`, `UpdateUserResponseContent`, `UserResponseSchema`) are now plain `DateTime?` instead of the `UserDateSchema` union. The `UserDateSchema` type and its `UserDateSchemaExtensions` (`ToDateTime`) helpers have been removed - callers can drop `.ToDateTime()` and use the value directly [\#1037](https://github.com/auth0/auth0.net/pull/1037) ([fern-api[bot]](https://github.com/apps/fern-api))
- User identity IDs: The `UserId` property on `UserIdentitySchema` and `DeleteUserIdentityResponseContentItem` is now the `UserId` union type instead of `string`, allowing string or numeric user identifiers [\#1037](https://github.com/auth0/auth0.net/pull/1037) ([fern-api[bot]](https://github.com/apps/fern-api))
- Native Social Login: `NativeSocialLogin` on `UpdateClientRequestContent` is now `Optional<NativeSocialLoginPatch?>` (with new `NativeSocialLoginPatch`, `NativeSocialLoginApplePatch`, `NativeSocialLoginFacebookPatch`, and `NativeSocialLoginGooglePatch` types) to support partial PATCH semantics [\#1037](https://github.com/auth0/auth0.net/pull/1037) ([fern-api[bot]](https://github.com/apps/fern-api))
- FedCM Login: `FedcmLogin` on `UpdateClientRequestContent` is now `Optional<FedCmLoginPatch?>` (with new `FedCmLoginPatch` and `FedCmLoginGooglePatch` types) to support partial PATCH semantics [\#1037](https://github.com/auth0/auth0.net/pull/1037) ([fern-api[bot]](https://github.com/apps/fern-api))

**Added**
- Phone Provider Protection: Added `AttackProtection.PhoneProviderProtection` sub-client with `GetAsync()` and `PatchAsync()` to read and update the tenant's phone provider protection configuration, plus `PatchPhoneProviderProtectionRequestContent`, `GetPhoneProviderProtectionResponseContent`, `PatchPhoneProviderProtectionResponseContent`, and the `PhoneProviderProtectionBackoffStrategyEnum` (`exponential`/`none`) type [\#1037](https://github.com/auth0/auth0.net/pull/1037) ([fern-api[bot]](https://github.com/apps/fern-api))
- Cross-App Access: Added `CrossAppAccessRequestingApp` type (with `Active`) and a `CrossAppAccessRequestingApp` property to the OIDC and Okta connection request/response types (`CreateConnectionRequestContentOidc`, `CreateConnectionRequestContentOkta`, `UpdateConnectionRequestContentOidc`, `UpdateConnectionRequestContentOkta`, `ConnectionResponseContentOidc`, `ConnectionResponseContentOkta`, `ConnectionForList`, and the connection response types) [\#1037](https://github.com/auth0/auth0.net/pull/1037) ([fern-api[bot]](https://github.com/apps/fern-api))
- Token Vault Privileged Access: Added `TokenVaultPrivilegedAccess` property to client types - `ClientTokenVaultPrivilegedAccessWithPublicKey` (with `Credentials` and `IpAllowlist`) on `CreateClientRequestContent`, and `ClientTokenVaultPrivilegedAccessWithCredentialId` on `UpdateClientRequestContent`, `Client`, and the client response types [\#1037](https://github.com/auth0/auth0.net/pull/1037) ([fern-api[bot]](https://github.com/apps/fern-api))
- Email Templates: Added `auth_email_by_code` (`AuthEmailByCode`) value to `EmailTemplateNameEnum` [\#1037](https://github.com/auth0/auth0.net/pull/1037) ([fern-api[bot]](https://github.com/apps/fern-api))

## [mgmt-8.5.0](https://github.com/auth0/auth0.net/tree/mgmt-8.5.0) (2026-06-10)
[Full Changelog](https://github.com/auth0/auth0.net/compare/mgmt-8.4.0...mgmt-8.5.0)

**Added**
- Tenant Security Headers: Added `SecurityHeaders` (`TenantSettingsNullableSecurityHeaders`) property to `UpdateTenantSettingsRequestContent`, `GetTenantSettingsResponseContent`, and `UpdateTenantSettingsResponseContent` for configuring Content Security Policy and XSS protection at the tenant level [\#1030](https://github.com/auth0/auth0.net/pull/1030) ([fern-api[bot]](https://github.com/apps/fern-api))
- Content Security Policy: Added `ContentSecurityPolicyConfig`, `CspPolicy`, `CspPolicyMode` (`enforcing`/`reporting`), `CspFlag` (`upgrade-insecure-requests`/`block-all-mixed-content`), `CspPolicyReporting`, `CspReportingInfrastructure`, `CspReportTo`, and `CspReportToEndpoint` types to model CSP directives, flags, and reporting endpoints [\#1030](https://github.com/auth0/auth0.net/pull/1030) ([fern-api[bot]](https://github.com/apps/fern-api))
- XSS Protection: Added `XssProtectionConfig` and `XssProtectionMode` (`block`) types to configure the `X-XSS-Protection` response header [\#1030](https://github.com/auth0/auth0.net/pull/1030) ([fern-api[bot]](https://github.com/apps/fern-api))
- Tenant Settings: Added minute-granularity session lifetime fields `SessionLifetimeInMinutes`, `IdleSessionLifetimeInMinutes`, `EphemeralSessionLifetimeInMinutes`, and `IdleEphemeralSessionLifetimeInMinutes` on `UpdateTenantSettingsRequestContent` (each mutually exclusive with its hours-based counterpart) [\#1030](https://github.com/auth0/auth0.net/pull/1030) ([fern-api[bot]](https://github.com/apps/fern-api))
- Tenant Settings: Added `IncludeSessionMetadataInTenantLogs` (`bool?`) on tenant settings request/response types to include session metadata in `slo` and OIDC back-channel logout tenant logs [\#1030](https://github.com/auth0/auth0.net/pull/1030) ([fern-api[bot]](https://github.com/apps/fern-api))
- Connections: Added `IdTokenSessionExpirySupported` (`bool?`) property to `ConnectionOptionsCommonOidc`, `ConnectionOptionsOidc`, `ConnectionOptionsOkta`, `ConnectionPropertiesOptions`, and `UpdateConnectionOptions` [\#1030](https://github.com/auth0/auth0.net/pull/1030) ([fern-api[bot]](https://github.com/apps/fern-api))
- Client My Organization: Added `InvitationLandingClientId` property to `ClientMyOrganizationPostConfiguration`, `ClientMyOrganizationPatchConfiguration`, and `ClientMyOrganizationResponseConfiguration` [\#1030](https://github.com/auth0/auth0.net/pull/1030) ([fern-api[bot]](https://github.com/apps/fern-api))
- Enums: Added `Experiment` value to `AculContextEnum`, and `Confirmation` value to `PromptGroupNameEnum` and `ScreenGroupNameEnum` [\#1030](https://github.com/auth0/auth0.net/pull/1030) ([fern-api[bot]](https://github.com/apps/fern-api))

**Removed**
- Branding Identifiers: Removed the `Identifiers` property (and the `BrandingIdentifiers` / `UpdateBrandingIdentifiers` types) from `UpdateBrandingRequestContent`, `GetBrandingResponseContent`, and `UpdateBrandingResponseContent`. **Breaking change** [\#1030](https://github.com/auth0/auth0.net/pull/1030) ([fern-api[bot]](https://github.com/apps/fern-api))
- Branding Phone Enums: Removed the `BrandingPhoneMaskingEnum`, `UpdateBrandingPhoneMaskingEnum`, and `UpdateBrandingPhoneFormattingEnum` types. **Breaking change** [\#1030](https://github.com/auth0/auth0.net/pull/1030) ([fern-api[bot]](https://github.com/apps/fern-api))

**Changed**
- Phone Templates: The `Id` property on `PhoneTemplate`, `GetPhoneTemplateResponseContent`, `CreatePhoneTemplateResponseContent`, `UpdatePhoneTemplateResponseContent`, and `ResetPhoneTemplateResponseContent` is now optional/nullable (`string?`) instead of `required`. **Breaking change** [\#1030](https://github.com/auth0/auth0.net/pull/1030) ([fern-api[bot]](https://github.com/apps/fern-api))
- Refresh Tokens: Clarified `RevokeRefreshTokensRequestContent.ClientId` semantics - it must be paired with `UserId` and can be narrowed further with `Audience`, rather than revoking all of a client's tokens [\#1030](https://github.com/auth0/auth0.net/pull/1030) ([fern-api[bot]](https://github.com/apps/fern-api))

## [mgmt-8.4.0](https://github.com/auth0/auth0.net/tree/mgmt-8.4.0) (2026-05-28)
[Full Changelog](https://github.com/auth0/auth0.net/compare/mgmt-8.3.0...mgmt-8.4.0)

**Added**
- Organizations Groups: Added `Organizations.Groups` sub-client with `ListAsync()` to list groups in an organization, plus `Organizations.Groups.Roles.ListAsync()`, `Organizations.Groups.Roles.CreateAsync()`, and `Organizations.Groups.Roles.DeleteAsync()` for managing roles assigned to organization groups [\#1022](https://github.com/auth0/auth0.net/pull/1022) ([fern-api[bot]](https://github.com/apps/fern-api))
- Organization Member Effective Roles: Added `Organizations.Members.EffectiveRoles.ListAsync()` to list effective roles for an organization member, and `Sources.Groups.ListAsync()` to list group sources for a member's effective role [\#1022](https://github.com/auth0/auth0.net/pull/1022) ([fern-api[bot]](https://github.com/apps/fern-api))
- User Effective Permissions: Added `Users.EffectivePermissions.ListAsync()` to list effective permissions for a user, and `Sources.Roles.ListAsync()` to list role sources for a user's effective permission [\#1022](https://github.com/auth0/auth0.net/pull/1022) ([fern-api[bot]](https://github.com/apps/fern-api))
- User Effective Roles: Added `Users.EffectiveRoles.ListAsync()` to list effective roles for a user, and `Sources.Groups.ListAsync()` to list group sources for a user's effective role [\#1022](https://github.com/auth0/auth0.net/pull/1022) ([fern-api[bot]](https://github.com/apps/fern-api))
- Roles Groups: Added `Roles.Groups` sub-client with `ListAsync()`, `AssignAsync()`, and `RemoveAsync()` for managing groups associated with a role [\#1022](https://github.com/auth0/auth0.net/pull/1022) ([fern-api[bot]](https://github.com/apps/fern-api))
- Tenant Settings: Added `TenantSettingsCountryCodes` / `TenantSettingsCountryCodesResponse` and `TenantSettingsCountryCodesMode` / `TenantSettingsCountryCodesModeResponse` types for phone country code configuration, with `CountryCodes` property on `UpdateTenantSettingsRequestContent`, `GetTenantSettingsResponseContent`, and `UpdateTenantSettingsResponseContent` [\#1022](https://github.com/auth0/auth0.net/pull/1022) ([fern-api[bot]](https://github.com/apps/fern-api))
- Rate Limit Policies: Added `RateLimitPolicies` client with full CRUD support - `CreateAsync`, `GetAsync`, `ListAsync`, `UpdateAsync`, and `DeleteAsync` [\#1017](https://github.com/auth0/auth0.net/pull/1017) ([fern-api[bot]](https://github.com/apps/fern-api))
- Group Roles: Added `Groups.Roles` sub-client with `CreateAsync()`, `DeleteAsync()`, and `ListAsync()` for managing roles assigned to groups [\#1017](https://github.com/auth0/auth0.net/pull/1017) ([fern-api[bot]](https://github.com/apps/fern-api))
- FedCM Login: Added `FedCmLogin` and `FedCmLoginGoogle` types to configure Federated Credential Management login settings for New Universal Login, with `FedcmLogin` property on `CreateClientRequestContent` and `UpdateClientRequestContent` [\#1016](https://github.com/auth0/auth0.net/pull/1016) ([fern-api[bot]](https://github.com/apps/fern-api))
- DPoP Signing Algorithms: Added `ES384` and `ES512` values to `ConnectionDpopSigningAlgEnum` [\#1016](https://github.com/auth0/auth0.net/pull/1016) ([fern-api[bot]](https://github.com/apps/fern-api))

**Fixed**
- Deserialization: Added `BooleanStringConverter` to handle boolean fields that the Auth0 server may return as JSON strings (e.g., `"true"`/`"false"`) instead of native JSON booleans, registered globally in `JsonConfiguration` [\#1015](https://github.com/auth0/auth0.net/pull/1015) ([kailash-b](https://github.com/kailash-b))

**Changed**
- Upgraded `WireMock.Net` test dependency to `2.7.0` [\#1016](https://github.com/auth0/auth0.net/pull/1016) ([fern-api[bot]](https://github.com/apps/fern-api))

## [mgmt-8.3.0](https://github.com/auth0/auth0.net/tree/mgmt-8.3.0) (2026-05-13)
[Full Changelog](https://github.com/auth0/auth0.net/compare/mgmt-8.2.0...mgmt-8.3.0)

**Added**
- Added `UserDateSchemaExtensions` with `ToDateTime(this UserDateSchema?)` and `ToDateTime(this UserDateSchema?, TimeZoneInfo)` extension methods to convert user date fields (e.g. `created_at`, `last_login`) to `DateTime?` [\#1009](https://github.com/auth0/auth0.net/pull/1009) ([kailash-b](https://github.com/kailash-b))
- Resource Servers: Added `AllowOnlineAccessWithEphemeralSessions` (`bool?`) property to `ResourceServer`, `CreateResourceServerRequestContent`, `UpdateResourceServerRequestContent`, `GetResourceServerResponseContent`, `CreateResourceServerResponseContent`, and `UpdateResourceServerResponseContent` for ephemeral session support [\#1007](https://github.com/auth0/auth0.net/pull/1007) ([fern-api[bot]](https://github.com/apps/fern-api))
- Refresh Tokens: Added `Audience` (`string`) property to `RevokeRefreshTokensRequestContent` to scope bulk token revocation by resource server identifier [\#1007](https://github.com/auth0/auth0.net/pull/1007) ([fern-api[bot]](https://github.com/apps/fern-api))
- User Authentication Methods: Added passkey-specific properties (`Aaguid`, `CredentialDeviceType`, `CredentialBackedUp`, `IdentityUserId`, `UserAgent`, `UserHandle`, `Transports`) to `CreateUserAuthenticationMethodRequestContent` [\#1007](https://github.com/auth0/auth0.net/pull/1007) ([fern-api[bot]](https://github.com/apps/fern-api))
- User Authentication Methods: Added `UserHandle` and `Transports` properties to `GetUserAuthenticationMethodResponseContent` and `UserAuthenticationMethod` response types [\#1007](https://github.com/auth0/auth0.net/pull/1007) ([fern-api[bot]](https://github.com/apps/fern-api))
- User Authentication Methods: Added new `CredentialDeviceTypeEnum` type with `single_device` and `multi_device` values [\#1007](https://github.com/auth0/auth0.net/pull/1007) ([fern-api[bot]](https://github.com/apps/fern-api))
- Error handling: Added new structured error schema types `BadRequestSchema`, `ForbiddenSchema`, `UnauthorizedSchema`, and `TooManyRequestsSchema` with associated `*Error` enum types [\#1007](https://github.com/auth0/auth0.net/pull/1007) ([fern-api[bot]](https://github.com/apps/fern-api))

**Fixed**
- Error handling: Added `400 BadRequest` and `404 NotFound` error handling to `Users.Roles` client [\#1007](https://github.com/auth0/auth0.net/pull/1007) ([fern-api[bot]](https://github.com/apps/fern-api))

**Changed**
- Connections: Made `id` and `name` fields `required` (non-nullable) on all `ConnectionResponseContent*` types and `ConnectionResponseCommon` [\#1007](https://github.com/auth0/auth0.net/pull/1007) ([fern-api[bot]](https://github.com/apps/fern-api))

## [mgmt-8.2.0](https://github.com/auth0/auth0.net/tree/mgmt-8.2.0) (2026-04-30)
[Full Changelog](https://github.com/auth0/auth0.net/compare/mgmt-8.1.0...mgmt-8.2.0)

**Added**
- SSE Events streaming: Added `IEventsClient` with `SubscribeAsync` returning `IAsyncEnumerable<EventStreamSubscribeEventsResponseContent>` for real-time event consumption with cursor-based resumption and typed CloudEvent variants (user, client, connection, organization, etc.) [\#995](https://github.com/auth0/auth0.net/pull/995) ([fern-api[bot]](https://github.com/apps/fern-api))
- New `GoneError` exception (HTTP 410) for expired stream cursors in SSE event streams [\#995](https://github.com/auth0/auth0.net/pull/995) ([fern-api[bot]](https://github.com/apps/fern-api))
- Refresh token bulk revocation: Added `RefreshTokensClient.RevokeAsync` to bulk-revoke tokens by `Ids`, `UserId`, or `ClientId` [\#995](https://github.com/auth0/auth0.net/pull/995) ([fern-api[bot]](https://github.com/apps/fern-api))
- Branding identifiers: Added `BrandingIdentifiers` type with `LoginDisplay`, `OtpAutocomplete`, and `PhoneDisplay` configuration options [\#995](https://github.com/auth0/auth0.net/pull/995) ([fern-api[bot]](https://github.com/apps/fern-api))
- SAML assertion decryption: Added `ConnectionAssertionDecryptionSettings` for configuring SAML assertion decryption on connections [\#995](https://github.com/auth0/auth0.net/pull/995) ([fern-api[bot]](https://github.com/apps/fern-api))
- Custom domain header forwarding: Added `ManagementClientOptions.CustomDomain` to inject `Auth0-Custom-Header` on allow-listed Management API endpoints via a new `CustomDomainInterceptor` [\#984](https://github.com/auth0/auth0.net/pull/984) ([kailash-b](https://github.com/kailash-b))
- Directory Provisioning: Added `ListSynchronizedGroupsAsync` and `SetAsync` to `DirectoryProvisioningClient` for managing synchronized groups on a connection [\#984](https://github.com/auth0/auth0.net/pull/984) ([kailash-b](https://github.com/kailash-b))
- New query filters: `Strategy` on `Connections.ListAsync`, `Hydrate` on Flows/Forms/FlowExecutions endpoints, `Search` on `Groups.ListAsync`, `Identifiers` on `ResourceServers.ListAsync`, and `GrantIds` on `Organizations.ClientGrants.ListAsync` [\#987](https://github.com/auth0/auth0.net/pull/987) ([kailash-b](https://github.com/kailash-b))
- Email providers: Added `Resend` as a supported value in `EmailProviderNameEnum` [\#987](https://github.com/auth0/auth0.net/pull/987) ([kailash-b](https://github.com/kailash-b))
- `UpdateUserAuthenticationMethodResponseContent`: Added `Confirmed` (`bool?`) property to indicate whether an authentication method has been confirmed [\#987](https://github.com/auth0/auth0.net/pull/987) ([kailash-b](https://github.com/kailash-b))
- Client configuration: Added `ThirdPartySecurityMode`, `RedirectionPolicy`, and `MyOrganizationConfiguration` properties on Client request/response types [\#984](https://github.com/auth0/auth0.net/pull/984) ([kailash-b](https://github.com/kailash-b))
- Client Grants: Added `DefaultFor` property and a matching `DefaultFor` filter on `ClientGrants.ListAsync` [\#984](https://github.com/auth0/auth0.net/pull/984) ([kailash-b](https://github.com/kailash-b))
- Tenant Settings: Added `DynamicClientRegistrationSecurityMode` and `ClientIdMetadataDocumentSupported` on tenant settings request/response types [\#984](https://github.com/auth0/auth0.net/pull/984) ([kailash-b](https://github.com/kailash-b))
- DPoP support on connections: Added `DpopSigningAlg` property to `ConnectionOptionsOidc`, `ConnectionOptionsOkta`, and `ConnectionPropertiesOptions` [\#984](https://github.com/auth0/auth0.net/pull/984) ([kailash-b](https://github.com/kailash-b))
- Pagination metadata: `Page<TItem>` now exposes `Response`, `StatusCode`, and `Headers` from the underlying HTTP response, populated via `WithRawResponse()` in pager requests [\#976](https://github.com/auth0/auth0.net/pull/976) ([fern-api[bot]](https://github.com/apps/fern-api))

**Fixed**
- `RefreshTokens.GetAsync` now correctly handles `BadRequestError` (HTTP 400) responses; previously only 401, 403, and 404 were handled [\#987](https://github.com/auth0/auth0.net/pull/987) ([kailash-b](https://github.com/kailash-b))
- Fixed pagination page-size handling to correctly defer page size when not specified [\#987](https://github.com/auth0/auth0.net/pull/987) ([kailash-b](https://github.com/kailash-b))
- Path parameters and query strings now use context-aware encoding (path-segment-safe vs. query key/value character sets) to prevent malformed URL construction [\#976](https://github.com/auth0/auth0.net/pull/976) ([fern-api[bot]](https://github.com/apps/fern-api))

**Changed**
- Self-Service Profiles: renamed "SSO Flow" concepts to "Enterprise Configuration" across request/response types [\#995](https://github.com/auth0/auth0.net/pull/995) ([fern-api[bot]](https://github.com/apps/fern-api))
- Upgraded `WireMock.Net` test dependency to `2.4.0` [\#992](https://github.com/auth0/auth0.net/pull/992) ([kailash-b](https://github.com/kailash-b))

## [mgmt-8.1.0](https://github.com/auth0/auth0.net/tree/mgmt-8.1.0) (2026-04-09)
[Full Changelog](https://github.com/auth0/auth0.net/compare/mgmt-8.0.0...mgmt-8.1.0)

**Added**
- Adds support to Get and Set Default Custom Domains [\#973](https://github.com/auth0/auth0.net/pull/973) ([fern-api[bot]](https://github.com/apps/fern-api))
- Adds support to manage CIMD [\#973](https://github.com/auth0/auth0.net/pull/973) ([fern-api[bot]](https://github.com/apps/fern-api))
- Adds new sub-client for Organization Connections endpoints [\#973](https://github.com/auth0/auth0.net/pull/973) ([fern-api[bot]](https://github.com/apps/fern-api))

**Removed**
- Deprecated connection types: Flickr, AOL [\#973](https://github.com/auth0/auth0.net/pull/973) ([fern-api[bot]](https://github.com/apps/fern-api))

[Full Changelog](https://github.com/auth0/auth0.net/compare/mgmt-7.46.0...mgmt-8.0.0)

v8 is a major release of `Auth0.ManagementApi` featuring a completely redesigned, OpenAPI-generated SDK. The Authentication API (`Auth0.AuthenticationApi`) remains **unchanged**.

For a comprehensive migration guide with side-by-side examples, see [V8_MIGRATION_GUIDE.md](https://github.com/auth0/auth0.net/blob/master/V8_MIGRATION_GUIDE.md).

**Added**
- OpenAPI-generated Management API SDK using [Fern](https://github.com/fern-api/fern), ensuring the SDK stays up-to-date and consistent with the Auth0 Management API [\#964](https://github.com/auth0/auth0.net/pull/964) ([kailash-b](https://github.com/kailash-b))
- Automatic token management via `ManagementClient` wrapper with built-in `ClientCredentialsTokenProvider` for token acquisition and refresh [\#964](https://github.com/auth0/auth0.net/pull/964) ([kailash-b](https://github.com/kailash-b))
- Custom token provider support via pluggable `ITokenProvider` interface, including `DelegateTokenProvider` for async token retrieval [\#926](https://github.com/auth0/auth0.net/pull/926) ([kailash-b](https://github.com/kailash-b))
- Strongly typed request and response models (`*RequestContent`, `*ResponseContent`, `*RequestParameters`) for all API operations [\#964](https://github.com/auth0/auth0.net/pull/964) ([kailash-b](https://github.com/kailash-b))
- Hierarchical sub-client organization for improved discoverability (e.g., `client.Users.Roles.ListAsync()`, `client.Users.Permissions.ListAsync()`) [\#964](https://github.com/auth0/auth0.net/pull/964) ([kailash-b](https://github.com/kailash-b))
- Unified exception hierarchy with specific exception types per HTTP status code (`BadRequestError`, `NotFoundError`, `TooManyRequestsError`, etc.) [\#964](https://github.com/auth0/auth0.net/pull/964) ([kailash-b](https://github.com/kailash-b))
- Raw HTTP response access via `.WithRawResponse()` method for status codes, headers, and URL metadata [\#964](https://github.com/auth0/auth0.net/pull/964) ([kailash-b](https://github.com/kailash-b))
- `Optional<T>` type to distinguish between undefined and explicitly null values in PATCH operations [\#964](https://github.com/auth0/auth0.net/pull/964) ([kailash-b](https://github.com/kailash-b))
- Async pagination support via `Pager<T>` with `IAsyncEnumerable<T>` for automatic multi-page iteration [\#964](https://github.com/auth0/auth0.net/pull/964) ([kailash-b](https://github.com/kailash-b))
- Comprehensive interfaces (`IManagementApiClient`, `IUsersClient`, etc.) for all clients to simplify dependency injection and testing [\#964](https://github.com/auth0/auth0.net/pull/964) ([kailash-b](https://github.com/kailash-b))
- Per-request configuration via `RequestOptions` (timeout, retries, custom headers) [\#964](https://github.com/auth0/auth0.net/pull/964) ([kailash-b](https://github.com/kailash-b))
- `Auth0-Client` telemetry header via `ClientOptions.Internal` partial class [\#964](https://github.com/auth0/auth0.net/pull/964) ([kailash-b](https://github.com/kailash-b))

**Changed**
- Serialization library changed from Newtonsoft.Json to System.Text.Json for `Auth0.ManagementApi` [\#964](https://github.com/auth0/auth0.net/pull/964) ([kailash-b](https://github.com/kailash-b))
- `ManagementClient` now inherits from the generated `ManagementApiClient`, simplifying internals [\#964](https://github.com/auth0/auth0.net/pull/964) ([kailash-b](https://github.com/kailash-b))
- Client initialization redesigned - use `ManagementClient` with `ManagementClientOptions` or `ManagementApiClient` with a pre-obtained token [\#964](https://github.com/auth0/auth0.net/pull/964) ([kailash-b](https://github.com/kailash-b))
- Request types renamed from `*CreateRequest`/`*UpdateRequest` to `*RequestContent` naming convention [\#964](https://github.com/auth0/auth0.net/pull/964) ([kailash-b](https://github.com/kailash-b))
- Response types renamed from domain objects (e.g., `User`) to `*ResponseContent` naming convention [\#964](https://github.com/auth0/auth0.net/pull/964) ([kailash-b](https://github.com/kailash-b))
- Pagination changed from `IPagedList<T>` with `PaginationInfo` to `Pager<T>` with built-in parameters [\#964](https://github.com/auth0/auth0.net/pull/964) ([kailash-b](https://github.com/kailash-b))
- Exception handling changed from `ErrorApiException`/`RateLimitApiException` to typed exceptions (`NotFoundError`, `TooManyRequestsError`, etc.) [\#964](https://github.com/auth0/auth0.net/pull/964) ([kailash-b](https://github.com/kailash-b))
- Namespace imports changed from `Auth0.ManagementApi.Models` to `Auth0.ManagementApi` and `Auth0.ManagementApi.Core` [\#964](https://github.com/auth0/auth0.net/pull/964) ([kailash-b](https://github.com/kailash-b))
- Dropped .NET 8 as a build-time dependency while maintaining full runtime support [\#927](https://github.com/auth0/auth0.net/pull/927) ([kailash-b](https://github.com/kailash-b))

**Breaking Changes**

This release contains breaking changes to client initialization, request/response types, method signatures, serialization, and exception handling. **All existing v7 Management API code will require updates to work with v8.** See the [V8 Migration Guide](https://github.com/auth0/auth0.net/blob/master/V8_MIGRATION_GUIDE.md) for detailed upgrade instructions.

**Supported Platforms**
- .NET 8.0+
- .NET Framework 4.6.2+
- .NET Standard 2.0+

## [8.0.0-beta.1](https://github.com/auth0/auth0.net/tree/8.0.0-beta.1) (2026-03-02)
[Full Changelog](https://github.com/auth0/auth0.net/compare/mgmt-8.0.0-beta.0...mgmt-8.0.0-beta.1)

**Added**
- Generated the SDK against the latest available spec.

**Changed**
- Dropped compile time support for .NET 8.0. 

**Fixed**
- Issue with rendering summary docs for some methods/classes.
- Refactored automatic token management wrapper to support custom token providers and asynchronous token acquisition. [\#926](https://github.com/auth0/auth0.net/pull/926) ([kailash-b](https://github.com/kailash-b))

## [mgmt-7.46.0](https://github.com/auth0/auth0.net/tree/mgmt-7.46.0) (2026-03-26)
[Full Changelog](https://github.com/auth0/auth0.net/compare/mgmt-7.45.1...mgmt-7.46.0)

**Added**
- mgmt: Adds Checkpoint Pagination support for fetching CustomDomains [\#939](https://github.com/auth0/auth0.net/pull/939) ([kailash-b](https://github.com/kailash-b))
- mgmt: Add support for optional custom domain header on whitelisted endpoints [\#943](https://github.com/auth0/auth0.net/pull/943) ([kailash-b](https://github.com/kailash-b))

**Fixed**
- mgmt: Add async_approval_notification_channels property to client model [\#938](https://github.com/auth0/auth0.net/pull/938) ([trivm963](https://github.com/trivm963))

## [mgmt-7.45.1](https://github.com/auth0/auth0.net/tree/mgmt-7.45.1) (2026-03-05)
[Full Changelog](https://github.com/auth0/auth0.net/compare/mgmt-7.45.0...mgmt-7.45.1)

**Added**
- mgmt: Adds missing fields in Create/Update connections [\#929](https://github.com/auth0/auth0.net/pull/929) ([kailash-b](https://github.com/kailash-b))

## [mgmt-7.45.0](https://github.com/auth0/auth0.net/tree/mgmt-7.45.0) (2026-02-23)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.44.0...mgmt-7.45.0)

**Fixed**
- mgmt: Fixes an issue in parsing JobErrorDetails when the job returns an empty array [\#921](https://github.com/auth0/auth0.net/pull/921) ([kailash-b](https://github.com/kailash-b))

## [8.0.0-beta.0](https://github.com/auth0/auth0.net/tree/8.0.0-beta.0) (2026-02-04)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.44.0...mgmt-8.0.0-beta.0)

This is a major version update that represents a complete modernization of the Management API SDK architecture and developer experience. 

**What's New:**
- **OpenAPI-Generated SDK**: The Management API SDK is now generated from Auth0's OpenAPI specifications using Fern, ensuring consistency, accuracy, and easier maintenance going forward.
- **Automatic Token Management**: Introduced a new `ManagementClient` wrapper that handles token acquisition and refresh automatically using client credentials, eliminating the need for manual token management.
- **Improved Type Safety**: All API operations now use strongly typed request and response models with proper validation and clear naming conventions (`*RequestContent`, `*ResponseContent`, `*RequestParameters`).
- **Better Organization**: API operations are now organized into logical hierarchical sub-clients (e.g., `client.Users.Permissions`, `client.Users.Roles`, `client.Organizations.Members`) for better discoverability and cleaner code.
- **Enhanced Exception Handling**: Unified exception hierarchy based on `ManagementApiException` with specific exception types for different HTTP status codes (`NotFoundError`, `BadRequestError`, `TooManyRequestsError`, etc.).
- **New Features**:
  - Raw response access via `.WithRawResponse()` for accessing status codes, headers, and other HTTP metadata
  - `Optional<T>` type for distinguishing between undefined and explicitly null values in PATCH operations
  - Built-in pagination support with async enumeration
  - Comprehensive interfaces for dependency injection and testing

**Breaking Changes:**

This is a major version with breaking changes to client initialization, request/response types, method signatures, and exception handling. All existing v7 Management API code will require updates to work with v8. The Authentication API (`Auth0.AuthenticationApi`) remains unchanged and fully compatible.

**Migration Guide:**

Please refer to the comprehensive migration guide at [V8_MIGRATION_GUIDE.md](https://github.com/auth0/auth0.net/blob/master/V8_MIGRATION_GUIDE.md) which includes side-by-side examples and detailed mappings from v7 to v8.

**Changed**
- Adds v8 for ManagementApi [\#911](https://github.com/auth0/auth0.net/pull/911) ([kailash-b](https://github.com/kailash-b))

## [7.44.0](https://github.com/auth0/auth0.net/tree/7.44.0) (2026-01-29)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.43.1...7.44.0)

**Added**
- feat(mgmt): Adds support to manage App Access configuration [\#904](https://github.com/auth0/auth0.net/pull/904) ([kailash-b](https://github.com/kailash-b))

## [7.43.1](https://github.com/auth0/auth0.net/tree/7.43.1) (2026-01-15)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.43.0...7.43.1)

**Added**
- Updates ClientApplicationType Enum to include newly added app_types [\#901](https://github.com/auth0/auth0.net/pull/901) ([kailash-b](https://github.com/kailash-b))

## [7.43.0](https://github.com/auth0/auth0.net/tree/7.43.0) (2025-12-05)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.42.0...7.43.0)

**Added**
- Adds support for managing DPoP configuration [\#891](https://github.com/auth0/auth0.net/pull/891) ([kailash-b](https://github.com/kailash-b))

**Fixed**
- Make OrganizationMember.Roles nullable [\#895](https://github.com/auth0/auth0.net/pull/895) ([g1n93r](https://github.com/g1n93r))

**Security**
- Bump actions/checkout from `v5` to `v6` [\#896](https://github.com/auth0/auth0.net/pull/896) ([kailash-b](https://github.com/kailash-b))
- Bump `System.IdentityModel.Tokens.Jwt` to `8.15.0` [\#896](https://github.com/auth0/auth0.net/pull/896) ([kailash-b](https://github.com/kailash-b))
- Bump `Microsoft.IdentityModel.Protocols.OpenIdConnect` to `8.15.0` [\#896](https://github.com/auth0/auth0.net/pull/896) ([kailash-b](https://github.com/kailash-b))
- Bump `Newtonsoft.Json` from `13.0.3` to `13.0.4` [\#889](https://github.com/auth0/auth0.net/pull/889) ([kailash-b](https://github.com/kailash-b))

## [7.42.0](https://github.com/auth0/auth0.net/tree/7.42.0) (2025-10-09)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.41.0...7.42.0)

**Added**
- Adds support to manage Native to SSO configuration on clients [\#885](https://github.com/auth0/auth0.net/pull/885) ([kailash-b](https://github.com/kailash-b))

## [7.41.0](https://github.com/auth0/auth0.net/tree/7.41.0) (2025-09-15)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.40.0...7.41.0)

**Added**
- Adds support for getting connections enabled for a specific client [\#877](https://github.com/auth0/auth0.net/pull/877) ([mikejr83](https://github.com/mikejr83) / [kailash-b](https://github.com/kailash-b))
- Adds CancellationToken parameter in IUsersClient.DeleteAsync [\#873](https://github.com/auth0/auth0.net/pull/873) ([kailash-b](https://github.com/kailash-b))

**Fixed**
- Allowing TokenLifeType to be null [\#878](https://github.com/auth0/auth0.net/pull/878) ([chris31389](https://github.com/chris31389) / [kailash-b](https://github.com/kailash-b))
- Fix inconsistent naming in Organizations.DeleteMemberAsync [\#876](https://github.com/auth0/auth0.net/pull/876) ([kailash-b](https://github.com/kailash-b))

**Security**
- Upgrade Dependencies [\#879](https://github.com/auth0/auth0.net/pull/879) ([kailash-b](https://github.com/kailash-b))

## [7.40.0](https://github.com/auth0/auth0.net/tree/7.40.0) (2025-08-13)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.39.0...7.40.0)

**Added**
- Add support for DomainAliasesConfig in SelfService SSO create request [\#847](https://github.com/auth0/auth0.net/pull/847) ([kailash-b](https://github.com/kailash-b))

**Deprecated**
- feat: Deprecate GetImpersonationUrlAsync [\#839](https://github.com/auth0/auth0.net/pull/839) ([kailash-b](https://github.com/kailash-b))

**Fixed**
- fix: Use case-insensitive string comparer for HTTP header parsing [\#857](https://github.com/auth0/auth0.net/pull/857) ([mikejr83](https://github.com/mikejr83))

**Security**
- deps: Bump `Microsoft.IdentityModel.Protocols.OpenIdConnect` and `System.IdentityModel.Tokens.Jwt` to 8.13.0 [\#846](https://github.com/auth0/auth0.net/pull/846) ([kailash-b](https://github.com/kailash-b))
- deps: Upgrade dependencies [\#841](https://github.com/auth0/auth0.net/pull/841) ([kailash-b](https://github.com/kailash-b))

## [7.39.0](https://github.com/auth0/auth0.net/tree/7.39.0) (2025-07-07)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.38.0...7.39.0)

**Added**
- feature: Add support for managing Network ACLs [\#828](https://github.com/auth0/auth0.net/pull/828) ([kailash-b](https://github.com/kailash-b))

**Changed**
- fix: data-type from `int` to `float` for Branding related configs [\#824](https://github.com/auth0/auth0.net/pull/824) ([kailash-b](https://github.com/kailash-b))

**Security**
- chore: Upgrade version of `System.IdentityModel.Tokens.Jwt` and `Microsoft.IdentityModel.Protocols.OpenIdConnect` [\#825](https://github.com/auth0/auth0.net/pull/825) ([kailash-b](https://github.com/kailash-b))

## [7.38.0](https://github.com/auth0/auth0.net/tree/7.38.0) (2025-06-23)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.37.0...7.38.0)

**Added**
- Add support for `v2/jobs/get-errors` API [\#819](https://github.com/auth0/auth0.net/pull/819) ([kailash-b](https://github.com/kailash-b))
- Use Polysharp to take advantage of latest language features [\#813](https://github.com/auth0/auth0.net/pull/813) ([kailash-b](https://github.com/kailash-b))

**Deprecated**
- Deprecate `EnabledClients` in `Connections` in favour of Get and Update EnabledClients [\#821](https://github.com/auth0/auth0.net/pull/821) ([kailash-b](https://github.com/kailash-b))

**Fixed**
- Fix query generation in GetAllAsync [\#820](https://github.com/auth0/auth0.net/pull/820) ([kailash-b](https://github.com/kailash-b))

## [7.37.0](https://github.com/auth0/auth0.net/tree/7.37.0) (2025-05-30)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.36.0...7.37.0)

**Added**
- Allow monitoring Token Quota limits on every M2M authentication call [\#808](https://github.com/auth0/auth0.net/pull/808) ([kailash-b](https://github.com/kailash-b))
- Add support for Delete authenticators registered to a user [\#810](https://github.com/auth0/auth0.net/pull/810) ([kailash-b](https://github.com/kailash-b))
- Adds missing fields in Tenant Settings and Tenant flags [\#809](https://github.com/auth0/auth0.net/pull/809) ([kailash-b](https://github.com/kailash-b))
- Adds support to update Token Quota at different levels [\#805](https://github.com/auth0/auth0.net/pull/805) ([kailash-b](https://github.com/kailash-b))

**Changed**
- Change `scope` from `string` to `dynamic` in `LogEntry` [\#811](https://github.com/auth0/auth0.net/pull/811) ([kailash-b](https://github.com/kailash-b))

**Fixed**
- Fix typo in `RelyingPartyIdentifier` [\#812](https://github.com/auth0/auth0.net/pull/812) ([kailash-b](https://github.com/kailash-b))

## [7.36.0](https://github.com/auth0/auth0.net/tree/7.36.0) (2025-04-10)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.35.0...7.36.0)

**Added**
- Adds support to Enroll / Verify / List / Challenge / Delete Multi Factor Authenticators [\#798](https://github.com/auth0/auth0.net/pull/798) ([czf](https://github.com/czf) / [kailash-b](https://github.com/kailash-b))
- Adds missing backchannel logout initiators [\#796](https://github.com/auth0/auth0.net/pull/796) ([dmarjoram](https://github.com/dmarjoram))

**Fixed**
- Fix for PasswordlessEmailRequest passing literal NULL when no client_secre… [\#800](https://github.com/auth0/auth0.net/pull/800) ([kailash-b](https://github.com/kailash-b))

## [7.35.0](https://github.com/auth0/auth0.net/tree/7.35.0) (2025-03-24)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.34.0...7.35.0)

**Added**
- Add missing fields in SelfServiceSso config [\#793](https://github.com/auth0/auth0.net/pull/793) ([kll2105](https://github.com/kll2105))
- Adds support for email verification_method in ConnectionOptions [\#792](https://github.com/auth0/auth0.net/pull/792) ([hdmoreland](https://github.com/hdmoreland))
- Support for LogFilterStream [\#791](https://github.com/auth0/auth0.net/pull/791) ([iamsushantk](https://github.com/iamsushantk))

## [7.34.0](https://github.com/auth0/auth0.net/tree/7.34.0) (2025-02-19)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.33.0...7.34.0)

**Added**
- Adding support for managing branding theme [\#784](https://github.com/auth0/auth0.net/pull/784) ([kailash-b](https://github.com/kailash-b))
- Add support for managing Branding Phone Notification Templates [\#783](https://github.com/auth0/auth0.net/pull/783) ([kailash-b](https://github.com/kailash-b))
- Add support for managing Branding Phone Provider settings [\#780](https://github.com/auth0/auth0.net/pull/780) ([kailash-b](https://github.com/kailash-b))

**Fixed**
- Update ChangeLog with for v7.30.0 [\#782](https://github.com/auth0/auth0.net/pull/782) ([kailash-b](https://github.com/kailash-b))

## [7.33.0](https://github.com/auth0/auth0.net/tree/7.33.0) (2025-02-05)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.32.0...7.33.0)

**Added**
- Adds support for managing SNS configuration - Push Notification - MFA policies [\#775](https://github.com/auth0/auth0.net/pull/775) ([kailash-b](https://github.com/kailash-b))
- Update documentation to clarify LoginHint.Issuer field usage in CIBA context [\#773](https://github.com/auth0/auth0.net/pull/773) ([kailash-b](https://github.com/kailash-b))
- Add support for /guardian end-points [\#771](https://github.com/auth0/auth0.net/pull/771) ([kailash-b](https://github.com/kailash-b))

**Changed**
- Allow Optional AssignMembershipOnLogin field to be nullable [\#776](https://github.com/auth0/auth0.net/pull/776) ([kailash-b](https://github.com/kailash-b))

## [7.32.0](https://github.com/auth0/auth0.net/tree/7.32.0) (2025-01-22)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.31.0...7.32.0)

**Added**
- Add support to manage /flows endpoints [\#765](https://github.com/auth0/auth0.net/pull/765) ([kailash-b](https://github.com/kailash-b))
- Add support to Update a Custom Domain [\#763](https://github.com/auth0/auth0.net/pull/763) ([kailash-b](https://github.com/kailash-b))
- Adds CnameApiKey to CustomDomainVerificationResponse (#757) [\#764](https://github.com/auth0/auth0.net/pull/764) ([tmschlot](https://github.com/tmschlot))

**Fixed**
- Added missing user ID field in Device Credentials class [\#768](https://github.com/auth0/auth0.net/pull/768) ([Mohsens22](https://github.com/Mohsens22))
- Added missing fields to LogEntry (#766) [\#767](https://github.com/auth0/auth0.net/pull/767) ([Mohsens22](https://github.com/Mohsens22))

## [7.31.0](https://github.com/auth0/auth0.net/tree/7.31.0) (2025-01-08)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.30.0...7.31.0)

**Added**
- Adds support for managing Forms [\#760](https://github.com/auth0/auth0.net/pull/760) ([kailash-b](https://github.com/kailash-b))
- Adds support for CIBA [\#755](https://github.com/auth0/auth0.net/pull/755) ([kailash-b](https://github.com/kailash-b))

## [7.30.0](https://github.com/auth0/auth0.net/tree/7.30.0) (2024-11-28)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.29.0...7.30.0)

**Added**
- Adds support for managing custom-text and partial-prompts [\#749](https://github.com/auth0/auth0.net/pull/749) ([kailash-b](https://github.com/kailash-b))
- Adds support for Self-Service-Profile endpoints [\#747](https://github.com/auth0/auth0.net/pull/747) ([kailash-b](https://github.com/kailash-b))
- Support PhoneNumber as a flexible identifier [\#746](https://github.com/auth0/auth0.net/pull/746) ([kailash-b](https://github.com/kailash-b))

**Changed**
- Adds Checkpoint Pagination support for fetching all connections [\#752](https://github.com/auth0/auth0.net/pull/752) ([kailash-b](https://github.com/kailash-b))

Note this change can cause compilation errors (ambiguous invocation) in cases where the code was calling `GetAllAsync` method in `ConnectionsClient` with only the first parameter. The users are recommended to choose the pagination explicitly after going through the recommendations in the [documentation](https://auth0.com/docs/api/management/v2/connections/get-connections)

## [7.29.0](https://github.com/auth0/auth0.net/tree/7.29.0) (2024-11-08)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.28.0...7.29.0)

**Added**
- Adds support for CYOK end-points [\#744](https://github.com/auth0/auth0.net/pull/744) ([kailash-b](https://github.com/kailash-b))
- Adds support for BYOK end-points [\#743](https://github.com/auth0/auth0.net/pull/743) ([kailash-b](https://github.com/kailash-b))
- Adds missing EmailTemplate types [\#742](https://github.com/auth0/auth0.net/pull/742) ([kailash-b](https://github.com/kailash-b))
- Support CheckPointPagination for fetching all clients [\#741](https://github.com/auth0/auth0.net/pull/741) ([kailash-b](https://github.com/kailash-b))
- Adds Integration information in Actions response [\#740](https://github.com/auth0/auth0.net/pull/740) ([kailash-b](https://github.com/kailash-b))

## [7.28.0](https://github.com/auth0/auth0.net/tree/7.28.0) (2024-10-25)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.27.0...7.28.0)

**Added**
- Adds support for HRI [\#738](https://github.com/auth0/auth0.net/pull/738) ([kailash-b](https://github.com/kailash-b))
- Adds support for session management and refresh-tokens [\#737](https://github.com/auth0/auth0.net/pull/737) ([kailash-b](https://github.com/kailash-b))
- Organization support for client credentials [\#733](https://github.com/auth0/auth0.net/pull/733) ([kailash-b](https://github.com/kailash-b))

## [7.27.0](https://github.com/auth0/auth0.net/tree/7.27.0) (2024-09-30)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.26.2...7.27.0)

**Added**
- Add support for Managing SCIM configuration [\#726](https://github.com/auth0/auth0.net/pull/726) ([kailash-b](https://github.com/kailash-b))
- Adds 'is_signup_enabled' for OrganisationConnection [\#724](https://github.com/auth0/auth0.net/pull/724) ([kailash-b](https://github.com/kailash-b))

**Fixed**
- Fixes issue where SendInvitationEmail is not defaulting to True [\#728](https://github.com/auth0/auth0.net/pull/728) ([kailash-b](https://github.com/kailash-b))

## [7.26.2](https://github.com/auth0/auth0.net/tree/7.26.2) (2024-04-03)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.26.1...7.26.2)

**Changed**
- Add show_as_button to organizations connection [\#706](https://github.com/auth0/auth0.net/pull/706) ([jpealing-fiscaltec](https://github.com/jpealing-fiscaltec))
- Update LogStreamType to include all types [\#713](https://github.com/auth0/auth0.net/pull/713) ([frederikprijck](https://github.com/frederikprijck))
- Support JWT Access Token Profile values in TokenDialect [\#714](https://github.com/auth0/auth0.net/pull/714) ([stevehobbsdev](https://github.com/stevehobbsdev))

## [7.26.1](https://github.com/auth0/auth0.net/tree/7.26.1) (2024-01-11)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.26.0...7.26.1)

**Fixed**
- Do not crash when User.Locale and UserInfo.Locale are an object [\#699](https://github.com/auth0/auth0.net/pull/699) ([frederikprijck](https://github.com/frederikprijck))
- Ensure AsyncAgedCache is correctly updated [\#693](https://github.com/auth0/auth0.net/pull/693) ([frederikprijck](https://github.com/frederikprijck))

## [7.26.0](https://github.com/auth0/auth0.net/tree/7.26.0) (2023-12-21)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.25.1...7.26.0)

**Changed**
- Target .NET Framework 4.6.2 instead of 4.5.2 [\#687](https://github.com/auth0/auth0.net/pull/687) ([frederikprijck](https://github.com/frederikprijck))

**Note:** This release drops support for .NET Framework 4.5.2, 4.6.0 and 4.6.1, [which have no longer been supported by Microsoft since April 2022](https://learn.microsoft.com/en-us/lifecycle/products/microsoft-net-framework?branch=live).

## [7.25.1](https://github.com/auth0/auth0.net/tree/7.25.1) (2023-12-14)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.25.0...7.25.1)

**Added**
- Add OIDC back channel logout [\#682](https://github.com/auth0/auth0.net/pull/682) ([mfolker-sage](https://github.com/mfolker-sage))

## [7.25.0](https://github.com/auth0/auth0.net/tree/7.25.0) (2023-11-28)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.24.0...7.25.0)

**Added**
- Add support for Pushed Authorization Request [\#677](https://github.com/auth0/auth0.net/pull/677) ([frederikprijck](https://github.com/frederikprijck))

**Fixed**
- Ensure external_id is defined as string instead of int [\#679](https://github.com/auth0/auth0.net/pull/679) ([frederikprijck](https://github.com/frederikprijck))
- Add Grants to IManagementApiClient [\#681](https://github.com/auth0/auth0.net/pull/681) ([pabrodez](https://github.com/pabrodez))

## [7.24.0](https://github.com/auth0/auth0.net/tree/7.24.0) (2023-11-08)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.23.1...7.24.0)

**Added**
- Add Organizations in Client Credentials [\#673](https://github.com/auth0/auth0.net/pull/673) ([frederikprijck](https://github.com/frederikprijck))

## [7.23.1](https://github.com/auth0/auth0.net/tree/7.23.1) (2023-10-25)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.23.0...7.23.1)

**Changed**
- Add customize_mfa_in_postlogin_action to TenantSettings [\#670](https://github.com/auth0/auth0.net/pull/670) ([frederikprijck](https://github.com/frederikprijck))
- Add passkey properties to AuthenticationMethod [\#669](https://github.com/auth0/auth0.net/pull/669) ([frederikprijck](https://github.com/frederikprijck))

## [7.23.0](https://github.com/auth0/auth0.net/tree/7.23.0) (2023-10-19)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.22.3...7.23.0)

**Added**
- Add roles to OrganizationMember [\#661](https://github.com/auth0/auth0.net/pull/661) ([frederikprijck](https://github.com/frederikprijck))
- Add fields to Organizations Get All Members [\#660](https://github.com/auth0/auth0.net/pull/660) ([frederikprijck](https://github.com/frederikprijck))
- Add external_id on Job [\#658](https://github.com/auth0/auth0.net/pull/658) ([frederikprijck](https://github.com/frederikprijck))
- Add show_as_button to ConnectionBase.cs [\#647](https://github.com/auth0/auth0.net/pull/647) ([dylanAtWork](https://github.com/dylanAtWork))

**Changed**
- Move IsDomainConnection down into ConnectionBase [\#656](https://github.com/auth0/auth0.net/pull/656) ([amummaprojectmanager](https://github.com/amummaprojectmanager))

## [7.22.3](https://github.com/auth0/auth0.net/tree/7.22.3) (2023-08-29)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.22.2...7.22.3)

**Changed**
- added generic get/set metadata methods on UserBase [\#646](https://github.com/auth0/auth0.net/pull/646) ([MichaelPruefer](https://github.com/MichaelPruefer))

## [7.22.2](https://github.com/auth0/auth0.net/tree/7.22.2) (2023-08-14)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.22.1...7.22.2)

**Changed**
- Support providing Organization when resetting password [\#635](https://github.com/auth0/auth0.net/pull/635) ([frederikprijck](https://github.com/frederikprijck))
- Add cross_origin_authentication on Clients [\#643](https://github.com/auth0/auth0.net/pull/643) ([frederikprijck](https://github.com/frederikprijck))

## [7.22.1](https://github.com/auth0/auth0.net/tree/7.22.1) (2023-07-28)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.22.0...7.22.1)

**Changed**
- Add Name to Org Update Request [\#639](https://github.com/auth0/auth0.net/pull/639) ([amummaprojectmanager](https://github.com/amummaprojectmanager))

**Fixed**
- Add post_login_prompt to OrganizationRequireBehavior [\#637](https://github.com/auth0/auth0.net/pull/637) ([frederikprijck](https://github.com/frederikprijck))

## [7.22.0](https://github.com/auth0/auth0.net/tree/7.22.0) (2023-07-19)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.21.1...7.22.0)

**Added**
- Add Grants endpoint [\#633](https://github.com/auth0/auth0.net/pull/633) ([frederikprijck](https://github.com/frederikprijck))
- Support Organization Name [\#631](https://github.com/auth0/auth0.net/pull/631) ([frederikprijck](https://github.com/frederikprijck))

## [7.21.1](https://github.com/auth0/auth0.net/tree/7.21.1) (2023-07-03)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.21.0...7.21.1)

**Fixed**
- Add ClientId to EmailVerificationTicket [\#629](https://github.com/auth0/auth0.net/pull/629) ([bellascalzi1](https://github.com/bellascalzi1))

## [7.21.0](https://github.com/auth0/auth0.net/tree/7.21.0) (2023-06-05)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.20.0...7.21.0)

**Added**
- Add support for Client Credentials endpoint support in Management API [\#607](https://github.com/auth0/auth0.net/pull/607) ([frederikprijck](https://github.com/frederikprijck))
- Added cancellation token to device credentials request [\#619](https://github.com/auth0/auth0.net/pull/619) ([msmolka](https://github.com/msmolka))

## [7.20.0](https://github.com/auth0/auth0.net/tree/7.20.0) (2023-05-16)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.19.1...7.20.0)

**Added**
- Added revoke refresh token endpoint support [\#617](https://github.com/auth0/auth0.net/pull/617) ([msmolka](https://github.com/msmolka))

## [7.19.1](https://github.com/auth0/auth0.net/tree/7.19.1) (2023-04-25)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.19.0...7.19.1)

**Changed**
- Move IDisposable to IAuthenticationApiClient [\#611](https://github.com/auth0/auth0.net/pull/611) ([frederikprijck](https://github.com/frederikprijck))

## [7.19.0](https://github.com/auth0/auth0.net/tree/7.19.0) (2023-03-13)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.18.0...7.19.0)

**Added**
- Add Factor Management Endpoints [\#608](https://github.com/auth0/auth0.net/pull/608) ([frederikprijck](https://github.com/frederikprijck))

## [7.18.0](https://github.com/auth0/auth0.net/tree/7.18.0) (2023-01-18)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.17.4...7.18.0)

**Added**
- Add support for Client Assertion [\#605](https://github.com/auth0/auth0.net/pull/605) ([frederikprijck](https://github.com/frederikprijck))
- Add support for the connection status API [\#601](https://github.com/auth0/auth0.net/pull/601) ([Hawxy](https://github.com/Hawxy))

## [7.17.4](https://github.com/auth0/auth0.net/tree/7.17.4) (2022-10-17)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.17.3...7.17.4)

**Changed**
- Rework IdTokenValidator to be able to use a proxy [\#596](https://github.com/auth0/auth0.net/pull/596) ([frederikprijck](https://github.com/frederikprijck))
- Add support for Ephemeral sessions [\#593](https://github.com/auth0/auth0.net/pull/593) ([frederikprijck](https://github.com/frederikprijck))

## [7.17.3](https://github.com/auth0/auth0.net/tree/7.17.3) (2022-10-03)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.17.2...7.17.3)

**Changed**
- [SDK-3641] Support stage property in Breached Password Detection configuration [\#591](https://github.com/auth0/auth0.net/pull/591) ([ewanharris](https://github.com/ewanharris))

## [7.17.2](https://github.com/auth0/auth0.net/tree/7.17.2) (2022-09-12)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.17.1...7.17.2)

**Changed**
- Support EnabledConnections in OrganizationCreateRequest [\#585](https://github.com/auth0/auth0.net/pull/585) ([ssurowiec](https://github.com/ssurowiec))

## [7.17.1](https://github.com/auth0/auth0.net/tree/7.17.1) (2022-09-12)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.17.0...7.17.1)

**Fixed**
- Moving IDisposable on to IManagementApiClient [\#581](https://github.com/auth0/auth0.net/pull/581) ([kevbite](https://github.com/kevbite))

## [7.17.0](https://github.com/auth0/auth0.net/tree/7.17.0) (2022-07-26)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.16.1...7.17.0)

**Added**
- Add interfaces for Management Clients [\#569](https://github.com/auth0/auth0.net/pull/569) ([DerKobe](https://github.com/derkobe))

## [7.16.1](https://github.com/auth0/auth0.net/tree/7.16.1) (2022-07-12)
[Full Changelog](https://github.com/auth0/auth0.net/compare/7.16.0...7.16.1)

**Changed**
- Add display_name to ConnectionCreateRequest and ConnectionUpdateRequest [\#573](https://github.com/auth0/auth0.net/pull/573) ([rinkeb](https://github.com/rinkeb))

## [release-7.16.0](https://github.com/auth0/auth0.net/tree/release-7.16.0) (2022-05-03)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.15.0...release-7.16.0)

**Changed**
- Add ProvisioningTicketUrl [\#562](https://github.com/auth0/auth0.net/pull/562) ([zzanol](https://github.com/zzanol))

**Security**
- [Snyk] Security upgrade Newtonsoft.Json from 12.0.3 to 13.0.1 [\#560](https://github.com/auth0/auth0.net/pull/560) ([crew-security](https://github.com/crew-security))
- [Snyk] Security upgrade Microsoft.IdentityModel.Protocols.OpenIdConnect from 5.6.0 to 6.5.0 [\#559](https://github.com/auth0/auth0.net/pull/559) ([snyk-bot](https://github.com/snyk-bot))

## [release-7.15.0](https://github.com/auth0/auth0.net/tree/release-7.15.0) (2022-03-04)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.14.0...release-7.15.0)

**Added**
- Add support for Rules Configs endpoints  [\#552](https://github.com/auth0/auth0.net/pull/552) ([caldwell0414](https://github.com/caldwell0414))

**Changed**
- Add ID Token validation to device-code and passwordless  [\#553](https://github.com/auth0/auth0.net/pull/553) ([frederikprijck](https://github.com/frederikprijck))

**Note** that with this release, ID Token validation has been added when retrieving a token using any of the Device Code or Passwordless flows.
There might be a rare occasion where this could break your application, in the situation where you are using invalid ID Tokens.
However, typically this should not cause any issues as ID Tokens are supposed to be valid. If they aren't, you probably want to get notified about it as soon as possible.

Prior to this change, those methods would return the tokens without checking the validaty of your ID Token.
However, given the fact that this should realy be an edge case, and we believe it's a good idea to inform you about invalid tokens sooner rather than later, we decided to introduce this change in a minor release.

## [release-7.14.0](https://github.com/auth0/auth0.net/tree/release-7.14.0) (2022-02-15)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.13.0...release-7.14.0)

**Added**
- Implement Attack Protection Endpoints [\#547](https://github.com/auth0/auth0.net/pull/547) ([frederikprijck](https://github.com/frederikprijck))

## [release-7.13.0](https://github.com/auth0/auth0.net/tree/release-7.13.0) (2022-02-11)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.12.1...release-7.13.0)

**Added**
- Retrieve and Update the Enabled Phone Factors [\#544](https://github.com/auth0/auth0.net/pull/544) ([frederikprijck](https://github.com/frederikprijck))

## [release-7.12.1](https://github.com/auth0/auth0.net/tree/release-7.12.1) (2022-01-07)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.12.0...release-7.12.1)

**Changed**
- Increase delay between subsequent retries [\#540](https://github.com/auth0/auth0.net/pull/540) ([frederikprijck](https://github.com/frederikprijck))

**Fixed**
- add webauthn-* enrollment auth methods [\#539](https://github.com/auth0/auth0.net/pull/539) ([frederikprijck](https://github.com/frederikprijck))
- Support updating all guardian factors [\#536](https://github.com/auth0/auth0.net/pull/536) ([frederikprijck](https://github.com/frederikprijck))

## [release-7.12.0](https://github.com/auth0/auth0.net/tree/release-7.12.0) (2021-10-27)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.11.0...release-7.12.0)

**Added**
- Support setting access token after instantiation of ManagementApiClient [\#532](https://github.com/auth0/auth0.net/pull/532) ([mfolker](https://github.com/mfolker))
- Add auth0-forwarded-for header to passwordless sms authentication for… [\#530](https://github.com/auth0/auth0.net/pull/530) ([rhyswilliamszip](https://github.com/rhyswilliamszip))

## [release-7.11.0](https://github.com/auth0/auth0.net/tree/release-7.11.0) (2021-10-01)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.10.0...release-7.11.0)

**Added**
- Add Keys Endpoints [\#527](https://github.com/auth0/auth0.net/pull/527) ([colinbobolin](https://github.com/colinbobolin))
- Added Prompt Client to Management API SDK [\#522](https://github.com/auth0/auth0.net/pull/522) ([hakuna-matata-in](https://github.com/hakuna-matata-in))

**Changed**
- [SDK-2548] Support unpaginated requests for some endpoints [\#525](https://github.com/auth0/auth0.net/pull/525) ([frederikprijck](https://github.com/frederikprijck))

## [release-7.10.0](https://github.com/auth0/auth0.net/tree/release-7.10.0) (2021-08-30)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.9.0...release-7.10.0)

**Added**
- Add support for Actions Management APIs [\#517](https://github.com/auth0/auth0.net/pull/517) ([frederikprijck](https://github.com/frederikprijck))

**Fixed**
- Ensure Checkpoint Pagination works when no next is returned [\#520](https://github.com/auth0/auth0.net/pull/520) ([frederikprijck](https://github.com/frederikprijck))

## [release-7.9.0](https://github.com/auth0/auth0.net/tree/release-7.9.0) (2021-08-24)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.8.1...release-7.9.0)

**Added**
- Add cancellation token support [\#513](https://github.com/auth0/auth0.net/pull/513) ([hawxy](https://github.com/hawxy))
- Implement automatic rate-limit handling [\#512](https://github.com/auth0/auth0.net/pull/512) ([frederikprijck](https://github.com/frederikprijck))
- Add connection property to OrganizationConnection [\#511](https://github.com/auth0/auth0.net/pull/511) ([frederikprijck](https://github.com/frederikprijck))
- Update pagination interface to support 'from' and 'take' checkpoint pagination parameters [\#507](https://github.com/auth0/auth0.net/pull/514) ([evansims](https://github.com/evansims))

**Fixed**
- GetAllMemberRolesAsync should return a list of Role instances [\#514](https://github.com/auth0/auth0.net/pull/514) ([frederikprijck](https://github.com/frederikprijck))
- Ensure CustomDomainVerification.Methods can be serialized [\#509](https://github.com/auth0/auth0.net/pull/509) ([frederikprijck](https://github.com/frederikprijck))

**Note**: In the situation where you are providing your own implementation for `IManagementConnection` or `IAuthenticationConnection`, upgrading to `7.9.0` will require changing your implementations to also include the optional `CancellationToken` parameters.

## [release-7.8.1](https://github.com/auth0/auth0.net/tree/release-7.8.1) (2021-07-07)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.8.0...release-7.8.1)

**Fixed**
- Make GuardianFactor serialization a bit more resilient to new factor names [\#504](https://github.com/auth0/auth0.net/pull/504) ([frederikprijck](https://github.com/frederikprijck))
- Set ClientSecret if defined when using PKCE [\#503](https://github.com/auth0/auth0.net/pull/503) ([frederikprijck](https://github.com/frederikprijck))

## [release-7.8.0](https://github.com/auth0/auth0.net/tree/release-7.8.0) (2021-04-02)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.7.0...release-7.8.0)

**Added**
- [SDK-2438] Add support for Organizations in Management API [\#489](https://github.com/auth0/auth0.net/pull/489) ([frederikprijck](https://github.com/frederikprijck))

## [release-7.7.0](https://github.com/auth0/auth0.net/tree/release-7.7.0) (2021-03-23)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.6.1...release-7.7.0)

**Added**
- [SDK-2400] Add support for Organizations [\#486](https://github.com/auth0/auth0.net/pull/486) ([frederikprijck](https://github.com/frederikprijck))

## [release-7.6.1](https://github.com/auth0/auth0.net/tree/release-7.6.1) (2021-03-12)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.6.0...release-7.6.1)

**Changed**
- Add ApiError to RateLimitException to access the response body [\#480](https://github.com/auth0/auth0.net/pull/480) ([fernandozpiccin](https://github.com/fernandozpiccin))

## [release-7.6.0](https://github.com/auth0/auth0.net/tree/release-7.6.0) (2021-02-15)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.5.1...release-7.6.0)

**Added**
- Adds support for /branding endpoints [\#475](https://github.com/auth0/auth0.net/pull/475) ([connorconway](https://github.com/connorconway))
- Adds support for /hooks endpoints [\#471](https://github.com/auth0/auth0.net/pull/471) ([connorconway](https://github.com/connorconway))

**Changed**
- Ensure await is using ConfigureAwait [\#474](https://github.com/auth0/auth0.net/pull/474) ([frederikprijck](https://github.com/frederikprijck))

## [release-7.5.1](https://github.com/auth0/auth0.net/tree/release-7.5.1) (2021-02-02)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.5.0...release-7.5.1)

**Changed**
- Sync Tenant Flags with API v2 [\#467](https://github.com/auth0/auth0.net/pull/467) ([frederikprijck](https://github.com/frederikprijck))
- Add ClientId to PasswordChangeTicketRequest [\#464](https://github.com/auth0/auth0.net/pull/464) ([frederikprijck](https://github.com/frederikprijck))

## [release-7.5.0](https://github.com/auth0/auth0.net/tree/release-7.5.0) (2021-01-21)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.4.0...release-7.5.0)

**Added**
- Add pagination to retrieving Device Credentials [\#460](https://github.com/auth0/auth0.net/pull/460) ([frederikprijck](https://github.com/frederikprijck))

## [release-7.4.0](https://github.com/auth0/auth0.net/tree/release-7.4.0) (2020-12-11)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.3.2...release-7.4.0)

**Added**
- Add Device Authorization flow [\#456](https://github.com/auth0/auth0.net/pull/456) ([acraven](https://github.com/acraven))

## [release-7.3.2](https://github.com/auth0/auth0.net/tree/release-7.3.2) (2020-11-13)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.3.1...release-7.3.2)

**Added**
- Allow creating and updating RefreshToken settings for Clients [\#451](https://github.com/auth0/auth0.net/pull/451) ([SamTheWizard](https://github.com/SamTheWizard))

## [release-7.3.1](https://github.com/auth0/auth0.net/tree/release-7.3.1) (2020-11-12)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.3.0...release-7.3.1)

**Fixed**
- Include WebAuthn Guardian Factory names [\#446](https://github.com/auth0/auth0.net/pull/446) ([frederikprijck](https://github.com/frederikprijck))

## [release-7.3.0](https://github.com/auth0/auth0.net/tree/release-7.3.0) (2020-10-23)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.2.0...release-7.3.0)

**Added**
- Complete passwordless API [\#438](https://github.com/auth0/auth0.net/pull/438) ([frederikprijck](https://github.com/frederikprijck))
- Implement the POST Job Users Export endpoint [\#436](https://github.com/auth0/auth0.net/pull/436) ([frederikprijck](https://github.com/frederikprijck))

## [release-7.2.0](https://github.com/auth0/auth0.net/tree/release-7.2.0)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.1.0...release-7.2.0)

- Support passing the Identity property to the payload sent to JobsClient.SendVerificationEmailAsync 
and TicketClient.CreateEmailVerificationTicketAsync in Auth0.ManagementApi
- Fix ConnectionsClient.GetAllAsync when trying to use multiple strategies in Auth0.ManagementApi
- Add Sources to the User's Permissions when using UserClient.GetPermissionsAsync in Auth0.ManagementApi.
The return type of the UserClient.GetPermissionsAsync method has been changed, 
so there might be use-cases where this is breaking your existing code base.
In case you are inheriting the UserClient and overriding the GetPermissionsAsync method, you will need to update your code
to ensure the return type matches the return type of the updated UserClient.GetPermissionsAsync method.

## [release-7.1.0](https://github.com/auth0/auth0.net/tree/release-7.1.0)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.0.9...release-7.1.0)

- Add support for Log Streams API in Auth0.ManagementApi

## [release-7.0.9](https://github.com/auth0/auth0.net/tree/release-7.0.9)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.0.8...release-7.0.9)

- Fix boolean casing on form post operations such as ImportUsersAsync so that upsert and sendCompletionEmail work.

## [release-7.0.8](https://github.com/auth0/auth0.net/tree/release-7.0.8)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.0.7...release-7.0.8)

- Add missing "connections" property on UserBlock class

## [release-7.0.7](https://github.com/auth0/auth0.net/tree/release-7.0.7)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.0.6...release-7.0.7)

- AuthenticationApiClient now respects path portions of the URI passed to the constructor.

## [release-7.0.6](https://github.com/auth0/auth0.net/tree/release-7.0.6)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.0.5...release-7.0.6)

- Force DateParseHandling of DateTime in JSON.NET serialization to avoid global setting.

## [release-7.0.5](https://github.com/auth0/auth0.net/tree/release-7.0.5)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.0.4...release-7.0.5)

- Use own JSON.NET serialization settings (avoids conflicts with changes to global)
- Fix Jobs ImportUsersAsync function, add new SendVerificationEmail setting.
- Add missing properties to Jobs class.
- Add client_secret support to passwordless authentication.

## [release-7.0.4](https://github.com/auth0/auth0.net/tree/release-7.0.4)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.0.3...release-7.0.4)

- Ensure JWKS keys are cached for the correct period.
- Raise RateLimitApiException on 429/TooManyRequests status code response.

## [release-7.0.3](https://github.com/auth0/auth0.net/tree/release-7.0.3)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.0.2...release-7.0.3)

- Fixed path encoding allowing ResourceServers.GetAsync to work with HTTP URLs #377
- Add support for extra error properties to faciliate mfa_required etc. #376

## [release-7.0.2](https://github.com/auth0/auth0.net/tree/release-7.0.2)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.0.1...release-7.0.2)

- Fixed a concurrency issue - missing ConfigureAwait(false) in HttpClient*Connections.

## [release-7.0.1](https://github.com/auth0/auth0.net/tree/release-7.0.1)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-7.0.0...release-7.0.1)

- Fixes request message disposal issue in HttpClient*Connection.GetAsync on .NET Framework 4.x

## [release-7.0.0](https://github.com/auth0/auth0.net/tree/release-7.0.0)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-6.5.6...release-7.0.0)

There are many breaking changes in this release. Please see our Migration Guide for v7 at
https://auth0.github.io/auth0.net/migrating.html

The summary of changes is:

- Authentication SDK includes new ID Token Validation. If your application uses HS256
signing you should set either SigningAlgorithm to SigningAlgorithm.HS256 on requests
you make to AuthenticationApiClient or switch to RS256 if your application is not confidential.

- Improved testing and mocking support. You can now mock `IAuthenticationConnection` /
`IManagementConnection` classes to provide local unit-testing functionality for
`AuthenticationApiClient` and `ManagementApiClient` respectively.

- Many classes moved namespace and assembly primarily ones in `Core` that were around paging.
Visual Studio should be able to suggest where classes you were using now reside.

- Disposal is now consistent. If `AuthenticationApiClient` or `ManagementApiClient` create a
connection for you they will manage its lifecycle. If you pass in a connection then it will be your
responsibility to manage it. This also applies to how `HttpClientAuthenticationConnection` and
`HttpClientManagementConnection` will only dispose of a `HttpClient` they create and not ones they
are given.

- Rate Limiting information is now only available on the `RateLimitApiException` which is raised when
the rate limit is exceeded.

- `ApiException` is now `ErrorApiException`. If you use the status code or error message on exception
you will need to switch to catching the later. The former is now a base class that does not have
this information but ensures any old catch `ApiException` will continue to catch rate limit
exceptions which also now inherit from this class.

- Microsoft recommends `HttpClient` is reused as much as possible.  Therefore you should use
dependency injection or inversion of control to ensure that either a single instance of
`AuthenticationApiClient` / `ManagementApiClient` or its connections `HttpClientXConnection` are
created to ensure sharing.  These classes are now thread-safe. You can additionally share
`HttpClient` objects between them if you wish by injecting it into the `HttpClientXConnection`
constructor.

- Connections now have DisplayName, Realms and IsDomainConnection properties.

## [release-6.5.6](https://github.com/auth0/auth0.net/tree/release-6.5.6)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-6.5.5...release-6.5.6)

- Fix sharing of ApiConnection objects (would keep expanding default Auth0-Client header)

## [release-6.5.5](https://github.com/auth0/auth0.net/tree/release-6.5.5)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-6.5.4...release-6.5.5)

- Signup API result now handles custom databases returning variations of "id" name
- Fix EnrollmentAuthMethod.Authenticator enum name
- ClientBase now has property for `initiate_login_uri`

## [release-6.5.4](https://github.com/auth0/auth0.net/tree/release-6.5.4)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-6.5.3...release-6.5.4)

SECURITY FIX for CVE-2019-16929. See https://github.com/auth0/auth0.net/blob/master/SECURITY-NOTICE.md#idtokenvalidator-public for more details.

## [release-6.5.3](https://github.com/auth0/auth0.net/tree/release-6.5.3)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-6.5.2...release-6.5.3)

WARNING: If you generate tokens in your project via System.IdentityModel.Tokens.Jwt
please read the important notice at https://github.com/auth0/auth0.net/issues/300

- Upgraded System.IdentityModel.Tokens.Jwt to 5.5 to fix incompatible kid
- Upgraded Microsoft.IdentityModel.Protocols.OpenIdConnect to 5.5
- Add ClientId to VerifyEmailJobRequest
- Updated all test dependencies (xunit, FluentAssertions, .NET Test SDK)
- Removed unused Console Workbench project

## [release-6.5.2](https://github.com/auth0/auth0.net/tree/release-6.5.2)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-6.5.1...release-6.5.2)

- UserClient.GetEnrollments now correctly passes user id.

## [release-6.5.1](https://github.com/auth0/auth0.net/tree/release-6.5.1)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-6.5.0...release-6.5.1)

- User and role permissions endpoints in UsersClient and RolesClient paging fix.

## [release-6.5.0](https://github.com/auth0/auth0.net/tree/release-6.5.0)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-6.4.0...release-6.5.0)

- Assembly is now strong-name-signed so it can be used by other strong-name-signed packages.
- NOTE: This is code signing only using a non-secret key. It is not authenticode or tamper protection.
- User and role permissions endpoints in UsersClient and RolesClient now correctly honoring paging.
- User model optional fields (CreatedAt, UpdatedAt, LastLogin) are now nullable.

## [release-6.4.0](https://github.com/auth0/auth0.net/tree/release-6.4.0)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-6.3.0...release-6.4.0)

- TenantSettings lifetimes are now double not integer.
- Added various Guardian-related endpoints on UserClient.

## [release-6.3.0](https://github.com/auth0/auth0.net/tree/release-6.3.0)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-6.2.0...release-6.3.0)

- Missing Tenant settings now available (device flow, Guardian MFA, Change Password, flags etc.

## [release-6.2.0](https://github.com/auth0/auth0.net/tree/release-6.2.0)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-6.1.0...release-6.2.0)

- Added client_id to GetDeviceCredentials response
- Added various user properties to UserUpdateRequest

## [release-6.1.0](https://github.com/auth0/auth0.net/tree/release-6.1.0)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-6.0.0...release-6.1.0)

- New user permission endpoints added to UsersClient
- New role permission endpoints added to RolesClient
- AuthenticationApiClient now implements IDisposable to dispose ApiConnection and HttpClient
- Added various new and missing properties to Resource Servers (ResourceServerBase)

## [release-6.0.0](https://github.com/auth0/auth0.net/tree/release-6.0.0)
[Full Changelog](https://github.com/auth0/auth0.net/compare/release-6.0.0...release-5.11.0)

- New GuardianClient for managing /guardian endpoints
- New RolesClient for managing /roles endpoints
- PasswordChangeTicket now has IncludeEmailInRedirect and MailEmailAsVerified
- ApiConnection now has Dispose to dispose the HttpClient it creates
- ManagementApiClient now has Dispose to dispose the ApiConnection it creates
- XML documentation tweaks
- Dependencies updated

BREAKING CHANGES
See our migration guide at https://github.com/auth0/auth0.net/blob/master/docs-source/migrating-to-v6.md

- All I*Client interfaces have been removed so adding endpoints is no longer breaking
- IManagementApi interface was removed so adding new clients is no longer breaking
- All non-paging GetAll methods have been removed
- DiagnosticsHeader/DiagnosticsComponent are no longer available

