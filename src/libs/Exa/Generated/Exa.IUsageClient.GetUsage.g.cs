#nullable enable

namespace Exa
{
    public partial interface IUsageClient
    {
        /// <summary>
        /// Get request volume<br/>
        /// Daily request counts for your team, grouped by product, actor or both, and filtered by either, with cursor pagination. An actor is the user or API key that made the requests. Days are Pacific calendar days (America/Los_Angeles), the billing calendar `GET /admin/costs` uses, so usage and costs over the same window cover identical periods. Each row's `startTime` and `endTime` give its exact span. Data starts on 2026-07-01. Requires an admin key.<br/>
        /// Beta: requires the `Exa-Beta: admin-api-2026-12-09` request header.<br/>
        /// Required permission: Usage: Read
        /// </summary>
        /// <param name="startDate">
        /// First day of the window, inclusive, as `YYYY-MM-DD` in Pacific time (America/Los_Angeles), the billing calendar costs use, so usage and costs over the same window cover identical periods. Data starts on 2026-07-01, and an earlier day is refused with `400`.
        /// </param>
        /// <param name="endDate">
        /// Last day of the window, inclusive, as `YYYY-MM-DD` in Pacific time (America/Los_Angeles), the billing calendar costs use, so usage and costs over the same window cover identical periods. The window spans 1 to 180 days.
        /// </param>
        /// <param name="groupBy">
        /// Dimensions to group rows by, each at most once. Every row carries `actor`, which is `null` when not grouped by it, and carries `product` only when grouped by it. Omit for one team total per day. Repeat the parameter once per dimension.
        /// </param>
        /// <param name="products">
        /// Only these products. At most 500 values. Repeat the parameter once per value.
        /// </param>
        /// <param name="actorIds">
        /// Only requests made by these actors, each named by the `id` its rows return. Each is a user ID or an API key ID. IDs of both kinds can be mixed, and a request matches when its actor's ID is any of them. Requests no actor can be attributed to never match. At most 500 values. Repeat the parameter once per value.
        /// </param>
        /// <param name="limit">
        /// Rows per page, from 1 to 10000. Defaults to 10000.<br/>
        /// Default Value: 10000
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
        global::System.Threading.Tasks.Task<global::Exa.Usage> GetUsageAsync(
            global::System.DateTime startDate,
            global::System.DateTime endDate,
            string exaBeta,
            global::System.Collections.Generic.IList<global::Exa.GetUsageGroupByItem>? groupBy = default,
            global::System.Collections.Generic.IList<global::Exa.GetUsageProduct>? products = default,
            global::System.Collections.Generic.IList<string>? actorIds = default,
            int? limit = default,
            string? cursor = default,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get request volume<br/>
        /// Daily request counts for your team, grouped by product, actor or both, and filtered by either, with cursor pagination. An actor is the user or API key that made the requests. Days are Pacific calendar days (America/Los_Angeles), the billing calendar `GET /admin/costs` uses, so usage and costs over the same window cover identical periods. Each row's `startTime` and `endTime` give its exact span. Data starts on 2026-07-01. Requires an admin key.<br/>
        /// Beta: requires the `Exa-Beta: admin-api-2026-12-09` request header.<br/>
        /// Required permission: Usage: Read
        /// </summary>
        /// <param name="startDate">
        /// First day of the window, inclusive, as `YYYY-MM-DD` in Pacific time (America/Los_Angeles), the billing calendar costs use, so usage and costs over the same window cover identical periods. Data starts on 2026-07-01, and an earlier day is refused with `400`.
        /// </param>
        /// <param name="endDate">
        /// Last day of the window, inclusive, as `YYYY-MM-DD` in Pacific time (America/Los_Angeles), the billing calendar costs use, so usage and costs over the same window cover identical periods. The window spans 1 to 180 days.
        /// </param>
        /// <param name="groupBy">
        /// Dimensions to group rows by, each at most once. Every row carries `actor`, which is `null` when not grouped by it, and carries `product` only when grouped by it. Omit for one team total per day. Repeat the parameter once per dimension.
        /// </param>
        /// <param name="products">
        /// Only these products. At most 500 values. Repeat the parameter once per value.
        /// </param>
        /// <param name="actorIds">
        /// Only requests made by these actors, each named by the `id` its rows return. Each is a user ID or an API key ID. IDs of both kinds can be mixed, and a request matches when its actor's ID is any of them. Requests no actor can be attributed to never match. At most 500 values. Repeat the parameter once per value.
        /// </param>
        /// <param name="limit">
        /// Rows per page, from 1 to 10000. Defaults to 10000.<br/>
        /// Default Value: 10000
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
        global::System.Threading.Tasks.Task<global::Exa.AutoSDKHttpResponse<global::Exa.Usage>> GetUsageAsResponseAsync(
            global::System.DateTime startDate,
            global::System.DateTime endDate,
            string exaBeta,
            global::System.Collections.Generic.IList<global::Exa.GetUsageGroupByItem>? groupBy = default,
            global::System.Collections.Generic.IList<global::Exa.GetUsageProduct>? products = default,
            global::System.Collections.Generic.IList<string>? actorIds = default,
            int? limit = default,
            string? cursor = default,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}