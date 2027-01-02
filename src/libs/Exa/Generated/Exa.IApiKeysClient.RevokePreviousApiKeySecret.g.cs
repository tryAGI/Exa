#nullable enable

namespace Exa
{
    public partial interface IApiKeysClient
    {
        /// <summary>
        /// Revoke an API key's previous secret<br/>
        /// End a rotation's grace period now. The previous secret stops working within seconds, and the current secret is unaffected. Calling it with no previous secret in its grace period changes nothing. Requires an admin key.<br/>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Exa.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Exa.ApiKey> RevokePreviousApiKeySecretAsync(
            string id,
            string exaBeta,
            string? idempotencyKey = default,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Revoke an API key's previous secret<br/>
        /// End a rotation's grace period now. The previous secret stops working within seconds, and the current secret is unaffected. Calling it with no previous secret in its grace period changes nothing. Requires an admin key.<br/>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Exa.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Exa.AutoSDKHttpResponse<global::Exa.ApiKey>> RevokePreviousApiKeySecretAsResponseAsync(
            string id,
            string exaBeta,
            string? idempotencyKey = default,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}