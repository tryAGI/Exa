
#nullable enable

namespace Exa
{
    /// <summary>
    /// The status of the monitor. `active` monitors run on schedule and can be triggered manually. `paused` monitors do not run and must be set back to `active` before triggering. `disabled` monitors are auto-disabled after 10 consecutive authentication failures.
    /// </summary>
    public enum UrlMonitorEnumStatus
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
    public static class UrlMonitorEnumStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UrlMonitorEnumStatus value)
        {
            return value switch
            {
                UrlMonitorEnumStatus.Active => "active",
                UrlMonitorEnumStatus.Disabled => "disabled",
                UrlMonitorEnumStatus.Paused => "paused",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UrlMonitorEnumStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => UrlMonitorEnumStatus.Active,
                "disabled" => UrlMonitorEnumStatus.Disabled,
                "paused" => UrlMonitorEnumStatus.Paused,
                _ => null,
            };
        }
    }
}