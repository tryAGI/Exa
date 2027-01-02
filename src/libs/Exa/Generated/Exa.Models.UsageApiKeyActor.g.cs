
#nullable enable

namespace Exa
{
    /// <summary>
    /// A team API key, including keys a member created.
    /// </summary>
    public sealed partial class UsageApiKeyActor
    {
        /// <summary>
        /// Always `api_key`.
        /// </summary>
        /// <default>"api_key"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "api_key";

        /// <summary>
        /// The API key ID, as stored. Treat it as opaque.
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
        /// Initializes a new instance of the <see cref="UsageApiKeyActor" /> class.
        /// </summary>
        /// <param name="id">
        /// The API key ID, as stored. Treat it as opaque.
        /// </param>
        /// <param name="type">
        /// Always `api_key`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageApiKeyActor(
            string id,
            string type = "api_key")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageApiKeyActor" /> class.
        /// </summary>
        public UsageApiKeyActor()
        {
        }

        /// <summary>
        /// Creates a new <see cref="UsageApiKeyActor"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static UsageApiKeyActor FromId(string id)
        {
            return new UsageApiKeyActor
            {
                Id = id,
            };
        }

    }
}