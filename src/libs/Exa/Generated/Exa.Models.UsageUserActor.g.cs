
#nullable enable

namespace Exa
{
    /// <summary>
    /// A team member.
    /// </summary>
    public sealed partial class UsageUserActor
    {
        /// <summary>
        /// Always `user`.
        /// </summary>
        /// <default>"user"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "user";

        /// <summary>
        /// The user ID, as stored. Treat it as opaque.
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
        /// Initializes a new instance of the <see cref="UsageUserActor" /> class.
        /// </summary>
        /// <param name="id">
        /// The user ID, as stored. Treat it as opaque.
        /// </param>
        /// <param name="type">
        /// Always `user`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UsageUserActor(
            string id,
            string type = "user")
        {
            this.Type = type;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UsageUserActor" /> class.
        /// </summary>
        public UsageUserActor()
        {
        }

        /// <summary>
        /// Creates a new <see cref="UsageUserActor"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static UsageUserActor FromId(string id)
        {
            return new UsageUserActor
            {
                Id = id,
            };
        }

    }
}