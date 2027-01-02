
#nullable enable

namespace Exa
{
    /// <summary>
    /// Confirmation that the API key was deleted. Requests with it are refused within seconds.
    /// </summary>
    public sealed partial class DeletedApiKey
    {
        /// <summary>
        /// The ID of the deleted api_key.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The object type, always `api_key.deleted`.
        /// </summary>
        /// <default>"api_key.deleted"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("object")]
        public string Object { get; set; } = "api_key.deleted";

        /// <summary>
        /// Always `true` for a successful delete.
        /// </summary>
        /// <default>true</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("deleted")]
        public bool Deleted { get; set; } = true;

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="DeletedApiKey" /> class.
        /// </summary>
        /// <param name="id">
        /// The ID of the deleted api_key.
        /// </param>
        /// <param name="object">
        /// The object type, always `api_key.deleted`.
        /// </param>
        /// <param name="deleted">
        /// Always `true` for a successful delete.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public DeletedApiKey(
            string id,
            string @object = "api_key.deleted",
            bool deleted = true)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Object = @object;
            this.Deleted = deleted;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DeletedApiKey" /> class.
        /// </summary>
        public DeletedApiKey()
        {
        }

        /// <summary>
        /// Creates a new <see cref="DeletedApiKey"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static DeletedApiKey FromId(string id)
        {
            return new DeletedApiKey
            {
                Id = id,
            };
        }

    }
}