
#nullable enable

namespace Exa
{
    /// <summary>
    /// The status of the monitor. `active` monitors run on schedule and can be triggered manually. `paused` monitors do not run and must be set back to `active` before triggering. `disabled` monitors are auto-disabled after 10 consecutive authentication failures.
    /// </summary>
    public enum CreateUrlMonitorResponseEnumStatus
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
    public static class CreateUrlMonitorResponseEnumStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateUrlMonitorResponseEnumStatus value)
        {
            return value switch
            {
                CreateUrlMonitorResponseEnumStatus.Active => "active",
                CreateUrlMonitorResponseEnumStatus.Disabled => "disabled",
                CreateUrlMonitorResponseEnumStatus.Paused => "paused",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateUrlMonitorResponseEnumStatus? ToEnum(string value)
        {
            return value switch
            {
                "active" => CreateUrlMonitorResponseEnumStatus.Active,
                "disabled" => CreateUrlMonitorResponseEnumStatus.Disabled,
                "paused" => CreateUrlMonitorResponseEnumStatus.Paused,
                _ => null,
            };
        }
    }
}