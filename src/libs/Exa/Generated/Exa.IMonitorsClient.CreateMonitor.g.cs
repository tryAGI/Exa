#nullable enable

namespace Exa
{
    public partial interface IMonitorsClient
    {
        /// <summary>
        /// Create a monitor<br/>
        /// Creates a Monitor that runs an Exa search on a schedule and sends new results to your webhook. Each run searches recent content and drops results that match what earlier runs already returned, so your webhook receives only new developments.<br/>
        /// The response includes a `webhookSecret` for verifying webhook signatures. It is returned only once, so store it securely.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Exa.ApiException"></exception>
        /// <remarks>
        /// curl -X POST https://api.exa.ai/monitors \<br/>
        ///   -H "x-api-key: $EXA_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -d '{ ... }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Exa.OneOf<global::Exa.CreateSearchMonitorResponse, global::Exa.CreateUrlMonitorResponse>> CreateMonitorAsync(

            global::Exa.OneOf<global::Exa.CreateSearchMonitorParameters, global::Exa.CreateUrlMonitorParameters> request,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a monitor<br/>
        /// Creates a Monitor that runs an Exa search on a schedule and sends new results to your webhook. Each run searches recent content and drops results that match what earlier runs already returned, so your webhook receives only new developments.<br/>
        /// The response includes a `webhookSecret` for verifying webhook signatures. It is returned only once, so store it securely.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Exa.ApiException"></exception>
        /// <remarks>
        /// curl -X POST https://api.exa.ai/monitors \<br/>
        ///   -H "x-api-key: $EXA_API_KEY" \<br/>
        ///   -H "Content-Type: application/json" \<br/>
        ///   -d '{ ... }'
        /// </remarks>
        global::System.Threading.Tasks.Task<global::Exa.AutoSDKHttpResponse<global::Exa.OneOf<global::Exa.CreateSearchMonitorResponse, global::Exa.CreateUrlMonitorResponse>>> CreateMonitorAsResponseAsync(

            global::Exa.OneOf<global::Exa.CreateSearchMonitorParameters, global::Exa.CreateUrlMonitorParameters> request,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create a monitor<br/>
        /// Creates a Monitor that runs an Exa search on a schedule and sends new results to your webhook. Each run searches recent content and drops results that match what earlier runs already returned, so your webhook receives only new developments.<br/>
        /// The response includes a `webhookSecret` for verifying webhook signatures. It is returned only once, so store it securely.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Exa.OneOf<global::Exa.CreateSearchMonitorResponse, global::Exa.CreateUrlMonitorResponse>> CreateMonitorAsync(
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}