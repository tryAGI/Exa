#nullable enable

namespace Exa
{
    public partial interface IApiKeysClient
    {
        /// <summary>
        /// Get an API key<br/>
        /// Retrieve one of your team's API keys by ID. These endpoints cover your team's regular API keys. Admin keys aren't listed or managed here and return `404`. Manage them in the dashboard. The secret is never returned. Requires an admin key.<br/>
        /// Beta: requires the `Exa-Beta: admin-api-2026-12-09` request header.<br/>
        /// Required permission: API keys: Read
        /// </summary>
        /// <param name="id">
        /// API key ID, exactly as a key's `id` returns it. Treat it as opaque. 1 to 128 characters.
        /// </param>
        /// <param name="exaBeta">
        /// Beta tokens, comma-separated. Must include `admin-api-2026-12-09`.<br/>
        /// Example: admin-api-2026-12-09
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Exa.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Exa.ApiKey> GetApiKeyAsync(
            string id,
            string exaBeta,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get an API key<br/>
        /// Retrieve one of your team's API keys by ID. These endpoints cover your team's regular API keys. Admin keys aren't listed or managed here and return `404`. Manage them in the dashboard. The secret is never returned. Requires an admin key.<br/>
        /// Beta: requires the `Exa-Beta: admin-api-2026-12-09` request header.<br/>
        /// Required permission: API keys: Read
        /// </summary>
        /// <param name="id">
        /// API key ID, exactly as a key's `id` returns it. Treat it as opaque. 1 to 128 characters.
        /// </param>
        /// <param name="exaBeta">
        /// Beta tokens, comma-separated. Must include `admin-api-2026-12-09`.<br/>
        /// Example: admin-api-2026-12-09
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Exa.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Exa.AutoSDKHttpResponse<global::Exa.ApiKey>> GetApiKeyAsResponseAsync(
            string id,
            string exaBeta,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}