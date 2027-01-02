
#nullable enable

namespace Exa
{
    /// <summary>
    /// Error response whose `error` is an object. Endpoints that return `ErrorResponse` send `error` as a string instead.
    /// </summary>
    public sealed partial class ApiErrorResponse
    {
        /// <summary>
        /// Unique identifier for the request, for support and debugging.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("requestId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string RequestId { get; set; }

        /// <summary>
        /// The error of a failed request.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Exa.ApiErrorObject Error { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiErrorResponse" /> class.
        /// </summary>
        /// <param name="requestId">
        /// Unique identifier for the request, for support and debugging.
        /// </param>
        /// <param name="error">
        /// The error of a failed request.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ApiErrorResponse(
            string requestId,
            global::Exa.ApiErrorObject error)
        {
            this.RequestId = requestId ?? throw new global::System.ArgumentNullException(nameof(requestId));
            this.Error = error ?? throw new global::System.ArgumentNullException(nameof(error));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiErrorResponse" /> class.
        /// </summary>
        public ApiErrorResponse()
        {
        }

    }
}