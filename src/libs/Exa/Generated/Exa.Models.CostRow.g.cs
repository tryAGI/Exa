
#nullable enable

namespace Exa
{
    /// <summary>
    /// Cost for one day and group. Rows are sorted by `startTime`, then by the `groupBy` dimensions in request order. Groups with nothing to report are omitted.
    /// </summary>
    public sealed partial class CostRow
    {
        /// <summary>
        /// The midnight Pacific time (America/Los_Angeles, the billing calendar) that starts the row's day, inclusive. An RFC 3339 date-time in whole seconds with the Pacific offset in force at that midnight, such as `2026-10-01T00:00:00-07:00` for October 1 and `2026-12-01T00:00:00-08:00` for December 1. Its date is the Pacific calendar day the row covers. Unlike the API's other timestamps, which are UTC with a trailing `Z`, it keeps the Pacific offset so the date reads as the day the row covers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("startTime")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime StartTime { get; set; }

        /// <summary>
        /// When the row's day ends, exclusive, at the next midnight Pacific time, in the same format with the offset in force then. The row covers 23 hours on the day daylight saving time starts and 25 hours on the day it ends, such as `2026-11-01T00:00:00-07:00` to `2026-11-02T00:00:00-08:00`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("endTime")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime EndTime { get; set; }

        /// <summary>
        /// The product. Present only when rows are grouped by `product`. This is an OPEN set: new values may be added at any time, so treat unrecognized values as a generic member of the set. Known values: search, deepSearch, contents, answer, context, agent, research, websets, fixedFees.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("product")]
        public string? Product { get; set; }

        /// <summary>
        /// Who made the requests. `null` when rows are not grouped by `actor`, for requests no user or API key can be attributed to, and for charges billed apart from requests (`websets`, `fixedFees`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("actor")]
        public global::Exa.UsageActor? Actor { get; set; }

        /// <summary>
        /// Cost in US dollars, the exact amount, not rounded. Rows with a zero amount are omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("amountDollars")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double AmountDollars { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CostRow" /> class.
        /// </summary>
        /// <param name="startTime">
        /// The midnight Pacific time (America/Los_Angeles, the billing calendar) that starts the row's day, inclusive. An RFC 3339 date-time in whole seconds with the Pacific offset in force at that midnight, such as `2026-10-01T00:00:00-07:00` for October 1 and `2026-12-01T00:00:00-08:00` for December 1. Its date is the Pacific calendar day the row covers. Unlike the API's other timestamps, which are UTC with a trailing `Z`, it keeps the Pacific offset so the date reads as the day the row covers.
        /// </param>
        /// <param name="endTime">
        /// When the row's day ends, exclusive, at the next midnight Pacific time, in the same format with the offset in force then. The row covers 23 hours on the day daylight saving time starts and 25 hours on the day it ends, such as `2026-11-01T00:00:00-07:00` to `2026-11-02T00:00:00-08:00`.
        /// </param>
        /// <param name="amountDollars">
        /// Cost in US dollars, the exact amount, not rounded. Rows with a zero amount are omitted.
        /// </param>
        /// <param name="product">
        /// The product. Present only when rows are grouped by `product`. This is an OPEN set: new values may be added at any time, so treat unrecognized values as a generic member of the set. Known values: search, deepSearch, contents, answer, context, agent, research, websets, fixedFees.
        /// </param>
        /// <param name="actor">
        /// Who made the requests. `null` when rows are not grouped by `actor`, for requests no user or API key can be attributed to, and for charges billed apart from requests (`websets`, `fixedFees`).
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CostRow(
            global::System.DateTime startTime,
            global::System.DateTime endTime,
            double amountDollars,
            string? product,
            global::Exa.UsageActor? actor)
        {
            this.StartTime = startTime;
            this.EndTime = endTime;
            this.Product = product;
            this.Actor = actor;
            this.AmountDollars = amountDollars;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CostRow" /> class.
        /// </summary>
        public CostRow()
        {
        }

    }
}