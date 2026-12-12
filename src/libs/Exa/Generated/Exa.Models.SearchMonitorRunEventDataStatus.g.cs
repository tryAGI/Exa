
#nullable enable

namespace Exa
{
    /// <summary>
    /// The status of the run
    /// </summary>
    public enum SearchMonitorRunEventDataStatus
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
    public static class SearchMonitorRunEventDataStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this SearchMonitorRunEventDataStatus value)
        {
            return value switch
            {
                SearchMonitorRunEventDataStatus.Cancelled => "cancelled",
                SearchMonitorRunEventDataStatus.Completed => "completed",
                SearchMonitorRunEventDataStatus.Failed => "failed",
                SearchMonitorRunEventDataStatus.Pending => "pending",
                SearchMonitorRunEventDataStatus.Running => "running",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static SearchMonitorRunEventDataStatus? ToEnum(string value)
        {
            return value switch
            {
                "cancelled" => SearchMonitorRunEventDataStatus.Cancelled,
                "completed" => SearchMonitorRunEventDataStatus.Completed,
                "failed" => SearchMonitorRunEventDataStatus.Failed,
                "pending" => SearchMonitorRunEventDataStatus.Pending,
                "running" => SearchMonitorRunEventDataStatus.Running,
                _ => null,
            };
        }
    }
}