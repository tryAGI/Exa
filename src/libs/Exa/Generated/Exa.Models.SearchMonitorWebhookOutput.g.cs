
#nullable enable

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SearchMonitorWebhookOutput
    {
        /// <summary>
        /// The HTTPS URL to receive webhook events. Must be a public host. Localhost, private IP ranges, `.local` domains, `example.com` and its subdomains are rejected.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// Which events to subscribe to. Defaults to all events if not specified.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("events")]
        public global::System.Collections.Generic.IList<global::Exa.SearchMonitorWebhookOutputEvent>? Events { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchMonitorWebhookOutput" /> class.
        /// </summary>
        /// <param name="url">
        /// The HTTPS URL to receive webhook events. Must be a public host. Localhost, private IP ranges, `.local` domains, `example.com` and its subdomains are rejected.
        /// </param>
        /// <param name="events">
        /// Which events to subscribe to. Defaults to all events if not specified.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SearchMonitorWebhookOutput(
            string url,
            global::System.Collections.Generic.IList<global::Exa.SearchMonitorWebhookOutputEvent>? events)
        {
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
            this.Events = events;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchMonitorWebhookOutput" /> class.
        /// </summary>
        public SearchMonitorWebhookOutput()
        {
        }

    }
}