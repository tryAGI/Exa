
#nullable enable

namespace Exa
{
    /// <summary>
    /// Update the monitor status (can only set to `active` or `paused`)
    /// </summary>
    public enum UpdateUrlMonitorTargetsParametersStatus
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Paused,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateUrlMonitorTargetsParametersStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateUrlMonitorTargetsParametersStatus value)
        {
            return value switch
            {
                UpdateUrlMonitorTargetsParametersStatus.Active => "active",
                UpdateUrlMonitorTargetsParametersStatus.Paused => "paused",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateUrlMonitorTargetsParametersStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => UpdateUrlMonitorTargetsParametersStatus.Active,
                "paused" => UpdateUrlMonitorTargetsParametersStatus.Paused,
                _ => null,
            };
        }
    }
}