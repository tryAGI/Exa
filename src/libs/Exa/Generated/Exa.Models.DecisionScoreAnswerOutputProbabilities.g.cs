
#nullable enable

namespace Exa
{
    /// <summary>
    /// The probability of each level, keyed by the level's index as in `legend`.<br/>
    /// Example: {"0":0,"1":0.02,"2":0.98}
    /// </summary>
    public sealed partial class DecisionScoreAnswerOutputProbabilities
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}