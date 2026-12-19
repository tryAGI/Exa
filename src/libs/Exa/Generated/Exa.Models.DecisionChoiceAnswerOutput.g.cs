
#nullable enable

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class DecisionChoiceAnswerOutput
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"choice"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "choice";

        /// <summary>
        /// The most likely option.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("choice")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Choice { get; set; }

        /// <summary>
        /// The probability of each option, keyed by option.
        /// </summary>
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
        /// Initializes a new instance of the <see cref="DecisionChoiceAnswerOutput" /> class.
        /// </summary>
        /// <param name="choice">
        /// The most likely option.
        /// </param>
        /// <param name="probabilities">
        /// The probability of each option, keyed by option.
        /// </param>
        /// <param name="confidence">
        /// The model's confidence in the answer, from 0 to 1.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionChoiceAnswerOutput(
            string choice,
            global::System.Collections.Generic.Dictionary<string, double> probabilities,
            double confidence,
            string type = "choice")
        {
            this.Type = type;
            this.Choice = choice ?? throw new global::System.ArgumentNullException(nameof(choice));
            this.Probabilities = probabilities ?? throw new global::System.ArgumentNullException(nameof(probabilities));
            this.Confidence = confidence;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionChoiceAnswerOutput" /> class.
        /// </summary>
        public DecisionChoiceAnswerOutput()
        {
        }

    }
}