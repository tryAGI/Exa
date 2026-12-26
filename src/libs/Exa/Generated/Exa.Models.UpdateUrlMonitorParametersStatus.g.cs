
#nullable enable

namespace Exa
{
    /// <summary>
    /// Update the monitor status (can only set to `active` or `paused`)
    /// </summary>
    public enum UpdateUrlMonitorParametersStatus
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
    public static class UpdateUrlMonitorParametersStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateUrlMonitorParametersStatus value)
        {
            return value switch
            {
                UpdateUrlMonitorParametersStatus.Active => "active",
                UpdateUrlMonitorParametersStatus.Paused => "paused",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateUrlMonitorParametersStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => UpdateUrlMonitorParametersStatus.Active,
                "paused" => UpdateUrlMonitorParametersStatus.Paused,
                _ => null,
            };
        }
    }
}