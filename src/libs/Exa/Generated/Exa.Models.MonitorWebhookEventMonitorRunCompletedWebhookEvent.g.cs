
#nullable enable

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class MonitorWebhookEventMonitorRunCompletedWebhookEvent
    {
        /// <summary>
        /// The unique identifier for the event. A retried delivery repeats the id, so use it to ignore duplicates.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The type of object
        /// </summary>
        /// <default>"event"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        public string Object { get; set; } = "event";

        /// <summary>
        /// The type of event
        /// </summary>
        /// <default>"monitor.run.completed"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "monitor.run.completed";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("data")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Exa.JsonConverters.OneOfJsonConverter<global::Exa.SearchMonitorRunEventData, global::Exa.UrlMonitorRunEventData>))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Exa.OneOf<global::Exa.SearchMonitorRunEventData, global::Exa.UrlMonitorRunEventData> Data { get; set; }

        /// <summary>
        /// When the event occurred
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("createdAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="MonitorWebhookEventMonitorRunCompletedWebhookEvent" /> class.
        /// </summary>
        /// <param name="id">
        /// The unique identifier for the event. A retried delivery repeats the id, so use it to ignore duplicates.
        /// </param>
        /// <param name="data"></param>
        /// <param name="createdAt">
        /// When the event occurred
        /// </param>
        /// <param name="object">
        /// The type of object
        /// </param>
        /// <param name="type">
        /// The type of event
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public MonitorWebhookEventMonitorRunCompletedWebhookEvent(
            string id,
            global::Exa.OneOf<global::Exa.SearchMonitorRunEventData, global::Exa.UrlMonitorRunEventData> data,
            global::System.DateTime createdAt,
            string @object = "event",
            string type = "monitor.run.completed")
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Object = @object;
            this.Type = type;
            this.Data = data;
            this.CreatedAt = createdAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="MonitorWebhookEventMonitorRunCompletedWebhookEvent" /> class.
        /// </summary>
        public MonitorWebhookEventMonitorRunCompletedWebhookEvent()
        {
        }

    }
}