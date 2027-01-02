
#nullable enable

namespace Exa
{
    /// <summary>
    /// A pick among named options. Answered with one option, a probability for each and a confidence.
    /// </summary>
    public sealed partial class DecisionChoiceQuestion
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"choice"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "choice";

        /// <summary>
        /// What to decide, in plain language.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instructions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Instructions { get; set; }

        /// <summary>
        /// 2 to 255 options. Each key is an option the answer can return, and each value describes when it applies.<br/>
        /// Example: {"operating":"Still operating as an independent company, private or public","acquired":"Acquired by or merged into another company","shut_down":"Shut down or stopped operating"}
        /// </summary>
        /// <example>{"operating":"Still operating as an independent company, private or public","acquired":"Acquired by or merged into another company","shut_down":"Shut down or stopped operating"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("criteria")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, string> Criteria { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionChoiceQuestion" /> class.
        /// </summary>
        /// <param name="instructions">
        /// What to decide, in plain language.
        /// </param>
        /// <param name="criteria">
        /// 2 to 255 options. Each key is an option the answer can return, and each value describes when it applies.<br/>
        /// Example: {"operating":"Still operating as an independent company, private or public","acquired":"Acquired by or merged into another company","shut_down":"Shut down or stopped operating"}
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionChoiceQuestion(
            string instructions,
            global::System.Collections.Generic.Dictionary<string, string> criteria,
            string type = "choice")
        {
            this.Type = type;
            this.Instructions = instructions ?? throw new global::System.ArgumentNullException(nameof(instructions));
            this.Criteria = criteria ?? throw new global::System.ArgumentNullException(nameof(criteria));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionChoiceQuestion" /> class.
        /// </summary>
        public DecisionChoiceQuestion()
        {
        }

    }
}