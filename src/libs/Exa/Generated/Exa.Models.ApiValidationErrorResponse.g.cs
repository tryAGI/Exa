
#nullable enable

namespace Exa
{
    /// <summary>
    /// Error response to an invalid request. `error.details` lists the failing fields.
    /// </summary>
    public sealed partial class ApiValidationErrorResponse
    {
        /// <summary>
        /// Unique identifier for the request, for support and debugging.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("requestId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RequestId { get; set; }

        /// <summary>
        /// The error of an invalid request, with the fields that failed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Exa.ApiValidationErrorObject Error { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiValidationErrorResponse" /> class.
        /// </summary>
        /// <param name="requestId">
        /// Unique identifier for the request, for support and debugging.
        /// </param>
        /// <param name="error">
        /// The error of an invalid request, with the fields that failed.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ApiValidationErrorResponse(
            string requestId,
            global::Exa.ApiValidationErrorObject error)
        {
            this.RequestId = requestId ?? throw new global::System.ArgumentNullException(nameof(requestId));
            this.Error = error ?? throw new global::System.ArgumentNullException(nameof(error));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiValidationErrorResponse" /> class.
        /// </summary>
        public ApiValidationErrorResponse()
        {
        }

    }
}