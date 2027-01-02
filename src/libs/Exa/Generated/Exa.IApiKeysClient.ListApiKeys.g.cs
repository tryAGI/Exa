#nullable enable

namespace Exa
{
    public partial interface IApiKeysClient
    {
        /// <summary>
        /// List API keys<br/>
        /// List your team's API keys with cursor pagination. These endpoints cover your team's regular API keys. Admin keys aren't listed or managed here and return `404`. Manage them in the dashboard. Deleted keys are never listed, and secrets are never returned. Requires an admin key.<br/>
        /// Beta: requires the `Exa-Beta: admin-api-2026-12-09` request header.<br/>
        /// Required permission: API keys: Read
        /// </summary>
        /// <param name="limit">
        /// Number of keys per page, from 1 to 100. Defaults to 50.<br/>
        /// Default Value: 50
        /// </param>
        /// <param name="cursor">
        /// Opaque cursor from the previous page's `nextCursor`. Omit it for the first page.
        /// </param>
        /// <param name="exaBeta">
        /// Beta tokens, comma-separated. Must include `admin-api-2026-12-09`.<br/>
        /// Example: admin-api-2026-12-09
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Exa.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Exa.ApiKeyList> ListApiKeysAsync(
            string exaBeta,
            int? limit = default,
            string? cursor = default,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List API keys<br/>
        /// List your team's API keys with cursor pagination. These endpoints cover your team's regular API keys. Admin keys aren't listed or managed here and return `404`. Manage them in the dashboard. Deleted keys are never listed, and secrets are never returned. Requires an admin key.<br/>
        /// Beta: requires the `Exa-Beta: admin-api-2026-12-09` request header.<br/>
        /// Required permission: API keys: Read
        /// </summary>
        /// <param name="limit">
        /// Number of keys per page, from 1 to 100. Defaults to 50.<br/>
        /// Default Value: 50
        /// </param>
        /// <param name="cursor">
        /// Opaque cursor from the previous page's `nextCursor`. Omit it for the first page.
        /// </param>
        /// <param name="exaBeta">
        /// Beta tokens, comma-separated. Must include `admin-api-2026-12-09`.<br/>
        /// Example: admin-api-2026-12-09
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Exa.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Exa.AutoSDKHttpResponse<global::Exa.ApiKeyList>> ListApiKeysAsResponseAsync(
            string exaBeta,
            int? limit = default,
            string? cursor = default,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}