
#nullable enable

namespace Exa
{
    /// <summary>
    /// The fields to change. Send at least one field.
    /// </summary>
    public sealed partial class UpdateApiKeyRequest
    {
        /// <summary>
        /// Display name, 1 to 100 characters after trimming. Names need not be unique. Can't be `null`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Requests per second. Setting the team's current limit stores `null` and inherits future changes. Omit to leave unchanged. `null` clears the value, and a value sets it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rateLimit")]
        public int? RateLimit { get; set; }

        /// <summary>
        /// Spending limit per billing cycle in USD, with up to two decimal places. Budget changes can take up to an hour to take effect. Omit to leave unchanged. `null` clears the value, and a value sets it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("budgetDollars")]
        public double? BudgetDollars { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateApiKeyRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// Display name, 1 to 100 characters after trimming. Names need not be unique. Can't be `null`.
        /// </param>
        /// <param name="rateLimit">
        /// Requests per second. Setting the team's current limit stores `null` and inherits future changes. Omit to leave unchanged. `null` clears the value, and a value sets it.
        /// </param>
        /// <param name="budgetDollars">
        /// Spending limit per billing cycle in USD, with up to two decimal places. Budget changes can take up to an hour to take effect. Omit to leave unchanged. `null` clears the value, and a value sets it.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateApiKeyRequest(
            string? name,
            int? rateLimit,
            double? budgetDollars)
        {
            this.Name = name;
            this.RateLimit = rateLimit;
            this.BudgetDollars = budgetDollars;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateApiKeyRequest" /> class.
        /// </summary>
        public UpdateApiKeyRequest()
        {
        }

    }
}