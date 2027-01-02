
#nullable enable

namespace Exa
{
    /// <summary>
    /// An actor of a type not listed here. Treat it as a generic actor.
    /// </summary>
    public sealed partial class UsageOtherActor
    {
        /// <summary>
        /// Any other actor type.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; }

        /// <summary>
        /// The actor's ID.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageOtherActor" /> class.
        /// </summary>
        /// <param name="type">
        /// Any other actor type.
        /// </param>
        /// <param name="id">
        /// The actor's ID.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageOtherActor(
            string type,
            string id)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageOtherActor" /> class.
        /// </summary>
        public UsageOtherActor()
        {
        }

    }
}