
#nullable enable

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateUrlMonitorParametersWebhookEvent
    {
        /// <summary>
        ///
        /// </summary>
        MonitorCreated,
        /// <summary>
        ///
        /// </summary>
        MonitorDeleted,
        /// <summary>
        ///
        /// </summary>
        MonitorRunCompleted,
        /// <summary>
        ///
        /// </summary>
        MonitorRunCreated,
        /// <summary>
        ///
        /// </summary>
        MonitorUpdated,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class UpdateUrlMonitorParametersWebhookEventExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateUrlMonitorParametersWebhookEvent value)
        {
            return value switch
            {
                UpdateUrlMonitorParametersWebhookEvent.MonitorCreated => "monitor.created",
                UpdateUrlMonitorParametersWebhookEvent.MonitorDeleted => "monitor.deleted",
                UpdateUrlMonitorParametersWebhookEvent.MonitorRunCompleted => "monitor.run.completed",
                UpdateUrlMonitorParametersWebhookEvent.MonitorRunCreated => "monitor.run.created",
                UpdateUrlMonitorParametersWebhookEvent.MonitorUpdated => "monitor.updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateUrlMonitorParametersWebhookEvent? ToEnum(string value)
        {
            return value switch
            {
                "monitor.created" => UpdateUrlMonitorParametersWebhookEvent.MonitorCreated,
                "monitor.deleted" => UpdateUrlMonitorParametersWebhookEvent.MonitorDeleted,
                "monitor.run.completed" => UpdateUrlMonitorParametersWebhookEvent.MonitorRunCompleted,
                "monitor.run.created" => UpdateUrlMonitorParametersWebhookEvent.MonitorRunCreated,
                "monitor.updated" => UpdateUrlMonitorParametersWebhookEvent.MonitorUpdated,
                _ => null,
            };
        }
    }
}