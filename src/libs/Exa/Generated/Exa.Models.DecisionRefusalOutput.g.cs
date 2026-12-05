
#nullable enable

namespace Exa
{
    /// <summary>
    /// No answer for this question. Handle it as its own outcome, not as false, the first option or a zero score.
    /// </summary>
    public sealed partial class DecisionRefusalOutput
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"refusal"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "refusal";

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionRefusalOutput" /> class.
        /// </summary>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionRefusalOutput(
            string type = "refusal")
        {
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionRefusalOutput" /> class.
        /// </summary>
        public DecisionRefusalOutput()
        {
        }

    }
}