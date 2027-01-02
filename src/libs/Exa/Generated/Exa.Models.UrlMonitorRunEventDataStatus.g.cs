
#nullable enable

namespace Exa
{
    /// <summary>
    /// The status of the run
    /// </summary>
    public enum UrlMonitorRunEventDataStatus
    {
        /// <summary>
        ///
        /// </summary>
        Cancelled,
        /// <summary>
        ///
        /// </summary>
        Completed,
        /// <summary>
        ///
        /// </summary>
        Failed,
        /// <summary>
        ///
        /// </summary>
        Pending,
        /// <summary>
        ///
        /// </summary>
        Running,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UrlMonitorRunEventDataStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UrlMonitorRunEventDataStatus value)
        {
            return value switch
            {
                UrlMonitorRunEventDataStatus.Cancelled => "cancelled",
                UrlMonitorRunEventDataStatus.Completed => "completed",
                UrlMonitorRunEventDataStatus.Failed => "failed",
                UrlMonitorRunEventDataStatus.Pending => "pending",
                UrlMonitorRunEventDataStatus.Running => "running",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UrlMonitorRunEventDataStatus? ToEnum(string value)
        {
            return value switch
            {
                "cancelled" => UrlMonitorRunEventDataStatus.Cancelled,
                "completed" => UrlMonitorRunEventDataStatus.Completed,
                "failed" => UrlMonitorRunEventDataStatus.Failed,
                "pending" => UrlMonitorRunEventDataStatus.Pending,
                "running" => UrlMonitorRunEventDataStatus.Running,
                _ => null,
            };
        }
    }
}