
#nullable enable

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateUrlMonitorTargetsParametersWebhookEvent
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
    public static class UpdateUrlMonitorTargetsParametersWebhookEventExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateUrlMonitorTargetsParametersWebhookEvent value)
        {
            return value switch
            {
                UpdateUrlMonitorTargetsParametersWebhookEvent.MonitorCreated => "monitor.created",
                UpdateUrlMonitorTargetsParametersWebhookEvent.MonitorDeleted => "monitor.deleted",
                UpdateUrlMonitorTargetsParametersWebhookEvent.MonitorRunCompleted => "monitor.run.completed",
                UpdateUrlMonitorTargetsParametersWebhookEvent.MonitorRunCreated => "monitor.run.created",
                UpdateUrlMonitorTargetsParametersWebhookEvent.MonitorUpdated => "monitor.updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateUrlMonitorTargetsParametersWebhookEvent? ToEnum(string value)
        {
            return value switch
            {
                "monitor.created" => UpdateUrlMonitorTargetsParametersWebhookEvent.MonitorCreated,
                "monitor.deleted" => UpdateUrlMonitorTargetsParametersWebhookEvent.MonitorDeleted,
                "monitor.run.completed" => UpdateUrlMonitorTargetsParametersWebhookEvent.MonitorRunCompleted,
                "monitor.run.created" => UpdateUrlMonitorTargetsParametersWebhookEvent.MonitorRunCreated,
                "monitor.updated" => UpdateUrlMonitorTargetsParametersWebhookEvent.MonitorUpdated,
                _ => null,
            };
        }
    }
}