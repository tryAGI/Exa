
#nullable enable

namespace Exa
{
    /// <summary>
    /// Update the monitor status (can only set to `active` or `paused`)
    /// </summary>
    public enum UpdateUrlMonitorInstructionsParametersStatus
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
    public static class UpdateUrlMonitorInstructionsParametersStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateUrlMonitorInstructionsParametersStatus value)
        {
            return value switch
            {
                UpdateUrlMonitorInstructionsParametersStatus.Active => "active",
                UpdateUrlMonitorInstructionsParametersStatus.Paused => "paused",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateUrlMonitorInstructionsParametersStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => UpdateUrlMonitorInstructionsParametersStatus.Active,
                "paused" => UpdateUrlMonitorInstructionsParametersStatus.Paused,
                _ => null,
            };
        }
    }
}