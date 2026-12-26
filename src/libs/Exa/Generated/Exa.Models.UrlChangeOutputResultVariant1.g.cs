
#nullable enable

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UrlChangeOutputResultVariant1
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// HTTP response status when known. Null when the fetch does not provide an HTTP status.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("statusCode")]
        public int? StatusCode { get; set; }

        /// <summary>
        /// When this page copy was fetched. Null when the fetch failed without returning a copy.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fetchedAt")]
        public global::System.DateTime? FetchedAt { get; set; }

        /// <summary>
        /// When the baseline copy compared against was fetched. Null on the first check.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("previousFetchedAt")]
        public global::System.DateTime? PreviousFetchedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        /// <default>false</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("hasChange")]
        public bool HasChange { get; set; } = false;

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        public global::Exa.UrlChangeOutputResultVariant1Error? Error { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UrlChangeOutputResultVariant1" /> class.
        /// </summary>
        /// <param name="url"></param>
        /// <param name="statusCode">
        /// HTTP response status when known. Null when the fetch does not provide an HTTP status.
        /// </param>
        /// <param name="fetchedAt">
        /// When this page copy was fetched. Null when the fetch failed without returning a copy.
        /// </param>
        /// <param name="previousFetchedAt">
        /// When the baseline copy compared against was fetched. Null on the first check.
        /// </param>
        /// <param name="error"></param>
        /// <param name="hasChange"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UrlChangeOutputResultVariant1(
            string url,
            int? statusCode,
            global::System.DateTime? fetchedAt,
            global::System.DateTime? previousFetchedAt,
            global::Exa.UrlChangeOutputResultVariant1Error? error,
            bool hasChange = false)
        {
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
            this.StatusCode = statusCode;
            this.FetchedAt = fetchedAt;
            this.PreviousFetchedAt = previousFetchedAt;
            this.HasChange = hasChange;
            this.Error = error;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UrlChangeOutputResultVariant1" /> class.
        /// </summary>
        public UrlChangeOutputResultVariant1()
        {
        }

        /// <summary>
        /// Creates a new <see cref="UrlChangeOutputResultVariant1"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static UrlChangeOutputResultVariant1 FromUrl(string url)
        {
            return new UrlChangeOutputResultVariant1
            {
                Url = url,
            };
        }

    }
}