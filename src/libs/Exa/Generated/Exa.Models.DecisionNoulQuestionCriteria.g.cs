
#nullable enable

namespace Exa
{
    /// <summary>
    /// What makes the statement true and what makes it false.
    /// </summary>
    public sealed partial class DecisionNoulQuestionCriteria
    {
        /// <summary>
        /// When the statement is true.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("true")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string True { get; set; }

        /// <summary>
        /// When the statement is false.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("false")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string False { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionNoulQuestionCriteria" /> class.
        /// </summary>
        /// <param name="true">
        /// When the statement is true.
        /// </param>
        /// <param name="false">
        /// When the statement is false.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DecisionNoulQuestionCriteria(
            string @true,
            string @false)
        {
            this.True = @true ?? throw new global::System.ArgumentNullException(nameof(@true));
            this.False = @false ?? throw new global::System.ArgumentNullException(nameof(@false));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DecisionNoulQuestionCriteria" /> class.
        /// </summary>
        public DecisionNoulQuestionCriteria()
        {
        }

    }
}