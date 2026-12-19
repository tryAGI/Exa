
#nullable enable

namespace Exa
{
    /// <summary>
    /// Answers to the request's `decisions`, judged from the highlights of the top results, up to 20 and no more than `numResults`. Probabilities, scores and confidences have at most 4 decimal places. Returned when `decisions` is set.
    /// </summary>
    public sealed partial class SearchDecisionsOutput
    {
        /// <summary>
        /// One answer for every question, keyed by the question's name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("answers")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::Exa.DecisionAnswerOutput> Answers { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchDecisionsOutput" /> class.
        /// </summary>
        /// <param name="answers">
        /// One answer for every question, keyed by the question's name.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SearchDecisionsOutput(
            global::System.Collections.Generic.Dictionary<string, global::Exa.DecisionAnswerOutput> answers)
        {
            this.Answers = answers ?? throw new global::System.ArgumentNullException(nameof(answers));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchDecisionsOutput" /> class.
        /// </summary>
        public SearchDecisionsOutput()
        {
        }

    }
}