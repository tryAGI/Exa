
#nullable enable

namespace Exa
{
    /// <summary>
    /// A single field-level validation failure.
    /// </summary>
    public sealed partial class ApiErrorDetail
    {
        /// <summary>
        /// JSON path to the request field that failed validation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Path { get; set; }

        /// <summary>
        /// Machine-readable validation failure code. This is an OPEN set: new values may be added at any time, so treat unrecognized values as a generic member of the set. Known values: REQUIRED, INVALID_TYPE, INVALID_VALUE, OUT_OF_RANGE, UNKNOWN_FIELD.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Code { get; set; }

        /// <summary>
        /// Human-readable description of this validation failure.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiErrorDetail" /> class.
        /// </summary>
        /// <param name="path">
        /// JSON path to the request field that failed validation.
        /// </param>
        /// <param name="code">
        /// Machine-readable validation failure code. This is an OPEN set: new values may be added at any time, so treat unrecognized values as a generic member of the set. Known values: REQUIRED, INVALID_TYPE, INVALID_VALUE, OUT_OF_RANGE, UNKNOWN_FIELD.
        /// </param>
        /// <param name="message">
        /// Human-readable description of this validation failure.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ApiErrorDetail(
            string path,
            string code,
            string message)
        {
            this.Path = path ?? throw new global::System.ArgumentNullException(nameof(path));
            this.Code = code ?? throw new global::System.ArgumentNullException(nameof(code));
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiErrorDetail" /> class.
        /// </summary>
        public ApiErrorDetail()
        {
        }

    }
}