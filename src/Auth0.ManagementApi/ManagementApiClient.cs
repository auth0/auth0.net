using Auth0.ManagementApi.Anomaly;
using Auth0.ManagementApi.AttackProtection;
using Auth0.ManagementApi.Core;
using Auth0.ManagementApi.Emails;
using Auth0.ManagementApi.Experimentation;
using Auth0.ManagementApi.Tenants;
using Auth0.ManagementApi.VerifiableCredentials;

namespace Auth0.ManagementApi;

public partial class ManagementApiClient : IManagementApiClient
{
    private readonly RawClient _client;

    public ManagementApiClient(string? token = null, ClientOptions? clientOptions = null)
    {
        clientOptions ??= new ClientOptions();
        if (clientOptions.TenantDomain != null)
        {
            var _tenantDomain = clientOptions.TenantDomain ?? "{TENANT}.auth0.com";
            if (!clientOptions.IsBaseUrlExplicitlySet)
            {
                clientOptions.BaseUrl = $"https://{_tenantDomain}/api/v2";
            }
            else if (clientOptions.BaseUrl == ManagementApiClientEnvironment.Default)
            {
                clientOptions.BaseUrl = $"https://{_tenantDomain}/api/v2";
            }
        }
        var platformHeaders = new Headers(new Dictionary<string, string>() { });
        foreach (var header in platformHeaders)
        {
            if (!clientOptions.Headers.ContainsKey(header.Key))
            {
                clientOptions.Headers[header.Key] = header.Value;
            }
        }
        var clientOptionsWithAuth = clientOptions.Clone();
        var authHeaders = new Headers(
            new Dictionary<string, string>() { { "Authorization", $"Bearer {token ?? ""}" } }
        );
        foreach (var header in authHeaders)
        {
            clientOptionsWithAuth.Headers[header.Key] = header.Value;
        }
        _client = new RawClient(clientOptionsWithAuth);
        Actions = new ActionsClient(_client);
        Agents = new AgentsClient(_client);
        Branding = new BrandingClient(_client);
        ClientGrants = new ClientGrantsClient(_client);
        ClientProfiles = new ClientProfilesClient(_client);
        Clients = new ClientsClient(_client);
        ConnectionProfiles = new ConnectionProfilesClient(_client);
        Connections = new ConnectionsClient(_client);
        CustomDomains = new CustomDomainsClient(_client);
        DeviceCredentials = new DeviceCredentialsClient(_client);
        EmailTemplates = new EmailTemplatesClient(_client);
        EventStreams = new EventStreamsClient(_client);
        Events = new EventsClient(_client);
        Flows = new FlowsClient(_client);
        Forms = new FormsClient(_client);
        UserGrants = new UserGrantsClient(_client);
        Groups = new GroupsClient(_client);
        Guardian = new GuardianClient(_client);
        Hooks = new HooksClient(_client);
        Jobs = new JobsClient(_client);
        LogStreams = new LogStreamsClient(_client);
        Logs = new LogsClient(_client);
        MetricStreams = new MetricStreamsClient(_client);
        NetworkAcls = new NetworkAclsClient(_client);
        OrganizationTemplates = new OrganizationTemplatesClient(_client);
        Organizations = new OrganizationsClient(_client);
        Portals = new PortalsClient(_client);
        Prompts = new PromptsClient(_client);
        RateLimitPolicies = new RateLimitPoliciesClient(_client);
        RefreshTokens = new RefreshTokensClient(_client);
        ResourceServers = new ResourceServersClient(_client);
        Roles = new RolesClient(_client);
        Rules = new RulesClient(_client);
        RulesConfigs = new RulesConfigsClient(_client);
        SelfServiceProfiles = new SelfServiceProfilesClient(_client);
        Sessions = new SessionsClient(_client);
        Stats = new StatsClient(_client);
        SupplementalSignals = new SupplementalSignalsClient(_client);
        Tickets = new TicketsClient(_client);
        TokenExchangeProfiles = new TokenExchangeProfilesClient(_client);
        UserAttributeProfiles = new UserAttributeProfilesClient(_client);
        UserBlocks = new UserBlocksClient(_client);
        Users = new UsersClient(_client);
        WorkloadIdentityIssuers = new WorkloadIdentityIssuersClient(_client);
        Anomaly = new AnomalyClient(_client);
        AttackProtection = new AttackProtectionClient(_client);
        Emails = new EmailsClient(_client);
        Experimentation = new ExperimentationClient(_client);
        Keys = new Auth0.ManagementApi.Keys.KeysClient(_client);
        RiskAssessments = new Auth0.ManagementApi.RiskAssessments.RiskAssessmentsClient(_client);
        Tenants = new TenantsClient(_client);
        VerifiableCredentials = new VerifiableCredentialsClient(_client);
    }

    public IActionsClient Actions { get; }

    public IAgentsClient Agents { get; }

    public IBrandingClient Branding { get; }

    public IClientGrantsClient ClientGrants { get; }

    public IClientProfilesClient ClientProfiles { get; }

    public IClientsClient Clients { get; }

    public IConnectionProfilesClient ConnectionProfiles { get; }

    public IConnectionsClient Connections { get; }

    public ICustomDomainsClient CustomDomains { get; }

    public IDeviceCredentialsClient DeviceCredentials { get; }

    public IEmailTemplatesClient EmailTemplates { get; }

    public IEventStreamsClient EventStreams { get; }

    public IEventsClient Events { get; }

    public IFlowsClient Flows { get; }

    public IFormsClient Forms { get; }

    public IUserGrantsClient UserGrants { get; }

    public IGroupsClient Groups { get; }

    public IGuardianClient Guardian { get; }

    public IHooksClient Hooks { get; }

    public IJobsClient Jobs { get; }

    public ILogStreamsClient LogStreams { get; }

    public ILogsClient Logs { get; }

    public IMetricStreamsClient MetricStreams { get; }

    public INetworkAclsClient NetworkAcls { get; }

    public IOrganizationTemplatesClient OrganizationTemplates { get; }

    public IOrganizationsClient Organizations { get; }

    public IPortalsClient Portals { get; }

    public IPromptsClient Prompts { get; }

    public IRateLimitPoliciesClient RateLimitPolicies { get; }

    public IRefreshTokensClient RefreshTokens { get; }

    public IResourceServersClient ResourceServers { get; }

    public IRolesClient Roles { get; }

    public IRulesClient Rules { get; }

    public IRulesConfigsClient RulesConfigs { get; }

    public ISelfServiceProfilesClient SelfServiceProfiles { get; }

    public ISessionsClient Sessions { get; }

    public IStatsClient Stats { get; }

    public ISupplementalSignalsClient SupplementalSignals { get; }

    public ITicketsClient Tickets { get; }

    public ITokenExchangeProfilesClient TokenExchangeProfiles { get; }

    public IUserAttributeProfilesClient UserAttributeProfiles { get; }

    public IUserBlocksClient UserBlocks { get; }

    public IUsersClient Users { get; }

    public IWorkloadIdentityIssuersClient WorkloadIdentityIssuers { get; }

    public IAnomalyClient Anomaly { get; }

    public IAttackProtectionClient AttackProtection { get; }

    public IEmailsClient Emails { get; }

    public IExperimentationClient Experimentation { get; }

    public Auth0.ManagementApi.Keys.IKeysClient Keys { get; }

    public Auth0.ManagementApi.RiskAssessments.IRiskAssessmentsClient RiskAssessments { get; }

    public ITenantsClient Tenants { get; }

    public IVerifiableCredentialsClient VerifiableCredentials { get; }
}
