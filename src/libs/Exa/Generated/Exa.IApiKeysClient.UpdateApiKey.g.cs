#nullable enable

namespace Exa
{
    public partial interface IApiKeysClient
    {
        /// <summary>
        /// Update an API key<br/>
        /// Change the fields sent and leave the rest unchanged. Send at least one field. Requires an admin key.<br/>
        /// Beta: requires the `Exa-Beta: admin-api-2026-12-09` request header.<br/>
        /// Required permission: API keys: Write
        /// </summary>
        /// <param name="id">
        /// API key ID, exactly as a key's `id` returns it. Treat it as opaque. 1 to 128 characters.
        /// </param>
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
        global::System.Threading.Tasks.Task<global::Exa.ApiKey> UpdateApiKeyAsync(
            string id,
            string exaBeta,

            global::Exa.UpdateApiKeyRequest request,
            string? idempotencyKey = default,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an API key<br/>
        /// Change the fields sent and leave the rest unchanged. Send at least one field. Requires an admin key.<br/>
        /// Beta: requires the `Exa-Beta: admin-api-2026-12-09` request header.<br/>
        /// Required permission: API keys: Write
        /// </summary>
        /// <param name="id">
        /// API key ID, exactly as a key's `id` returns it. Treat it as opaque. 1 to 128 characters.
        /// </param>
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
        global::System.Threading.Tasks.Task<global::Exa.AutoSDKHttpResponse<global::Exa.ApiKey>> UpdateApiKeyAsResponseAsync(
            string id,
            string exaBeta,

            global::Exa.UpdateApiKeyRequest request,
            string? idempotencyKey = default,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an API key<br/>
        /// Change the fields sent and leave the rest unchanged. Send at least one field. Requires an admin key.<br/>
        /// Beta: requires the `Exa-Beta: admin-api-2026-12-09` request header.<br/>
        /// Required permission: API keys: Write
        /// </summary>
        /// <param name="id">
        /// API key ID, exactly as a key's `id` returns it. Treat it as opaque. 1 to 128 characters.
        /// </param>
        /// <param name="idempotencyKey">
        /// A unique key for safely retrying this request without performing the operation twice. Reuse the same key when retrying a failed request; use a new key for each logical operation. 1 to 255 printable ASCII characters (space through `~`).
        /// </param>
        /// <param name="exaBeta">
        /// Beta tokens, comma-separated. Must include `admin-api-2026-12-09`.<br/>
        /// Example: admin-api-2026-12-09
        /// </param>
        /// <param name="name">
        /// Display name, 1 to 100 characters after trimming. Names need not be unique. Can't be `null`.
        /// </param>
        /// <param name="rateLimit">
        /// Requests per second. Setting the team's current limit stores `null` and inherits future changes. Omit to leave unchanged. `null` clears the value, and a value sets it.
        /// </param>
        /// <param name="budgetDollars">
        /// Spending limit per billing cycle in USD, with up to two decimal places. Budget changes can take up to an hour to take effect. Omit to leave unchanged. `null` clears the value, and a value sets it.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Exa.ApiKey> UpdateApiKeyAsync(
            string id,
            string exaBeta,
            string? idempotencyKey = default,
            string? name = default,
            int? rateLimit = default,
            double? budgetDollars = default,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}