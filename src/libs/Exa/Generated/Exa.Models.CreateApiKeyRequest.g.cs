
#nullable enable

namespace Exa
{
    /// <summary>
    /// A new team key. It acts for the whole team, with full access to the team's API, within the limits set here.
    /// </summary>
    public sealed partial class CreateApiKeyRequest
    {
        /// <summary>
        /// Display name, 1 to 100 characters after trimming. Names need not be unique.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Requests per second. Omit or set to the team's current limit to inherit future changes. `null` is treated as omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("rateLimit")]
        public int? RateLimit { get; set; }

        /// <summary>
        /// Spending limit per billing cycle in USD, with up to two decimal places. Omit for no budget. `null` is treated as omitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("budgetDollars")]
        public double? BudgetDollars { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateApiKeyRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// Display name, 1 to 100 characters after trimming. Names need not be unique.
        /// </param>
        /// <param name="rateLimit">
        /// Requests per second. Omit or set to the team's current limit to inherit future changes. `null` is treated as omitted.
        /// </param>
        /// <param name="budgetDollars">
        /// Spending limit per billing cycle in USD, with up to two decimal places. Omit for no budget. `null` is treated as omitted.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateApiKeyRequest(
            string name,
            int? rateLimit,
            double? budgetDollars)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.RateLimit = rateLimit;
            this.BudgetDollars = budgetDollars;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateApiKeyRequest" /> class.
        /// </summary>
        public CreateApiKeyRequest()
        {
        }

    }
}