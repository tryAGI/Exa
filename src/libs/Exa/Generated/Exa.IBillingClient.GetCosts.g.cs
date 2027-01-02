#nullable enable

namespace Exa
{
    public partial interface IBillingClient
    {
        /// <summary>
        /// Get costs<br/>
        /// Daily costs for your team in US dollars, grouped, filtered and paged like request volume (`GET /admin/usage`). Days are Pacific calendar days (America/Los_Angeles), the billing calendar your invoices use. Amounts are charges before prepaid credit is applied, and credit purchases are not costs, so totals can differ from an invoice's amount due. Each row's `startTime` and `endTime` are the Pacific midnights that bound its day, written with their Pacific offset. Amounts are live pricing of your usage, current to within a few hours. Websets and fixed fees are the products `websets` and `fixedFees`. They have no actor, so an actor filter leaves them out, and they can lag several days. Requires an admin key.<br/>
        /// Beta: requires the `Exa-Beta: admin-api-2026-12-09` request header.<br/>
        /// Required permissions: Billing: Read and Usage: Read
        /// </summary>
        /// <param name="startDate">
        /// First day of the window, inclusive, as `YYYY-MM-DD` in Pacific time (America/Los_Angeles), the billing calendar your invoices use. Costs start on 2025-04-12, and an earlier day is refused with `400`.
        /// </param>
        /// <param name="endDate">
        /// Last day of the window, inclusive, as `YYYY-MM-DD` in Pacific time (America/Los_Angeles), the billing calendar your invoices use. The window spans 1 to 180 days.
        /// </param>
        /// <param name="groupBy">
        /// Dimensions to group rows by, each at most once. Every row carries `actor`, which is `null` when not grouped by it, and carries `product` only when grouped by it. Omit for one team total per day. Repeat the parameter once per dimension.
        /// </param>
        /// <param name="products">
        /// Only these products. At most 500 values. Repeat the parameter once per value.
        /// </param>
        /// <param name="actorIds">
        /// Only requests made by these actors, each named by the `id` its rows return. Each is a user ID or an API key ID. IDs of both kinds can be mixed, and a request matches when its actor's ID is any of them. Requests no actor can be attributed to, and charges billed apart from requests (Websets, fixed fees), never match. At most 500 values. Repeat the parameter once per value.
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
        global::System.Threading.Tasks.Task<global::Exa.Costs> GetCostsAsync(
            global::System.DateTime startDate,
            global::System.DateTime endDate,
            string exaBeta,
            global::System.Collections.Generic.IList<global::Exa.GetCostsGroupByItem>? groupBy = default,
            global::System.Collections.Generic.IList<global::Exa.GetCostsProduct>? products = default,
            global::System.Collections.Generic.IList<string>? actorIds = default,
            int? limit = default,
            string? cursor = default,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get costs<br/>
        /// Daily costs for your team in US dollars, grouped, filtered and paged like request volume (`GET /admin/usage`). Days are Pacific calendar days (America/Los_Angeles), the billing calendar your invoices use. Amounts are charges before prepaid credit is applied, and credit purchases are not costs, so totals can differ from an invoice's amount due. Each row's `startTime` and `endTime` are the Pacific midnights that bound its day, written with their Pacific offset. Amounts are live pricing of your usage, current to within a few hours. Websets and fixed fees are the products `websets` and `fixedFees`. They have no actor, so an actor filter leaves them out, and they can lag several days. Requires an admin key.<br/>
        /// Beta: requires the `Exa-Beta: admin-api-2026-12-09` request header.<br/>
        /// Required permissions: Billing: Read and Usage: Read
        /// </summary>
        /// <param name="startDate">
        /// First day of the window, inclusive, as `YYYY-MM-DD` in Pacific time (America/Los_Angeles), the billing calendar your invoices use. Costs start on 2025-04-12, and an earlier day is refused with `400`.
        /// </param>
        /// <param name="endDate">
        /// Last day of the window, inclusive, as `YYYY-MM-DD` in Pacific time (America/Los_Angeles), the billing calendar your invoices use. The window spans 1 to 180 days.
        /// </param>
        /// <param name="groupBy">
        /// Dimensions to group rows by, each at most once. Every row carries `actor`, which is `null` when not grouped by it, and carries `product` only when grouped by it. Omit for one team total per day. Repeat the parameter once per dimension.
        /// </param>
        /// <param name="products">
        /// Only these products. At most 500 values. Repeat the parameter once per value.
        /// </param>
        /// <param name="actorIds">
        /// Only requests made by these actors, each named by the `id` its rows return. Each is a user ID or an API key ID. IDs of both kinds can be mixed, and a request matches when its actor's ID is any of them. Requests no actor can be attributed to, and charges billed apart from requests (Websets, fixed fees), never match. At most 500 values. Repeat the parameter once per value.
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
        global::System.Threading.Tasks.Task<global::Exa.AutoSDKHttpResponse<global::Exa.Costs>> GetCostsAsResponseAsync(
            global::System.DateTime startDate,
            global::System.DateTime endDate,
            string exaBeta,
            global::System.Collections.Generic.IList<global::Exa.GetCostsGroupByItem>? groupBy = default,
            global::System.Collections.Generic.IList<global::Exa.GetCostsProduct>? products = default,
            global::System.Collections.Generic.IList<string>? actorIds = default,
            int? limit = default,
            string? cursor = default,
            global::Exa.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}