
#nullable enable

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateUrlMonitorTargetsParameters
    {
        /// <summary>
        /// Update the monitor status (can only set to `active` or `paused`)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Exa.JsonConverters.UpdateUrlMonitorTargetsParametersStatusJsonConverter))]
        public global::Exa.UpdateUrlMonitorTargetsParametersStatus? Status { get; set; }

        /// <summary>
        /// Update metadata. Set to null to remove. Echoed back in webhook deliveries so you can route updates to systems like Slack.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("metadata")]
        public global::System.Collections.Generic.Dictionary<string, string>? Metadata { get; set; }

        /// <summary>
        /// Partial webhook params to merge. All fields are optional for updates.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook")]
        public global::Exa.UpdateUrlMonitorTargetsParametersWebhook? Webhook { get; set; }

        /// <summary>
        /// Update the monitor name
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Unique pages to check, in response order. Send either url or urls, not both.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("urls")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Urls { get; set; }

        /// <summary>
        /// What changes to report. Set to null to clear the instructions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        public string? Instructions { get; set; }

        /// <summary>
        /// Update the schedule. Set to null to remove the schedule.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("trigger")]
        public global::Exa.SearchMonitorTrigger? Trigger { get; set; }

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
        /// Initializes a new instance of the <see cref="UpdateUrlMonitorTargetsParameters" /> class.
        /// </summary>
        /// <param name="urls">
        /// Unique pages to check, in response order. Send either url or urls, not both.
        /// </param>
        /// <param name="status">
        /// Update the monitor status (can only set to `active` or `paused`)
        /// </param>
        /// <param name="metadata">
        /// Update metadata. Set to null to remove. Echoed back in webhook deliveries so you can route updates to systems like Slack.
        /// </param>
        /// <param name="webhook">
        /// Partial webhook params to merge. All fields are optional for updates.
        /// </param>
        /// <param name="name">
        /// Update the monitor name
        /// </param>
        /// <param name="instructions">
        /// What changes to report. Set to null to clear the instructions.
        /// </param>
        /// <param name="trigger">
        /// Update the schedule. Set to null to remove the schedule.
        /// </param>
        /// <param name="outputSchema">
        /// Controls the format of the run output. Defaults to `{ "type": "text" }` if not specified. When `type` is `"text"`, the output is a plain text summary. When `type` is `"object"`, the output is structured JSON. If no `properties` are specified with `"object"` type, a schema is inferred automatically; otherwise the output adheres to the provided schema.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateUrlMonitorTargetsParameters(
            global::System.Collections.Generic.IList<string> urls,
            global::Exa.UpdateUrlMonitorTargetsParametersStatus? status,
            global::System.Collections.Generic.Dictionary<string, string>? metadata,
            global::Exa.UpdateUrlMonitorTargetsParametersWebhook? webhook,
            string? name,
            string? instructions,
            global::Exa.SearchMonitorTrigger? trigger,
            global::Exa.SearchMonitorOutputSchemaVariant1? outputSchema)
        {
            this.Status = status;
            this.Metadata = metadata;
            this.Webhook = webhook;
            this.Name = name;
            this.Urls = urls ?? throw new global::System.ArgumentNullException(nameof(urls));
            this.Instructions = instructions;
            this.Trigger = trigger;
            this.OutputSchema = outputSchema;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateUrlMonitorTargetsParameters" /> class.
        /// </summary>
        public UpdateUrlMonitorTargetsParameters()
        {
        }

    }
}