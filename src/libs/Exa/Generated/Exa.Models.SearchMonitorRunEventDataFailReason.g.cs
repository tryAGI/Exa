
#nullable enable

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    public enum SearchMonitorRunEventDataFailReason
    {
        /// <summary>
        ///
        /// </summary>
        ApiKeyInvalid,
        /// <summary>
        ///
        /// </summary>
        Forbidden,
        /// <summary>
        ///
        /// </summary>
        InsufficientCredits,
        /// <summary>
        ///
        /// </summary>
        InternalError,
        /// <summary>
        ///
        /// </summary>
        InvalidParams,
        /// <summary>
        ///
        /// </summary>
        RateLimited,
        /// <summary>
        ///
        /// </summary>
        SearchFailed,
        /// <summary>
        ///
        /// </summary>
        SearchUnavailable,
        /// <summary>
        ///
        /// </summary>
        SourceNotAvailable,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class SearchMonitorRunEventDataFailReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SearchMonitorRunEventDataFailReason value)
        {
            return value switch
            {
                SearchMonitorRunEventDataFailReason.ApiKeyInvalid => "api_key_invalid",
                SearchMonitorRunEventDataFailReason.Forbidden => "forbidden",
                SearchMonitorRunEventDataFailReason.InsufficientCredits => "insufficient_credits",
                SearchMonitorRunEventDataFailReason.InternalError => "internal_error",
                SearchMonitorRunEventDataFailReason.InvalidParams => "invalid_params",
                SearchMonitorRunEventDataFailReason.RateLimited => "rate_limited",
                SearchMonitorRunEventDataFailReason.SearchFailed => "search_failed",
                SearchMonitorRunEventDataFailReason.SearchUnavailable => "search_unavailable",
                SearchMonitorRunEventDataFailReason.SourceNotAvailable => "source_not_available",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SearchMonitorRunEventDataFailReason? ToEnum(string value)
        {
            return value switch
            {
                "api_key_invalid" => SearchMonitorRunEventDataFailReason.ApiKeyInvalid,
                "forbidden" => SearchMonitorRunEventDataFailReason.Forbidden,
                "insufficient_credits" => SearchMonitorRunEventDataFailReason.InsufficientCredits,
                "internal_error" => SearchMonitorRunEventDataFailReason.InternalError,
                "invalid_params" => SearchMonitorRunEventDataFailReason.InvalidParams,
                "rate_limited" => SearchMonitorRunEventDataFailReason.RateLimited,
                "search_failed" => SearchMonitorRunEventDataFailReason.SearchFailed,
                "search_unavailable" => SearchMonitorRunEventDataFailReason.SearchUnavailable,
                "source_not_available" => SearchMonitorRunEventDataFailReason.SourceNotAvailable,
                _ => null,
            };
        }
    }
}