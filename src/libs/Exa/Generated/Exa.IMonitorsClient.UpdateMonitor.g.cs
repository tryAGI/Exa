#nullable enable

namespace Exa
{
    public partial interface IMonitorsClient
    {
        /// <summary>
        /// Update a monitor<br/>
        /// Updates an existing monitor. All fields are optional. For `search`, you can send a partial object containing only the fields you want to change. Set `trigger` to `null` to remove the schedule.
        /// </summary>
        /// <param name="id">
        /// The monitor ID
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Exa.ApiException"></exception>
        /// <remarks>
        /// curl -X PATCH https://api.exa.ai/monitors/&lt;id&gt; \<br/>
        ///   -H "x-api-key: $EXA_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -d '{ ... }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Exa.OneOf<global::Exa.SearchMonitor, global::Exa.UrlMonitor>> UpdateMonitorAsync(
            string id,

            global::Exa.OneOf<global::Exa.UpdateSearchMonitorParameters, global::Exa.UpdateUrlMonitorParameters, global::Exa.UpdateUrlMonitorTargetsParameters, global::Exa.UpdateUrlMonitorInstructionsParameters> request,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a monitor<br/>
        /// Updates an existing monitor. All fields are optional. For `search`, you can send a partial object containing only the fields you want to change. Set `trigger` to `null` to remove the schedule.
        /// </summary>
        /// <param name="id">
        /// The monitor ID
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Exa.ApiException"></exception>
        /// <remarks>
        /// curl -X PATCH https://api.exa.ai/monitors/&lt;id&gt; \<br/>
        ///   -H "x-api-key: $EXA_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -d '{ ... }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Exa.AutoSDKHttpResponse<global::Exa.OneOf<global::Exa.SearchMonitor, global::Exa.UrlMonitor>>> UpdateMonitorAsResponseAsync(
            string id,

            global::Exa.OneOf<global::Exa.UpdateSearchMonitorParameters, global::Exa.UpdateUrlMonitorParameters, global::Exa.UpdateUrlMonitorTargetsParameters, global::Exa.UpdateUrlMonitorInstructionsParameters> request,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update a monitor<br/>
        /// Updates an existing monitor. All fields are optional. For `search`, you can send a partial object containing only the fields you want to change. Set `trigger` to `null` to remove the schedule.
        /// </summary>
        /// <param name="id">
        /// The monitor ID
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Exa.OneOf<global::Exa.SearchMonitor, global::Exa.UrlMonitor>> UpdateMonitorAsync(
            string id,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}