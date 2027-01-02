
#nullable enable

namespace Exa
{
    /// <summary>
    /// Part of the balance that expires at one instant.
    /// </summary>
    public sealed partial class ExpiringBalance
    {
        /// <summary>
        /// Balance that expires, in US dollars.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("amountDollars")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double AmountDollars { get; set; }

        /// <summary>
        /// When the balance expires.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiresAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ExpiringBalance" /> class.
        /// </summary>
        /// <param name="amountDollars">
        /// Balance that expires, in US dollars.
        /// </param>
        /// <param name="expiresAt">
        /// When the balance expires.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ExpiringBalance(
            double amountDollars,
            global::System.DateTime expiresAt)
        {
            this.AmountDollars = amountDollars;
            this.ExpiresAt = expiresAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ExpiringBalance" /> class.
        /// </summary>
        public ExpiringBalance()
        {
        }

    }
}