
#nullable enable

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateUrlMonitorParameters
    {
        /// <summary>
        /// An optional name for the monitor
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trigger")]
        public global::Exa.SearchMonitorTrigger? Trigger { get; set; }

        /// <summary>
        /// Optional key-value metadata. Echoed back in webhook deliveries so you can route updates to systems like Slack.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public global::System.Collections.Generic.Dictionary<string, string>? Metadata { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Exa.SearchMonitorWebhook Webhook { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>"url"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "url";

        /// <summary>
        /// The HTTP or HTTPS URL to check.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        public string? Url { get; set; }

        /// <summary>
        /// Unique pages to check, in response order. Send either url or urls, not both.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("urls")]
        public global::System.Collections.Generic.IList<string>? Urls { get; set; }

        /// <summary>
        /// Only report changes that satisfy these instructions. Omit to report any text change. Up to 4096 characters. Changing instructions starts a new baseline. Changing only outputSchema preserves it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        /// Controls the format of the run output. Defaults to `{ "type": "text" }` if not specified. When `type` is `"text"`, the output is a plain text summary. When `type` is `"object"`, the output is structured JSON. If no `properties` are specified with `"object"` type, a schema is inferred automatically; otherwise the output adheres to the provided schema.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outputSchema")]
        public global::Exa.SearchMonitorOutputSchemaVariant1? OutputSchema { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateUrlMonitorParameters" /> class.
        /// </summary>
        /// <param name="webhook"></param>
        /// <param name="name">
        /// An optional name for the monitor
        /// </param>
        /// <param name="trigger"></param>
        /// <param name="metadata">
        /// Optional key-value metadata. Echoed back in webhook deliveries so you can route updates to systems like Slack.
        /// </param>
        /// <param name="url">
        /// The HTTP or HTTPS URL to check.
        /// </param>
        /// <param name="urls">
        /// Unique pages to check, in response order. Send either url or urls, not both.
        /// </param>
        /// <param name="instructions">
        /// Only report changes that satisfy these instructions. Omit to report any text change. Up to 4096 characters. Changing instructions starts a new baseline. Changing only outputSchema preserves it.
        /// </param>
        /// <param name="outputSchema">
        /// Controls the format of the run output. Defaults to `{ "type": "text" }` if not specified. When `type` is `"text"`, the output is a plain text summary. When `type` is `"object"`, the output is structured JSON. If no `properties` are specified with `"object"` type, a schema is inferred automatically; otherwise the output adheres to the provided schema.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateUrlMonitorParameters(
            global::Exa.SearchMonitorWebhook webhook,
            string? name,
            global::Exa.SearchMonitorTrigger? trigger,
            global::System.Collections.Generic.Dictionary<string, string>? metadata,
            string? url,
            global::System.Collections.Generic.IList<string>? urls,
            string? instructions,
            global::Exa.SearchMonitorOutputSchemaVariant1? outputSchema,
            string type = "url")
        {
            this.Name = name;
            this.Trigger = trigger;
            this.Metadata = metadata;
            this.Webhook = webhook ?? throw new global::System.ArgumentNullException(nameof(webhook));
            this.Type = type;
            this.Url = url;
            this.Urls = urls;
            this.Instructions = instructions;
            this.OutputSchema = outputSchema;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateUrlMonitorParameters" /> class.
        /// </summary>
        public CreateUrlMonitorParameters()
        {
        }

        /// <summary>
        /// Creates a new <see cref="CreateUrlMonitorParameters"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static CreateUrlMonitorParameters FromWebhook(global::Exa.SearchMonitorWebhook webhook)
        {
            return new CreateUrlMonitorParameters
            {
                Webhook = webhook,
            };
        }

    }
}