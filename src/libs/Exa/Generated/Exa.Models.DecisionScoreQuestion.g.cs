
#nullable enable

namespace Exa
{
    /// <summary>
    /// A rating against ordered levels. Answered with the probability-weighted mean of the level indices, a probability for each level and a confidence.
    /// </summary>
    public sealed partial class DecisionScoreQuestion
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"score"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "score";

        /// <summary>
        /// What to decide, in plain language.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Instructions { get; set; }

        /// <summary>
        /// 2 to 10 levels, lowest first. Levels are indexed from 0.<br/>
        /// Example: [Not a software company, Software, but not for developers or data teams, Builds software for developers or data teams]
        /// </summary>
        /// <example>[Not a software company, Software, but not for developers or data teams, Builds software for developers or data teams]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Criteria { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionScoreQuestion" /> class.
        /// </summary>
        /// <param name="instructions">
        /// What to decide, in plain language.
        /// </param>
        /// <param name="criteria">
        /// 2 to 10 levels, lowest first. Levels are indexed from 0.<br/>
        /// Example: [Not a software company, Software, but not for developers or data teams, Builds software for developers or data teams]
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionScoreQuestion(
            string instructions,
            global::System.Collections.Generic.IList<string> criteria,
            string type = "score")
        {
            this.Type = type;
            this.Instructions = instructions ?? throw new global::System.ArgumentNullException(nameof(instructions));
            this.Criteria = criteria ?? throw new global::System.ArgumentNullException(nameof(criteria));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionScoreQuestion" /> class.
        /// </summary>
        public DecisionScoreQuestion()
        {
        }

    }
}