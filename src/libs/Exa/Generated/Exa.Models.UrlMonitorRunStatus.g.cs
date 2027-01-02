
#nullable enable

namespace Exa
{
    /// <summary>
    /// The status of the run
    /// </summary>
    public enum UrlMonitorRunStatus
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
    public static class UrlMonitorRunStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UrlMonitorRunStatus value)
        {
            return value switch
            {
                UrlMonitorRunStatus.Cancelled => "cancelled",
                UrlMonitorRunStatus.Completed => "completed",
                UrlMonitorRunStatus.Failed => "failed",
                UrlMonitorRunStatus.Pending => "pending",
                UrlMonitorRunStatus.Running => "running",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UrlMonitorRunStatus? ToEnum(string value)
        {
            return value switch
            {
                "cancelled" => UrlMonitorRunStatus.Cancelled,
                "completed" => UrlMonitorRunStatus.Completed,
                "failed" => UrlMonitorRunStatus.Failed,
                "pending" => UrlMonitorRunStatus.Pending,
                "running" => UrlMonitorRunStatus.Running,
                _ => null,
            };
        }
    }
}