
#nullable enable

namespace Exa
{
    /// <summary>
    /// 1 to 100 named questions. Each answer is returned under the question's name. Names are 1 to 64 letters, digits, underscores or hyphens. A question's name, instructions and criteria together are at most 5,000 characters, and all questions' together at most 15,000.<br/>
    /// Example: {"status":{"type":"choice","instructions":"What is Mailgun\u0027s status today?","criteria":{"operating":"Still operating as an independent company, private or public","acquired":"Acquired by or merged into another company","shut_down":"Shut down or stopped operating"}},"sells_to_businesses":{"type":"noul","instructions":"Does Mailgun sell mainly to businesses rather than to consumers?"}}
    /// </summary>
    public sealed partial class DecisionsInputQuestions
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}