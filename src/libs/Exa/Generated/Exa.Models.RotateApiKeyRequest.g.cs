
#nullable enable

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RotateApiKeyRequest
    {
        /// <summary>
        /// How long the current secret keeps working after it is replaced, in whole seconds, from 0 to 7776000 (90 days). With `0`, it stops working within seconds. A key has at most one previous secret. While one still works, only `0` is accepted, and it doesn't revoke that previous secret.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gracePeriodSeconds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int GracePeriodSeconds { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RotateApiKeyRequest" /> class.
        /// </summary>
        /// <param name="gracePeriodSeconds">
        /// How long the current secret keeps working after it is replaced, in whole seconds, from 0 to 7776000 (90 days). With `0`, it stops working within seconds. A key has at most one previous secret. While one still works, only `0` is accepted, and it doesn't revoke that previous secret.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RotateApiKeyRequest(
            int gracePeriodSeconds)
        {
            this.GracePeriodSeconds = gracePeriodSeconds;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RotateApiKeyRequest" /> class.
        /// </summary>
        public RotateApiKeyRequest()
        {
        }

    }
}