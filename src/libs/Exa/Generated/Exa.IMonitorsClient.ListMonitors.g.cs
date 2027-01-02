#nullable enable

namespace Exa
{
    public partial interface IMonitorsClient
    {
        /// <summary>
        /// List monitors<br/>
        /// Lists all monitors for the authenticated team. Supports filtering by status and cursor-based pagination.
        /// </summary>
        /// <param name="type">
        /// Defaults to search monitors. Pass url for URL monitors or all for both.<br/>
        /// Default Value: search
        /// </param>
        /// <param name="status">
        /// Filter monitors by status
        /// </param>
        /// <param name="cursor">
        /// Pagination cursor from a previous response
        /// </param>
        /// <param name="limit">
        /// Number of results per page<br/>
        /// Default Value: 50
        /// </param>
        /// <param name="name">
        /// Filter monitors by name (case-insensitive substring match)
        /// </param>
        /// <param name="metadata">
        /// Filter monitors by metadata key-value pairs (exact match, AND semantics). Use bracket notation: `metadata[key]=value`.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Exa.ApiException"></exception>
        /// <remarks>
        /// curl -X GET https://api.exa.ai/monitors \<br/>
        ///   -H "x-api-key: $EXA_API_KEY"
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Exa.ListSearchMonitorsResponse> ListMonitorsAsync(
            string? type = default,
            global::Exa.ListMonitorsStatus? status = default,
            string? cursor = default,
            int? limit = default,
            string? name = default,
            global::System.Collections.Generic.Dictionary<string, string>? metadata = default,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List monitors<br/>
        /// Lists all monitors for the authenticated team. Supports filtering by status and cursor-based pagination.
        /// </summary>
        /// <param name="type">
        /// Defaults to search monitors. Pass url for URL monitors or all for both.<br/>
        /// Default Value: search
        /// </param>
        /// <param name="status">
        /// Filter monitors by status
        /// </param>
        /// <param name="cursor">
        /// Pagination cursor from a previous response
        /// </param>
        /// <param name="limit">
        /// Number of results per page<br/>
        /// Default Value: 50
        /// </param>
        /// <param name="name">
        /// Filter monitors by name (case-insensitive substring match)
        /// </param>
        /// <param name="metadata">
        /// Filter monitors by metadata key-value pairs (exact match, AND semantics). Use bracket notation: `metadata[key]=value`.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Exa.ApiException"></exception>
        /// <remarks>
        /// curl -X GET https://api.exa.ai/monitors \<br/>
        ///   -H "x-api-key: $EXA_API_KEY"
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Exa.AutoSDKHttpResponse<global::Exa.ListSearchMonitorsResponse>> ListMonitorsAsResponseAsync(
            string? type = default,
            global::Exa.ListMonitorsStatus? status = default,
            string? cursor = default,
            int? limit = default,
            string? name = default,
            global::System.Collections.Generic.Dictionary<string, string>? metadata = default,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}