
#nullable enable

namespace Exa
{
    /// <summary>
    ///
    /// </summary>
    public enum UpdateUrlMonitorInstructionsParametersWebhookEvent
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
    public static class UpdateUrlMonitorInstructionsParametersWebhookEventExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this UpdateUrlMonitorInstructionsParametersWebhookEvent value)
        {
            return value switch
            {
                UpdateUrlMonitorInstructionsParametersWebhookEvent.MonitorCreated => "monitor.created",
                UpdateUrlMonitorInstructionsParametersWebhookEvent.MonitorDeleted => "monitor.deleted",
                UpdateUrlMonitorInstructionsParametersWebhookEvent.MonitorRunCompleted => "monitor.run.completed",
                UpdateUrlMonitorInstructionsParametersWebhookEvent.MonitorRunCreated => "monitor.run.created",
                UpdateUrlMonitorInstructionsParametersWebhookEvent.MonitorUpdated => "monitor.updated",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static UpdateUrlMonitorInstructionsParametersWebhookEvent? ToEnum(string value)
        {
            return value switch
            {
                "monitor.created" => UpdateUrlMonitorInstructionsParametersWebhookEvent.MonitorCreated,
                "monitor.deleted" => UpdateUrlMonitorInstructionsParametersWebhookEvent.MonitorDeleted,
                "monitor.run.completed" => UpdateUrlMonitorInstructionsParametersWebhookEvent.MonitorRunCompleted,
                "monitor.run.created" => UpdateUrlMonitorInstructionsParametersWebhookEvent.MonitorRunCreated,
                "monitor.updated" => UpdateUrlMonitorInstructionsParametersWebhookEvent.MonitorUpdated,
                _ => null,
            };
        }
    }
}