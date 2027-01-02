
#nullable enable

namespace Exa
{
    /// <summary>
    /// URL check results in target order. Quiet checks and page errors return hasChange: false with no content or diff. Extracted text must be nonblank. Summaries are limited to 4000 characters. Structured content and complete raw diffs are limited to 24 KiB each. Comparisons also fail above 4096 edits or 1 second of computation. These diff limits apply before instruction filtering. Diff-limit errors advance the baseline after reporting the failure. Other fetch or analysis errors preserve the last successful baseline. Runs complete even if every page has an error. Request-level failures fail the run. Follow nextCursor with GET of the same run to read more results.
    /// </summary>
    public sealed partial class UrlChangeOutput
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("results")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Exa.OneOf<global::Exa.UrlChangeOutputResultVariant1, global::Exa.UrlChangeOutputResultVariant2>> Results { get; set; }

        /// <summary>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hasMore")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HasMore { get; set; }

        /// <summary>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("nextCursor")]
        public string? NextCursor { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UrlChangeOutput" /> class.
        /// </summary>
        /// <param name="results"></param>
        /// <param name="hasMore">
        /// Default Value: false
        /// </param>
        /// <param name="nextCursor">
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UrlChangeOutput(
            global::System.Collections.Generic.IList<global::Exa.OneOf<global::Exa.UrlChangeOutputResultVariant1, global::Exa.UrlChangeOutputResultVariant2>> results,
            bool hasMore,
            string? nextCursor)
        {
            this.Results = results ?? throw new global::System.ArgumentNullException(nameof(results));
            this.HasMore = hasMore;
            this.NextCursor = nextCursor;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UrlChangeOutput" /> class.
        /// </summary>
        public UrlChangeOutput()
        {
        }

    }
}