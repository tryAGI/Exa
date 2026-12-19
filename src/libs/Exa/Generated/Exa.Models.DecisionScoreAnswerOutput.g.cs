
#nullable enable

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionScoreAnswerOutput
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"score"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "score";

        /// <summary>
        /// Probability-weighted mean of the level indices, from 0 to the number of levels minus 1. Can be fractional.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("score")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Score { get; set; }

        /// <summary>
        /// Each level's description from the question's `criteria`, keyed by the level's index from 0 as a string.<br/>
        /// Example: {"0":"Not a software company","1":"Software, but not for developers or data teams","2":"Builds software for developers or data teams"}
        /// </summary>
        /// <example>{"0":"Not a software company","1":"Software, but not for developers or data teams","2":"Builds software for developers or data teams"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("legend")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> Legend { get; set; }

        /// <summary>
        /// The probability of each level, keyed by the level's index as in `legend`.<br/>
        /// Example: {"0":0,"1":0.02,"2":0.98}
        /// </summary>
        /// <example>{"0":0,"1":0.02,"2":0.98}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("probabilities")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, double> Probabilities { get; set; }

        /// <summary>
        /// The model's confidence in the answer, from 0 to 1.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("confidence")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Confidence { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionScoreAnswerOutput" /> class.
        /// </summary>
        /// <param name="score">
        /// Probability-weighted mean of the level indices, from 0 to the number of levels minus 1. Can be fractional.
        /// </param>
        /// <param name="legend">
        /// Each level's description from the question's `criteria`, keyed by the level's index from 0 as a string.<br/>
        /// Example: {"0":"Not a software company","1":"Software, but not for developers or data teams","2":"Builds software for developers or data teams"}
        /// </param>
        /// <param name="probabilities">
        /// The probability of each level, keyed by the level's index as in `legend`.<br/>
        /// Example: {"0":0,"1":0.02,"2":0.98}
        /// </param>
        /// <param name="confidence">
        /// The model's confidence in the answer, from 0 to 1.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionScoreAnswerOutput(
            double score,
            global::System.Collections.Generic.Dictionary<string, string> legend,
            global::System.Collections.Generic.Dictionary<string, double> probabilities,
            double confidence,
            string type = "score")
        {
            this.Type = type;
            this.Score = score;
            this.Legend = legend ?? throw new global::System.ArgumentNullException(nameof(legend));
            this.Probabilities = probabilities ?? throw new global::System.ArgumentNullException(nameof(probabilities));
            this.Confidence = confidence;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionScoreAnswerOutput" /> class.
        /// </summary>
        public DecisionScoreAnswerOutput()
        {
        }

    }
}