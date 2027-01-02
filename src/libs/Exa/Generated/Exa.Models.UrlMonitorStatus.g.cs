
#nullable enable

namespace Exa
{
    /// <summary>
    /// The status of the monitor. `active` monitors run on schedule and can be triggered manually. `paused` monitors do not run and must be set back to `active` before triggering. `disabled` monitors are auto-disabled after 10 consecutive authentication failures.
    /// </summary>
    public enum UrlMonitorStatus
    {
        /// <summary>
        ///
        /// </summary>
        Active,
        /// <summary>
        ///
        /// </summary>
        Disabled,
        /// <summary>
        ///
        /// </summary>
        Paused,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UrlMonitorStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UrlMonitorStatus value)
        {
            return value switch
            {
                UrlMonitorStatus.Active => "active",
                UrlMonitorStatus.Disabled => "disabled",
                UrlMonitorStatus.Paused => "paused",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UrlMonitorStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => UrlMonitorStatus.Active,
                "disabled" => UrlMonitorStatus.Disabled,
                "paused" => UrlMonitorStatus.Paused,
                _ => null,
            };
        }
    }
}