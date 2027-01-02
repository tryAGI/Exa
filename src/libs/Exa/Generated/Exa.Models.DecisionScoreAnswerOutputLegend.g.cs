
#nullable enable

namespace Exa
{
    /// <summary>
    /// Each level's description from the question's `criteria`, keyed by the level's index from 0 as a string.<br/>
    /// Example: {"0":"Not a software company","1":"Software, but not for developers or data teams","2":"Builds software for developers or data teams"}
    /// </summary>
    public sealed partial class DecisionScoreAnswerOutputLegend
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}