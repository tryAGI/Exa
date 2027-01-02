
#nullable enable

namespace Exa
{
    /// <summary>
    /// The secret replaced by an earlier rotation, which keeps working during its grace period.
    /// </summary>
    public sealed partial class ApiKeyPreviousSecret
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiresAt")]
        public global::System.DateTime? ExpiresAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKeyPreviousSecret" /> class.
        /// </summary>
        /// <param name="expiresAt"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ApiKeyPreviousSecret(
            global::System.DateTime? expiresAt)
        {
            this.ExpiresAt = expiresAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiKeyPreviousSecret" /> class.
        /// </summary>
        public ApiKeyPreviousSecret()
        {
        }

    }
}