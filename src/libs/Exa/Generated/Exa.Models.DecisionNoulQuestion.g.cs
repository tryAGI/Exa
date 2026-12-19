
#nullable enable

namespace Exa
{
    /// <summary>
    /// A yes/no question, written as a statement that is true or false. Answered with the probability that it is true.
    /// </summary>
    public sealed partial class DecisionNoulQuestion
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"noul"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "noul";

        /// <summary>
        /// What to decide, in plain language.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Instructions { get; set; }

        /// <summary>
        /// What makes the statement true and what makes it false.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria")]
        public global::Exa.DecisionNoulQuestionCriteria? Criteria { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionNoulQuestion" /> class.
        /// </summary>
        /// <param name="instructions">
        /// What to decide, in plain language.
        /// </param>
        /// <param name="criteria">
        /// What makes the statement true and what makes it false.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionNoulQuestion(
            string instructions,
            global::Exa.DecisionNoulQuestionCriteria? criteria,
            string type = "noul")
        {
            this.Type = type;
            this.Instructions = instructions ?? throw new global::System.ArgumentNullException(nameof(instructions));
            this.Criteria = criteria;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionNoulQuestion" /> class.
        /// </summary>
        public DecisionNoulQuestion()
        {
        }

        /// <summary>
        /// Creates a new <see cref="DecisionNoulQuestion"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static DecisionNoulQuestion FromInstructions(string instructions)
        {
            return new DecisionNoulQuestion
            {
                Instructions = instructions,
            };
        }

    }
}