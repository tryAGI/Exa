
#nullable enable

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    public enum UrlMonitorRunEventDataFailReason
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
    public static class UrlMonitorRunEventDataFailReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UrlMonitorRunEventDataFailReason value)
        {
            return value switch
            {
                UrlMonitorRunEventDataFailReason.ApiKeyInvalid => "api_key_invalid",
                UrlMonitorRunEventDataFailReason.Forbidden => "forbidden",
                UrlMonitorRunEventDataFailReason.InsufficientCredits => "insufficient_credits",
                UrlMonitorRunEventDataFailReason.InternalError => "internal_error",
                UrlMonitorRunEventDataFailReason.InvalidParams => "invalid_params",
                UrlMonitorRunEventDataFailReason.RateLimited => "rate_limited",
                UrlMonitorRunEventDataFailReason.SearchFailed => "search_failed",
                UrlMonitorRunEventDataFailReason.SearchUnavailable => "search_unavailable",
                UrlMonitorRunEventDataFailReason.SourceNotAvailable => "source_not_available",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UrlMonitorRunEventDataFailReason? ToEnum(string value)
        {
            return value switch
            {
                "api_key_invalid" => UrlMonitorRunEventDataFailReason.ApiKeyInvalid,
                "forbidden" => UrlMonitorRunEventDataFailReason.Forbidden,
                "insufficient_credits" => UrlMonitorRunEventDataFailReason.InsufficientCredits,
                "internal_error" => UrlMonitorRunEventDataFailReason.InternalError,
                "invalid_params" => UrlMonitorRunEventDataFailReason.InvalidParams,
                "rate_limited" => UrlMonitorRunEventDataFailReason.RateLimited,
                "search_failed" => UrlMonitorRunEventDataFailReason.SearchFailed,
                "search_unavailable" => UrlMonitorRunEventDataFailReason.SearchUnavailable,
                "source_not_available" => UrlMonitorRunEventDataFailReason.SourceNotAvailable,
                _ => null,
            };
        }
    }
}