
#nullable enable

namespace Exa
{
    /// <summary>
    /// The team's prepaid credit balance.
    /// </summary>
    public sealed partial class Balance
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("balanceDollars")]
        public double? BalanceDollars { get; set; }

        /// <summary>
        /// Balance that will expire, soonest first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expiringBalance")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Exa.ExpiringBalance> ExpiringBalance { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Balance" /> class.
        /// </summary>
        /// <param name="expiringBalance">
        /// Balance that will expire, soonest first.
        /// </param>
        /// <param name="balanceDollars"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Balance(
            global::System.Collections.Generic.IList<global::Exa.ExpiringBalance> expiringBalance,
            double? balanceDollars)
        {
            this.BalanceDollars = balanceDollars;
            this.ExpiringBalance = expiringBalance ?? throw new global::System.ArgumentNullException(nameof(expiringBalance));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Balance" /> class.
        /// </summary>
        public Balance()
        {
        }

    }
}