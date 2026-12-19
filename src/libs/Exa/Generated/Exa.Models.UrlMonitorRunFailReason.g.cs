
#nullable enable

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    public enum UrlMonitorRunFailReason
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
    public static class UrlMonitorRunFailReasonExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UrlMonitorRunFailReason value)
        {
            return value switch
            {
                UrlMonitorRunFailReason.ApiKeyInvalid => "api_key_invalid",
                UrlMonitorRunFailReason.Forbidden => "forbidden",
                UrlMonitorRunFailReason.InsufficientCredits => "insufficient_credits",
                UrlMonitorRunFailReason.InternalError => "internal_error",
                UrlMonitorRunFailReason.InvalidParams => "invalid_params",
                UrlMonitorRunFailReason.RateLimited => "rate_limited",
                UrlMonitorRunFailReason.SearchFailed => "search_failed",
                UrlMonitorRunFailReason.SearchUnavailable => "search_unavailable",
                UrlMonitorRunFailReason.SourceNotAvailable => "source_not_available",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UrlMonitorRunFailReason? ToEnum(string value)
        {
            return value switch
            {
                "api_key_invalid" => UrlMonitorRunFailReason.ApiKeyInvalid,
                "forbidden" => UrlMonitorRunFailReason.Forbidden,
                "insufficient_credits" => UrlMonitorRunFailReason.InsufficientCredits,
                "internal_error" => UrlMonitorRunFailReason.InternalError,
                "invalid_params" => UrlMonitorRunFailReason.InvalidParams,
                "rate_limited" => UrlMonitorRunFailReason.RateLimited,
                "search_failed" => UrlMonitorRunFailReason.SearchFailed,
                "search_unavailable" => UrlMonitorRunFailReason.SearchUnavailable,
                "source_not_available" => UrlMonitorRunFailReason.SourceNotAvailable,
                _ => null,
            };
        }
    }
}