#nullable enable

namespace Exa
{
    public partial interface IApiKeysClient
    {
        /// <summary>
        /// Create an API key<br/>
        /// Create a team API key, with the settings sent. The response is the only time the `secret` is returned. A retry with the same `Idempotency-Key` and the same request returns the original response without `secret`. To get a new secret, rotate the key. Requires an admin key.<br/>
        /// Beta: requires the `Exa-Beta: admin-api-2026-12-09` request header.<br/>
        /// Required permission: API keys: Write
        /// </summary>
        /// <param name="idempotencyKey">
        /// A unique key for safely retrying this request without performing the operation twice. Reuse the same key when retrying a failed request; use a new key for each logical operation. 1 to 255 printable ASCII characters (space through `~`).
        /// </param>
        /// <param name="exaBeta">
        /// Beta tokens, comma-separated. Must include `admin-api-2026-12-09`.<br/>
        /// Example: admin-api-2026-12-09
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Exa.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Exa.ApiKeyWithSecret> CreateApiKeyAsync(
            string exaBeta,

            global::Exa.CreateApiKeyRequest request,
            string? idempotencyKey = default,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create an API key<br/>
        /// Create a team API key, with the settings sent. The response is the only time the `secret` is returned. A retry with the same `Idempotency-Key` and the same request returns the original response without `secret`. To get a new secret, rotate the key. Requires an admin key.<br/>
        /// Beta: requires the `Exa-Beta: admin-api-2026-12-09` request header.<br/>
        /// Required permission: API keys: Write
        /// </summary>
        /// <param name="idempotencyKey">
        /// A unique key for safely retrying this request without performing the operation twice. Reuse the same key when retrying a failed request; use a new key for each logical operation. 1 to 255 printable ASCII characters (space through `~`).
        /// </param>
        /// <param name="exaBeta">
        /// Beta tokens, comma-separated. Must include `admin-api-2026-12-09`.<br/>
        /// Example: admin-api-2026-12-09
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Exa.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Exa.AutoSDKHttpResponse<global::Exa.ApiKeyWithSecret>> CreateApiKeyAsResponseAsync(
            string exaBeta,

            global::Exa.CreateApiKeyRequest request,
            string? idempotencyKey = default,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create an API key<br/>
        /// Create a team API key, with the settings sent. The response is the only time the `secret` is returned. A retry with the same `Idempotency-Key` and the same request returns the original response without `secret`. To get a new secret, rotate the key. Requires an admin key.<br/>
        /// Beta: requires the `Exa-Beta: admin-api-2026-12-09` request header.<br/>
        /// Required permission: API keys: Write
        /// </summary>
        /// <param name="idempotencyKey">
        /// A unique key for safely retrying this request without performing the operation twice. Reuse the same key when retrying a failed request; use a new key for each logical operation. 1 to 255 printable ASCII characters (space through `~`).
        /// </param>
        /// <param name="exaBeta">
        /// Beta tokens, comma-separated. Must include `admin-api-2026-12-09`.<br/>
        /// Example: admin-api-2026-12-09
        /// </param>
        /// <param name="name">
        /// Display name, 1 to 100 characters after trimming. Names need not be unique.
        /// </param>
        /// <param name="rateLimit">
        /// Requests per second. Omit or set to the team's current limit to inherit future changes. `null` is treated as omitted.
        /// </param>
        /// <param name="budgetDollars">
        /// Spending limit per billing cycle in USD, with up to two decimal places. Omit for no budget. `null` is treated as omitted.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Exa.ApiKeyWithSecret> CreateApiKeyAsync(
            string exaBeta,
            string name,
            string? idempotencyKey = default,
            int? rateLimit = default,
            double? budgetDollars = default,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}