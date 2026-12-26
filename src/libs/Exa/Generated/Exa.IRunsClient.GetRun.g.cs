#nullable enable

namespace Exa
{
    public partial interface IRunsClient
    {
        /// <summary>
        /// Get a run<br/>
        /// Retrieves a single run by its ID, including its output if the run is completed. For URL monitors, results are paginated (up to `limit`, default 25) with `hasMore` and `nextCursor`.
        /// </summary>
        /// <param name="id">
        /// The monitor ID
        /// </param>
        /// <param name="runId">
        /// The run ID
        /// </param>
        /// <param name="limit">
        /// Maximum number of URL monitor results to return.<br/>
        /// Default Value: 25
        /// </param>
        /// <param name="cursor">
        /// The nextCursor from the same run and hasChange filter.
        /// </param>
        /// <param name="hasChange">
        /// Filter results by change status. Set to true for changed URLs only, or false for unchanged and errored URLs. Omit to return all results.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Exa.ApiException"></exception>
        /// <remarks>
        /// curl -X GET https://api.exa.ai/monitors/&lt;id&gt;/runs/&lt;runId&gt; \<br/>
        ///   -H "x-api-key: $EXA_API_KEY"
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Exa.OneOf<global::Exa.SearchMonitorRun, global::Exa.UrlMonitorRun>> GetRunAsync(
            string id,
            string runId,
            int? limit = default,
            string? cursor = default,
            bool? hasChange = default,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get a run<br/>
        /// Retrieves a single run by its ID, including its output if the run is completed. For URL monitors, results are paginated (up to `limit`, default 25) with `hasMore` and `nextCursor`.
        /// </summary>
        /// <param name="id">
        /// The monitor ID
        /// </param>
        /// <param name="runId">
        /// The run ID
        /// </param>
        /// <param name="limit">
        /// Maximum number of URL monitor results to return.<br/>
        /// Default Value: 25
        /// </param>
        /// <param name="cursor">
        /// The nextCursor from the same run and hasChange filter.
        /// </param>
        /// <param name="hasChange">
        /// Filter results by change status. Set to true for changed URLs only, or false for unchanged and errored URLs. Omit to return all results.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Exa.ApiException"></exception>
        /// <remarks>
        /// curl -X GET https://api.exa.ai/monitors/&lt;id&gt;/runs/&lt;runId&gt; \<br/>
        ///   -H "x-api-key: $EXA_API_KEY"
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Exa.AutoSDKHttpResponse<global::Exa.OneOf<global::Exa.SearchMonitorRun, global::Exa.UrlMonitorRun>>> GetRunAsResponseAsync(
            string id,
            string runId,
            int? limit = default,
            string? cursor = default,
            bool? hasChange = default,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}