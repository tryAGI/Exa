
#nullable enable

namespace Exa
{
    /// <summary>
    /// 2 to 255 options. Each key is an option the answer can return, and each value describes when it applies.<br/>
    /// Example: {"operating":"Still operating as an independent company, private or public","acquired":"Acquired by or merged into another company","shut_down":"Shut down or stopped operating"}
    /// </summary>
    public sealed partial class DecisionChoiceQuestionCriteria
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}