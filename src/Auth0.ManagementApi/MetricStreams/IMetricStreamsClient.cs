using Auth0.ManagementApi.Core;

namespace Auth0.ManagementApi;

public partial interface IMetricStreamsClient
{
    /// <summary>
    /// Retrieve a list of metric streams available in your tenant.
    /// </summary>
    Task<Pager<MetricStreamResponse>> ListAsync(
        ListMetricStreamsRequestParameters request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Create a new metric stream. The request body must contain the properties of the metric stream to be created.
    /// </summary>
    WithRawResponseTask<CreateMetricStreamResponseContent> CreateAsync(
        CreateMetricStreamRequestContent request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Retrieve details about a single metric stream specified by ID.
    /// </summary>
    WithRawResponseTask<GetMetricStreamResponseContent> GetAsync(
        string id,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete a metric stream specified by ID.
    /// </summary>
    WithRawResponseTask DeleteAsync(
        string id,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Update a metric stream specified by ID. The request body must contain the updated properties of the metric stream.
    /// </summary>
    WithRawResponseTask<UpdateMetricStreamResponseContent> UpdateAsync(
        string id,
        UpdateMetricStreamRequestContent request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
