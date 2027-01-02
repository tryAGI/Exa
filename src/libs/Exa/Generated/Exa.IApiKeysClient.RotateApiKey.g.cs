#nullable enable

namespace Exa
{
    public partial interface IApiKeysClient
    {
        /// <summary>
        /// Rotate an API key<br/>
        /// Replace an API key's current secret with a new one. The key keeps its ID, settings and history. The secret it had becomes its previous secret and keeps working for `gracePeriodSeconds`.<br/>
        /// The response is the only time the new `secret` is returned. A retry with the same `Idempotency-Key` and the same request returns the original response without `secret`. If you lose it, rotate again with `gracePeriodSeconds: 0`. Requires an admin key.<br/>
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
        global::System.Threading.Tasks.Task<global::Exa.ApiKeyWithSecret> RotateApiKeyAsync(
            string id,
            string exaBeta,

            global::Exa.RotateApiKeyRequest request,
            string? idempotencyKey = default,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Rotate an API key<br/>
        /// Replace an API key's current secret with a new one. The key keeps its ID, settings and history. The secret it had becomes its previous secret and keeps working for `gracePeriodSeconds`.<br/>
        /// The response is the only time the new `secret` is returned. A retry with the same `Idempotency-Key` and the same request returns the original response without `secret`. If you lose it, rotate again with `gracePeriodSeconds: 0`. Requires an admin key.<br/>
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
        global::System.Threading.Tasks.Task<global::Exa.AutoSDKHttpResponse<global::Exa.ApiKeyWithSecret>> RotateApiKeyAsResponseAsync(
            string id,
            string exaBeta,

            global::Exa.RotateApiKeyRequest request,
            string? idempotencyKey = default,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Rotate an API key<br/>
        /// Replace an API key's current secret with a new one. The key keeps its ID, settings and history. The secret it had becomes its previous secret and keeps working for `gracePeriodSeconds`.<br/>
        /// The response is the only time the new `secret` is returned. A retry with the same `Idempotency-Key` and the same request returns the original response without `secret`. If you lose it, rotate again with `gracePeriodSeconds: 0`. Requires an admin key.<br/>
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
        /// <param name="gracePeriodSeconds">
        /// How long the current secret keeps working after it is replaced, in whole seconds, from 0 to 7776000 (90 days). With `0`, it stops working within seconds. A key has at most one previous secret. While one still works, only `0` is accepted, and it doesn't revoke that previous secret.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Exa.ApiKeyWithSecret> RotateApiKeyAsync(
            string id,
            string exaBeta,
            int gracePeriodSeconds,
            string? idempotencyKey = default,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}