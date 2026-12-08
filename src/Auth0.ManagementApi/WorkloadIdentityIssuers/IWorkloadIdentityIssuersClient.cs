using Auth0.ManagementApi.Core;

namespace Auth0.ManagementApi;

public partial interface IWorkloadIdentityIssuersClient
{
    /// <summary>
    /// List the tenant's workload identity issuers, newest first by <c>created_at</c>. Uses checkpoint pagination: pass the <c>next</c> cursor from a previous response as the <c>from</c> query parameter to retrieve the following page.
    /// </summary>
    Task<Pager<WorkloadIdentityIssuer>> ListAsync(
        ListWorkloadIdentityIssuersRequestParameters request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create a workload identity issuer for the tenant. A tenant may hold at most 10 issuers, and the <c>issuer</c> URL is unique per tenant, so a duplicate returns <c>409 Conflict</c>.
    /// </summary>
    WithRawResponseTask<WorkloadIdentityIssuer> CreateAsync(
        CreateWorkloadIdentityIssuerRequestContent request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieve a single workload identity issuer by its identifier. Returns <c>404</c> if no issuer with the given ID exists for the tenant.
    /// </summary>
    WithRawResponseTask<WorkloadIdentityIssuer> GetAsync(
        string issuerId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete a workload identity issuer. Idempotent: returns <c>204 No Content</c> whether or not an issuer with the given ID existed. Deleting an issuer that a client is still associated with returns <c>409 Conflict</c>.
    /// </summary>
    WithRawResponseTask DeleteAsync(
        string issuerId,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update a workload identity issuer. Omitted top-level fields remain unchanged, and a supplied <c>mappings</c> replaces the stored array. <c>issuer</c> and <c>jwks_uri</c> cannot be cleared.
    /// </summary>
    WithRawResponseTask<WorkloadIdentityIssuer> UpdateAsync(
        string issuerId,
        UpdateWorkloadIdentityIssuerRequestContent request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
