
#nullable enable

namespace Exa
{
    /// <summary>
    /// The costs are still being computed. Call again after the `Retry-After` seconds.
    /// </summary>
    public sealed partial class CostsRunning
    {
        /// <summary>
        /// Always `running`.
        /// </summary>
        /// <default>"running"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        public string Status { get; set; } = "running";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CostsRunning" /> class.
        /// </summary>
        /// <param name="status">
        /// Always `running`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CostsRunning(
            string status = "running")
        {
            this.Status = status;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CostsRunning" /> class.
        /// </summary>
        public CostsRunning()
        {
        }

    }
}