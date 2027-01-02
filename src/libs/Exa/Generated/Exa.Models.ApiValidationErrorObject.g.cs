
#nullable enable

namespace Exa
{
    /// <summary>
    /// The error of an invalid request, with the fields that failed.
    /// </summary>
    public sealed partial class ApiValidationErrorObject
    {
        /// <summary>
        /// Machine-readable error code identifying the failure. This is an OPEN set: new values may be added at any time, so treat unrecognized values as a generic member of the set. Known values: INTERNAL_ERROR, INVALID_API_KEY, INVALID_REQUEST, INSUFFICIENT_SCOPE, PERMISSION_DENIED, NOT_FOUND, CONFLICT, FAILED_PRECONDITION, RATE_LIMIT_EXCEEDED, NO_MORE_CREDITS, BUDGET_EXCEEDED, QUOTA_EXCEEDED, PROHIBITED_CONTENT, FEATURE_DISABLED, IDEMPOTENCY_KEY_REUSED, SERVICE_OVERLOADED, SERVICE_UNAVAILABLE, TEAM_NOT_FOUND, RUN_NOT_FOUND, PREVIOUS_RUN_NOT_FOUND, PREVIOUS_RUN_NOT_COMPLETED, CONCURRENCY_LIMIT_REACHED, INVALID_OUTPUT_SCHEMA, INVALID_DATA_SOURCE, TIMEOUT, TIMEOUT_ERROR, SERVER_ERROR, TEAM_BLOCKED, TEAM_BUDGET_EXCEEDED, API_KEY_BUDGET_EXCEEDED, REGION_UNAVAILABLE, OUTPUT_TOO_LARGE, MANAGED_KEY, PREVIOUS_SECRET_ACTIVE, KEY_DISABLED, KEY_IN_USE, KEY_LIMIT_REACHED, BUDGETS_NOT_ENABLED, TEAM_BUDGET_SET.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Code { get; set; }

        /// <summary>
        /// Human-readable message describing the error.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// Field-level failure details, with at least one entry per failing field.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("details")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Exa.ApiErrorDetail> Details { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiValidationErrorObject" /> class.
        /// </summary>
        /// <param name="code">
        /// Machine-readable error code identifying the failure. This is an OPEN set: new values may be added at any time, so treat unrecognized values as a generic member of the set. Known values: INTERNAL_ERROR, INVALID_API_KEY, INVALID_REQUEST, INSUFFICIENT_SCOPE, PERMISSION_DENIED, NOT_FOUND, CONFLICT, FAILED_PRECONDITION, RATE_LIMIT_EXCEEDED, NO_MORE_CREDITS, BUDGET_EXCEEDED, QUOTA_EXCEEDED, PROHIBITED_CONTENT, FEATURE_DISABLED, IDEMPOTENCY_KEY_REUSED, SERVICE_OVERLOADED, SERVICE_UNAVAILABLE, TEAM_NOT_FOUND, RUN_NOT_FOUND, PREVIOUS_RUN_NOT_FOUND, PREVIOUS_RUN_NOT_COMPLETED, CONCURRENCY_LIMIT_REACHED, INVALID_OUTPUT_SCHEMA, INVALID_DATA_SOURCE, TIMEOUT, TIMEOUT_ERROR, SERVER_ERROR, TEAM_BLOCKED, TEAM_BUDGET_EXCEEDED, API_KEY_BUDGET_EXCEEDED, REGION_UNAVAILABLE, OUTPUT_TOO_LARGE, MANAGED_KEY, PREVIOUS_SECRET_ACTIVE, KEY_DISABLED, KEY_IN_USE, KEY_LIMIT_REACHED, BUDGETS_NOT_ENABLED, TEAM_BUDGET_SET.
        /// </param>
        /// <param name="message">
        /// Human-readable message describing the error.
        /// </param>
        /// <param name="details">
        /// Field-level failure details, with at least one entry per failing field.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ApiValidationErrorObject(
            string code,
            string message,
            global::System.Collections.Generic.IList<global::Exa.ApiErrorDetail> details)
        {
            this.Code = code ?? throw new global::System.ArgumentNullException(nameof(code));
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.Details = details ?? throw new global::System.ArgumentNullException(nameof(details));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiValidationErrorObject" /> class.
        /// </summary>
        public ApiValidationErrorObject()
        {
        }

    }
}