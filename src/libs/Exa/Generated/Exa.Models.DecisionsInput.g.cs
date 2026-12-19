
#nullable enable

namespace Exa
{
    /// <summary>
    /// Typed questions answered from the search results and returned in `decisions`, beside the usual `results`. Works with every search type, including `lite`. Not available under HIPAA, including `compliance: "hipaa"`. Such a request is rejected with a 400. When the query, `decisions.decisionPrompt` and `decisions.questions` together are too long to judge beside the results, the request is rejected with a 400 naming what to shorten.<br/>
    /// Example: {"questions":{"status":{"type":"choice","instructions":"What is Mailgun\u0027s status today?","criteria":{"operating":"Still operating as an independent company, private or public","acquired":"Acquired by or merged into another company","shut_down":"Shut down or stopped operating"}},"sells_to_businesses":{"type":"noul","instructions":"Does Mailgun sell mainly to businesses rather than to consumers?"}},"decisionPrompt":"Answer about Mailgun, the company at https://www.mailgun.com. Ignore other companies with a similar name."}
    /// </summary>
    public sealed partial class DecisionsInput
    {
        /// <summary>
        /// 1 to 100 named questions. Each answer is returned under the question's name. Names are 1 to 64 letters, digits, underscores or hyphens. A question's name, instructions and criteria together are at most 5,000 characters, and all questions' together at most 15,000.<br/>
        /// Example: {"status":{"type":"choice","instructions":"What is Mailgun\u0027s status today?","criteria":{"operating":"Still operating as an independent company, private or public","acquired":"Acquired by or merged into another company","shut_down":"Shut down or stopped operating"}},"sells_to_businesses":{"type":"noul","instructions":"Does Mailgun sell mainly to businesses rather than to consumers?"}}
        /// </summary>
        /// <example>{"status":{"type":"choice","instructions":"What is Mailgun\u0027s status today?","criteria":{"operating":"Still operating as an independent company, private or public","acquired":"Acquired by or merged into another company","shut_down":"Shut down or stopped operating"}},"sells_to_businesses":{"type":"noul","instructions":"Does Mailgun sell mainly to businesses rather than to consumers?"}}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("questions")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::Exa.DecisionQuestion> Questions { get; set; }

        /// <summary>
        /// Guidance applied to every question, such as which company the questions are about or which sources count as evidence. At most 5,000 characters.<br/>
        /// Example: Answer about Mailgun, the company at https://www.mailgun.com. Ignore other companies with a similar name.
        /// </summary>
        /// <example>Answer about Mailgun, the company at https://www.mailgun.com. Ignore other companies with a similar name.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("decisionPrompt")]
        public string? DecisionPrompt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsInput" /> class.
        /// </summary>
        /// <param name="questions">
        /// 1 to 100 named questions. Each answer is returned under the question's name. Names are 1 to 64 letters, digits, underscores or hyphens. A question's name, instructions and criteria together are at most 5,000 characters, and all questions' together at most 15,000.<br/>
        /// Example: {"status":{"type":"choice","instructions":"What is Mailgun\u0027s status today?","criteria":{"operating":"Still operating as an independent company, private or public","acquired":"Acquired by or merged into another company","shut_down":"Shut down or stopped operating"}},"sells_to_businesses":{"type":"noul","instructions":"Does Mailgun sell mainly to businesses rather than to consumers?"}}
        /// </param>
        /// <param name="decisionPrompt">
        /// Guidance applied to every question, such as which company the questions are about or which sources count as evidence. At most 5,000 characters.<br/>
        /// Example: Answer about Mailgun, the company at https://www.mailgun.com. Ignore other companies with a similar name.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionsInput(
            global::System.Collections.Generic.Dictionary<string, global::Exa.DecisionQuestion> questions,
            string? decisionPrompt)
        {
            this.Questions = questions ?? throw new global::System.ArgumentNullException(nameof(questions));
            this.DecisionPrompt = decisionPrompt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionsInput" /> class.
        /// </summary>
        public DecisionsInput()
        {
        }

    }
}